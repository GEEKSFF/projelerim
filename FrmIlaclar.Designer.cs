namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmIlaclar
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
            btnYeni = new Button();
            btnDuzenle = new Button();
            btnSil = new Button();
            btnStokEkle = new Button();
            pnlIslemler = new Panel();
            label5 = new Label();
            pnlFiltre = new Panel();
            checkBox2 = new CheckBox();
            chkKritik = new CheckBox();
            cmbKategori = new ComboBox();
            txtAra = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel3 = new Panel();
            gridIlaclar = new DataGridView();
            pnlAlt = new Panel();
            lblStokDegeri = new Label();
            lblToplamKayit = new Label();
            pnlIslemler.SuspendLayout();
            pnlFiltre.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridIlaclar).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            // 
            // btnYeni
            // 
            btnYeni.Location = new Point(184, 0);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(193, 88);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "YENİ KART";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.Location = new Point(393, 0);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(193, 88);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "DÜZENLE";
            btnDuzenle.UseVisualStyleBackColor = true;
            btnDuzenle.Click += btnDuzenle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(609, 0);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(193, 88);
            btnSil.TabIndex = 2;
            btnSil.Text = "SİL";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnStokEkle
            // 
            btnStokEkle.Location = new Point(822, 0);
            btnStokEkle.Name = "btnStokEkle";
            btnStokEkle.Size = new Size(193, 88);
            btnStokEkle.TabIndex = 3;
            btnStokEkle.Text = "STOK EKLE";
            btnStokEkle.UseVisualStyleBackColor = true;
            btnStokEkle.Click += btnStokEkle_Click;
            // 
            // pnlIslemler
            // 
            pnlIslemler.Controls.Add(label5);
            pnlIslemler.Controls.Add(btnYeni);
            pnlIslemler.Controls.Add(btnStokEkle);
            pnlIslemler.Controls.Add(btnDuzenle);
            pnlIslemler.Controls.Add(btnSil);
            pnlIslemler.Location = new Point(12, 12);
            pnlIslemler.Name = "pnlIslemler";
            pnlIslemler.Size = new Size(1114, 144);
            pnlIslemler.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(13, 10);
            label5.Name = "label5";
            label5.Size = new Size(143, 28);
            label5.TabIndex = 8;
            label5.Text = "İLAÇ AYARLARI";
            // 
            // pnlFiltre
            // 
            pnlFiltre.Controls.Add(checkBox2);
            pnlFiltre.Controls.Add(chkKritik);
            pnlFiltre.Controls.Add(cmbKategori);
            pnlFiltre.Controls.Add(txtAra);
            pnlFiltre.Controls.Add(label4);
            pnlFiltre.Controls.Add(label3);
            pnlFiltre.Controls.Add(label2);
            pnlFiltre.Controls.Add(label1);
            pnlFiltre.Location = new Point(12, 162);
            pnlFiltre.Name = "pnlFiltre";
            pnlFiltre.Size = new Size(1114, 170);
            pnlFiltre.TabIndex = 5;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Segoe UI", 14F);
            checkBox2.Location = new Point(822, 95);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(193, 36);
            checkBox2.TabIndex = 7;
            checkBox2.Text = "Tarihi Geçenler";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // chkKritik
            // 
            chkKritik.AutoSize = true;
            chkKritik.Font = new Font("Segoe UI", 14F);
            chkKritik.Location = new Point(822, 53);
            chkKritik.Name = "chkKritik";
            chkKritik.Size = new Size(169, 36);
            chkKritik.TabIndex = 6;
            chkKritik.Text = "Kritik Stoklar";
            chkKritik.UseVisualStyleBackColor = true;
            chkKritik.CheckedChanged += chkKritik_CheckedChanged;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(425, 105);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(248, 28);
            cmbKategori.TabIndex = 5;
            cmbKategori.SelectedIndexChanged += chkKritik_CheckedChanged;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(53, 105);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(223, 27);
            txtAra.TabIndex = 4;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(822, 22);
            label4.Name = "label4";
            label4.Size = new Size(84, 28);
            label4.TabIndex = 3;
            label4.Text = "DURUM";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(425, 58);
            label3.Name = "label3";
            label3.Size = new Size(102, 28);
            label3.TabIndex = 2;
            label3.Text = "KATEGORİ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(53, 58);
            label2.Name = "label2";
            label2.Size = new Size(161, 28);
            label2.TabIndex = 1;
            label2.Text = "BARKOT/AD ARA";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(235, 28);
            label1.TabIndex = 0;
            label1.Text = "FİLTRELEME SEÇENEKLERİ";
            // 
            // panel3
            // 
            panel3.Controls.Add(gridIlaclar);
            panel3.Location = new Point(12, 338);
            panel3.Name = "panel3";
            panel3.Size = new Size(1114, 456);
            panel3.TabIndex = 6;
            // 
            // gridIlaclar
            // 
            gridIlaclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridIlaclar.Dock = DockStyle.Fill;
            gridIlaclar.Location = new Point(0, 0);
            gridIlaclar.Name = "gridIlaclar";
            gridIlaclar.RowHeadersWidth = 51;
            gridIlaclar.Size = new Size(1114, 456);
            gridIlaclar.TabIndex = 0;
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(lblStokDegeri);
            pnlAlt.Controls.Add(lblToplamKayit);
            pnlAlt.Location = new Point(12, 800);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(1114, 84);
            pnlAlt.TabIndex = 7;
            // 
            // lblStokDegeri
            // 
            lblStokDegeri.AutoSize = true;
            lblStokDegeri.Font = new Font("Segoe UI", 14F);
            lblStokDegeri.Location = new Point(624, 24);
            lblStokDegeri.Name = "lblStokDegeri";
            lblStokDegeri.Size = new Size(258, 32);
            lblStokDegeri.TabIndex = 1;
            lblStokDegeri.Text = "\"Toplam Değer: 0,00 ₺\"";
            // 
            // lblToplamKayit
            // 
            lblToplamKayit.AutoSize = true;
            lblToplamKayit.Font = new Font("Segoe UI", 14F);
            lblToplamKayit.Location = new Point(73, 24);
            lblToplamKayit.Name = "lblToplamKayit";
            lblToplamKayit.Size = new Size(175, 32);
            lblToplamKayit.TabIndex = 0;
            lblToplamKayit.Text = "\"Kayıt Sayısı: 0\"";
            // 
            // FrmIlaclar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 893);
            Controls.Add(pnlAlt);
            Controls.Add(panel3);
            Controls.Add(pnlFiltre);
            Controls.Add(pnlIslemler);
            Name = "FrmIlaclar";
            Text = "FrmIlaclar";
            Load += FrmIlaclar_Load;
            pnlIslemler.ResumeLayout(false);
            pnlIslemler.PerformLayout();
            pnlFiltre.ResumeLayout(false);
            pnlFiltre.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridIlaclar).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnYeni;
        private Button btnDuzenle;
        private Button btnSil;
        private Button btnStokEkle;
        private Panel pnlFiltre;
        private Panel pnlIslemler;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label5;
        private CheckBox checkBox2;
        private CheckBox chkKritik;
        private ComboBox cmbKategori;
        private TextBox txtAra;
        private Panel panel3;
        private Panel pnlAlt;
        private DataGridView gridIlaclar;
        private Label lblToplamKayit;
        private Label lblStokDegeri;
    }
}