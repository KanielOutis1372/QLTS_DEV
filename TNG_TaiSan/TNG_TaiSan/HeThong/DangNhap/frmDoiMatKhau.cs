using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.DangNhap
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
           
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

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var nhanvien = new clsTaiKhoan().ChiTiet(GlobalModuls.Global.glbUName);
            var matKhauCu = CreateMD5(txtMatKhauCu.Text);
            //kiểm tra
            if (matKhauCu.ToLower().Equals(nhanvien.Rows[0]["MatKhau"].ToString()) ==false)
            {
                new Alert().ShowWarning("Mật khẩu cũ không đúng");
                txtMatKhauCu.Focus();
                return;
            }
            if (txtMatKhauMoi.Text == "" | txtXacNhan.Text == "")
            {
                new Alert().ShowWarning("Hãy nhập mật khẩu mới và xác nhận");
                txtMatKhauMoi.Focus(); 
                return;
            }
            if (txtMatKhauMoi.Text  != txtXacNhan.Text )
            {
                new Alert().ShowWarning("Xác nhận mật khẩu không khớp");
                txtXacNhan.Focus();
                return;
            }

            var matKhauMoi = CreateMD5(txtMatKhauMoi.Text).ToLower();
            new clsTaiKhoan().DoiMatKhau(GlobalModuls.Global.glbUName, matKhauMoi);

            new Alert().ShowSuccess("Đổi mật khẩu thành công");
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        } 
    }
}
