namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmHastalar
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
            panel1 = new Panel();
            gridHastalar = new DataGridView();
            txtAra = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            btnTemizle = new Button();
            btnSil = new Button();
            btnKaydet = new Button();
            label8 = new Label();
            label7 = new Label();
            txtAdres = new TextBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtTC = new TextBox();
            cmbSGK = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHastalar).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(gridHastalar);
            panel1.Controls.Add(txtAra);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(22, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(725, 1031);
            panel1.TabIndex = 0;
            // 
            // gridHastalar
            // 
            gridHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHastalar.Location = new Point(3, 170);
            gridHastalar.Name = "gridHastalar";
            gridHastalar.RowHeadersWidth = 51;
            gridHastalar.Size = new Size(719, 858);
            gridHastalar.TabIndex = 2;
            gridHastalar.CellDoubleClick += gridHastalar_CellDoubleClick;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(19, 115);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(304, 27);
            txtAra.TabIndex = 1;
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(19, 50);
            label1.Name = "label1";
            label1.Size = new Size(115, 28);
            label1.TabIndex = 0;
            label1.Text = "HASTA ARA";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(btnTemizle);
            panel2.Controls.Add(btnSil);
            panel2.Controls.Add(btnKaydet);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txtAdres);
            panel2.Controls.Add(txtAd);
            panel2.Controls.Add(txtSoyad);
            panel2.Controls.Add(txtTelefon);
            panel2.Controls.Add(txtTC);
            panel2.Controls.Add(cmbSGK);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(762, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(469, 1031);
            panel2.TabIndex = 1;
            // 
            // btnTemizle
            // 
            btnTemizle.Font = new Font("Segoe UI", 12F);
            btnTemizle.ForeColor = SystemColors.ActiveCaptionText;
            btnTemizle.Location = new Point(89, 816);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(280, 54);
            btnTemizle.TabIndex = 17;
            btnTemizle.Text = "YENİ KAYIT";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnSil
            // 
            btnSil.Font = new Font("Segoe UI", 12F);
            btnSil.ForeColor = SystemColors.ActiveCaptionText;
            btnSil.Location = new Point(89, 727);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(280, 54);
            btnSil.TabIndex = 16;
            btnSil.Text = "SİL";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 12F);
            btnKaydet.ForeColor = SystemColors.ActiveCaptionText;
            btnKaydet.Location = new Point(89, 626);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(280, 54);
            btnKaydet.TabIndex = 15;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.Control;
            label8.Font = new Font("Segoe UI", 12F);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(45, 50);
            label8.Name = "label8";
            label8.Size = new Size(127, 28);
            label8.TabIndex = 3;
            label8.Text = "HASTA KAYIT";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.Control;
            label7.Font = new Font("Segoe UI", 12F);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(45, 449);
            label7.Name = "label7";
            label7.Size = new Size(104, 28);
            label7.TabIndex = 14;
            label7.Text = "SGK TÜRÜ";
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(45, 384);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(376, 27);
            txtAdres.TabIndex = 13;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(45, 201);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(376, 27);
            txtAd.TabIndex = 12;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(45, 262);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(376, 27);
            txtSoyad.TabIndex = 11;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(45, 323);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(376, 27);
            txtTelefon.TabIndex = 10;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(45, 140);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(376, 27);
            txtTC.TabIndex = 9;
            // 
            // cmbSGK
            // 
            cmbSGK.FormattingEnabled = true;
            cmbSGK.Items.AddRange(new object[] { "Emekli", "", "", "Çalışan", "", "", "Bağkur", "", "", "Yeşilkart", "", "", "Özel Sigorta" });
            cmbSGK.Location = new Point(45, 506);
            cmbSGK.Name = "cmbSGK";
            cmbSGK.Size = new Size(376, 28);
            cmbSGK.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.Control;
            label6.Font = new Font("Segoe UI", 12F);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(45, 353);
            label6.Name = "label6";
            label6.Size = new Size(62, 28);
            label6.TabIndex = 7;
            label6.Text = "Adres";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Control;
            label5.Font = new Font("Segoe UI", 12F);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(45, 292);
            label5.Name = "label5";
            label5.Size = new Size(74, 28);
            label5.TabIndex = 6;
            label5.Text = "Telefon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(45, 231);
            label4.Name = "label4";
            label4.Size = new Size(67, 28);
            label4.TabIndex = 5;
            label4.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(45, 170);
            label3.Name = "label3";
            label3.Size = new Size(37, 28);
            label3.TabIndex = 4;
            label3.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Font = new Font("Segoe UI", 12F);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(45, 109);
            label2.Name = "label2";
            label2.Size = new Size(92, 28);
            label2.TabIndex = 3;
            label2.Text = "TC Kimlik";
            // 
            // FrmHastalar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1237, 1055);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = SystemColors.Control;
            Name = "FrmHastalar";
            Text = "FrmHastalar";
            Load += FrmHastalar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridHastalar).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label7;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox txtTC;
        private ComboBox cmbSGK;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtAra;
        private Button btnTemizle;
        private Button btnSil;
        private Button btnKaydet;
        private Label label8;
        private TextBox txtAdres;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTelefon;
        private DataGridView gridHastalar;
    }
}