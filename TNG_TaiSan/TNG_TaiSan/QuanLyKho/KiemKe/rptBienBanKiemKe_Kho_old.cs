using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using System.Data;
using System.IO;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    /// <summary>
    /// Summary description for rptKiemTra_BienBan.
    /// </summary>
    public partial class rptBienBanKiemKe_Kho_old : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int idKK;
        public rptBienBanKiemKe_Kho_old(int idKiemKe)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            idKK = idKiemKe;
        }

        private void rptBienBanKiemKe_PhuTung_ReportStart(object sender, EventArgs e)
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

        private void rptBienBanKiemKe_PhuTung_DataInitialize(object sender, EventArgs e)
        {
            //DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_PhuTung(idKK);
            //this.DataSource = listChiTiet;

            //if (listChiTiet.Rows.Count > 0)
            //{
            //    lblChiNhanh.Text = listChiTiet.Rows[0]["TenDayDu"].ToString();
            //    txtSoBB.Text = listChiTiet.Rows[0]["SoBienBan"].ToString();
            //}


            //foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
            //    if (!Fields.Contains(Fields[_lb.DataField]))
            //        Fields.Add(_lb.DataField);


            //clsPD_Duyet clsPD = new clsPD_Duyet();
            //DataTable dtPD = clsPD.ThongTin_PheDuyet("BienBanKiemKe", idKK);
            //byte[] MyData = new byte[0];
            //MemoryStream stream;
            //DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 1");
            //if (dr1.Length > 0)
            //{
            //    lblDuyet1a.Text = dr1[0]["TenDayDu"].ToString();
            //    lblDuyet1CV.Text = dr1[0]["TenChucVu"].ToString();
            //    lblDuyet1.Text = dr1[0]["TenDayDu"].ToString();
            //    if (dr1[0]["ChuKy"] != null && dr1[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr1[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet1.Image = Image.FromStream(stream);
            //    }
            //}
            
            //DataRow[] dr2 = dtPD.Select("ThuTuDuyet = 2");
            //if (dr2.Length > 0)
            //{
            //    lblDuyet2a.Text = dr2[0]["TenDayDu"].ToString();
            //    lblDuyet2.Text = dr2[0]["TenDayDu"].ToString();
            //    lblDuyet2CV.Text = dr2[0]["TenChucVu"].ToString();
            //    if (dr2[0]["ChuKy"] != null && dr2[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr2[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet2.Image = Image.FromStream(stream);
            //    }
            //}
            //DataRow[] dr3 = dtPD.Select("ThuTuDuyet = 3");
            //if (dr3.Length > 0)
            //{
            //    lblDuyet3a.Text = dr3[0]["TenDayDu"].ToString();
            //    lblDuyet3.Text = dr3[0]["TenDayDu"].ToString();
            //    lblDuyet3CV.Text = dr3[0]["TenChucVu"].ToString();
            //    if (dr3[0]["ChuKy"] != null && dr3[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr3[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet3.Image = Image.FromStream(stream);
            //    }
            //}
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
