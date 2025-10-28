using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmViTriTaiSan_ThemMoi : Form
    {
        public string machinhanh;
        public frmViTriTaiSan_ThemMoi()
        {
            InitializeComponent();
        }

        private void frmViTriTaiSan_ThemMoi_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong(); 
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = machinhanh;

            clsDanhMucChung clsDM = new clsDanhMucChung();
            cbbPhanLoai.Properties.DataSource = clsDM.DanhSachTheoNhom("PhanLoai_ViTri");
            cbbTrangThai.Properties.DataSource = clsDM.DanhSachTheoNhom("TaiSan_TrangThai");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbBoPhan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Bộ phận", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbBoPhan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbTrangThai.Text))
            {
                MessageBox.Show("Thiếu thông tin: trạng thái tài sản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbTrangThai.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbPhanLoai.Text))
            {
                MessageBox.Show("Thiếu thông tin: Phân loại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbPhanLoai.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTenViTri.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên vị trí", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenViTri.Focus();
                return;
            }
            clsViTri vitri = new clsViTri();
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            string sTenViTri = txtTenViTri.Text;
            int iIddmNhomViTri = Convert.ToInt32(cbbPhanLoai.EditValue);
            string sMaBoPhan = Convert.ToString(cbbBoPhan.EditValue);
            int TrangThai = Convert.ToInt32(cbbTrangThai.EditValue);
            vitri.ViTri_ThemMoi(sMaChiNhanh, sTenViTri, iIddmNhomViTri, sMaBoPhan, TrangThai);
            new Alert().ShowSuccess("Lưu thành công");
            this.DialogResult = DialogResult.OK;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append vitri = new clsDM_BoPhan_Append();
            DataTable dt = vitri.DanhSachBoPhan_TheoHeThong(Convert.ToString(cbbChiNhanh.EditValue));
            cbbBoPhan.Properties.DataSource = dt;
        }
    }
}
