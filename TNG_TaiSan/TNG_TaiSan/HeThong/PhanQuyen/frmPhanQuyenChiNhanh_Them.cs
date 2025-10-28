using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.PhanQuyen
{
    public partial class frmPhanQuyenChiNhanh_Them : Form
    {
        public frmPhanQuyenChiNhanh_Them()
        {
            InitializeComponent();
        }

        private void frmPhanQuyenChiNhanh_Them_Load(object sender, EventArgs e)
        {
            // chi nhanh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            cbbChiNhanh.Properties.DataSource = dt;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            DataTable dt = phanquyen.DanhSachNhanVien(Convert.ToString(cbbChiNhanh.EditValue));
            cbbNhanVien.Properties.DataSource = dt;
            cbbNhanVien.EditValue = null;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbNhanVien.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên nhân viên", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhanVien.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            string sTenDangNhap = Convert.ToString(cbbNhanVien.EditValue);
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            phanquyen.PhanQuyen_ChiNhanh_Insert(sTenDangNhap, sMaChiNhanh, 1);
            new Alert().ShowSuccess("Lưu thành công");
            this.Close();
        }

        private void cbbNhanVien_EditValueChanged(object sender, EventArgs e)
        {

        }
    }
}
