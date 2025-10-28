using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.PheDuyet;

namespace TNG_TaiSan.PheDuyet
{
    public partial class frmPhanQuyenPheDuyet : Form
    {
        int iID_QuyenDuyet = 0;
        public frmPhanQuyenPheDuyet()
        {
            InitializeComponent();
            fgThietLap.AutoSizeRow(0);
            fg_nhanvien.AutoSizeRow(0);
            fg.AutoSizeRow(0);
            btnThemLoaiTrinh.KiemTraChucNang(427);
            btnSuaLoaiTrinh.KiemTraChucNang(428);
            btnThemNhanVienDuyet.KiemTraChucNang(429);
        }
        private void frmPhanQuyenPheDuyet_Load(object sender, EventArgs e)
        {
            Load_LoaiTrinhKy();
            Load_cbbChiNhanh();

            Load_cbbLoaiPhieuXuat();
            Load_cbbLoaiPhieuNhap();

            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dtdanhmuc = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dtdanhmuc;

            if (cbbChiNhanh.EditValue == null)
            {
                Load_cbbNhanVien();
            }
        }

        #region LOAD Dữ liệu
        private void Load_LoaiTrinhKy()
        {
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            DataTable dtThietLap = thietlap.BangThongTin();
            cbbLoai.Properties.DataSource = dtThietLap;
        }
        private void Load_cbbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = null;
        }
        private void Load_cbbKho()
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan Kho = new clsDM_KhoTaiSan();
            DataTable dtKHO = Kho.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dtKHO;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            //cbbKho.EditValue = dtKHO.Rows[0]["ID_DMKhoTS"];
        }
        private void Load_cbbLoaiPhieuXuat()
        {
            clsDanhMucChung dm = new clsDanhMucChung();
            DataTable data = dm.DanhSachTheoNhom("Loai_PhieuXuat");
            cbbLoaiPhieuXuat.Properties.DataSource = data;
            cbbLoaiPhieuXuat.Tag = 0;
            cbbLoaiPhieuXuat.Tag = 1;
        }
        private void Load_cbbLoaiPhieuNhap()
        {
            clsDanhMucChung dm = new clsDanhMucChung();
            DataTable data = dm.DanhSachTheoNhom("Loai_PhieuNhap");
            cbbLoaiPhieuNhap.Properties.DataSource = data;
            cbbLoaiPhieuNhap.Tag = 0;
            cbbLoaiPhieuNhap.Tag = 1;
        }
        private void Load_fgThietLap()
        {
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            int idKho = 0, idLoaiPhieuXuat = 0, idLoaiPhieuNhap = 0, idLoaiToTrinh = 0;
            if (cbbKho.EditValue != null)
            {
                idKho = (int)cbbKho.EditValue;
            }
            if (cbbLoaiPhieuXuat.EditValue != null)
            {
                idLoaiPhieuXuat = (int)cbbLoaiPhieuXuat.EditValue;
            }
            if (cbbLoaiPhieuNhap.EditValue != null)
            {
                idLoaiPhieuNhap = (int)cbbLoaiPhieuNhap.EditValue;
            }
            if (cbbLoaiDonHang.EditValue != null)
            {
                idLoaiToTrinh = (int)cbbLoaiDonHang.EditValue;
            }
            DataTable dt = thietlap.DanhSach(Convert.ToString(cbbLoai.EditValue), Convert.ToString(cbbChiNhanh.EditValue), idKho, idLoaiPhieuXuat, idLoaiPhieuNhap, idLoaiToTrinh);
            fgThietLap.SetDataSource(dt, true);
            Functions.Fg_ClearAll(fg_nhanvien);
            // New FG Thiết lập 
            fgThietLap.Rows.Insert(fgThietLap.Rows.Count);
        }
        private void Load_fg()
        {
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            int idLoaiPhieuXuat = 0, idLoaiPhieuNhap = 0, idLoaiToTrinh = 0;
            if (cbbLoaiPhieuXuat.EditValue != null)
            {
                idLoaiPhieuXuat = (int)cbbLoaiPhieuXuat.EditValue;
            }
            if (cbbLoaiPhieuNhap.EditValue != null)
            {
                idLoaiPhieuNhap = (int)cbbLoaiPhieuNhap.EditValue;
            }
            if (cbbLoaiDonHang.EditValue != null)
            {
                idLoaiToTrinh = (int)cbbLoaiDonHang.EditValue;
            }
            DataTable dt = thietlap.DanhSachChiNhanhDaPhanQuyen(Convert.ToString(cbbLoai.EditValue), idLoaiPhieuXuat, idLoaiPhieuNhap, idLoaiToTrinh);
            fg.SetDataSource(dt, true);
        }
        #endregion

        #region THỨ TỰ DUYỆT
        private void fgThietLap_Click(object sender, EventArgs e)
        {
            Load_fg_nhanvien();
        }
        private void fgThietLap_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Insert)
            //{
            //    fgThietLap.Rows.Insert(fgThietLap.Rows.Count);
            //}

            //if (e.KeyCode == Keys.Enter)
            //{
            //    clsPD_ThietLap thietlap = new clsPD_ThietLap();
            //    for (int i = fgThietLap.Rows.Fixed; i < fgThietLap.Rows.Count; i++)
            //    {
            //        if (fgThietLap.GetBoolValue(i, "IsEdit") == true)
            //        {
            //            thietlap.iID = fgThietLap.GetIntValue(i, "ID");
            //            thietlap.sBangThongTin = Convert.ToString(cbbLoai.EditValue); 
            //            thietlap.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            //            thietlap.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
            //            thietlap.iThuTuDuyet = fgThietLap.GetIntValue(i, "ThuTuDuyet");
            //            thietlap.sChucVu = fgThietLap.GetDataDisplay(i, "ChucVu");
            //            if (thietlap.iID == 0)
            //            {
            //                thietlap.Insert();
            //            }
            //            else
            //            {
            //                thietlap.Update();
            //            }
            //        }

            //    }
            //    Load_fgThietLap();
            //    Load_LoaiTrinhKy();
            //}

            if (e.KeyCode == Keys.Delete)
            {
                clsPD_ThietLap thietlap = new clsPD_ThietLap();
                int iID = fgThietLap.GetIntValue(fgThietLap.Row, "ID");
                if (iID == 0)
                {
                    return;
                }
                thietlap.PD_ThietLap_Delete(iID);
                Load_fgThietLap();
                new Alert().ShowWarning("Xóa thành công!!!");
            }
        }
        private void fgThietLap_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fgThietLap[e.Row, "IsEdit"] = true;
        }
        private void cbbLoaiPhieuXuat_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThietLap();
            Load_fg();
        }

        private void cbbLoaiPhieuNhap_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThietLap();
            Load_fg();
        }
        private void cbbLoai_EditValueChanged(object sender, EventArgs e)
        {
            cbbChiNhanh.EditValue = null;
            cbbKho.EditValue = null;
            cbbLoaiDonHang.EditValue = null;
            cbbLoaiPhieuNhap.EditValue = null;
            cbbLoaiPhieuXuat.EditValue = null;
            
            Load_fgThietLap();
            Load_button();
            Load_fg();
        }
        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThietLap();
            Load_fg();
        }
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_cbbKho();
            Load_fgThietLap();
            Load_cbbNhanVien();
        }
        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThietLap();

        }
        #endregion

        #region NHÂN VIÊN DUYỆT
        private void Load_cbbNhanVien()
        {
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            DataTable dt = phanquyen.DanhSachNhanVien("");
            cbbNhanVien.Properties.DataSource = dt;
        }
        private void Load_fg_nhanvien()
        {
            if (fgThietLap.Row < 0 || fgThietLap.Rows[fgThietLap.Row].IsNode == true)
            {
                return;
            }
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            DataTable dt = thietlap.QuyenDuyet_DanhSach(fgThietLap.GetIntValue(fgThietLap.Row, "ID"));
            fg_nhanvien.SetDataSource(dt, true);
        }
        private void btnThemNhanVienDuyet_Click(object sender, EventArgs e)
        {
            if (fgThietLap.Row < 0 || fgThietLap.Rows[fgThietLap.Row].IsNode == true)
            {
                return;
            }
            if (cbbNhanVien.Text == "")
            {
                MessageBox.Show("Mời chọn nhân viên!!!");
                return;
            }
            clsPD_ThietLap quyen = new clsPD_ThietLap();
            int iID_ThietLap = fgThietLap.GetIntValue(fgThietLap.Row, "ID");
            string sMaNhanVien = cbbNhanVien.EditValue.ToString();
            quyen.PD_QuyenDuyet_Insert(iID_ThietLap, sMaNhanVien);
            Load_fg_nhanvien();
        }
        private void fg_nhanvien_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Tab)
            //{
            //    clsPD_QuyenDuyet quyen = new clsPD_QuyenDuyet();
            //    quyen.iID_ThietLap = fgThietLap.GetIntValue(fgThietLap.Row, "ID"); 
            //    for (int i = fg_nhanvien.Rows.Fixed; i < fg_nhanvien.Rows.Count; i++)
            //    {
            //        if (fg_nhanvien.GetBoolValue(i, "IsEdit") == true)
            //        {
            //            quyen.iID = fg_nhanvien.GetIntValue(i, "ID");
            //            quyen.sMaNhanVien = Convert.ToString(fg_nhanvien.GetData(i, "MaNhanVien"));
            //            if (quyen.iID == 0)
            //            {
            //                quyen.Insert();
            //            }
            //            else
            //            {
            //                quyen.Update();
            //            }
            //        }
            //    }
            //}

            if (e.KeyCode == Keys.Delete)
            {
                //clsPD_ThietLap quyenduyet = new clsPD_ThietLap();
                ////int iID = fg_nhanvien.GetIntValue(fg_nhanvien.Row, "ID");
                ////quyenduyet.PD_QuyenDuyet_Delete(iID);
                //Load_fg_nhanvien();
                //new Alert().ShowWarning("Xóa thành công!!");

                clsPD_QuyenDuyet quyenduyet = new clsPD_QuyenDuyet();
                quyenduyet.iID = iID_QuyenDuyet;
                quyenduyet.Delete();
                Load_fg_nhanvien();
                new Alert().ShowWarning("Xóa thành công!!");
            }
        }
        #endregion

        #region button
        private void btnThemLoaiTrinh_Click(object sender, EventArgs e)
        {
            frmPhanQuyenPheDuyet_ThemMoi frm = new frmPhanQuyenPheDuyet_ThemMoi();
            if (cbbLoai.EditValue != null)
            {
                frm.tenBangThongTin = cbbLoai.EditValue.ToString();
            }
            if (cbbChiNhanh.EditValue != null)
            {
                frm.maChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (cbbKho.EditValue != null)
            {
                frm.idKho = Convert.ToInt32(cbbKho.EditValue);
            }
            if (cbbLoaiPhieuXuat.EditValue != null)
            {
                frm.idLoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieuXuat.EditValue);
            }
            if (cbbLoaiPhieuNhap.EditValue != null)
            {
                frm.idLoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieuNhap.EditValue);
            }
            if (cbbLoaiDonHang.EditValue != null)
            {
                frm.idLoaiToTrinh = Convert.ToInt32(cbbLoaiDonHang.EditValue);
            }
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fgThietLap();
            }
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_LoaiTrinhKy();
            Load_fgThietLap();
        }
        private void btnSuaLoaiTrinh_Click(object sender, EventArgs e)
        {
            frmPhanQuyenPheDuyet_CapNhat frm = new frmPhanQuyenPheDuyet_CapNhat();
            if (cbbLoai.EditValue != null)
            {
                frm.tenBangThongTin = cbbLoai.EditValue.ToString();
            }
            if (cbbChiNhanh.EditValue != null)
            {
                frm.maChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (cbbKho.EditValue != null)
            {
                frm.idKho = Convert.ToInt32(cbbKho.EditValue);
            }
            if (cbbLoaiPhieuXuat.EditValue != null)
            {
                frm.idLoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieuXuat.EditValue);
            }
            if (cbbLoaiPhieuNhap.EditValue != null)
            {
                frm.idLoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieuNhap.EditValue);
            }
            if (cbbLoaiDonHang.EditValue != null)
            {
                frm.idLoaiToTrinh = Convert.ToInt32(cbbLoaiDonHang.EditValue);
            }
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fgThietLap();
            }
        }
        #endregion

        private void Load_button()
        {
            cbbChiNhanh.Enabled = false;
            cbbKho.Enabled = false;
            cbbLoaiDonHang.Enabled = false;
            cbbLoaiPhieuXuat.Enabled = false;
            cbbLoaiPhieuNhap.Enabled = false;

            if (cbbLoai.EditValue.ToString() == "ToTrinh" 
                || cbbLoai.EditValue.ToString() == "ToTrinhMua_Tbi" 
                //|| cbbLoai.EditValue.ToString() == "DonHang"
                )
            {
                cbbChiNhanh.Enabled = true;
                cbbLoaiDonHang.Enabled = true;
            }
            else if (cbbLoai.EditValue.ToString() == "DonHang")
            {
                cbbChiNhanh.Enabled = false;
                cbbLoaiDonHang.Enabled = true;
            }
            else if (cbbLoai.EditValue.ToString() == "PhieuNhap")
            {
                cbbChiNhanh.Enabled = true;
                cbbKho.Enabled = true;
                cbbLoaiPhieuNhap.Enabled = true;
            }
            else if (cbbLoai.EditValue.ToString() == "PhieuXuat")
            {
                cbbChiNhanh.Enabled = true;
                cbbKho.Enabled = true;
                cbbLoaiPhieuXuat.Enabled = true;
            }
            else if (cbbLoai.EditValue.ToString() == "KeHoachBaoDuong")
            {
                cbbChiNhanh.Enabled = true;
            }
            else if (cbbLoai.EditValue.ToString() == "ToTrinhThanhLySauDeNghi")
            {
                cbbChiNhanh.Enabled = true;
            }
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {

        }

        
        private void fg_nhanvien_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            int iID = fg_nhanvien.GetIntValue(e.Row, "ID");
            int iHanMucDuyet = fg_nhanvien.GetIntValue(e.Row, "HanMucDuyet");
            new clsPD_QuyenDuyet_Append().PD_QuyenDuyet_Update_HanMucDuyet(iID, iHanMucDuyet);
            Load_fg_nhanvien();
        }

        private void fg_nhanvien_Click(object sender, EventArgs e)
        {
            if (fg_nhanvien.RowSel < fg_nhanvien.Rows.Fixed) return;
            iID_QuyenDuyet = fg_nhanvien.GetIntValue(fg_nhanvien.RowSel, "ID");
        }
    }
}
