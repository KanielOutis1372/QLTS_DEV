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
    public partial class frmTaiKhoan_Sua : HeThong.FormBaseTNG
    {
        public string TenDangNhap;
        public frmTaiKhoan_Sua()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Sua_Load(object sender, EventArgs e)
        {
            /// chi nhánh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            cbbChiNhanh.Properties.DataSource = cls.DanhSach();

            // chức vụ
            clsDM_ChucVu_Append clsCV = new clsDM_ChucVu_Append();
            cbbChucVu.Properties.DataSource = clsCV.DanhSach();

            Load_ThongTin();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dt = cls.DanhSachBoPhan_TheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbBoPhan.Properties.DataSource = dt;
        }

        private void Load_ThongTin()
        {
            clsTaiKhoan cls = new clsTaiKhoan();
            DataTable dt = cls.ChiTiet(TenDangNhap);
            if (dt.Rows.Count > 0)
            {
                txtTenDangNhap.Text = dt.Rows[0]["TenDangNhap"].ToString();
                //txtMatKhau.Text = dt.Rows[0]["MatKhau"].ToString();
                txtMaNS.Text = dt.Rows[0]["MaNhanVien"].ToString();
                txtTenDayDu.Text = dt.Rows[0]["TenDayDu"].ToString();
                cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"].ToString();
                cbbBoPhan.EditValue = dt.Rows[0]["MaBoPhan"].ToString();
                cbbChucVu.EditValue = dt.Rows[0]["MaChucVu"].ToString();
                txtSDT.Text = dt.Rows[0]["DienThoai"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                checkSuDung.Checked = Convert.ToBoolean( dt.Rows[0]["TonTai"]);
            }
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
                bool tontai = checkSuDung.Checked;
                cls.CapNhat(TenDangDang,  MaNhanVien, TenDayDu, MaChiNhanh, TenChiNhanh, MaBoPhan, TenBoPhan
                         , MaChucVu, TenChucVu, SDT, Email,tontai
                    );
                new Alert().ShowSuccess("Cập nhật thành công!!!");
                this.Close();
            }
            catch
            {
                new Alert().ShowWarning("Cập nhật thật bại!!!");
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
    }
}
