namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmDoktorlar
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
            gridDoktorlar = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnKaydet = new Button();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtDiplomaNo = new TextBox();
            txtBrans = new TextBox();
            ((System.ComponentModel.ISupportInitialize)gridDoktorlar).BeginInit();
            SuspendLayout();
            // 
            // gridDoktorlar
            // 
            gridDoktorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDoktorlar.Location = new Point(12, 12);
            gridDoktorlar.Name = "gridDoktorlar";
            gridDoktorlar.RowHeadersWidth = 51;
            gridDoktorlar.Size = new Size(510, 655);
            gridDoktorlar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(575, 41);
            label1.Name = "label1";
            label1.Size = new Size(46, 32);
            label1.TabIndex = 1;
            label1.Text = "AD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(575, 112);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 2;
            label2.Text = "SOYAD";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(575, 198);
            label3.Name = "label3";
            label3.Size = new Size(158, 32);
            label3.TabIndex = 3;
            label3.Text = "DİPLOMA NO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(575, 292);
            label4.Name = "label4";
            label4.Size = new Size(88, 32);
            label4.TabIndex = 4;
            label4.Text = "BRANŞ";
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(575, 372);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(224, 93);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(771, 47);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(199, 27);
            txtAd.TabIndex = 6;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(771, 118);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(199, 27);
            txtSoyad.TabIndex = 7;
            // 
            // txtDiplomaNo
            // 
            txtDiplomaNo.Location = new Point(771, 203);
            txtDiplomaNo.Name = "txtDiplomaNo";
            txtDiplomaNo.Size = new Size(199, 27);
            txtDiplomaNo.TabIndex = 8;
            // 
            // txtBrans
            // 
            txtBrans.Location = new Point(771, 292);
            txtBrans.Name = "txtBrans";
            txtBrans.Size = new Size(199, 27);
            txtBrans.TabIndex = 9;
            // 
            // FrmDoktorlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 683);
            Controls.Add(txtBrans);
            Controls.Add(txtDiplomaNo);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(btnKaydet);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(gridDoktorlar);
            Name = "FrmDoktorlar";
            Text = "FrmDoktorlar";
            Load += FrmDoktorlar_Load;
            ((System.ComponentModel.ISupportInitialize)gridDoktorlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridDoktorlar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnKaydet;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtDiplomaNo;
        private TextBox txtBrans;
    }
}