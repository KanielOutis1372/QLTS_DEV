using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;

namespace TNG_TaiSan.BaoDuong
{
    /// <summary>
    /// Summary description for rptBaoDuong_KeHoach.
    /// </summary>
    public partial class rptBaoDuong_KeHoach : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        int iID;
        public rptBaoDuong_KeHoach(int ID)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            iID = ID;
        }

        private void rptBaoDuong_KeHoach_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;

            imgLogo.Image = GlobalModuls.Functions.Get_Logo();
        }

        private void rptBaoDuong_KeHoach_DataInitialize(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong thongtin = new clsBD_LichBaoDuong();
            DataTable dtThongtin = thongtin.LichBaoDuong_GetOne(iID);
            DateTime NgayLamViec = GlobalModuls.Global.NgayLV();

            txtNgay.Text = DateTime.Parse(dtThongtin.Rows[0]["NgayTao"].ToString()).ToShortDateString();
            txtNgayThangNam.Text = "Ngày " + NgayLamViec.Day + " tháng " + NgayLamViec.Month + " năm " + NgayLamViec.Year;
            txtChiNhanh.Text = dtThongtin.Rows[0]["TenDayDuCN"].ToString();
            txtLanhDao.Text = dtThongtin.Rows[0]["Duyet2_Ten"].ToString();
            txtPhongCoDien.Text = dtThongtin.Rows[0]["Duyet1_Ten"].ToString();
            txtChucVuLD.Text = dtThongtin.Rows[0]["Duyet2_ChucVu"].ToString();
            txtChucVuCD.Text = dtThongtin.Rows[0]["Duyet1_ChucVu"].ToString();
            txtSo.Text = "KHBD-" + dtThongtin.Rows[0]["ID"].ToString();
            //txtLanhDao.Text = dtThongtin.Rows[0]["TenNguoiTao"].ToString();
            //txtPhongCoDien.Text = dtThongtin.Rows[0]["TenNguoiDuyet"].ToString();

            clsBD_LichBaoDuong lich = new clsBD_LichBaoDuong();
            DataTable dt = lich.LichBaoDuongChiTiet_XemIn(iID);
            this.DataSource = dt;
        }

        private void detail_BeforePrint(object sender, EventArgs e)
        {
            foreach (TextBox txt in detail.Controls) txt.Height = detail.Height;
        }

        private void detail_Format(object sender, EventArgs e)
        {
            txtSTT.Text = STT.ToString();
            STT++;
        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
        }
    }
}
