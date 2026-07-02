namespace EnvanterBot
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.btnTest = new System.Windows.Forms.Button();
            this.btnArkaPlan = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnKontrol = new System.Windows.Forms.Button();
            this.btnEnvanter = new System.Windows.Forms.Button();
            this.listArabalar = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Tesla Envanter Bot";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(12, 12);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(75, 36);
            this.btnTest.TabIndex = 0;
            this.btnTest.Text = "Test";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnArkaPlan
            // 
            this.btnArkaPlan.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.6F);
            this.btnArkaPlan.Location = new System.Drawing.Point(107, 12);
            this.btnArkaPlan.Name = "btnArkaPlan";
            this.btnArkaPlan.Size = new System.Drawing.Size(75, 36);
            this.btnArkaPlan.TabIndex = 1;
            this.btnArkaPlan.Text = "ArkaPlana At";
            this.btnArkaPlan.UseVisualStyleBackColor = true;
            this.btnArkaPlan.Click += new System.EventHandler(this.btnArkaPlan_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(324, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Can TeslaTakip - V008 Beta";
            // 
            // btnKontrol
            // 
            this.btnKontrol.Location = new System.Drawing.Point(107, 64);
            this.btnKontrol.Name = "btnKontrol";
            this.btnKontrol.Size = new System.Drawing.Size(75, 36);
            this.btnKontrol.TabIndex = 5;
            this.btnKontrol.Text = "Kontrol";
            this.btnKontrol.UseVisualStyleBackColor = true;
            this.btnKontrol.Click += new System.EventHandler(this.btnKontrol_Click);
            // 
            // btnEnvanter
            // 
            this.btnEnvanter.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.6F);
            this.btnEnvanter.Location = new System.Drawing.Point(12, 64);
            this.btnEnvanter.Name = "btnEnvanter";
            this.btnEnvanter.Size = new System.Drawing.Size(75, 36);
            this.btnEnvanter.TabIndex = 6;
            this.btnEnvanter.Text = "Envantere Git";
            this.btnEnvanter.UseVisualStyleBackColor = true;
            this.btnEnvanter.Click += new System.EventHandler(this.btnEnvanter_Click);
            // 
            // listArabalar
            // 
            this.listArabalar.FormattingEnabled = true;
            this.listArabalar.ItemHeight = 16;
            this.listArabalar.Location = new System.Drawing.Point(198, 12);
            this.listArabalar.Name = "listArabalar";
            this.listArabalar.Size = new System.Drawing.Size(301, 84);
            this.listArabalar.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 133);
            this.Controls.Add(this.listArabalar);
            this.Controls.Add(this.btnEnvanter);
            this.Controls.Add(this.btnKontrol);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnArkaPlan);
            this.Controls.Add(this.btnTest);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Can\'ın Tesla Envanter Takip Botu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnArkaPlan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKontrol;
        private System.Windows.Forms.Button btnEnvanter;
        private System.Windows.Forms.ListBox listArabalar;
    }
}

