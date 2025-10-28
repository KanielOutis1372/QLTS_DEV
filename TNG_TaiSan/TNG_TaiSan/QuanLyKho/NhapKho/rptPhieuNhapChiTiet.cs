using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using TNG_TaiSan.Classes;
using System.Data;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{

    public partial class rptPhieuNhapChiTiet : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int m_iID_PhieuNhap;
        string sMa_ChiNhanh = "";
        DateTime dNgay;
        public rptPhieuNhapChiTiet(int ID_PhieuNhap)
        {
            InitializeComponent();
            m_iID_PhieuNhap = ID_PhieuNhap;
        }

        private void rptPhieuNhapChiTiet_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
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

        private void rptPhieuNhapChiTiet_DataInitialize(object sender, EventArgs e)
        {
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.Select_WID_PhieuNhap(m_iID_PhieuNhap);

            DataTable chitiet = new DataTable();
            foreach (DataRow dr in dt.Rows)
            {
                clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
                DataTable ct = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                chitiet.Merge(ct);
            }
            txtTongSL.Text = chitiet.Rows.Count.ToString();

            this.DataSource = chitiet;
            //this.DataSource = dt;
            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);
        }
    }
}
