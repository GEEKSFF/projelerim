namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmSatis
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
            txtArama = new TextBox();
            label5 = new Label();
            label4 = new Label();
            btnEkle = new Button();
            txtBarkod = new TextBox();
            panel2 = new Panel();
            lblMusteriAd = new Label();
            button2 = new Button();
            button1 = new Button();
            groupBox1 = new GroupBox();
            rbKrediKarti = new RadioButton();
            rbNakit = new RadioButton();
            btnIptal = new Button();
            btnSatisYap = new Button();
            label1 = new Label();
            lblGenelToplam = new Label();
            panel3 = new Panel();
            gridSepet = new DataGridView();
            gridUrunler = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            splitter1 = new Splitter();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSepet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridUrunler).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(txtArama);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnEkle);
            panel1.Controls.Add(txtBarkod);
            panel1.Location = new Point(12, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(1148, 103);
            panel1.TabIndex = 0;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(95, 45);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(221, 27);
            txtArama.TabIndex = 4;
            txtArama.Click += txtArama_TextChanged;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 45);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 3;
            label5.Text = "İLAÇ ARA";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(453, 52);
            label4.Name = "label4";
            label4.Size = new Size(71, 20);
            label4.TabIndex = 2;
            label4.Text = "BARKOD ";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(927, 41);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 29);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "EKLE";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(569, 45);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(221, 27);
            txtBarkod.TabIndex = 0;
            txtBarkod.KeyDown += txtBarkod_KeyDown;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(lblMusteriAd);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(btnIptal);
            panel2.Controls.Add(btnSatisYap);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblGenelToplam);
            panel2.Location = new Point(12, 724);
            panel2.Name = "panel2";
            panel2.Size = new Size(1148, 160);
            panel2.TabIndex = 1;
            // 
            // lblMusteriAd
            // 
            lblMusteriAd.AutoSize = true;
            lblMusteriAd.Location = new Point(653, 56);
            lblMusteriAd.Name = "lblMusteriAd";
            lblMusteriAd.Size = new Size(73, 20);
            lblMusteriAd.TabIndex = 7;
            lblMusteriAd.Text = "MÜŞTERİ ";
            // 
            // button2
            // 
            button2.Location = new Point(513, 101);
            button2.Name = "button2";
            button2.Size = new Size(122, 38);
            button2.TabIndex = 6;
            button2.Text = "Müşteri SIFIRLA";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnMusteriSifirla_Click;
            // 
            // button1
            // 
            button1.Location = new Point(513, 38);
            button1.Name = "button1";
            button1.Size = new Size(122, 38);
            button1.TabIndex = 5;
            button1.Text = "Müşteri SEÇ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnHastaSec_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbKrediKarti);
            groupBox1.Controls.Add(rbNakit);
            groupBox1.Font = new Font("Segoe UI", 14F);
            groupBox1.Location = new Point(151, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(263, 120);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ödeme yöntemi";
            // 
            // rbKrediKarti
            // 
            rbKrediKarti.AutoSize = true;
            rbKrediKarti.Location = new Point(21, 63);
            rbKrediKarti.Name = "rbKrediKarti";
            rbKrediKarti.Size = new Size(230, 36);
            rbKrediKarti.TabIndex = 1;
            rbKrediKarti.TabStop = true;
            rbKrediKarti.Text = "\"Kredi Kartı / POS\"";
            rbKrediKarti.UseVisualStyleBackColor = true;
            // 
            // rbNakit
            // 
            rbNakit.AutoSize = true;
            rbNakit.Location = new Point(21, 33);
            rbNakit.Name = "rbNakit";
            rbNakit.Size = new Size(109, 36);
            rbNakit.TabIndex = 0;
            rbNakit.TabStop = true;
            rbNakit.Text = "\"Nakit\"";
            rbNakit.UseVisualStyleBackColor = true;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(960, 82);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(155, 57);
            btnIptal.TabIndex = 3;
            btnIptal.Text = "İPTAL ET";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            // 
            // btnSatisYap
            // 
            btnSatisYap.Location = new Point(960, 19);
            btnSatisYap.Name = "btnSatisYap";
            btnSatisYap.Size = new Size(155, 57);
            btnSatisYap.TabIndex = 2;
            btnSatisYap.Text = "SATIŞI TAMAMLA";
            btnSatisYap.UseVisualStyleBackColor = true;
            btnSatisYap.Click += btnSatisYap_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(25, 19);
            label1.Name = "label1";
            label1.Size = new Size(120, 37);
            label1.TabIndex = 1;
            label1.Text = "TOPLAM";
            // 
            // lblGenelToplam
            // 
            lblGenelToplam.AutoSize = true;
            lblGenelToplam.Font = new Font("Segoe UI", 14F);
            lblGenelToplam.Location = new Point(40, 72);
            lblGenelToplam.Name = "lblGenelToplam";
            lblGenelToplam.Size = new Size(78, 32);
            lblGenelToplam.TabIndex = 0;
            lblGenelToplam.Text = "0,00 ₺";
            lblGenelToplam.Click += lblGenelToplam_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(gridSepet);
            panel3.Controls.Add(gridUrunler);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(splitter1);
            panel3.Location = new Point(12, 136);
            panel3.Name = "panel3";
            panel3.Size = new Size(1148, 573);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint;
            // 
            // gridSepet
            // 
            gridSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSepet.Location = new Point(18, 58);
            gridSepet.Name = "gridSepet";
            gridSepet.RowHeadersWidth = 51;
            gridSepet.ScrollBars = ScrollBars.Horizontal;
            gridSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSepet.Size = new Size(356, 499);
            gridSepet.TabIndex = 4;
            // 
            // gridUrunler
            // 
            gridUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridUrunler.Location = new Point(429, 58);
            gridUrunler.Name = "gridUrunler";
            gridUrunler.RowHeadersWidth = 51;
            gridUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUrunler.Size = new Size(686, 499);
            gridUrunler.TabIndex = 3;
            gridUrunler.CellDoubleClick += gridUrunler_CellDoubleClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(429, 25);
            label3.Name = "label3";
            label3.Size = new Size(125, 20);
            label3.TabIndex = 2;
            label3.Text = "ÜRÜN KATALOĞU";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 25);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 1;
            label2.Text = "SEPET LİSTESİ";
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(401, 573);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // FrmSatis
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1215, 929);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmSatis";
            Text = "FrmSatis";
            Load += FrmSatis_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridSepet).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridUrunler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnEkle;
        private TextBox txtBarkod;
        private Panel panel2;
        private Label lblGenelToplam;
        private Button btnSatisYap;
        private Label label1;
        private Button btnIptal;
        private Panel panel3;
        private DataGridView gridUrunler;
        private DataGridView gridSepet;
        private Label label3;
        private Label label2;
        private Splitter splitter1;
        
        private TextBox txtArama;
        private Label label5;
        private Label label4;
        private GroupBox groupBox1;
        private RadioButton rbKrediKarti;
        private RadioButton rbNakit;
        private Button button2;
        private Button button1;
        private Label lblMusteriAd;
    }
}