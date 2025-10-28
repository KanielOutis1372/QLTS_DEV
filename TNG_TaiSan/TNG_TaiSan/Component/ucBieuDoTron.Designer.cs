namespace TNG_TaiSan.Component
{
    partial class ucBieuDoTron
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.lblTenBieuDo = new System.Windows.Forms.Label();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenBieuDo
            // 
            this.lblTenBieuDo.BackColor = System.Drawing.Color.Transparent;
            this.lblTenBieuDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenBieuDo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTenBieuDo.Location = new System.Drawing.Point(8, 7);
            this.lblTenBieuDo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTenBieuDo.Name = "lblTenBieuDo";
            this.lblTenBieuDo.Size = new System.Drawing.Size(256, 15);
            this.lblTenBieuDo.TabIndex = 0;
            this.lblTenBieuDo.Text = "Biểu đồ tròn";
            this.lblTenBieuDo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chart
            // 
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart.Legends.Add(legend1);
            this.chart.Location = new System.Drawing.Point(0, 28);
            this.chart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chart.Name = "chart";
            this.chart.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.chart.Size = new System.Drawing.Size(317, 214);
            this.chart.TabIndex = 1;
            this.chart.Text = "chart1";
            this.chart.MouseClick += new System.Windows.Forms.MouseEventHandler(this.chart_MouseClick);
            // 
            // ucBieuDoTron
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chart);
            this.Controls.Add(this.lblTenBieuDo);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ucBieuDoTron";
            this.Size = new System.Drawing.Size(276, 250);
            this.Load += new System.EventHandler(this.ucBieuDoCot_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTenBieuDo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
    }
}
