namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmReceteKayit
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
            btnHastaSec = new Button();
            label2 = new Label();
            lblSecilenHasta = new Label();
            cmbDoktor = new ComboBox();
            label4 = new Label();
            txtReceteNo = new TextBox();
            label5 = new Label();
            label6 = new Label();
            cmbTur = new ComboBox();
            dtpTarih = new DateTimePicker();
            panel2 = new Panel();
            txtIlacAra = new TextBox();
            btnKaydet = new Button();
            txtDoz = new TextBox();
            label9 = new Label();
            label8 = new Label();
            gridRecete = new DataGridView();
            label7 = new Label();
            label3 = new Label();
            panel3 = new Panel();
            label1 = new Label();
            numAdet = new NumericUpDown();
            btnIlacEkle = new Button();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecete).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAdet).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(4, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1128, 38);
            panel1.TabIndex = 0;
            // 
            // btnHastaSec
            // 
            btnHastaSec.Location = new Point(12, 3);
            btnHastaSec.Name = "btnHastaSec";
            btnHastaSec.Size = new Size(113, 57);
            btnHastaSec.TabIndex = 1;
            btnHastaSec.Text = "HASTA SEÇ";
            btnHastaSec.UseVisualStyleBackColor = true;
            btnHastaSec.Click += btnHastaSec_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(12, 91);
            label2.Name = "label2";
            label2.Size = new Size(78, 28);
            label2.TabIndex = 2;
            label2.Text = "Doktor:";
            // 
            // lblSecilenHasta
            // 
            lblSecilenHasta.AutoSize = true;
            lblSecilenHasta.Font = new Font("Segoe UI", 12F);
            lblSecilenHasta.Location = new Point(131, 14);
            lblSecilenHasta.Name = "lblSecilenHasta";
            lblSecilenHasta.Size = new Size(77, 28);
            lblSecilenHasta.TabIndex = 3;
            lblSecilenHasta.Text = "Seçilen:";
            // 
            // cmbDoktor
            // 
            cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoktor.FormattingEnabled = true;
            cmbDoktor.Location = new Point(177, 91);
            cmbDoktor.Name = "cmbDoktor";
            cmbDoktor.Size = new Size(196, 28);
            cmbDoktor.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(12, 150);
            label4.Name = "label4";
            label4.Size = new Size(115, 28);
            label4.TabIndex = 5;
            label4.Text = "REÇETE NO:";
            // 
            // txtReceteNo
            // 
            txtReceteNo.Location = new Point(177, 151);
            txtReceteNo.Name = "txtReceteNo";
            txtReceteNo.Size = new Size(196, 27);
            txtReceteNo.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(457, 87);
            label5.Name = "label5";
            label5.Size = new Size(65, 28);
            label5.TabIndex = 7;
            label5.Text = "TARİH";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(457, 147);
            label6.Name = "label6";
            label6.Size = new Size(48, 28);
            label6.TabIndex = 8;
            label6.Text = "TÜR";
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(633, 150);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(196, 28);
            cmbTur.TabIndex = 9;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(633, 87);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(196, 27);
            dtpTarih.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnIlacEkle);
            panel2.Controls.Add(numAdet);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtIlacAra);
            panel2.Controls.Add(btnKaydet);
            panel2.Controls.Add(txtDoz);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(gridRecete);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(4, 257);
            panel2.Name = "panel2";
            panel2.Size = new Size(1128, 503);
            panel2.TabIndex = 11;
            // 
            // txtIlacAra
            // 
            txtIlacAra.Location = new Point(177, 91);
            txtIlacAra.Name = "txtIlacAra";
            txtIlacAra.Size = new Size(196, 27);
            txtIlacAra.TabIndex = 19;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(8, 443);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(205, 57);
            btnKaydet.TabIndex = 18;
            btnKaydet.Text = "REÇETEYİ KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtDoz
            // 
            txtDoz.Location = new Point(177, 199);
            txtDoz.Name = "txtDoz";
            txtDoz.Size = new Size(196, 27);
            txtDoz.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.Location = new Point(8, 195);
            label9.Name = "label9";
            label9.Size = new Size(160, 28);
            label9.TabIndex = 14;
            label9.Text = "KULLANIM ŞEKLİ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F);
            label8.Location = new Point(12, 91);
            label8.Name = "label8";
            label8.Size = new Size(95, 28);
            label8.TabIndex = 11;
            label8.Text = "İLAÇ ARA";
            // 
            // gridRecete
            // 
            gridRecete.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRecete.Location = new Point(596, 61);
            gridRecete.Name = "gridRecete";
            gridRecete.RowHeadersWidth = 51;
            gridRecete.Size = new Size(520, 439);
            gridRecete.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(596, 0);
            label7.Name = "label7";
            label7.Size = new Size(142, 28);
            label7.TabIndex = 12;
            label7.Text = "REÇETE LİSTESİ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(12, 0);
            label3.Name = "label3";
            label3.Size = new Size(126, 28);
            label3.TabIndex = 11;
            label3.Text = "İLAÇ EKLEME";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnHastaSec);
            panel3.Controls.Add(lblSecilenHasta);
            panel3.Controls.Add(cmbTur);
            panel3.Controls.Add(dtpTarih);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(cmbDoktor);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(txtReceteNo);
            panel3.Location = new Point(4, 44);
            panel3.Name = "panel3";
            panel3.Size = new Size(1128, 207);
            panel3.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(8, 296);
            label1.Name = "label1";
            label1.Size = new Size(104, 28);
            label1.TabIndex = 20;
            label1.Text = "KAÇ KUTU";
            // 
            // numAdet
            // 
            numAdet.Location = new Point(177, 297);
            numAdet.Name = "numAdet";
            numAdet.Size = new Size(196, 27);
            numAdet.TabIndex = 21;
            // 
            // btnIlacEkle
            // 
            btnIlacEkle.Location = new Point(8, 361);
            btnIlacEkle.Name = "btnIlacEkle";
            btnIlacEkle.Size = new Size(205, 58);
            btnIlacEkle.TabIndex = 22;
            btnIlacEkle.Text = "İLAÇ EKLE";
            btnIlacEkle.UseVisualStyleBackColor = true;
            btnIlacEkle.Click += btnIlacEkle_Click;
            // 
            // FrmReceteKayit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 772);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmReceteKayit";
            Text = "FrmReceteKayit";
            WindowState = FormWindowState.Maximized;
            Load += FrmReceteKayit_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecete).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAdet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblSecilenHasta;
        private Button btnHastaSec;
        private Label label2;
        private Label label3;
        private ComboBox cmbDoktor;
        private Label label4;
        private TextBox txtReceteNo;
        private Label label5;
        private Label label6;
        private ComboBox cmbTur;
        private DateTimePicker dtpTarih;
        private Panel panel2;
        private Panel panel3;
        private Button btnKaydet;
        private TextBox txtDoz;
        private Label label9;
        private Label label8;
        private DataGridView gridRecete;
        private Label label7;
        private TextBox txtIlacAra;
        private Button btnIlacEkle;
        private NumericUpDown numAdet;
        private Label label1;
    }
}