namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmSiparisler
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
            tabPage2 = new TabPage();
            btnTeslimAl = new Button();
            gridBekleyenler = new DataGridView();
            tabPage1 = new TabPage();
            btnKaydet = new Button();
            panel1 = new Panel();
            btnEkle = new Button();
            numAdet = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            txtIlacAra = new TextBox();
            label1 = new Label();
            cmbTedarikci = new ComboBox();
            panel2 = new Panel();
            gridSiparisListesi = new DataGridView();
            tabControl1 = new TabControl();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBekleyenler).BeginInit();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAdet).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSiparisListesi).BeginInit();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnTeslimAl);
            tabPage2.Controls.Add(gridBekleyenler);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1173, 845);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Bekleyen Siparişler / Mal Kabul";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.Font = new Font("Segoe UI", 12F);
            btnTeslimAl.Location = new Point(814, 7);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(356, 76);
            btnTeslimAl.TabIndex = 1;
            btnTeslimAl.Text = "TESLİM AL ";
            btnTeslimAl.UseVisualStyleBackColor = true;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // gridBekleyenler
            // 
            gridBekleyenler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridBekleyenler.Location = new Point(6, 89);
            gridBekleyenler.Name = "gridBekleyenler";
            gridBekleyenler.RowHeadersWidth = 51;
            gridBekleyenler.Size = new Size(1177, 558);
            gridBekleyenler.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnKaydet);
            tabPage1.Controls.Add(panel1);
            tabPage1.Controls.Add(panel2);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1173, 845);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Yeni Sipariş Oluştur";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 12F);
            btnKaydet.Location = new Point(945, 143);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(180, 76);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "SİPARİŞ OLUŞTUR";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnEkle);
            panel1.Controls.Add(numAdet);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtIlacAra);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(cmbTedarikci);
            panel1.Location = new Point(18, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(1133, 104);
            panel1.TabIndex = 0;
            // 
            // btnEkle
            // 
            btnEkle.Font = new Font("Segoe UI", 12F);
            btnEkle.Location = new Point(873, 34);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(234, 46);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "LİSTEYE EKLE";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // numAdet
            // 
            numAdet.Location = new Point(615, 53);
            numAdet.Name = "numAdet";
            numAdet.Size = new Size(175, 27);
            numAdet.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(615, 22);
            label3.Name = "label3";
            label3.Size = new Size(59, 28);
            label3.TabIndex = 4;
            label3.Text = "ADET";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(300, 22);
            label2.Name = "label2";
            label2.Size = new Size(95, 28);
            label2.TabIndex = 3;
            label2.Text = "İLAÇ ARA";
            // 
            // txtIlacAra
            // 
            txtIlacAra.Location = new Point(300, 53);
            txtIlacAra.Name = "txtIlacAra";
            txtIlacAra.Size = new Size(158, 27);
            txtIlacAra.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(25, 15);
            label1.Name = "label1";
            label1.Size = new Size(104, 28);
            label1.TabIndex = 1;
            label1.Text = "TEDARİKÇİ";
            // 
            // cmbTedarikci
            // 
            cmbTedarikci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTedarikci.FormattingEnabled = true;
            cmbTedarikci.Location = new Point(25, 53);
            cmbTedarikci.Name = "cmbTedarikci";
            cmbTedarikci.Size = new Size(151, 28);
            cmbTedarikci.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(gridSiparisListesi);
            panel2.Location = new Point(18, 143);
            panel2.Name = "panel2";
            panel2.Size = new Size(889, 684);
            panel2.TabIndex = 1;
            // 
            // gridSiparisListesi
            // 
            gridSiparisListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSiparisListesi.Dock = DockStyle.Fill;
            gridSiparisListesi.Location = new Point(0, 0);
            gridSiparisListesi.Name = "gridSiparisListesi";
            gridSiparisListesi.RowHeadersWidth = 51;
            gridSiparisListesi.Size = new Size(889, 684);
            gridSiparisListesi.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1181, 878);
            tabControl1.TabIndex = 2;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // FrmSiparisler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 902);
            Controls.Add(tabControl1);
            Name = "FrmSiparisler";
            Text = "FrmSiparisler";
            Load += FrmSiparisler_Load;
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridBekleyenler).EndInit();
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAdet).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSiparisListesi).EndInit();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage tabPage2;
        private TabPage tabPage1;
        private Button btnKaydet;
        private Panel panel1;
        private Button btnEkle;
        private NumericUpDown numAdet;
        private Label label3;
        private Label label2;
        private TextBox txtIlacAra;
        private Label label1;
        private ComboBox cmbTedarikci;
        private Panel panel2;
        private DataGridView gridSiparisListesi;
        private TabControl tabControl1;
        private Button btnTeslimAl;
        private DataGridView gridBekleyenler;
    }
}