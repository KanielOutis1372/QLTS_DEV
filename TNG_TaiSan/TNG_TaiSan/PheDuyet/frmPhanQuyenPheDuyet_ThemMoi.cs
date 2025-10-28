using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.PheDuyet
{ 
    public partial class frmPhanQuyenPheDuyet_ThemMoi : Form
    {
        public string maChiNhanh = "";
        public int idKho = 0, idLoaiPhieuXuat = 0, idLoaiPhieuNhap = 0, idLoaiToTrinh = 0;
        public string tenBangThongTin = "";

        public frmPhanQuyenPheDuyet_ThemMoi()
        {
            InitializeComponent();
        }

        private void frmPhanQuyenPheDuyet_ThemMoi_Load(object sender, EventArgs e)
        {
            //chi nhanh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = maChiNhanh;  
            // Loại trình
            Load_LoaiTrinhKy();
            Load_cbbLoaiPhieuXuat();
            Load_cbbLoaiPhieuNhap();

            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dtdanhmuc = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dtdanhmuc;
            cbbLoaiDonHang.EditValue = idLoaiToTrinh;
            
        }

        #region load dữ liệu
        private void Load_LoaiTrinhKy()
        {  
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            DataTable dtThietLap = thietlap.BangThongTin();
            cbbLoai.Properties.DataSource = dtThietLap;

            cbbLoai.EditValue = tenBangThongTin;
        }

        private void Load_cbbLoaiPhieuXuat()
        {
            clsDanhMucChung dm = new clsDanhMucChung();
            DataTable data = dm.DanhSachTheoNhom("Loai_PhieuXuat");
            cbbLoaiPhieuXuat.Properties.DataSource = data;
            cbbLoaiPhieuXuat.Tag = 0;
            cbbLoaiPhieuXuat.Tag = 1;
            cbbLoaiPhieuXuat.EditValue = idLoaiPhieuXuat;
        }

        private void Load_cbbLoaiPhieuNhap()
        {
            clsDanhMucChung dm = new clsDanhMucChung();
            DataTable data = dm.DanhSachTheoNhom("Loai_PhieuNhap");
            cbbLoaiPhieuNhap.Properties.DataSource = data;
            cbbLoaiPhieuNhap.Tag = 0;
            cbbLoaiPhieuNhap.Tag = 1;
            cbbLoaiPhieuNhap.EditValue = idLoaiPhieuNhap;
        }
        #endregion

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //Kho
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan Kho = new clsDM_KhoTaiSan();
            DataTable dtKHO = Kho.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dtKHO;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            cbbKho.EditValue = idKho;
        }
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }


        private void ctxiThem_Click(object sender, EventArgs e)
        {
            int rowIndex = fg.Rows.Count;
            fg.Rows.Insert(rowIndex);
        }

        private void xtciXoa_Click(object sender, EventArgs e)
        {
            fg.RemoveItem(fg.RowSel);
        }

        #endregion

        #region button
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbbLoai.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Loại trình ký", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbLoai.Focus();
                return;
            }
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            string sBangThongTin = cbbLoai.EditValue.ToString(); ;
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            int iID_Kho = 0;
            if (cbbKho.EditValue != null)
            {
                iID_Kho = Convert.ToInt32(cbbKho.EditValue);
            }
            int iID_LoaiPhieuXuat = 0;
            if (cbbLoaiPhieuXuat.EditValue != null)
            {
                iID_LoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieuXuat.EditValue);
            }
            int iID_LoaiPhieuNhap = 0;
            if (cbbLoaiPhieuNhap.EditValue != null)
            {
                iID_LoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieuNhap.EditValue);
            }
            int iID_LoaiToTrinh = 0;
            if (cbbLoaiDonHang.EditValue != null)
            {
                iID_LoaiToTrinh = Convert.ToInt32(cbbLoaiDonHang.EditValue);
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    int iThuTuDuyet = fg.GetIntValue(i, "ThuTuDuyet");
                    string sChucVu = fg.GetDataDisplay(i, "ChucVu");
                    thietlap.PD_ThietLap_Insert(sBangThongTin, sMaChiNhanh, iID_Kho, iID_LoaiPhieuXuat, iID_LoaiPhieuNhap,
                                                iThuTuDuyet, sChucVu, iID_LoaiToTrinh);
                }
            }
            new Alert().ShowSuccess("Đã lưu");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        private void frmPhanQuyenPheDuyet_ThemMoi_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
       
    }
}
