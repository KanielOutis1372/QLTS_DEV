using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using DataDynamics.ActiveReports.Viewer;

namespace TNG_TaiSan.Component
{
    public partial class ucBieuDoTron : UserControl
    {
        public bool isShowNumber = false;
        public ucBieuDoTron()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.BackgroundImage = Properties.Resources.bg_white_70;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            //ẩn lưới
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
            // Đặt font chữ cho trục X và trục Y
            chart.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 7); // Font Arial kích thước 8
            chart.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 7); // Font Arial kích thước 8 
            // Đặt font chữ cho các giá trị trên trục X và trục Y
            chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 7); // Font Arial kích thước 8
            chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Arial", 7); // Font Arial kích thước 8 
            // Đặt font chữ cho các dòng chú thích (Legend)
            chart.Legends[0].Font = new Font("Arial", 7); // Font Arial kích thước 8
            //
            chart.BackColor = Color.Transparent;
            chart.ChartAreas[0].BackColor = Color.Transparent;
            chart.Legends[0].BackColor = Color.Transparent;
        }
        private void ucBieuDoCot_Load(object sender, EventArgs e)
        {
        } 
        public void SetName(string tenBieuDo)
        {
            lblTenBieuDo.Text = tenBieuDo;
        }
        public void ViewChart(string seriName,  List<double> listData, List<string> listLableData)
        {
            if (listData != null)
            {
                //Tính lại theo %
                List<double> listPercent = new List<double>();
                foreach (var item in listData)
                {
                    var percent = item / listData.Sum();
                    listPercent.Add(Math.Round(percent,2));
                }
                //
                Series series = new Series("");
                series.ChartType = SeriesChartType.Pie;
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "P2"; 
                //
                if (isShowNumber == true)
                {
                    series.IsValueShownAsLabel = true;
                }
                //
                chart.Series.Add(series);
                for (int i = 0; i < listPercent.Count; i++)
                {
                    series.Points.Add(listPercent[i]);
                    series.Points[i].LegendText = listLableData[i] +": " + string.Format("{0:#,0}", listData[i]);
                } 
            }
        }  
        private void chart_MouseClick(object sender, MouseEventArgs e)
        {
              ToolTip tooltip = new ToolTip(); 
            // Lấy biểu đồ và vị trí chuột
            Chart chart = (Chart)sender;
            Point mousePoint = new Point(e.X, e.Y);

            // Tìm khu vực gần chuột
            HitTestResult hitResult = chart.HitTest(mousePoint.X, mousePoint.Y);

            if (hitResult.ChartElementType == ChartElementType.DataPoint)
            {
                // Nếu con trỏ chuột nằm trên một DataPoint
                DataPoint dataPoint = chart.Series[0].Points[hitResult.PointIndex];
                double value = dataPoint.YValues[0]; // Lấy giá trị của DataPoint
                string label = dataPoint.AxisLabel; // Lấy nhãn của DataPoint

                // Hiển thị giá trị khi trỏ chuột
                tooltip.SetToolTip(chart, value.ToString());
            }
            else
            {
                tooltip.SetToolTip(chart, ""); // Xóa tooltip nếu không trỏ vào DataPoint
            }
        }
    }
}
