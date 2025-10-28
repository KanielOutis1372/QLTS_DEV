using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class frmXuatKho_Phieu : Form
    {
        public int iActionFrm = 0;
        public string sMaChiNhanh_Xuat = "";
        public int iID_KhoXuat = 0;
        public int iID_LoaiPhieuXuat = 0;
        public frmXuatKho_Phieu()
        {
            InitializeComponent();
        }

        private void frmXuatKho_Phieu_Load(object sender, EventArgs e)
        {
            cbbChiNhanh_Xuat.EditValueChanged -= cbbChiNhanh_Xuat_EditValueChanged;
            cbbLoaiPhieuXuat.EditValueChanged -= cbbLoaiPhieuXuat_EditValueChanged;

            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            cbbChiNhanh_Xuat.Properties.DataSource = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh_Xuat.EditValue = sMaChiNhanh_Xuat;

            //kho xuất
            DataTable dt = new clsDM_KhoTaiSan().pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh_Xuat.EditValue.ToString());
            cbbKho_Xuat.Properties.DataSource = dt;
            cbbKho_Xuat.EditValue = iID_KhoXuat;

            DataTable dtnhan = new clsDM_ChiNhanh_Append().DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh_Nhan.Properties.DataSource = dtnhan;

            //cbb don vi ngoai
            clsDM_NhaCungCap nhacc = new clsDM_NhaCungCap();
            cbbDonViNgoai.Properties.DataSource = nhacc.DanhSach();

            //Load loại phiếu 
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuXuat");
            cbbLoaiPhieuXuat.Properties.DataSource = dtLoaiPN;
            cbbLoaiPhieuXuat.EditValue = iID_LoaiPhieuXuat;

            // load loại tài sản
            clsDM_LoaiTaiSan clsLoai = new clsDM_LoaiTaiSan();
            DataTable dtLoai = clsLoai.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtLoai;

            cbbChiNhanh_Xuat.EditValueChanged += cbbChiNhanh_Xuat_EditValueChanged;
            cbbLoaiPhieuXuat.EditValueChanged += cbbLoaiPhieuXuat_EditValueChanged;
        }

        private void cbbChiNhanh_Xuat_EditValueChanged(object sender, EventArgs e)
        {
            Load_cbbKhoXuat();
        }

        private void cbbKho_Xuat_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void cbbLoaiPhieuXuat_EditValueChanged(object sender, EventArgs e)
        {
            iID_LoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieuXuat.EditValue.ToString());
            LoadOption_Phieu(iID_LoaiPhieuXuat);
        }

        private void LoadOption_Phieu(int iID_LoaiPhieuXuat)
        {
            switch (iID_LoaiPhieuXuat)
            {
                case 36: // xuất điều chuyển nội bộ
                case 281: // xuất chuyển đơn vị quản lý
                case 317: // xuất hoàn trả nội bộ
                    cbbChiNhanh_Nhan.Properties.ReadOnly = false;
                    cbbNhanVienNhan.Properties.ReadOnly = false;
                    cbbLoaiTaiSan.Properties.ReadOnly = false;
                    cbbDonViNgoai.Properties.ReadOnly = true;
                    cbbToTrinhTLy.Properties.ReadOnly = true;
                    break;
                case 38: // xuất thanh lý
                case 315: // Xuất phụ tùng(VTK) đi tiêu hủy / thanh lý
                    cbbChiNhanh_Nhan.Properties.ReadOnly = true;
                    cbbNhanVienNhan.Properties.ReadOnly = true;
                    cbbDonViNgoai.Properties.ReadOnly = true;
                    cbbLoaiTaiSan.Properties.ReadOnly = true;
                    cbbToTrinhTLy.Properties.ReadOnly = false;
                    //load tờ trình thanh lý
                    //Load_ccbToTrinh();
                    break;
                case 39: // xuất trả thuê đơn vị ngoài
                case 107: // xuất MMTB đi sửa chữa bảo hành
                case 230: // xuất cho đơn vị ngoài mượn
                case 312: // xuất cho đơn vị ngoài mượn
                case 313: // xuất cho đơn vị ngoài mượn
                case 314: // xuất cho đơn vị ngoài mượn
                    cbbChiNhanh_Nhan.Properties.ReadOnly = true;
                    cbbNhanVienNhan.Properties.ReadOnly = true;
                    cbbDonViNgoai.Properties.ReadOnly = false;
                    cbbLoaiTaiSan.Properties.ReadOnly = false;
                    cbbToTrinhTLy.Properties.ReadOnly = true;
                    break;
                case 338: // xuất sử dụng PT
                case 382: // Xuất chung (Nguyên Phụ liệu ...)
                    // show thông báo
                    break;
                default:
                    break;
            }
        }

        private void Load_cbbKhoXuat()
        {
            try
            {
                DataTable dt = new clsDM_KhoTaiSan().pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh_Xuat.EditValue.ToString());
                cbbKho_Xuat.Properties.DataSource = dt;
                cbbKho_Xuat.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
            catch (NullReferenceException err)
            {
                MessageBox.Show("Chọn chi nhánh xuất!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void cbbChiNhanh_Nhan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh_Nhan.EditValue == null)
            {
                cbbNhanVienNhan.EditValue = "";
            } 
            Load_cbbNhanVien();
        }

        private void Load_cbbNhanVien()
        {
            try
            {
                clsDanhMucChung chung = new clsDanhMucChung();
                //DataTable dtNhanVien = chung.DanhSachNhanVien_TheoMaChiNhanh(Convert.ToString(cbbChiNhanh_Nhan.EditValue));
                DataTable dtNhanVien = chung.DanhSachNhanVien_TheoMaChiNhanh("");
                cbbNhanVienNhan.Properties.DataSource = dtNhanVien;
            }
            catch
            {
                MessageBox.Show("Thiếu chi nhánh nhận!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            VisibleCols();
            Load_fg();
        }

        private void Load_fg()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var dt = new clsTaiSan().TaiSanChiNhanh(sMaChiNhanh_Xuat);
            fg.SetDataSource(dt, true);

            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void VisibleCols()
        {

        }
    }
}
