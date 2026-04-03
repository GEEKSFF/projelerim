namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmReceteler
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
            gridReceteler = new DataGridView();
            label1 = new Label();
            gridReceteDetay = new DataGridView();
            btnYeniRecete = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridReceteler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridReceteDetay).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(gridReceteler);
            panel1.Location = new Point(12, 74);
            panel1.Name = "panel1";
            panel1.Size = new Size(1011, 272);
            panel1.TabIndex = 0;
            // 
            // gridReceteler
            // 
            gridReceteler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridReceteler.Location = new Point(0, 0);
            gridReceteler.Name = "gridReceteler";
            gridReceteler.RowHeadersWidth = 51;
            gridReceteler.Size = new Size(1014, 272);
            gridReceteler.TabIndex = 0;
            gridReceteler.CellDoubleClick += gridReceteler_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(12, 4);
            label1.Name = "label1";
            label1.Size = new Size(142, 28);
            label1.TabIndex = 1;
            label1.Text = "REÇETE LİSTESİ";
            // 
            // gridReceteDetay
            // 
            gridReceteDetay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridReceteDetay.Location = new Point(12, 352);
            gridReceteDetay.Name = "gridReceteDetay";
            gridReceteDetay.RowHeadersWidth = 51;
            gridReceteDetay.Size = new Size(1011, 269);
            gridReceteDetay.TabIndex = 1;
            // 
            // btnYeniRecete
            // 
            btnYeniRecete.Location = new Point(862, 29);
            btnYeniRecete.Name = "btnYeniRecete";
            btnYeniRecete.Size = new Size(156, 39);
            btnYeniRecete.TabIndex = 2;
            btnYeniRecete.Text = "YENİ REÇETE GİRİŞİ";
            btnYeniRecete.UseVisualStyleBackColor = true;
            btnYeniRecete.Click += btnYeniRecete_Click;
            // 
            // FrmReceteler
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1030, 806);
            Controls.Add(btnYeniRecete);
            Controls.Add(gridReceteDetay);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "FrmReceteler";
            Text = "FrmReceteler";
            WindowState = FormWindowState.Maximized;
            Load += FrmReceteler_Load;
            Click += FrmReceteler_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridReceteler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridReceteDetay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private DataGridView gridReceteler;
        private Label label1;
        private DataGridView gridReceteDetay;
        private Button btnYeniRecete;
    }
}