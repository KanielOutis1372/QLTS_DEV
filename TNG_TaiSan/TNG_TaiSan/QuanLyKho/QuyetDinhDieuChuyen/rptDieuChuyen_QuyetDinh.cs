using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;
using System.IO;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    /// <summary>
    /// Summary description for frmDieuChuyen_QuyetDinh.
    /// </summary>
    public partial class rptDieuChuyen_QuyetDinh : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        int iID;
        string sTenKhoGui, sTenKhoNhan, s_SoQD;
        public rptDieuChuyen_QuyetDinh(int ID)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            iID = ID;
        }

        private void frmDieuChuyen_QuyetDinh_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;

            imgLogo.Image = GlobalModuls.Functions.Get_Logo();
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

        private void frmDieuChuyen_QuyetDinh_DataInitialize(object sender, EventArgs e)
        {
            DateTime NgayLamViec = GlobalModuls.Global.NgayLV();

            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            DataTable dt2 = cls.DanhSachTheTaiSanDieuChuyen(iID);
            //DataTable dt2 = cls.ChiTiet(iID);
            this.DataSource = dt2;
            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);

            DataTable dt = cls.ThongTinQuyetDinh(iID);
            txtSo.Text ="Số: "+ dt.Rows[0]["SoQuyetDinh"].ToString();
            txtChiNhanhDi.Text = dt.Rows[0]["ChiNhanhGui"].ToString();
            if (!string.IsNullOrEmpty(dt.Rows[0]["ChiNhanhNhan"].ToString()))
            {
                txtChiNhanhDen.Text = dt.Rows[0]["ChiNhanhNhan"].ToString();
            }
            else
            {
                txtChiNhanhDen.Text = dt.Rows[0]["Ten_DonViNgoai"].ToString();
            }
            txtNgayThangNam.Text = "Ngày "+ DateTime.Parse(dt.Rows[0]["NgayLap"].ToString()).Day
                + " Tháng "+DateTime.Parse(dt.Rows[0]["NgayLap"].ToString()).Month
                + " Năm " + DateTime.Parse(dt.Rows[0]["NgayLap"].ToString()).Year;

            clsPD_Duyet clsPD = new clsPD_Duyet();
            DataTable dtPD = clsPD.ThongTin_PheDuyet("QuyetDinhDieuChuyen", iID);
            byte[] MyData = new byte[0];
            MemoryStream stream;

            DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 1");
            if (dr1.Length > 0)
            {
                lblDuyet1.Text = dr1[0]["TenDayDu"].ToString();
                lblDuyet1CV.Text = dr1[0]["TenChucVu"].ToString();
                if (dr1[0]["ChuKy"] != null && dr1[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr1[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picDuyet1.Image = Image.FromStream(stream);
                }
            }
            DataRow[] dr2 = dtPD.Select("ThuTuDuyet = 2");
            if (dr2.Length > 0)
            {
                lblDuyet2CV.Text = dr2[0]["TenChucVu"].ToString();
                lblDuyet2.Text = dr2[0]["TenDayDu"].ToString();
                if (dr2[0]["ChuKy"] != null && dr2[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr2[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picDuyet2.Image = Image.FromStream(stream);
                }
            }
            DataRow[] dr3 = dtPD.Select("ThuTuDuyet = 3");
            if (dr3.Length > 0)
            {
                lblDuyet3.Text = dr3[0]["TenDayDu"].ToString();
                lblDuyet3CV.Text = dr3[0]["TenChucVu"].ToString();
                if (dr3[0]["ChuKy"] != null && dr3[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr3[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picDuyet3.Image = Image.FromStream(stream);
                }
            }
            
        }
    }
}
