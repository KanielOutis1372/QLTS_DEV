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

namespace TNG_TaiSan.Component
{
    public partial class frmDashboard2 : Form
    {
        public frmDashboard2()
        {
            InitializeComponent();

            pnlSoLuong.BackColor = Color.Transparent;
            pnlSoLuong.LookAndFeel.UseDefaultLookAndFeel = false;
            pnlSoLuong.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnlSoLuong.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;


            pnlBieuDo1.BackColor = Color.Transparent;
            pnlBieuDo1.LookAndFeel.UseDefaultLookAndFeel = false;
            pnlBieuDo1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnlBieuDo1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            pnlBieuDo2.BackColor = Color.Transparent;
            pnlBieuDo2.LookAndFeel.UseDefaultLookAndFeel = false;
            pnlBieuDo2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnlBieuDo2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            //pnlBieuDo2.Hide();

        }

        private void frmDashboard2_Load(object sender, EventArgs e)
        {
            try
            {
                BieuDo_SoLuong();
            }
            catch { }

            try
            {
                BieuDo1_SoLuongThietBiQuanLy();
            }
            catch { }
            try
            {
                BieuDo2_SoLuongThietBiThucTe();
            }
            catch { }
            try
            {
                BieuDo3_TyLeSoLuongQuanLy();
            }
            catch { }
            try
            {
                BieuDo8_TyLe_MuaThueMuon();
            }
            catch { } 

            //Chi nhánh gửi
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtXuat = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dtXuat;
            cbbChiNhanh.EditValue = "02";
        }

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

        private void pnlBieuDo1_SizeChanged(object sender, EventArgs e)
        {
            pnlSoLuong.Width = this.Width;
            int wid = (pnlSoLuong.Width - 100) / 8;
            int wid2 = wid * 2 + 10;
            ucSL_QL.Width = wid2;
            ucSL_QL.Left = 0;

            ucSL_TT.Width = wid2;
            ucSL_TT.Left = ucSL_QL.Left + wid2 + 11;

            ucTyLe_QL.Width = wid2;
            ucTyLe_QL.Left = ucSL_TT.Left + wid2 + 11;

            ucThueMuonMua.Width = wid2;
            ucThueMuonMua.Left = ucTyLe_QL.Left + wid2 + 11;
        }

        private void pnlBieuDo2_SizeChanged(object sender, EventArgs e)
        {
            pnlSoLuong.Width = this.Width;
            int wid = (pnlSoLuong.Width - 100) / 8;
            int wid2 = wid * 2 + 10;

            ucDauTu.Width = wid2;
            ucDauTu.Left = 0;

            ucPhuTung.Width = wid2;
            ucPhuTung.Left = ucDauTu.Left + wid2 + 10;

            ucBaoDuong.Width = wid2;
            ucBaoDuong.Left = ucPhuTung.Left + wid2 + 10;

            ucSuaChua.Width = wid2;
            ucSuaChua.Left = ucBaoDuong.Left + wid2 + 10;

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

        private void BieuDo1_SoLuongThietBiQuanLy()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongTheTaiSanQuanLy();
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
           // List<int> datas2 = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["TenChiNhanh"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
                //datas2.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong2"].ToString()));
            }
            ucSL_QL.SetName("Số lượng thiết bị quản lý");
            ucSL_QL.isShowNumber = true;
            ucSL_QL.ViewChart2_XoayLables("Thiết bị", lables, datas);
        }

        private void BieuDo2_SoLuongThietBiThucTe()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongTheTaiSanSuDung();
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["TenChiNhanh"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
            }
            ucSL_TT.SetName("Số lượng thiết bị sử dụng");
            ucSL_TT.isShowNumber = true;
            ucSL_TT.ViewChart2_XoayLables("Thiết bị", lables, datas);
        }

        private void BieuDo3_TyLeSoLuongQuanLy()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongTheTaiSanQuanLy();
            List<string> lables = new List<string>();
            List<double> datas = new List<double>();
           
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["TenChiNhanh"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
            }
            if (datas.Count() ==0 || datas.Count(m => m == 0) > 0)
            {
                return;
            }
            ucTyLe_QL.SetName("Tỷ lệ thẻ tài sản quản lý giữa các chi nhánh");
            ucTyLe_QL.isShowNumber = true;
            ucTyLe_QL.ViewChart("", datas, lables);
        }

        private void BieuDo4_GiaTriMuaMMTB()
        {
            
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptGiaTriMuaMMTB(Convert.ToString(cbbChiNhanh.EditValue));
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            ucDauTu.ViewChart2("", lables, datas);
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["Nam"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["GiaTri"].ToString()));
            }
            ucDauTu.SetName("Giá trị đầu tư tài sản theo năm");
            ucDauTu.isShowNumber = true;
            ucDauTu.ViewChart2("Triệu", lables, datas);
        }

        private void BieuDo5_SoLuongBaoDuongTheoThang()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongBaoDuongTheoThang(Convert.ToString(cbbChiNhanh.EditValue));
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["Thang"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
            }
            ucBaoDuong.SetName("Số lượng bảo dưỡng theo tháng");
            ucBaoDuong.isShowNumber = true;
            ucBaoDuong.ViewChart2("Thiết bị", lables, datas);
        }

        private void BieuDo6_SoLuongSuaChua()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptSoLuongSuaChuaTheoThang(Convert.ToString(cbbChiNhanh.EditValue));
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["Thang"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
            }
            ucSuaChua.SetName("Số lượt sửa chữa theo tháng" );
            ucSuaChua.isShowNumber = true;
            ucSuaChua.ViewChart2("Thiết bị", lables, datas);
        }

        private void BieuDo7_GiaTriMuaPhuTung()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptGiaTriMuaPhuTung(Convert.ToString(cbbChiNhanh.EditValue));
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["Thang"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["GiaTri"].ToString()));
            }
            ucPhuTung.SetName("Giá trị mua phụ tùng(VTK) theo tháng");
            ucPhuTung.isShowNumber = true;
            ucPhuTung.ViewChart2("Triệu", lables, datas);
        }

        private void BieuDo8_TyLe_MuaThueMuon()
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptTyLe_MuaThueMuon((int)DateTime.Now.Year);
            List<string> lables = new List<string>();
            List<double> datas = new List<double>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                lables.Add(DataTable.Rows[i]["TenLoai"].ToString());
                datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
            }
            ucThueMuonMua.SetName("Tỷ lệ mua mới, thuê, mượn năm " + DateTime.Now.Year);
            ucThueMuonMua.isShowNumber = true;
            ucThueMuonMua.ViewChart("", datas, lables);

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            BieuDo4_GiaTriMuaMMTB();
            BieuDo7_GiaTriMuaPhuTung();
            BieuDo5_SoLuongBaoDuongTheoThang();
            BieuDo6_SoLuongSuaChua();
        }
    }
}
