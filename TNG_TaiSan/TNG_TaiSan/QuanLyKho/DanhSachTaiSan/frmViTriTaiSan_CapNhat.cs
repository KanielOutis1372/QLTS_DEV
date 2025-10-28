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
    public partial class frmViTriTaiSan_CapNhat : Form
    {
        public int idvitri;
        public frmViTriTaiSan_CapNhat()
        {
            InitializeComponent();
        }

        private void frmViTriTaiSan_CapNhat_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtCN = cls.DanhSachChiNhanhTheoHeThong(); 
            cbbChiNhanh.Properties.DataSource = dtCN;

            clsDanhMucChung clsDM = new clsDanhMucChung();
            cbbTrangThai.Properties.DataSource = clsDM.DanhSachTheoNhom("TaiSan_TrangThai");
            cbbPhanLoai.Properties.DataSource = clsDM.DanhSachTheoNhom("PhanLoai_ViTri");
            Load_ThongTin();
        }

        private void Load_ThongTin() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.ViTri_SelectOne(idvitri);
            if (dt.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"];
                if (dt.Rows[0]["MaBoPhan"] != null)
                {
                    cbbBoPhan.EditValue = dt.Rows[0]["MaBoPhan"];
                }
                if (dt.Rows[0]["iddmNhomViTri"] != null)
                {
                    cbbPhanLoai.EditValue = dt.Rows[0]["iddmNhomViTri"];
                }

                txtTenViTri.Text = dt.Rows[0]["TenViTri"].ToString();
                cbbTrangThai.EditValue = dt.Rows[0]["idTrangThai"];
            }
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
            if (string.IsNullOrEmpty(txtTenViTri.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên vị trí", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenViTri.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbPhanLoai.Text))
            {
                MessageBox.Show("Thiếu thông tin: Phân loại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbPhanLoai.Focus();
                return;
            }
            clsViTri vitri = new clsViTri();
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            string sTenViTri = txtTenViTri.Text;
            int iIddmNhomViTri = Convert.ToInt32(cbbPhanLoai.EditValue);
            string sMaBoPhan = Convert.ToString(cbbBoPhan.EditValue);
            int idtrangthai = Convert.ToInt32(cbbTrangThai.EditValue);
            vitri.ViTri_CapNhat(idvitri, sMaChiNhanh, sTenViTri, iIddmNhomViTri, sMaBoPhan, idtrangthai);
            new Alert().ShowSuccess("Lưu thành công");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append vitri = new clsDM_BoPhan_Append();
            //DataTable dt = vitri.DanhSachBoPhan_TheoHeThong(Convert.ToString(cbbChiNhanh.EditValue));
            DataTable dt = vitri.DanhSachBoPhan_TheoHeThong("");
            cbbBoPhan.Properties.DataSource = dt;
        }
    }
}
