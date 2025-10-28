using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TNG_TaiSan.DangNhap;
using TNG_SYSDB;
using System.Threading;
using System.Diagnostics;
using System.Reflection;

namespace TNG_TaiSan
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            

            //Lấy CultureInfo của Win trước khi gán thành vi-VN của phần mềm
            System.Globalization.CultureInfo cul = new System.Globalization.CultureInfo("vi-VN", false);
            cul.NumberFormat.NumberDecimalSeparator = ".";
            cul.NumberFormat.PercentDecimalSeparator = ".";
            cul.NumberFormat.CurrencyDecimalSeparator = ".";
            cul.NumberFormat.NumberGroupSeparator = ",";
            cul.NumberFormat.PercentGroupSeparator = ",";
            cul.NumberFormat.CurrencyGroupSeparator = ",";
            Application.CurrentCulture = cul; 

            #region LOẠI CŨ
            //string[] SwitchKeys = { "/TenND", "/MatKhauND", "/LoaiND", "/Ngay", "/TenMC", "/TenDangNhapMC", "/MatKhauMC", "/Internet" };
            //string[] CommandLines = System.Environment.CommandLine.Split(SwitchKeys, StringSplitOptions.None);
            //if (CommandLines.Length < 9)
            //{
            //    MessageBox.Show("Sai tham số khởi tạo chương trình", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            //System.Globalization.CultureInfo cultureinfo = new System.Globalization.CultureInfo("vi-VN", false);
            //Application.CurrentCulture = cultureinfo;
            //// Add an Application setting.                    
            //GlobalModuls.Global.glbConnectToDatabase_TNG_SYSDB =
            //    string.Format("Data Source={0};Initial Catalog={1}; User ID={2}; Password={3}", CommandLines[5], GlobalModuls.Global.glbDatabase_TNG_SYSDB, CommandLines[6].Trim(), CommandLines[7].Trim());

            //GlobalModuls.Global.dboLoaiNguoiDung = int.Parse(CommandLines[3]);
            //GlobalModuls.Global.glbLogin_Internet = CommandLines[8].Trim();
            //GlobalModuls.Global.glbUName = CommandLines[1].Trim().ToLower();
            //GlobalModuls.Global.CreateConnToDatabase();
            //GlobalModuls.Global.GetFullThongTinOfUser();
            #endregion


            #region LOẠI MỚI
            GlobalModuls.Global.glbConnectToDatabase_TNG_SYSDB = "Data Source= 14.225.7.203;Initial Catalog=QLTS_DEV_V2; User ID=qltsdonggoi; Password=tng@qlts2023";
            frmLogin3 login = new frmLogin3();
            if (login.ShowDialog() == DialogResult.OK)
            {
                new Alert().ShowSuccess("Đăng nhâp thành công");
            }
            else
            {
                return;
            } 
            #endregion
            Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.UserSkins.BonusSkins.Register();
            Application.Run(new frmMain_new());

        }   
    }
}
