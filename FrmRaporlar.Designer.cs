namespace EczaneOtomasyonu.DesktopUI
{
    partial class FrmRaporlar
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            panel1 = new Panel();
            btnYenile = new Button();
            label1 = new Label();
            chartKategori = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartUrunler = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartKategori).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartUrunler).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnYenile);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(927, 62);
            panel1.TabIndex = 0;
            // 
            // btnYenile
            // 
            btnYenile.Font = new Font("Segoe UI", 12F);
            btnYenile.Location = new Point(691, 15);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(214, 35);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "🔄 YENİLE";
            btnYenile.UseVisualStyleBackColor = true;
            btnYenile.Click += btnYenile_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(3, 18);
            label1.Name = "label1";
            label1.Size = new Size(404, 32);
            label1.TabIndex = 0;
            label1.Text = "📊 GENEL DURUM VE CİRO RAPORU";
            // 
            // chartKategori
            // 
            chartArea1.Name = "ChartArea1";
            chartKategori.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartKategori.Legends.Add(legend1);
            chartKategori.Location = new Point(12, 151);
            chartKategori.Name = "chartKategori";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartKategori.Series.Add(series1);
            chartKategori.Size = new Size(557, 667);
            chartKategori.TabIndex = 1;
            chartKategori.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "Kategoriye Göre Ciro";
            chartKategori.Titles.Add(title1);
            // 
            // chartUrunler
            // 
            chartArea2.Name = "ChartArea1";
            chartUrunler.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartUrunler.Legends.Add(legend2);
            chartUrunler.Location = new Point(575, 151);
            chartUrunler.Name = "chartUrunler";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartUrunler.Series.Add(series2);
            chartUrunler.Size = new Size(663, 667);
            chartUrunler.TabIndex = 2;
            chartUrunler.Text = "chart2";
            title2.Name = "Title1";
            title2.Text = "En Çok Satan 5 Ürün";
            chartUrunler.Titles.Add(title2);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(15, 100);
            label2.Name = "label2";
            label2.Size = new Size(160, 30);
            label2.TabIndex = 3;
            label2.Text = "CİRO DAĞILIMI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(643, 100);
            label3.Name = "label3";
            label3.Size = new Size(242, 30);
            label3.TabIndex = 4;
            label3.Text = "EN ÇOK SATAN 5 ÜRÜN";
            // 
            // FrmRaporlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1253, 871);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(chartUrunler);
            Controls.Add(chartKategori);
            Controls.Add(panel1);
            Name = "FrmRaporlar";
            Text = "FrmRaporlar";
            Load += FrmRaporlar_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartKategori).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartUrunler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnYenile;
        private Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKategori;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUrunler;
        private Label label2;
        private Label label3;
    }
}