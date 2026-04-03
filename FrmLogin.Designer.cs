namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmLogin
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
            txtKadi = new TextBox();
            txtSifre = new TextBox();
            btnCikis = new Button();
            btnGiris = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(231, 30);
            label1.Name = "label1";
            label1.Size = new Size(158, 28);
            label1.TabIndex = 0;
            label1.Text = "ECZANE SİSTEMİ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(34, 115);
            label2.Name = "label2";
            label2.Size = new Size(144, 28);
            label2.TabIndex = 1;
            label2.Text = "KULLANICI ADI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(34, 186);
            label3.Name = "label3";
            label3.Size = new Size(60, 28);
            label3.TabIndex = 2;
            label3.Text = "ŞİFRE";
            // 
            // txtKadi
            // 
            txtKadi.Location = new Point(215, 115);
            txtKadi.Name = "txtKadi";
            txtKadi.Size = new Size(218, 27);
            txtKadi.TabIndex = 3;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(215, 190);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(218, 27);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(465, 153);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(162, 61);
            btnCikis.TabIndex = 6;
            btnCikis.Text = "ÇIKIŞ YAP";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(465, 86);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(162, 61);
            btnGiris.TabIndex = 5;
            btnGiris.Text = "GİRİŞ YAP";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 299);
            Controls.Add(btnCikis);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtKadi);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmLogin";
            Text = "FrmLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtKadi;
        private TextBox txtSifre;
        private Button btnCikis;
        private Button btnGiris;
    }
}