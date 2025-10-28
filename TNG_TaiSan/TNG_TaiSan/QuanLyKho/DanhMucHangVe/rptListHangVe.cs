using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;

namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    /// <summary>
    /// Summary description for rptKiemKe_BienBan.
    /// </summary>
    public partial class rptListHangVe : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int m_iID_NhapKho;
        string sTenDonVi;
        DateTime dNgay;
        DataTable dt;
        int idList;
        public rptListHangVe(int tb)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            idList = tb;
        }

        private void rptListHangVe_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
            //txtNgayThangNam.Text = string.Format("Thái Nguyên, ngày {0:dd} tháng {0:MM} năm {0:yyyy}", GlobalModuls.Global.NgayLV());

        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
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

        private void rptListHangVe_DataInitialize(object sender, EventArgs e)
        {
            // Chưa lấy đc data
            clsListNhap list = new clsListNhap();
            DataTable dt = list.Select_WSL_DonDatHang(idList);
            this.DataSource = dt;

            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);
            //txtTenChiNhanh.Text = label19.Text = "CHI NHÁNH " + sTenDonVi.ToUpper();
            //label16.Text = "Hôm nay ngày " + dNgay.Day + " tháng " + dNgay.Month + " năm " + dNgay.Year + " tại chi nhánh " + sTenDonVi;
            //if (dt.Rows.Count > 0)
            //{
            //    label8.Text = dt.Rows[0]["TenDangNhap_TrinhDuyet"].ToString(); 
            //    label9.Text = dt.Rows[0]["TenDangNhap_PheDuyet1"].ToString();
            //    label7.Text = dt.Rows[0]["TenDangNhap_PheDuyet2"].ToString();
            //}
        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }

        private void pageHeader_Format(object sender, EventArgs e)
        {

        }
    }
}
