namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmKasa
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
            panel4 = new Panel();
            lblGunlukGider = new Label();
            label3 = new Label();
            panel3 = new Panel();
            lblGunlukSatis = new Label();
            label2 = new Label();
            panel2 = new Panel();
            lblToplamBakiye = new Label();
            label1 = new Label();
            panel5 = new Panel();
            gridKasa = new DataGridView();
            label4 = new Label();
            panel6 = new Panel();
            numGiderTutar = new NumericUpDown();
            txtGiderAciklama = new TextBox();
            label8 = new Label();
            btnGiderEkle = new Button();
            label7 = new Label();
            cmbGiderTuru = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridKasa).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiderTutar).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(1238, 153);
            panel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveBorder;
            panel4.Controls.Add(lblGunlukGider);
            panel4.Controls.Add(label3);
            panel4.Font = new Font("Segoe UI", 14F);
            panel4.Location = new Point(888, 17);
            panel4.Name = "panel4";
            panel4.Size = new Size(278, 120);
            panel4.TabIndex = 1;
            // 
            // lblGunlukGider
            // 
            lblGunlukGider.AutoSize = true;
            lblGunlukGider.Font = new Font("Segoe UI", 12F);
            lblGunlukGider.Location = new Point(28, 64);
            lblGunlukGider.Name = "lblGunlukGider";
            lblGunlukGider.Size = new Size(23, 28);
            lblGunlukGider.TabIndex = 4;
            lblGunlukGider.Text = "₺";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(28, 18);
            label3.Name = "label3";
            label3.Size = new Size(148, 28);
            label3.TabIndex = 3;
            label3.Text = "TOPLAM GİDER";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveBorder;
            panel3.Controls.Add(lblGunlukSatis);
            panel3.Controls.Add(label2);
            panel3.Font = new Font("Segoe UI", 14F);
            panel3.Location = new Point(453, 17);
            panel3.Name = "panel3";
            panel3.Size = new Size(278, 120);
            panel3.TabIndex = 1;
            // 
            // lblGunlukSatis
            // 
            lblGunlukSatis.AutoSize = true;
            lblGunlukSatis.Font = new Font("Segoe UI", 12F);
            lblGunlukSatis.Location = new Point(26, 64);
            lblGunlukSatis.Name = "lblGunlukSatis";
            lblGunlukSatis.Size = new Size(23, 28);
            lblGunlukSatis.TabIndex = 3;
            lblGunlukSatis.Text = "₺";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(24, 18);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 2;
            label2.Text = "GÜNLÜK SATIŞ";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.Controls.Add(lblToplamBakiye);
            panel2.Controls.Add(label1);
            panel2.Font = new Font("Segoe UI", 14F);
            panel2.ForeColor = SystemColors.ControlText;
            panel2.Location = new Point(25, 17);
            panel2.Name = "panel2";
            panel2.Size = new Size(278, 120);
            panel2.TabIndex = 0;
            // 
            // lblToplamBakiye
            // 
            lblToplamBakiye.AutoSize = true;
            lblToplamBakiye.Font = new Font("Segoe UI", 12F);
            lblToplamBakiye.Location = new Point(21, 64);
            lblToplamBakiye.Name = "lblToplamBakiye";
            lblToplamBakiye.Size = new Size(23, 28);
            lblToplamBakiye.TabIndex = 2;
            lblToplamBakiye.Text = "₺";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(21, 18);
            label1.Name = "label1";
            label1.Size = new Size(142, 28);
            label1.TabIndex = 1;
            label1.Text = "TOPLAM KASA";
            // 
            // panel5
            // 
            panel5.Controls.Add(gridKasa);
            panel5.Controls.Add(label4);
            panel5.Location = new Point(13, 171);
            panel5.Name = "panel5";
            panel5.Size = new Size(1237, 508);
            panel5.TabIndex = 1;
            // 
            // gridKasa
            // 
            gridKasa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridKasa.Location = new Point(-1, 26);
            gridKasa.Name = "gridKasa";
            gridKasa.RowHeadersWidth = 51;
            gridKasa.Size = new Size(1166, 456);
            gridKasa.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(139, 23);
            label4.TabIndex = 0;
            label4.Text = "HAREKET LİSTESİ";
            // 
            // panel6
            // 
            panel6.Controls.Add(numGiderTutar);
            panel6.Controls.Add(txtGiderAciklama);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(btnGiderEkle);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(cmbGiderTuru);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(label5);
            panel6.Font = new Font("Segoe UI", 14F);
            panel6.Location = new Point(13, 706);
            panel6.Name = "panel6";
            panel6.Size = new Size(1237, 200);
            panel6.TabIndex = 2;
            // 
            // numGiderTutar
            // 
            numGiderTutar.DecimalPlaces = 2;
            numGiderTutar.Location = new Point(258, 126);
            numGiderTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numGiderTutar.Name = "numGiderTutar";
            numGiderTutar.Size = new Size(210, 39);
            numGiderTutar.TabIndex = 8;
            // 
            // txtGiderAciklama
            // 
            txtGiderAciklama.Location = new Point(542, 125);
            txtGiderAciklama.Name = "txtGiderAciklama";
            txtGiderAciklama.Size = new Size(233, 39);
            txtGiderAciklama.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(542, 53);
            label8.Name = "label8";
            label8.Size = new Size(128, 32);
            label8.TabIndex = 6;
            label8.Text = "AÇIKLAMA";
            // 
            // btnGiderEkle
            // 
            btnGiderEkle.Location = new Point(875, 53);
            btnGiderEkle.Name = "btnGiderEkle";
            btnGiderEkle.Size = new Size(290, 113);
            btnGiderEkle.TabIndex = 5;
            btnGiderEkle.Text = "GİDER KAYDET";
            btnGiderEkle.UseVisualStyleBackColor = true;
            btnGiderEkle.Click += btnGiderEkle_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(258, 53);
            label7.Name = "label7";
            label7.Size = new Size(83, 32);
            label7.TabIndex = 3;
            label7.Text = "TUTAR";
            // 
            // cmbGiderTuru
            // 
            cmbGiderTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGiderTuru.FormattingEnabled = true;
            cmbGiderTuru.Location = new Point(19, 126);
            cmbGiderTuru.Name = "cmbGiderTuru";
            cmbGiderTuru.Size = new Size(151, 39);
            cmbGiderTuru.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 53);
            label6.Name = "label6";
            label6.Size = new Size(62, 32);
            label6.TabIndex = 1;
            label6.Text = "TÜR:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 10);
            label5.Name = "label5";
            label5.Size = new Size(149, 32);
            label5.TabIndex = 0;
            label5.Text = "GİRDER EKLE";
            // 
            // FrmKasa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1344, 918);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel1);
            Name = "FrmKasa";
            Text = "FrmKasa";
            Load += FrmKasa_Load;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridKasa).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiderTutar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel4;
        private Label lblGunlukGider;
        private Label label3;
        private Panel panel3;
        private Label lblGunlukSatis;
        private Label label2;
        private Panel panel2;
        private Label lblToplamBakiye;
        private Label label1;
        private Panel panel5;
        private DataGridView gridKasa;
        private Label label4;
        private Panel panel6;
        private Button btnGiderEkle;
        private Label label7;
        private ComboBox cmbGiderTuru;
        private Label label6;
        private Label label5;
        private TextBox txtGiderAciklama;
        private Label label8;
        private NumericUpDown numGiderTutar;
    }
}