using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using System.Data;
using System.Collections.Generic;
using TNG_TaiSan.QuanLyKho.QR;

namespace TNG_TaiSan.DanhMuc.QR
{
    public partial class rptQRcode_ViTri : DataDynamics.ActiveReports.ActiveReport
    {
        public List<ThongTinViTri> listViTri = new List<ThongTinViTri>();
        public string TenChiNhanh = "";
        public rptQRcode_ViTri()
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
            //var logo = new Bitmap(Properties.Resources.);
            //picLogo.Image = logo;
            //picLogo2.Image = logo;
            //picLogo3.Image = logo;
            //picLogo4.Image = logo;
            //picLogo5.Image = logo;
            //picLogo6.Image = logo;
            //tên chi nhánh
            txtChiNhanh.Text = TenChiNhanh;
            txtChiNhanh2.Text = TenChiNhanh;
            txtChiNhanh3.Text = TenChiNhanh;
            txtChiNhanh4.Text = TenChiNhanh;
            txtChiNhanh5.Text = TenChiNhanh;
            txtChiNhanh6.Text = TenChiNhanh;
            // hiện text
            if (listViTri.Count >= 1)
            {
                txtTenThietBi.Text = listViTri[0].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString( listViTri[0].idvitri)) == false)
                {
                    imgThietBi.Image = renderQRCode("location-" + listViTri[0].idvitri.ToString("D6"));
                } 
            }
            if (listViTri.Count >= 2)
            {
                txtTenThietBi2.Text = listViTri[1].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString(listViTri[1].idvitri)) == false)
                {
                    imgThietBi2.Image = renderQRCode("location-" + listViTri[1].idvitri.ToString("D6"));
                } 
            }
            if (listViTri.Count >= 3)
            {
                txtTenThietBi3.Text = listViTri[2].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString(listViTri[2].idvitri)) == false)
                {
                    imgThietBi3.Image = renderQRCode("location-" + listViTri[2].idvitri.ToString("D6"));
                }
            }
            if (listViTri.Count >= 4)
            {
                txtTenThietBi4.Text = listViTri[3].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString(listViTri[3].idvitri)) == false)
                {
                    imgThietBi4.Image = renderQRCode("location-" + listViTri[3].idvitri.ToString("D6"));
                }
            }
            if (listViTri.Count >= 5)
            {
                txtTenThietBi5.Text = listViTri[4].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString(listViTri[4].idvitri)) == false)
                {
                    imgThietBi5.Image = renderQRCode("location-" + listViTri[4].idvitri.ToString("D6"));
                }
            }
            if (listViTri.Count >= 6)
            {
                txtTenThietBi6.Text = listViTri[5].tenvitri;
                if (string.IsNullOrEmpty(Convert.ToString(listViTri[5].idvitri)) == false)
                {
                    imgThietBi6.Image = renderQRCode("location-" + listViTri[5].idvitri.ToString("D6"));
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
