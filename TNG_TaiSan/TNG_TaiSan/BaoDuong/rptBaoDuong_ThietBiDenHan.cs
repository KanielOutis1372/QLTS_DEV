using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong
{
    /// <summary>
    /// Summary description for rptThanhLy_ThongBao.
    /// </summary>
    public partial class rptBaoDuong_ThietBiDenHan : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        DataTable dtSource;
        string sMaChiNhanh = "";
        DateTime tuNgay, denNgay;
        public rptBaoDuong_ThietBiDenHan(DataTable dt, string MaChiNhanh, DateTime _tuNgay, DateTime _denNgay)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            dtSource = dt;
            sMaChiNhanh = MaChiNhanh;
            tuNgay = _tuNgay;
            denNgay = _denNgay;
        }

        private void detail_Format(object sender, EventArgs e)
        {
            //STT
            txtSTT.Text = STT.ToString();
            STT++;
        }

        private void detail_BeforePrint(object sender, EventArgs e)
        {
            foreach (TextBox txt in detail.Controls) txt.Height = detail.Height;
        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
        }

        private void rptThanhLy_ThongBao_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;

            imgLogo.Image = GlobalModuls.Functions.Get_Logo();
        }

        private void rptThanhLy_ThongBao_DataInitialize(object sender, EventArgs e)
        {
            //Load thông tin chung
            txtThoiGianXem.Text = "Thời gian: Từ ngày " + tuNgay.ToShortDateString() + " Đến ngày " + denNgay.ToShortDateString();
            //txtNguoiLap.Text = GlobalModuls.Global.glbUTenDayDu.ToString();

            DateTime NgayLV = GlobalModuls.Global.NgayLV();
            txtNgayThangNam.Text = "Ngày " + NgayLV.Day.ToString() + " tháng " + NgayLV.Month.ToString() + " năm " + NgayLV.Year.ToString();

            if (sMaChiNhanh == "") 
            {
                txtChiNhanh.Text = "Tất cả các chi nhánh";
            }
            else
            {
                var cls = new clsBD_KeHoach();
                DataTable dt = cls.TenDayDu_ChiNhanh(sMaChiNhanh);

                txtChiNhanh.Text = "Chi nhánh: " + dt.Rows[0]["TenDayDu"].ToString();
            }
            //Datasource

            //foreach (DataRow dr in dtSource.Rows) 
            //{
            //    if (dr["LichBaoDuong_NgayKeHoach"] != DBNull.Value)
            //        dr["SoNgayDenHanBD"] = 0;
            //}
            this.DataSource = dtSource;
        }

    }
}
