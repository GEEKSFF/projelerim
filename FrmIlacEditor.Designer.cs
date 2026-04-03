namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmIlacEditor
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
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtBarkod = new TextBox();
            txtAd = new TextBox();
            cmbKategori = new ComboBox();
            txtAlis = new TextBox();
            txtSatis = new TextBox();
            txtKdv = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(87, 30);
            label1.TabIndex = 0;
            label1.Text = "Barkod:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 52);
            label2.Name = "label2";
            label2.Size = new Size(88, 30);
            label2.TabIndex = 1;
            label2.Text = "İlaç Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(12, 94);
            label3.Name = "label3";
            label3.Size = new Size(100, 30);
            label3.TabIndex = 2;
            label3.Text = "Kategori:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(12, 136);
            label4.Name = "label4";
            label4.Size = new Size(107, 30);
            label4.TabIndex = 3;
            label4.Text = "Alış Fiyatı:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(12, 181);
            label5.Name = "label5";
            label5.Size = new Size(118, 30);
            label5.TabIndex = 4;
            label5.Text = "Satış Fiyatı:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13F);
            label6.Location = new Point(12, 224);
            label6.Name = "label6";
            label6.Size = new Size(97, 30);
            label6.TabIndex = 5;
            label6.Text = "KDV (%):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13F);
            label7.Location = new Point(12, 266);
            label7.Name = "label7";
            label7.Size = new Size(98, 30);
            label7.TabIndex = 6;
            label7.Text = "Aktif Mi?";
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(140, 14);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(174, 27);
            txtBarkod.TabIndex = 7;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(140, 55);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(174, 27);
            txtAd.TabIndex = 8;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(140, 96);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(174, 28);
            cmbKategori.TabIndex = 9;
            // 
            // txtAlis
            // 
            txtAlis.Location = new Point(140, 139);
            txtAlis.Name = "txtAlis";
            txtAlis.Size = new Size(174, 27);
            txtAlis.TabIndex = 10;
            // 
            // txtSatis
            // 
            txtSatis.Location = new Point(140, 184);
            txtSatis.Name = "txtSatis";
            txtSatis.Size = new Size(174, 27);
            txtSatis.TabIndex = 11;
            // 
            // txtKdv
            // 
            txtKdv.Location = new Point(140, 227);
            txtKdv.Name = "txtKdv";
            txtKdv.Size = new Size(174, 27);
            txtKdv.TabIndex = 12;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(140, 272);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(64, 24);
            chkAktif.TabIndex = 13;
            chkAktif.Text = "EVET";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(134, 312);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(180, 38);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(134, 365);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(180, 38);
            btnIptal.TabIndex = 15;
            btnIptal.Text = "IPTAL ET";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            // 
            // FrmIlacEditor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(316, 413);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(txtKdv);
            Controls.Add(txtSatis);
            Controls.Add(txtAlis);
            Controls.Add(cmbKategori);
            Controls.Add(txtAd);
            Controls.Add(txtBarkod);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmIlacEditor";
            Text = "FrmIlacEditor";
            Load += FrmIlacEditor_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtBarkod;
        private TextBox txtAd;
        private ComboBox cmbKategori;
        private TextBox txtAlis;
        private TextBox txtSatis;
        private TextBox txtKdv;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnIptal;
    }
}