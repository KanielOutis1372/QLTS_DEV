using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmSC_ThemMoiYeuCau : Form
    {
        public string MaChiNhanh = "";
        public frmSC_ThemMoiYeuCau()
        {
            InitializeComponent();
        }

        private void frmSC_ThemMoiYeuCau_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = MaChiNhanh;
            //Thời gian
            dateThoiGian.EditValue = DateTime.Now;
            //
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //Get vị trí
            if (cbbChiNhanh.EditValue == null) return;
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.ViTriTaiSan_byChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbViTri.Properties.DataSource = dt;
            cbbViTri.Tag = 0;
            cbbViTri.Tag = 1;
            cbbViTri.EditValue = null;
            //Get nhân viên
            clsDanhMucChung chung = new clsDanhMucChung();
            DataTable dtChung = chung.DanhSachNhanVien_TheoMaChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbNhanVien.Properties.DataSource = dtChung;
            cbbNhanVien.Tag = 0;
            cbbNhanVien.Tag = 1;
            cbbNhanVien.EditValue = null;

            //Get tài sản
            clsTaiSan taiSan = new clsTaiSan();
            DataTable dtTaiSan = taiSan.TaiSanChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbTaiSan.Properties.DataSource = dtTaiSan;
            cbbTaiSan.Tag = 0;
            cbbTaiSan.Tag = 1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var model = new clsSC_YeuCau();
            DataTable dtnvsua = model.Get_NhanVienSua(Convert.ToInt32(cbbTaiSan.EditValue));

            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbViTri.Text))
            {
                MessageBox.Show("Thiếu thông tin: Bộ phận", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbViTri.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbNhanVien.Text))
            {
                MessageBox.Show("Thiếu thông tin: Nhân viên", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhanVien.Focus();
                return;
            }
            if (string.IsNullOrEmpty(dateThoiGian.Text))
            {
                MessageBox.Show("Thiếu thông tin: Thời gian", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateThoiGian.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbTaiSan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tài sản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbTaiSan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtMoTaLoi.Text))
            {
                MessageBox.Show("Thiếu thông tin: @sMoTaLoi", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTaLoi.Focus();
                return;
            }
            try
            {
                string sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
                int iID_ViTri =  Convert.ToInt32(cbbViTri.EditValue);
                string sNhanVienYeuCau = cbbNhanVien.EditValue.ToString();
                DateTime daThoiGianYeuCau = Convert.ToDateTime(dateThoiGian.EditValue);
                string sMoTaLoi = txtMoTaLoi.Text;
                int iID_TaiSan = Convert.ToInt32(cbbTaiSan.EditValue);
                string sTH_NhanVien = "";
                int iIddmTrangThai = 15; 
                if (dtnvsua.Rows.Count > 0)
                {
                    sTH_NhanVien = dtnvsua.Rows[0]["MaNS"].ToString();
                }
                model.SC_YeuCau_Insert(sMaChiNhanh, iID_ViTri, sNhanVienYeuCau, daThoiGianYeuCau, sMoTaLoi, iID_TaiSan, sTH_NhanVien, iIddmTrangThai);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi, không thể thê mới. \n" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
           
        }
    }
}
