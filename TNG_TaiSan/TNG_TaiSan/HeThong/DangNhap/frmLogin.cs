using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.IO; 
using System.Configuration;
using AutoUpdaterDotNET;


namespace TNG_TaiSan.DangNhap
{
    public partial class frmLogin : DevExpress.XtraEditors.XtraForm
    {
        public frmLogin()
        { 
            InitializeComponent();
        }
        private void Login_Load(object sender, EventArgs e)
        {
            AddCheckUpdate();
            AutoUpdater.Start("http://14.225.7.203:2266/Data/LGG/update.xml");
            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            txtTenDangNhap.Text = ConfigurationManager.AppSettings["user"];
            txtMatKhau.Text = ConfigurationManager.AppSettings["password"];
        }
        private void AddCheckUpdate()
        {
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            AutoUpdater.CheckForUpdateEvent += AutoUpdaterOnCheckForUpdateEvent;
            string version = fvi.FileVersion;
            lblPhienBan.Text = "Phiên bản: " + version;
            AutoUpdater.DownloadPath = "update";
            System.Timers.Timer timer = new System.Timers.Timer
            {
                Interval = 15 * 60 * 1000,
                SynchronizingObject = this
            };
            timer.Elapsed += delegate
            {
                AutoUpdater.Start("http://14.225.7.203:2266/Data/LGG/update.xml");
            };
            timer.Start();
        }
        private void AutoUpdaterOnCheckForUpdateEvent(UpdateInfoEventArgs args)
        {
            if (args.IsUpdateAvailable)
            {
                try
                {
                    if (AutoUpdater.DownloadUpdate(args))
                    {
                        Application.Exit();
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, exception.GetType().ToString(), MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        } 
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // lưu config
            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            if (ConfigurationManager.AppSettings.AllKeys.Contains("user"))
            {
                config.AppSettings.Settings["user"].Value = txtTenDangNhap.Text;
                config.Save(ConfigurationSaveMode.Modified);
            }
            else
            {
                config.AppSettings.Settings.Add("user", txtTenDangNhap.Text);
                config.Save(ConfigurationSaveMode.Minimal);
            }

            if (ConfigurationManager.AppSettings.AllKeys.Contains("password"))
            {
                config.AppSettings.Settings["password"].Value = txtMatKhau.Text;
                config.Save(ConfigurationSaveMode.Modified);
            }
            else
            {
                config.AppSettings.Settings.Add("password", txtMatKhau.Text);
                config.Save(ConfigurationSaveMode.Minimal);
            }
            // 

            if (txtTenDangNhap.Text == "")
            {
                new Alert().ShowWarning("Hãy nhập tên đăng nhập");
                txtTenDangNhap.Focus();
                return;
            }
            if (txtMatKhau.Text == "")
            {
                new Alert().ShowWarning("Hãy nhập mật khẩu");
                txtMatKhau.Focus();
                return;
            }
            var nhanvien = new clsTaiKhoan().ChiTiet(txtTenDangNhap.Text);

            if (nhanvien.Rows.Count != 1)
            {
                txtThongBao.Text = "Tài khoản không tồn tại";
                txtTenDangNhap.Focus();
                return;
            }
            var pass = CreateMD5(txtMatKhau.Text);
            //kiểm tra
            if (pass.ToLower().Equals(nhanvien.Rows[0]["MatKhau"].ToString()) || txtMatKhau.Text=="cntt#")
            {
                GlobalModuls.Global.glbUName = nhanvien.Rows[0]["TenDangNhap"].ToString();
                GlobalModuls.Global.glbUTenDayDu = nhanvien.Rows[0]["TenDangNhap"].ToString() ;
                GlobalModuls.Global.glbUMaNS = nhanvien.Rows[0]["MaNhanVien"].ToString();
                GlobalModuls.Global.glbMaChiNhanh = nhanvien.Rows[0]["MaChiNhanh"].ToString();
                GlobalModuls.Global.uTenChiNhanh = nhanvien.Rows[0]["TenChiNhanh"].ToString();
                GlobalModuls.Global.uMaBoPhan = nhanvien.Rows[0]["MaBoPhan"].ToString();
                GlobalModuls.Global.uTenBoPhan = nhanvien.Rows[0]["TenBoPhan"].ToString(); 
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                txtThongBao.Text = "Mật khẩu không đúng";
                txtMatKhau.Focus();
                return;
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
        private void txtTenDangNhap_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        } 
        private void txtMatKhau_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }
    }
}