namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmDashboard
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
            lblGunlukCiro = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            label2 = new Label();
            lblKritikStok = new Label();
            panel3 = new Panel();
            lbl = new Label();
            lblToplamHasta = new Label();
            groupBox1 = new GroupBox();
            monthCalendar1 = new MonthCalendar();
            lblSecilenTarih = new Label();
            lblGecmisCiro = new Label();
            lblIslemAdedi = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblGunlukCiro
            // 
            lblGunlukCiro.AutoSize = true;
            lblGunlukCiro.Font = new Font("Segoe UI", 14F);
            lblGunlukCiro.Location = new Point(290, 19);
            lblGunlukCiro.Name = "lblGunlukCiro";
            lblGunlukCiro.Size = new Size(78, 32);
            lblGunlukCiro.TabIndex = 0;
            lblGunlukCiro.Text = "0,00 ₺";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(3, 19);
            label1.Name = "label1";
            label1.Size = new Size(151, 32);
            label1.TabIndex = 1;
            label1.Text = "GÜNLÜK CİO";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblGunlukCiro);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(621, 55);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblKritikStok);
            panel2.Location = new Point(3, 62);
            panel2.Name = "panel2";
            panel2.Size = new Size(618, 55);
            panel2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(3, 14);
            label2.Name = "label2";
            label2.Size = new Size(256, 32);
            label2.TabIndex = 1;
            label2.Text = "KRİTİK STOK (AZALAN)";
            // 
            // lblKritikStok
            // 
            lblKritikStok.AutoSize = true;
            lblKritikStok.Font = new Font("Segoe UI", 14F);
            lblKritikStok.Location = new Point(287, 14);
            lblKritikStok.Name = "lblKritikStok";
            lblKritikStok.Size = new Size(78, 32);
            lblKritikStok.TabIndex = 0;
            lblKritikStok.Text = "0,00 ₺";
            // 
            // panel3
            // 
            panel3.Controls.Add(lbl);
            panel3.Controls.Add(lblToplamHasta);
            panel3.Location = new Point(3, 123);
            panel3.Name = "panel3";
            panel3.Size = new Size(618, 55);
            panel3.TabIndex = 4;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 14F);
            lbl.Location = new Point(3, 14);
            lbl.Name = "lbl";
            lbl.Size = new Size(184, 32);
            lbl.TabIndex = 1;
            lbl.Text = "TOPLAM HASTA";
            // 
            // lblToplamHasta
            // 
            lblToplamHasta.AutoSize = true;
            lblToplamHasta.Font = new Font("Segoe UI", 14F);
            lblToplamHasta.Location = new Point(287, 14);
            lblToplamHasta.Name = "lblToplamHasta";
            lblToplamHasta.Size = new Size(78, 32);
            lblToplamHasta.TabIndex = 0;
            lblToplamHasta.Text = "0,00 ₺";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(monthCalendar1);
            groupBox1.Location = new Point(648, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(286, 257);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "\"GÜNLÜK CİRO GEÇMİŞİ\"";
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(12, 32);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 6;
            monthCalendar1.DateChanged += calGecmis_DateChanged;
            // 
            // lblSecilenTarih
            // 
            lblSecilenTarih.AutoSize = true;
            lblSecilenTarih.Font = new Font("Segoe UI", 13F);
            lblSecilenTarih.Location = new Point(648, 294);
            lblSecilenTarih.Name = "lblSecilenTarih";
            lblSecilenTarih.Size = new Size(63, 30);
            lblSecilenTarih.TabIndex = 6;
            lblSecilenTarih.Text = "..........";
            // 
            // lblGecmisCiro
            // 
            lblGecmisCiro.AutoSize = true;
            lblGecmisCiro.Font = new Font("Segoe UI", 13F);
            lblGecmisCiro.Location = new Point(648, 356);
            lblGecmisCiro.Name = "lblGecmisCiro";
            lblGecmisCiro.Size = new Size(63, 30);
            lblGecmisCiro.TabIndex = 7;
            lblGecmisCiro.Text = "..........";
            // 
            // lblIslemAdedi
            // 
            lblIslemAdedi.AutoSize = true;
            lblIslemAdedi.Font = new Font("Segoe UI", 13F);
            lblIslemAdedi.Location = new Point(648, 423);
            lblIslemAdedi.Name = "lblIslemAdedi";
            lblIslemAdedi.Size = new Size(63, 30);
            lblIslemAdedi.TabIndex = 8;
            lblIslemAdedi.Text = "..........";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 613);
            Controls.Add(lblIslemAdedi);
            Controls.Add(lblGecmisCiro);
            Controls.Add(lblSecilenTarih);
            Controls.Add(groupBox1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmDashboard";
            Text = "FrmDashboard";
            Load += FrmDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGunlukCiro;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label lblKritikStok;
        private Panel panel3;
        private Label lblToplamHasta;
        private Label lbl;
        private GroupBox groupBox1;
        private MonthCalendar monthCalendar1;
        private Label lblSecilenTarih;
        private Label lblGecmisCiro;
        private Label lblIslemAdedi;
    }
}