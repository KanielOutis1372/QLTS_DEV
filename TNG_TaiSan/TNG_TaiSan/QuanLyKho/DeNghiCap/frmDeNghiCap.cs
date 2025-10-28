using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.DonHang;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.XuatKho;

namespace TNG_TaiSan.QuanLyKho.KhoTaiSan
{
    public partial class frmDeNghiCap : Form
    {

        private int iID_DeNghiCap = 0;

        public frmDeNghiCap()
        {
            InitializeComponent();
        }

        private void frmDeNghiCap_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            cbbLoaiTaiSan.EditValueChanged -= cbbLoaiTaiSan_EditValueChanged;
            dtpTuNgay.ValueChanged -= dtpTuNgay_ValueChanged;
            dtpDenNgay.ValueChanged -= dtpDenNgay_ValueChanged;
            cbbTrangThai.EditValueChanged -= cbbTrangThai_EditValueChanged;

            clsHeThong_Append cls = new clsHeThong_Append();
            var dtCN = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow newRow = dtCN.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dtCN.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dtCN;

            cbbChiNhanh.EditValue = GlobalModuls.Global.glbMaChiNhanh;

            DateTime today = DateTime.Today;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1); // Đầu tháng
            dtpDenNgay.Value = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month)); // Cuối tháng

            DataTable dt = new clsDanhMucChung().DanhSachTheoNhom("DeNghiCap_TrangThai");
            cbbTrangThai.Properties.DataSource = dt;
            DataRow dRow = dt.NewRow();
            dRow[0] = 0;
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbTrangThai.Properties.DataSource = dt;
            cbbTrangThai.EditValue = 0;

            Load_fg_DeNghiCap();

            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;
            cbbLoaiTaiSan.EditValueChanged += cbbLoaiTaiSan_EditValueChanged;
            dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;
            cbbTrangThai.EditValueChanged += cbbTrangThai_EditValueChanged;
        }

        private void Load_fg_DeNghiCap()
        {
            var dt = new clsDeNghiCap().DeNghiCap_DanhSach(
                                        cbbChiNhanh.EditValue.ToString()
                                        , 9 // Phụ tùng / VTK
                                        , dtpTuNgay.Value.Date
                                        , dtpDenNgay.Value.Date
                                        , Convert.ToInt32(cbbTrangThai.EditValue.ToString()));
            fg_DeNghiCap.SetDataSource(dt, true);
            fg_DeNghiCap.ChangeColorStatus("", "ID_TrangThai", "MauNen", "MauChu");
        }

        #region BUTTON

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            var frm = new frmDeNghiCap_ChiTiet();
            frm.sMaChiNhanh = sMaChiNhanh;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fg_DeNghiCap();
                fg_DeNghiCap.ScrollToRowByID("ID", iID_DeNghiCap);
                Load_fg_DeNghiCapCT();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (iID_DeNghiCap == 0)
            {
                MessageBox.Show("Chọn đề nghị cấp cần cập nhât!!!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int iID_DeNghi = fg_DeNghiCap.GetIntValue(fg_DeNghiCap.RowSel, "ID");
            var frm = new frmDeNghiCap_ChiTiet();
            frm.iID_DeNghi = iID_DeNghi;
            frm.isUpdate = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fg_DeNghiCap();
                fg_DeNghiCap.ScrollToRowByID("ID", iID_DeNghi);
                Load_fg_DeNghiCapCT();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult isDel = MessageBox.Show("Xóa đề nghị cấp này?", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (isDel == DialogResult.OK)
            {
                new clsDeNghiCap().DeNghiCap_Delete(iID_DeNghiCap);
                new Alert().ShowSuccess("Đã xóa đề nghị cấp!");
                Load_fg_DeNghiCap();
                fg_DeNghiCap_CT.ClearRows();
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }
      
        private void btnTaoPhieuXuat_Click(object sender, EventArgs e)
        {
            var frm = new frmXuatKhoChiTiet_V2();
            frm.idLoaiPhieu = 36; // điều chuển nội bộ
            frm.iID_DeNghiCap = iID_DeNghiCap;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                new Alert().ShowSuccess("Đã tạo phiếu xuất theo đề nghị!");
                Load_fg_DeNghiCap();
            }
        }

        #endregion

        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }

        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_DeNghiCap();
        }

        #endregion

        private void fg_DeNghiCap_Click(object sender, EventArgs e)
        {
            if (fg_DeNghiCap.RowSel >= fg_DeNghiCap.Rows.Fixed)
            {
                iID_DeNghiCap = fg_DeNghiCap.GetIntValue(fg_DeNghiCap.RowSel, "ID");
                Load_fg_DeNghiCapCT();
            }
        }

        private void Load_fg_DeNghiCapCT()
        {
            var dt = new clsDeNghiCap().DeNghiCap_ChiTiet_GetByID_DeNghiCap(iID_DeNghiCap);
            fg_DeNghiCap_CT.SetDataSource(dt, true);
            fg_DeNghiCap_CT.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS", 3);
        }

    
    }
}
