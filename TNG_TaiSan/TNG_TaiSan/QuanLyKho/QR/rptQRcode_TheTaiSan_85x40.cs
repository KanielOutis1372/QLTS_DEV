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
    public partial class rptQRcode_TheTaiSan_85x40 : DataDynamics.ActiveReports.ActiveReport
    {
        public List<ThongTinTaiSan> listTaiSan = new List<ThongTinTaiSan>();
        public string TenChiNhanh = "";
        public rptQRcode_TheTaiSan_85x40()
        {
            InitializeComponent(); 
        }


        private void rptMaVach_TheTaiSan_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            //PageSettings.PaperHeight = (float)4;
            //PageSettings.PaperWidth = (float)3;
            PageSettings.PaperWidth = (float)3.340;  // 85 mm
            PageSettings.PaperHeight = (float)1.65; // 40 mm
            PageSettings.Margins.Left = (float)0.01;
            PageSettings.Margins.Right = (float)0.01;
            PageSettings.Margins.Bottom = (float)0.01;
            PageSettings.Margins.Top = (float)0.01;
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
            ////picLogo4.Image = logo;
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
                //lblID_TaiSan.Text = Convert.ToString( listTaiSan[0].ID_TaiSan);
                txtTenThietBi.Text = listTaiSan[0].TenTS;
                txtSoMay.Text = listTaiSan[0].SoMay;
                soThe1.Text = listTaiSan[0].SoThe.Split('-')[0];
                txtChiNhanh.Text = listTaiSan[0].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[0].SoThe) == false)
                {
                    imgThietBi.Image = renderQRCode(listTaiSan[0].SoThe);
                } 
            }
            if (listTaiSan.Count >= 2)
            {
                //lblID_TaiSan.Text = Convert.ToString(listTaiSan[1].ID_TaiSan);
                txtTenThietBi2.Text = listTaiSan[1].TenTS;
                //txtHangSanXuat2.Text = listTaiSan[1].HangSX;
                //txtNam2.Text = listTaiSan[1].Nam;
                txtSoMay2.Text = listTaiSan[1].SoMay;
                soThe2.Text = listTaiSan[1].SoThe.Split('-')[0];
                txtChiNhanh2.Text = listTaiSan[1].tenchinhanh;
                if (string.IsNullOrEmpty(listTaiSan[1].SoThe) == false)
                {
                    imgThietBi2.Image = renderQRCode(listTaiSan[1].SoThe);
                }
            }
            //if (listTaiSan.Count >= 3)
            //{
            //    //lblID_TaiSan.Text = Convert.ToString(listTaiSan[2].ID_TaiSan);
            //    txtTenThietBi3.Text = listTaiSan[2].TenTS;
            //    //txtHangSanXuat3.Text = listTaiSan[2].HangSX;
            //    //txtNam3.Text = listTaiSan[2].Nam;
            //    txtSoMay3.Text = listTaiSan[2].SoMay;
            //    soThe3.Text = listTaiSan[2].SoThe.Split('-')[0];

            //    txtChiNhanh3.Text = listTaiSan[2].tenchinhanh;
            //    if (string.IsNullOrEmpty(listTaiSan[2].SoThe) == false)
            //    {
            //        imgThietBi3.Image = renderQRCode(listTaiSan[2].SoThe);
            //    }
            //}
            //if (listTaiSan.Count >= 4)
            //{
            //    //lblID_TaiSan.Text = Convert.ToString(listTaiSan[3].ID_TaiSan);
            //    txtTenThietBi4.Text = listTaiSan[3].TenTS;
            //    //txtHangSanXuat4.Text = listTaiSan[3].HangSX;
            //    //txtNam4.Text = listTaiSan[3].Nam;
            //    txtSoMay4.Text = listTaiSan[3].SoMay;
            //    txtChiNhanh4.Text = listTaiSan[3].tenchinhanh;
            //    soThe4.Text = listTaiSan[3].SoThe.Split('-')[0];

            //    if (string.IsNullOrEmpty(listTaiSan[3].SoThe) == false)
            //    {
            //        imgThietBi4.Image = renderQRCode(listTaiSan[3].SoThe);
            //    }
            //}
            //if (listTaiSan.Count >= 5)
            //{
            //    txtTenThietBi5.Text = listTaiSan[4].TenTS;
            //    //txtHangSanXuat5.Text = listTaiSan[4].HangSX;
            //    //txtNam5.Text = listTaiSan[4].Nam;
            //    txtSoMay5.Text = listTaiSan[4].SoMay;
            //    soThe5.Text = listTaiSan[4].SoThe.Split('-')[0];
            //    txtChiNhanh5.Text = listTaiSan[4].tenchinhanh;
            //    if (string.IsNullOrEmpty(listTaiSan[4].SoThe) == false)
            //    {
            //        imgThietBi5.Image = renderQRCode(listTaiSan[4].SoThe);
            //    }
            //}
            //if (listTaiSan.Count >= 6)
            //{
            //    txtTenThietBi6.Text = listTaiSan[5].TenTS;
            //    //txtHangSanXuat6.Text = listTaiSan[5].HangSX;
            //    //txtNam6.Text = listTaiSan[5].Nam;
            //    txtSoMay6.Text = listTaiSan[5].SoMay;
            //    soThe6.Text = listTaiSan[5].SoThe.Split('-')[0];
            //    txtChiNhanh6.Text = listTaiSan[5].tenchinhanh;
            //    if (string.IsNullOrEmpty(listTaiSan[5].SoThe) == false)
            //    {
            //        imgThietBi6.Image = renderQRCode(listTaiSan[5].SoThe);
            //    }
            //}
            //if (listTaiSan.Count >= 7)
            //{
            //    txtTenThietBi7.Text = listTaiSan[6].TenTS;
            //    //txtHangSanXuat6.Text = listTaiSan[5].HangSX;
            //    //txtNam6.Text = listTaiSan[5].Nam;
            //    txtSoMay7.Text = listTaiSan[6].SoMay;
            //    soThe7.Text = listTaiSan[6].SoThe.Split('-')[0];
            //    txtChiNhanh7.Text = listTaiSan[6].tenchinhanh;
            //    if (string.IsNullOrEmpty(listTaiSan[6].SoThe) == false)
            //    {
            //        imgThietBi7.Image = renderQRCode(listTaiSan[6].SoThe);
            //    }
            //}
            //if (listTaiSan.Count >= 8)
            //{
            //    txtTenThietBi8.Text = listTaiSan[7].TenTS;
            //    //txtHangSanXuat6.Text = listTaiSan[5].HangSX;
            //    //txtNam6.Text = listTaiSan[5].Nam;
            //    txtSoMay8.Text = listTaiSan[7].SoMay;
            //    soThe8.Text = listTaiSan[7].SoThe.Split('-')[0];
            //    txtChiNhanh8.Text = listTaiSan[7].tenchinhanh;
            //    if (string.IsNullOrEmpty(listTaiSan[7].SoThe) == false)
            //    {
            //        imgThietBi8.Image = renderQRCode(listTaiSan[7].SoThe);
            //    }
            //}
        }  

        private Bitmap renderQRCode(string m_SoThe_TaiSan)
        { 
            QRCodeGenerator.ECCLevel eccLevel = (QRCodeGenerator.ECCLevel)1;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(m_SoThe_TaiSan.Trim(), eccLevel);
            QRCode qrCode = new QRCode(qrCodeData); 
            return qrCode.GetGraphic(20, Color.Black, Color.White, null, 15, 6);
        }

        private void pageFooter_Format(object sender, EventArgs e)
        {

        }
    }
}
