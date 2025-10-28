using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using System.Data;
using System.IO;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong
{
    /// <summary>
    /// Summary description for rptKiemTra_BienBan.
    /// </summary>
    public partial class rptTongHop_KHBD_TheoThang : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        string sMaChiNhanh;
        int iNam;
        public rptTongHop_KHBD_TheoThang(string MaChiNhanh, int Nam)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            sMaChiNhanh = MaChiNhanh;
            iNam = Nam;
        }

        private void rptTongHop_KHBD_TheoThang_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Landscape;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.2;
            //imgLogo.Image = GlobalModuls.Functions.Get_Logo();
        }

        private void detail_Format(object sender, EventArgs e)
        {
            txtSTT.Text = string.Format("{0}", int.Parse(txtSTT.Text) + 1);
            STT += 1;
        }

        private void detail_BeforePrint(object sender, EventArgs e)
        {
            foreach (TextBox txt in detail.Controls) txt.Height = detail.Height;
        }

        private void rptTongHop_KHBD_TheoThang_DataInitialize(object sender, EventArgs e)
        {
            clsBD_BaoCaoThucHienBaoDuong cls = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = cls.KeHoachBD(iNam, sMaChiNhanh);
            this.DataSource = dt;

            lblNam.Text = "NĂM " + Convert.ToString( iNam);

            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtCN = clsHT.Select_WMaChiNhanh(sMaChiNhanh);
            if (dtCN.Rows.Count > 0)
            {
                lblChiNhanh.Text = dtCN.Rows[0]["TenDayDu"].ToString();
            }
            
        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
    }
}
