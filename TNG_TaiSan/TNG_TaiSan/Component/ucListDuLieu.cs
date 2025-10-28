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
    public partial class ucListDuLieu : UserControl
    {
        struct DataList
        {
            public int ThuTu;
            public string TieuDe;
            public delegate void MyDelegate(int x, int y);
        }

        public ucListDuLieu()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.BackgroundImage = Properties.Resources.bg_white_70;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            panelControl1.BackColor = Color.Transparent;
            panelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            panelControl1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;  
        }
        private void ucBieuDoCot_Load(object sender, EventArgs e)
        {
        } 
        public void SetName(string tenBieuDo)
        {
            lblTenBieuDo.Text = tenBieuDo;
        }
        public void ViewData(string seriName,  List<double> listData, List<string> listLableData)
        {
            if (listData != null)
            {
                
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
