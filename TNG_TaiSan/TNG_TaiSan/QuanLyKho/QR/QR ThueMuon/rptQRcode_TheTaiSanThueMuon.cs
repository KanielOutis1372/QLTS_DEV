using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using System.Data;
using System.Collections.Generic;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class rptQRcode_TheTaiSanThueMuon : DataDynamics.ActiveReports.ActiveReport
    {
        public List<ThongTinTaiSan> listTaiSan = new List<ThongTinTaiSan>();
        public string TenChiNhanh = "";
        public rptQRcode_TheTaiSanThueMuon()
        {
            InitializeComponent(); 
        }


        private void rptMaVach_TheTaiSan_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            PageSettings.PaperHeight = (float)1.1;
            PageSettings.PaperWidth = (float)0.1;
            PageSettings.Margins.Left = (float)0.01;
            PageSettings.Margins.Right = (float)0.01;
            PageSettings.Margins.Bottom = (float)0.02;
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

            var cls = new clsTaiSan();
            
            // hiện text
            if (listTaiSan.Count >= 1)
            {
                DataTable dt = cls.GetAll_v2(listTaiSan[0].ID_TaiSan);
                if (dt.Rows.Count > 0)
                {
                    lblDVN.Text = dt.Rows[0]["TenNguonGoc"].ToString() + ": " + dt.Rows[0]["TenVietTat"].ToString();
                    if (dt.Rows[0]["NgayNhapXuat"] != DBNull.Value)
                    {
                        string ngayNhapXuatString = dt.Rows[0]["NgayNhapXuat"].ToString();
                        DateTime ngayNhapXuat = DateTime.Parse(ngayNhapXuatString);
                        lblNgay.Text = "Ngày: " + ngayNhapXuat.ToString("dd/MM/yyyy");
                    }
                }
                txtTenThietBi.Text = listTaiSan[0].TenTS;
                txtSoMay.Text = listTaiSan[0].SoMay;
                if (string.IsNullOrEmpty(listTaiSan[0].SoThe) == false)
                {
                    imgThietBi.Image = renderQRCode(listTaiSan[0].SoThe);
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

        private void pageFooter_Format(object sender, EventArgs e)
        {

        }
    }
}
