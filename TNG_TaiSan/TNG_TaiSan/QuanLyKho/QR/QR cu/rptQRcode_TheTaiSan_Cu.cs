using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using System.Data;
using System.Collections.Generic;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class rptQRcode_TheTaiSan_Cu : DataDynamics.ActiveReports.ActiveReport
    {
        public List<ThongTinTaiSan> listTaiSan = new List<ThongTinTaiSan>();
        public string TenChiNhanh = "";
        public rptQRcode_TheTaiSan_Cu()
        {
            InitializeComponent(); 
        }


        private void rptMaVach_TheTaiSan_ReportStart(object sender, EventArgs e)
        {
            //PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            //PageSettings.PaperHeight = (float)2.1;
            //PageSettings.PaperWidth = (float)4.25;

            //PageSettings.Orientation = PageOrientation.Portrait;
            //PageSettings.Margins.Bottom = (float)0.005;
            //PageSettings.Margins.Top = (float)0.05;
            //PageSettings.Margins.Left = (float)0.01;
            //PageSettings.Margins.Right = (float)0.005;

            //PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            //PageSettings.PaperHeight = (float)6.1;
            //PageSettings.PaperWidth = (float)4.25;

            //PageSettings.Orientation = PageOrientation.Portrait;
            //PageSettings.Margins.Bottom = (float)0;
            //PageSettings.Margins.Top = (float)0.32;
            //PageSettings.Margins.Left = (float)0.01;
            //PageSettings.Margins.Right = (float)0.005;

            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            //PageSettings.Margins.Bottom = (float)0.4;
            //PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;

            
        }
        private void rptQRcode_TheTaiSan_DataInitialize(object sender, EventArgs e)
        {
            ViewData();
        }
        private void ViewData()
        {
            //logo
            //var logo = new Bitmap(TNG_TaiSan.Properties.Resources.logo_tng);
            //picLogo.Image = logo;
            //picLogo2.Image = logo;
            //picLogo3.Image = logo;
            //picLogo4.Image = logo;
            //picLogo5.Image = logo;
            //picLogo6.Image = logo;

            //tên chi nhánh
            //txtChiNhanh2.Text = TenChiNhanh;
            //txtChiNhanh3.Text = TenChiNhanh;
            //txtChiNhanh4.Text = TenChiNhanh;
            //txtChiNhanh5.Text = TenChiNhanh;
            //txtChiNhanh6.Text = TenChiNhanh;
            // hiện text
            if (listTaiSan.Count >= 1)
            {
                txtTenThietBi.Text = listTaiSan[0].TenTS;
                txtHangSanXuat.Text = listTaiSan[0].HangSX;
                txtNam.Text = listTaiSan[0].Nam;
                txtSoMay.Text = listTaiSan[0].SoMay;
                txtChiNhanh.Text = listTaiSan[0].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[0].SoThe) == false)
                {
                    imgThietBi.Image = renderQRCode(listTaiSan[0].SoThe);
                } 
            }
            if (listTaiSan.Count >= 2)
            {
                txtTenThietBi2.Text = listTaiSan[1].TenTS;
                txtHangSanXuat2.Text = listTaiSan[1].HangSX;
                txtNam2.Text = listTaiSan[1].Nam;
                txtSoMay2.Text = listTaiSan[1].SoMay;
                txtChiNhanh2.Text = listTaiSan[1].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[1].SoThe) == false)
                {
                    imgThietBi2.Image = renderQRCode(listTaiSan[1].SoThe);
                } 
            }
            if (listTaiSan.Count >= 3)
            {
                txtTenThietBi3.Text = listTaiSan[2].TenTS;
                txtHangSanXuat3.Text = listTaiSan[2].HangSX;
                txtNam3.Text = listTaiSan[2].Nam;
                txtSoMay3.Text = listTaiSan[2].SoMay;
                txtChiNhanh3.Text = listTaiSan[2].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[2].SoThe) == false)
                {
                    imgThietBi3.Image = renderQRCode(listTaiSan[2].SoThe);
                }
            }
            if (listTaiSan.Count >= 4)
            {
                txtTenThietBi4.Text = listTaiSan[3].TenTS;
                txtHangSanXuat4.Text = listTaiSan[3].HangSX;
                txtNam4.Text = listTaiSan[3].Nam;
                txtSoMay4.Text = listTaiSan[3].SoMay;
                txtChiNhanh4.Text = listTaiSan[3].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[3].SoThe) == false)
                {
                    imgThietBi4.Image = renderQRCode(listTaiSan[3].SoThe);
                }
            }
            if (listTaiSan.Count >= 5)
            {
                txtTenThietBi5.Text = listTaiSan[4].TenTS;
                txtHangSanXuat5.Text = listTaiSan[4].HangSX;
                txtNam5.Text = listTaiSan[4].Nam;
                txtSoMay5.Text = listTaiSan[4].SoMay;
                txtChiNhanh5.Text = listTaiSan[4].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[4].SoThe) == false)
                {
                    imgThietBi5.Image = renderQRCode(listTaiSan[4].SoThe);
                }
            }
            if (listTaiSan.Count >= 6)
            {
                txtTenThietBi6.Text = listTaiSan[5].TenTS;
                txtHangSanXuat6.Text = listTaiSan[5].HangSX;
                txtNam6.Text = listTaiSan[5].Nam;
                txtSoMay6.Text = listTaiSan[5].SoMay;
                txtChiNhanh6.Text = listTaiSan[5].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[5].SoThe) == false)
                {
                    imgThietBi6.Image = renderQRCode(listTaiSan[5].SoThe);
                }
            }
        }  

        private Bitmap renderQRCode(string m_SoThe_TaiSan)
        { 
            QRCodeGenerator.ECCLevel eccLevel = (QRCodeGenerator.ECCLevel)1;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(m_SoThe_TaiSan.Trim(), eccLevel);
            QRCode qrCode = new QRCode(qrCodeData); 
            return qrCode.GetGraphic(20, Color.Black, Color.White, null, 15, 6);
        }
    }
}
