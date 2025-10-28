using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc.TaiKhoan
{
    public partial class frmTaiKhoan_Them : HeThong.FormBaseTNG
    {
        public string MaChiNhanh, MaBoPhan;
        public frmTaiKhoan_Them()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Them_Load(object sender, EventArgs e)
        {
            /// chi nhánh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            cbbChiNhanh.Properties.DataSource = cls.DanhSach();
            cbbChiNhanh.EditValue = MaChiNhanh;

            // chức vụ
            clsDM_ChucVu_Append clsCV = new clsDM_ChucVu_Append();
            cbbChucVu.Properties.DataSource = clsCV.DanhSach();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dt = cls.DanhSachBoPhan_TheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbBoPhan.Properties.DataSource = dt;
            cbbBoPhan.EditValue = MaBoPhan;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tên đăng nhập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtMatKhau.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Mật khẩu", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtMaNS.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Mã nhân sự", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNS.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtTenDayDu.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tên đầy đủ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDayDu.Focus();
                    return;
                }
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
                if (string.IsNullOrEmpty(cbbChucVu.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Chức vụ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChucVu.Focus();
                    return;
                }
                clsTaiKhoan cls = new clsTaiKhoan();
                string TenDangDang = txtTenDangNhap.Text;
                string MatKhau = CreateMD5(txtMatKhau.Text);
                string MaNhanVien = txtMaNS.Text;
                string TenDayDu = txtTenDayDu.Text;
                string MaChiNhanh = cbbChiNhanh.EditValue.ToString();
                string TenChiNhanh = cbbChiNhanh.Text;
                string MaBoPhan = cbbBoPhan.EditValue.ToString();
                string TenBoPhan = cbbBoPhan.Text;
                string MaChucVu = cbbChucVu.EditValue.ToString();
                string TenChucVu = cbbChucVu.Text;
                string SDT = txtSDT.Text;
                string Email = txtEmail.Text;
                string NguoiTao = GlobalModuls.Global.glbUName;
                DateTime NgayTao = DateTime.Now;
                bool TonTai = true;
                cls.Them(TenDangDang, MatKhau, MaNhanVien, TenDayDu, MaChiNhanh, TenChiNhanh, MaBoPhan, TenBoPhan
                         , MaChucVu, TenChucVu, SDT, Email, NguoiTao, NgayTao, TonTai
                    );
                new Alert().ShowSuccess("Thêm mới thành công!!!");
                txtTenDangNhap.Text = "";
                txtTenDayDu.Text = "";
                txtMaNS.Text = "";
                txtSDT.Text = "";
                txtEmail.Text = "";
            }
            catch 
            {
                new Alert().ShowWarning("Thêm mới thật bại!!!");
            }
        }

        
        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to hexadecimal string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString().ToLower();
            }
        }

        private void txtTenDangNhap_MouseHover(object sender, EventArgs e)
        {
            clsTaiKhoan cls = new clsTaiKhoan();
            DataTable dt = cls.ChiTiet(txtTenDangNhap.Text);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Đã có tên đăng nhập này, mời điền tên đăng nhập khác, xin cảm ơn!!!");
                txtTenDangNhap.Text = "";
            }
        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {
            clsTaiKhoan cls = new clsTaiKhoan();
            DataTable dt = cls.ChiTiet(txtTenDangNhap.Text);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Đã có tên đăng nhập này, mời điền tên đăng nhập khác, xin cảm ơn!!!");
                txtTenDangNhap.Text = "";
            }
        } 
    }
}
