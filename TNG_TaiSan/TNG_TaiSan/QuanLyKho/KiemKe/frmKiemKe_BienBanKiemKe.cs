using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmKiemKe_BienBanKiemKe : Form
    {
        public int iD;
        private bool tontaiLoi = false;
        public string Machinhanh;
        public frmKiemKe_BienBanKiemKe()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmKiemKe_BienBanKiemKe_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = null;

            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID = iD;
            DataTable dtKiemKe = kiemke.SelectOne();
            this.Text += "Kiểm kê biên bản: " + dtKiemKe.Rows[0]["SoBienBan"].ToString();

            Load_ThongTinBienBan();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
        }

        private void Load_ThongTinBienBan()
        {
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID = iD;
            DataTable dtKiemKe = kiemke.SelectOne();
            cbbChiNhanh.EditValue = Machinhanh;
            cbbKho.EditValue = dtKiemKe.Rows[0]["ID_Kho"];
            txtSoBienBan.Text = dtKiemKe.Rows[0]["SoBienBan"].ToString();
            txtTenBienBan.Text = dtKiemKe.Rows[0]["TenBienBan"].ToString();
            txtNoiDung.Text = dtKiemKe.Rows[0]["NoiDung"].ToString();
            dtpBatDau.Value = Convert.ToDateTime(dtKiemKe.Rows[0]["ThoiGianBatDau"]);
            dtpKetThuc.Value = Convert.ToDateTime(dtKiemKe.Rows[0]["ThoiGianKetThuc"]);

            DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(iD);
            fg.SetDataSource(listChiTiet, true);

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (tontaiLoi)
            {
                MessageBox.Show("Hãy kiểm tra lại số lượng đã nhập.", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID = iD;
            kiemke.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
            kiemke.sSoBienBan = txtSoBienBan.Text;
            kiemke.sTenBienBan = txtTenBienBan.Text;
            kiemke.sNoiDung = txtNoiDung.Text;
            kiemke.daThoiGianBatDau = Convert.ToDateTime(dtpBatDau.Value);
            kiemke.daThoiGianKetThuc = Convert.ToDateTime(dtpKetThuc.Value);
            kiemke.sNguoiTao = GlobalModuls.Global.glbUName;
            kiemke.daNgayTao = GlobalModuls.Global.NgayLV();
            kiemke.bTonTai = true;
            kiemke.Update();

            clsKho_KiemKe_ChiTiet kiemke_ct = new clsKho_KiemKe_ChiTiet();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    kiemke_ct.iID = fg.GetIntValue(i, "ID");
                    kiemke_ct.iID_KiemKe = kiemke.iID;
                    ///kiemke_ct.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    kiemke_ct.fSoLuongTonKho = Convert.ToDouble(fg.GetData(i, "SoLuongTonKho"));
                    kiemke_ct.fSoLuongKiemKe = Convert.ToDouble(fg.GetData(i, "SoLuongKiemKe"));
                    kiemke_ct.fSoLuongHong = Convert.ToDouble(fg.GetData(i, "SoLuongHong"));
                    kiemke_ct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    kiemke_ct.Update();
                }

            }
            this.Close();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            var col = fg.GetCellRange(e.Row, fg.Cols["SoLuongKiemKe"].Index, e.Row, fg.Cols["SoLuongKiemKe"].Index);
            if (Convert.ToDouble(fg.GetData(fg.Row, "SoLuongKiemKe")) > Convert.ToDouble(fg.GetData(fg.Row, "SoLuongTonKho")))
            {
                MessageBox.Show("Số lượng kiểm kê không thể lớn hơn tổng số lượng.", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                col.Style = fg.Styles["CustomStyle2"];
                tontaiLoi = true;
            }
            else
            {
                col.Style = fg.Styles["CustomStyle1"];
                tontaiLoi = false;
            }
            var col2 = fg.GetCellRange(e.Row, fg.Cols["SoLuongHong"].Index, e.Row, fg.Cols["SoLuongHong"].Index);
            if (Convert.ToDouble(fg.GetData(fg.Row, "SoLuongHong")) > Convert.ToDouble(fg.GetData(fg.Row, "SoLuongKiemKe")))
            {
                MessageBox.Show("Số lượng hỏng không thể lớn hơn số lượng kiểm kê.", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                col2.Style = fg.Styles["CustomStyle2"];
                tontaiLoi = true;
            }
            else
            {
                col2.Style = fg.Styles["CustomStyle1"];
                tontaiLoi = false;
            }
        }
    }
}
