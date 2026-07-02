using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Security.Policy;
using System.Globalization;


namespace EnvanterBot
{
    public partial class Form1 : Form
    {
        // ——— Telegram Ayarları ———
        private static string TelegramToken = "";
        private static string TelegramChatId = "";

        // " 📊 ⚠️ ✖ 🚗 🚀 → 🔔 ❌ 🎨 💰 "


        // ——— Envanter URL’i ———
        private const string InventoryUrl =
            "https://www.tesla.com/tr_TR/inventory/new/my?arrangeby=plh&zip=34890&range=0";

        // http bağlantısı yarın ayrı ayrı değil burda yap hata verio
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            LoadSettings();

            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            client.DefaultRequestHeaders.Add("Accept", "application/json, text/plain, */*");
            client.DefaultRequestHeaders.Add("Accept-Language", "tr-TR,tr;q=0.9");// en-GB,en;q=0.9
        }

        private void LoadSettings()
        {
            try
            {
                string fileName = "appsettings.json";
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

                // Geliştirme aşamasında (Visual Studio Debug/Release çalışırken)
                // proje kök dizinindeki appsettings.json'ı da kontrol et
                if (!File.Exists(path))
                {
                    string devPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", fileName);
                    if (File.Exists(devPath))
                    {
                        path = devPath;
                    }
                }

                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    var config = JObject.Parse(json);
                    TelegramToken = config["TelegramToken"]?.ToString() ?? "";
                    TelegramChatId = config["TelegramChatId"]?.ToString() ?? "";
                }
                else
                {
                    WriteLog("UYARI: appsettings.json dosyası bulunamadı! Telegram bildirimleri çalışmayabilir.");
                }
            }
            catch (Exception ex)
            {
                WriteLog($"Ayarlar yüklenirken hata oluştu: {ex.Message}");
            }
        }

        private async void Timer1_Tick(object sender, EventArgs e)
        {
            WriteLog("Timer Tetiklendi.");
            timer1.Stop();
            await KontrolVeBildirimYap();
            timer1.Start();


            // Timer'ı rastgele 5-10 dakika arası ayarla
            //Random rnd = new Random();
            //int dakika = rnd.Next(1, 2); // 5 ile 10 dahil
            //timer1.Interval = dakika * 60 * 1000; // Dakikayı milisaniyeye çevir
        }

        private async Task KontrolVeBildirimYap()
        {
            try
            {
                string url = "https://www.tesla.com/inventory/api/v4/inventory-results?query=%7B%22query%22%3A%7B%22model%22%3A%22my%22%2C%22condition%22%3A%22new%22%2C%22options%22%3A%7B%7D%2C%22arrangeby%22%3A%22Price%22%2C%22order%22%3A%22asc%22%2C%22market%22%3A%22TR%22%2C%22language%22%3A%22tr%22%2C%22super_region%22%3A%22north%20america%22%2C%22lng%22%3A32.4206%2C%22lat%22%3A37.9275%2C%22zip%22%3A%2242100%22%2C%22range%22%3A0%2C%22region%22%3A%22TR%22%7D%2C%22offset%22%3A0%2C%22count%22%3A24%2C%22outsideOffset%22%3A0%2C%22outsideSearch%22%3Afalse%2C%22isFalconDeliverySelectionEnabled%22%3Atrue%2C%22version%22%3A%22v2%22%7D";
                //string url = "https://www.tesla.com/inventory/api/v4/inventory-results?query=%7B%22query%22%3A%7B%22model%22%3A%22my%22%2C%22condition%22%3A%22new%22%2C%22options%22%3A%7B%7D%2C%22arrangeby%22%3A%22Price%22%2C%22order%22%3A%22asc%22%2C%22market%22%3A%22GB%22%2C%22language%22%3A%22en%22%2C%22super_region%22%3A%22north%20america%22%2C%22lng%22%3A-0.1415627%2C%22lat%22%3A51.50101009999999%2C%22zip%22%3A%22SW1A%201AA%22%2C%22range%22%3A0%2C%22region%22%3A%22England%22%7D%2C%22offset%22%3A0%2C%22count%22%3A24%2C%22outsideOffset%22%3A0%2C%22outsideSearch%22%3Afalse%2C%22isFalconDeliverySelectionEnabled%22%3Atrue%2C%22version%22%3A%22v2%22%7D";

                string json = await client.GetStringAsync(url);

                JObject obj = JObject.Parse(json);
                var vehicles = obj["results"] as JArray;

                if (vehicles == null || vehicles.Count == 0)
                {
                    await TelegramaMesajGonder("❌ *TeslaBot:* Şu anda envanterde hiç araç yok :(");
                    listArabalar.Items.Clear();
                    return;
                }

                StringBuilder mesajBuilder = new StringBuilder();
                mesajBuilder.AppendLine($"🚀 *TeslaBot:* Toplam *{vehicles.Count}* araç bulundu: \n");

                foreach (var vehicle in vehicles)
                {
                    string trimVariantCode = vehicle["TrimVariantCode"]?.ToString() ?? "";
                    bool isJuniper = trimVariantCode.Contains("NV36");

                    string modelCode = vehicle["Model"]?.ToString() ?? "Bilinmiyor";
                    string modelName = ModelKodunuIsmeCevir(modelCode); // my -> Model Y, ms -> Model S gibi

                    // Renk bilgisini düzgün çıkar
                    var paintArray = vehicle["PAINT"] as JArray;
                    string paintColor = "Renk Bilinmiyor";

                    if (paintArray != null && paintArray.Count > 0)
                    {
                        paintColor = PaintKodunuIsmeCevir(paintArray[0]?.ToString() ?? ""); // Array'den ilk elemanı al
                    }

                    long priceValue = vehicle["InventoryPrice"]?.Value<long>()
                                    ?? vehicle["PurchasePrice"]?.Value<long>()
                                    ?? vehicle["Price"]?.Value<long>()
                                    ?? 0L;

                    string priceText = priceValue > 0
                        ? priceValue.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " ₺"
                        : "Fiyat Bilinmiyor";

                    if(isJuniper)
                    {
                        modelName = "Juniper";
                    }

                    listArabalar.Items.Clear();
                    listArabalar.Items.Add($"{modelName} - {paintColor} - {priceText}");

                    mesajBuilder.AppendLine($"🚗 {modelName}\n🎨 *Renk:* {paintColor}\n💰 *Fiyat:* {priceText}\n");

                    WriteLog("Veriler API'dan başarıyla çekildi.");

                }

                await TelegramaMesajGonder(mesajBuilder.ToString());
            }
            catch (Exception ex)
            {
                await TelegramaMesajGonder($"❗Telegrama mesaj gönderilirken hata oluştu: {ex.Message}");
                MessageBox.Show($"TG Bir hata oluştu: {ex.Message}");
            }
        }

        private string ModelKodunuIsmeCevir(string kod)
        {
            switch (kod)
            {
                case "my": return "Model Y";
                case "ms": return "Model S";
                case "mx": return "Model X";
                case "m3": return "Model 3";
                default: return "Bilinmeyen Model";
            }
        }

        private string PaintKodunuIsmeCevir(string kod)
        {
            switch (kod)
            {
                case "WHITE": return "Beyaz";
                case "BLACK": return "Siyah";
                case "MIDNIGHT_SILVER": return "Gri";
                case "DEEP_BLUE": return "Mavi";
                case "RED_MULTI_COAT": return "Kırmızı";
                case "CHERRY": return "Cherry";
                case "PEARL_WHITE": return "İnci Beyazı";
                case "SOLID_BLACK": return "Düz Siyah";
                case "STEALTH_GRAY": return "Gizli Gri";
                default: return kod;
            }
        }


        private async Task TelegramaMesajGonder(string mesaj)
        {
            string url = $"https://api.telegram.org/bot{TelegramToken}/sendMessage?chat_id={TelegramChatId}&text={Uri.EscapeDataString(mesaj)}&parse_mode=Markdown";

            WriteLog("Telegram mesajı başarıyla gönderildi.");

            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Telegram mesajı gönderilemedi.");

                    WriteLog("Status Code başarılı olmadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}");

                WriteLog($"Telegram mesajı gönderilirken hata oluştu: {ex.Message}");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            notifyIcon1.Visible = false;
            base.OnFormClosing(e);
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            // Test bildirimleri
            notifyIcon1.BalloonTipTitle = "🔔 Test Bildirimi";
            notifyIcon1.BalloonTipText = "Bu bir testtir, bildirimler çalışıyor!";
            notifyIcon1.ShowBalloonTip(3000);

            await TelegramaMesajGonder($"🔔 *TeslaBot:* Test! Sistem çalışıyor!");
            
            WriteLog("Test yapıldı.");
        }

        private void btnArkaPlan_Click(object sender, EventArgs e)
        {
            Form formBot = new Form();
            this.Hide();
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Form formBot = new Form();
            this.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MaximizeBox = false;
            MinimizeBox = false;

            //timer1.Interval = 1000 * 60 * 5; // static olarak kaç dk'de bir kontrol edicek // 5
            //timer1.Start();

            Random rnd = new Random();
            int saniye = rnd.Next(90, 151); // 90–150 sn
            timer1.Interval = saniye * 1000;

            timer1.Start();
            WriteLog($"Interval: {saniye} sn");
        }

        private void WriteLog(string message)
        {
            // Uygulamanın çalıştığı klasöre bot.log oluşturur / ekler
            var logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "bot.log"
            );
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}\n";
            File.AppendAllText(logPath, line);
        }

        private void btnCalistir_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private async void btnKontrol_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            await KontrolVeBildirimYap();
            MessageBox.Show("Program yeniden başlatılana kadar otomatik kontrol askıya alınmıştır. " +
                "Sadece MANUEL olarak butona basarak kontrol edebilirsiniz.", "Dikkat!", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            WriteLog("Manuel moda geçildi. (Kontrol Butonu)");
        }

        private void btnEnvanter_Click(object sender, EventArgs e)
        {
            string linkEnv = "https://www.tesla.com/tr_TR/inventory/new/my?arrangeby=plh&zip=34890&range=0";
            
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = linkEnv,
                UseShellExecute = true
            });
        }
    }
}
