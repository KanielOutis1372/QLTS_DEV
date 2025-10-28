using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;
using System.Threading.Tasks;
using System.Threading;

namespace TNG_TaiSan.Component
{
    public partial class frmDashboard3 : Form
    {
        public frmDashboard3()
        {
            InitializeComponent();

            pnlSoLuong.BackColor = Color.Transparent;
            pnlSoLuong.LookAndFeel.UseDefaultLookAndFeel = false;
            pnlSoLuong.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnlSoLuong.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        }

        private void frmDashboard3_Load(object sender, EventArgs e)
        {

            try
            {
                BieuDo_SoLuong();
            }
            catch { }

            //Chi nhánh gửi
            //clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            //DataTable dtXuat = cls.DanhSachChiNhanhTheoHeThong();
            //cbbChiNhanh.Properties.DataSource = dtXuat;
            //cbbChiNhanh.EditValue = "";
            cbbChiNhanh.Tag = 0;
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
            cbbChiNhanh.Tag = 1;


            Load_chartSL_QL();
            Load_chartSL_TT();
            Load_chartTyLe_QL();
            Load_chartThueMuaMuon();
            Load_chartBaoDuong();
            Load_chartSuaChua();
            Load_chartChiPhiPT();
            //Load_Form_chartThueMuaMuon();
        }

        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_chartBaoDuong();
            Load_chartSuaChua();
            Load_chartChiPhiPT();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region LOAD DATA
        private void pnlSoLuong_SizeChanged(object sender, EventArgs e)
        {
            int left = 0;
            pnlSoLuong.Width = this.Width;
            int wid = (pnlSoLuong.Width - 100) / 8;
            foreach (Control control in pnlSoLuong.Controls.OfType<Control>().OrderBy(c => c.Name).ToList())
            {
                control.Top = pnlSoLuong.Top;
                control.Width = wid;
                control.Left = left;
                left += control.Width + 10;
            }
        }
        private void BieuDo_SoLuong()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable DataTable = cls.pr_BaoCao_SoLuong_TongQuan();
            DataRow row0 = DataTable.Rows[0];
            DataRow row1 = DataTable.Rows[1];
            DataRow row2 = DataTable.Rows[2];
            DataRow row3 = DataTable.Rows[3];
            DataRow row4 = DataTable.Rows[4];
            DataRow row5 = DataTable.Rows[5];
            DataRow row6 = DataTable.Rows[6];
            DataRow row7 = DataTable.Rows[7];
            ucSoLuong1.lblTieuDe.Text = "Thẻ tài sản";
            ucSoLuong1.lblSoLuong.Text = row0["SoLuong"].ToString() == null || row0["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row0["SoLuong"].ToString()));
            ucSoLuong2.lblTieuDe.Text = "Phụ tùng";
            ucSoLuong2.lblSoLuong.Text = row1["SoLuong"].ToString() == null || row1["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row1["SoLuong"].ToString()));
            ucSoLuong3.lblTieuDe.Text = "Công cụ dụng cụ";
            ucSoLuong3.lblSoLuong.Text = row2["SoLuong"].ToString() == null || row2["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row2["SoLuong"].ToString()));
            ucSoLuong4.lblTieuDe.Text = "Đơn hàng";
            ucSoLuong4.lblSoLuong.Text = row3["SoLuong"].ToString() == null || row3["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row3["SoLuong"].ToString()));
            ucSoLuong5.lblTieuDe.Text = "Phiếu nhập";
            ucSoLuong5.lblSoLuong.Text = row4["SoLuong"].ToString() == null || row4["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row4["SoLuong"].ToString()));
            ucSoLuong6.lblTieuDe.Text = "Phiếu xuất";
            ucSoLuong6.lblSoLuong.Text = row5["SoLuong"].ToString() == null || row5["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row5["SoLuong"].ToString()));
            ucSoLuong7.lblTieuDe.Text = "Lượt bảo dưỡng";
            ucSoLuong7.lblSoLuong.Text = row6["SoLuong"].ToString() == null || row6["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row6["SoLuong"].ToString()));
            ucSoLuong8.lblTieuDe.Text = "Lượt sửa chữa";
            ucSoLuong8.lblSoLuong.Text = row7["SoLuong"].ToString() == null || row7["SoLuong"].ToString() == "" ? "0" : string.Format("{0:#,0}", Convert.ToDouble(row7["SoLuong"].ToString()));
        }
        private void Load_chartSL_QL()
        {
            DataTable DataTable = new clsBaoCao_New().rptSoLuongTheTaiSanQuanLy();

            List<string> categories = DataTable.AsEnumerable()
                                               .Select(row => row["TenChiNhanh"].ToString())
                                               .ToList();

            // Tên các series
            List<string> seriesNames = new List<string> { "Tài sản" };

            // Dữ liệu từng series
            List<List<double>> quantities = new List<List<double>>
            {
                DataTable.AsEnumerable().Select(row => Convert.ToDouble(row["SoLuong"])).ToList()
            };


            // Tạo biểu đồ cột chồng
            // Tiêu đề biểu đồ
            string sTitle = "Số lượng thiết bị quản lý";
            
            clsChartHelperDev_12.OneColumnChart_V2(chartSL_QL, categories, seriesNames, quantities, sTitle);

        }
        private void Load_chartSL_TT()
        {
            DataTable DataTable = new clsBaoCao_New().rptSoLuongTheTaiSanSuDung();

            List<string> categories = DataTable.AsEnumerable()
                                               .Select(row => row["TenChiNhanh"].ToString())
                                               .ToList();

            // Tên các series
            List<string> seriesNames = new List<string> { "Tài sản" };

            // Dữ liệu từng series
            List<List<double>> quantities = new List<List<double>>
            {
                DataTable.AsEnumerable().Select(row => Convert.ToDouble(row["SoLuong"])).ToList()
            };


            // Tạo biểu đồ cột chồng
            // Tiêu đề biểu đồ
            string sTitle = "Số lượng thiết bị sử dụng";

            clsChartHelperDev_12.OneColumnChart_V2(chartSL_TT, categories, seriesNames, quantities, sTitle);

        }
        private void Load_chartTyLe_QL()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongTheTaiSanQuanLy();
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                if (Convert.ToInt64(DataTable.Rows[i]["SoLuong"].ToString()) > 0)
                {
                    var tenDanhMuc = DataTable.Rows[i]["TenChiNhanh"].ToString();
                    lables.Add(tenDanhMuc);
                    datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
                }
            }
            clsChartHelperDev_12.PieChart(chartTyLe_QL, lables, datas, "Tỷ lệ thẻ tài sản quản lý giữa các chi nhánh");
        }
        private void Load_chartThueMuaMuon()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptTyLe_MuaThueMuon((int)DateTime.Now.Year);
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                if (Convert.ToInt64(DataTable.Rows[i]["SoLuong"].ToString()) > 0)
                {
                    var tenDanhMuc = DataTable.Rows[i]["TenLoai"].ToString();
                    lables.Add(tenDanhMuc);
                    datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
                }
            }
            clsChartHelperDev_12.PieChart(chartThueMuaMuon, lables, datas, "Tỷ lệ mua mới, thuê, mượn năm " + DateTime.Now.Year);
        }
        private void Load_chartBaoDuong()
        {
            DataTable DataTable = new clsBaoCao_New().rptSoLuongBaoDuongTheoThang(Convert.ToString(cbbChiNhanh.EditValue));

            List<string> categories = DataTable.AsEnumerable()
                                               .Select(row => "Tháng " + row["Thang"].ToString())
                                               .ToList();

            // Tên các series
            List<string> seriesNames = new List<string> { "Thiết bị" };

            // Dữ liệu từng series
            List<List<double>> quantities = new List<List<double>>
            {
                DataTable.AsEnumerable().Select(row => Convert.ToDouble(row["SoLuong"])).ToList()
            };


            // Tạo biểu đồ cột chồng
            // Tiêu đề biểu đồ
            string sTitle = "";
            if (cbbChiNhanh.EditValue.ToString() == "")
                sTitle = "Kế hoạch bảo dưỡng MMTB các chi nhánh năm " + DateTime.Now.Year;
            else
                sTitle = "Kế hoạch bảo dưỡng MMTB của " + cbbChiNhanh.Text + " năm " + DateTime.Now.Year;

            clsChartHelperDev_12.OneColumnChart_V2(chartBaoDuong, categories, seriesNames, quantities, sTitle);

        }
        private void Load_chartSuaChua()
        {
            DataTable DataTable = new clsBaoCao_New().rptSoLuongSuaChuaTheoThang(Convert.ToString(cbbChiNhanh.EditValue));

            List<string> categories = DataTable.AsEnumerable()
                                               .Select(row => "Tháng " + row["Thang"].ToString())
                                               .ToList();

            // Tên các series
            List<string> seriesNames = new List<string> { "Thiết bị" };

            // Dữ liệu từng series
            List<List<double>> quantities = new List<List<double>>
            {
                DataTable.AsEnumerable().Select(row => Convert.ToDouble(row["SoLuong"])).ToList()
            };


            // Tạo biểu đồ cột chồng
            // Tiêu đề biểu đồ
            string sTitle = "";
            if (cbbChiNhanh.EditValue.ToString() == "")
                sTitle = "Số lượng MMTB sửa chữa các chi nhánh " + DateTime.Now.Year;
            else
                sTitle = "Số lượng MMTB sửa chữa của " + cbbChiNhanh.Text + " năm " + DateTime.Now.Year;

            clsChartHelperDev_12.OneColumnChart_V2(chartSuaChua, categories, seriesNames, quantities, sTitle);

        }
        private void Load_chartChiPhiPT()
        {
            DataTable DataTable = new clsBaoCao_New().rptGiaTriMuaPhuTung(Convert.ToString(cbbChiNhanh.EditValue));
            List<string> categories = DataTable.AsEnumerable()
                                       .Select(row => "Tháng " + row["Thang"].ToString())
                                       .ToList();

            // Tên các series
            List<string> seriesNames = new List<string> { "Chi phí: Triệu" };

            // Dữ liệu từng series
            List<List<double>> quantities = new List<List<double>>
            {
                DataTable.AsEnumerable().Select(row => Convert.ToDouble(row["GiaTri"])).ToList()
            };

            // Tiêu đề biểu đồ
            string sTitle = "";
            if (cbbChiNhanh.EditValue.ToString() == "")
                sTitle = "Chi phí đầu tư PT/ VTK các chi nhánh năm " + DateTime.Now.Year;
            else
                sTitle = "Chi phí đầu tư PT/ VTK của " + cbbChiNhanh.Text + " năm " + DateTime.Now.Year;
            clsChartHelperDev_12.LineChart(chartChiPhiPT, categories, seriesNames, quantities, sTitle);
        }
        #endregion

        //private void Load_Form_chartThueMuaMuon()
        //{
        //    VSCM.Base.Forms.WaitForm.ShowSplashScreen();

        //    Task.Factory.StartNew(() =>
        //    {
        //        Thread.Sleep(2000); // Giả lập xử lý dữ liệu

        //        this.Invoke(new Action(() =>
        //        {
        //            // Thêm form vào Panel
        //            frmTest form = new frmTest();
        //            form.TopLevel = false;
        //            form.FormBorderStyle = FormBorderStyle.None;
        //            form.Dock = DockStyle.Fill;
        //            pnFormTest.Controls.Add(form);
        //            form.Show();

        //            // Đóng WaitForm
        //            VSCM.Base.Forms.WaitForm.CloseForm();
        //        }));
        //    });

        //}
    }
}
