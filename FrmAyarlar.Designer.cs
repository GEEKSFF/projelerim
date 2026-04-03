namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmAyarlar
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtFirmaAdi = new TextBox();
            txtTelefon = new TextBox();
            txtAdres = new TextBox();
            txtVergiNo = new TextBox();
            btnKaydet = new Button();
            btnYedekle = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 26);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(115, 32);
            label1.TabIndex = 0;
            label1.Text = "Firma Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 95);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(93, 32);
            label2.TabIndex = 1;
            label2.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 159);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(74, 32);
            label3.TabIndex = 2;
            label3.Text = "Adres";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 224);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(107, 32);
            label4.TabIndex = 3;
            label4.Text = "Vergi No";
            // 
            // txtFirmaAdi
            // 
            txtFirmaAdi.Location = new Point(174, 23);
            txtFirmaAdi.Name = "txtFirmaAdi";
            txtFirmaAdi.Size = new Size(173, 39);
            txtFirmaAdi.TabIndex = 4;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(174, 88);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(173, 39);
            txtTelefon.TabIndex = 5;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(174, 152);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(173, 39);
            txtAdres.TabIndex = 6;
            // 
            // txtVergiNo
            // 
            txtVergiNo.Location = new Point(174, 217);
            txtVergiNo.Name = "txtVergiNo";
            txtVergiNo.Size = new Size(173, 39);
            txtVergiNo.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(389, 23);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(152, 104);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "AYARLARI KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnYedekle
            // 
            btnYedekle.Location = new Point(389, 153);
            btnYedekle.Name = "btnYedekle";
            btnYedekle.Size = new Size(152, 103);
            btnYedekle.TabIndex = 9;
            btnYedekle.Text = "VERİTABANI YEDEKLE";
            btnYedekle.UseVisualStyleBackColor = true;
            btnYedekle.Click += btnYedekle_Click;
            // 
            // FrmAyarlar
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 307);
            Controls.Add(btnYedekle);
            Controls.Add(btnKaydet);
            Controls.Add(txtVergiNo);
            Controls.Add(txtAdres);
            Controls.Add(txtTelefon);
            Controls.Add(txtFirmaAdi);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmAyarlar";
            Text = "FrmAyarlar";
            Load += FrmAyarlar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtFirmaAdi;
        private TextBox txtTelefon;
        private TextBox txtAdres;
        private TextBox txtVergiNo;
        private Button btnKaydet;
        private Button btnYedekle;
    }
}