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
    public partial class ucBieuDoCot : UserControl
    {
        public bool isShowNumber = false;
        public ucBieuDoCot()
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
        public void ViewChart(string seriName, List<DataPoint> data)
        {
            if (data != null)
            {
                Series series = new Series("");
                series.ChartType = SeriesChartType.Column;
                series.IsVisibleInLegend = false;
                chart.Series.Add(series);
                foreach (var item in data)
                {
                    series.Points.Add(new DataPoint(item.XValue, item.YValues));
                }
            }
        }
        public void ViewChart2(string dataName, List<string> categories, List<int> data)
        {
            chart.Series.Clear();
            Series series = new Series(dataName);
            series.ChartType = SeriesChartType.Column;
            series.Points.DataBindXY(categories, data);
            //
            if (isShowNumber == true)
            {
                series.IsValueShownAsLabel = true;
            }
            //
            chart.Series.Add(series);
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisX.MajorTickMark.Enabled = false;
            chart.Invalidate();
        }

        public void ViewChart2_XoayLables(string dataName, List<string> categories, List<int> data)
        {
            chart.Series.Clear();
            Series series = new Series(dataName)
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = isShowNumber // Hiển thị số trên cột nếu được bật
            };
            series.Points.DataBindXY(categories, data);

            if (isShowNumber)
            {
                series.LabelFormat = "#,##0"; // Hiển thị định dạng số lớn với dấu phẩy (ví dụ: 1,000)
            }

            chart.Series.Add(series);

            // Cấu hình trục X
            chart.ChartAreas[0].AxisX.Interval = 1;
            //chart.ChartAreas[0].AxisX.IsMarginVisible = false; // Loại bỏ khoảng trắng ở hai đầu trục
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas[0].AxisX.MajorTickMark.Enabled = false;
            chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 8);

            // Cấu hình trục Y
            chart.ChartAreas[0].AxisY.Minimum = 0;
            chart.ChartAreas[0].AxisY.Maximum = Math.Max(data.Max() * 1.2, 1); // Thêm khoảng trống trên trục Y
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Arial", 8);

            // Xoay nhãn trên trục X để tạo không gian
            chart.ChartAreas[0].AxisX.LabelStyle.Angle = -45;

            // Cải thiện hiển thị nhãn
            series.Font = new Font("Arial", 10);

            // Vẽ lại biểu đồ
            chart.Invalidate();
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
