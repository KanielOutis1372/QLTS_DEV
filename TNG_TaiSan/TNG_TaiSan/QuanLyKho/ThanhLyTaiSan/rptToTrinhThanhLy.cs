using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;
using System.IO;

namespace TNG_TaiSan.QuanLyKho.ThanhLyTaiSan
{
    /// <summary>
    /// Summary description for rptKiemKe_BienBan.
    /// </summary>
    public partial class rptToTrinhThanhLy : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int iID_ToTrinh;
        string sTenDonVi;
        DateTime dNgay;
        DataTable dt;
        public rptToTrinhThanhLy(int _ID_ToTrinh)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            iID_ToTrinh = _ID_ToTrinh;
        }

        private void rptToTrinhThanhLy_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;

            txtNgayThangNam2.Text = string.Format("Thái Nguyên, ngày {0:dd} tháng {0:MM} năm {0:yyyy}", GlobalModuls.Global.NgayLV());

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

        private void rptToTrinhThanhLy_DataInitialize(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy thanhly = new clsKho_ToTrinhThanhLy();
            DataTable dt = thanhly.ChiTietToTrinh(iID_ToTrinh);
            DateTime ngaytrinh = Convert.ToDateTime(dt.Rows[0]["NgayTrinh"]);
            txtNgayThangNam.Text = string.Format("Trình ký ngày {0:dd} tháng {0:MM} năm {0:yyyy}", ngaytrinh);
            lblSoToTrinh.Text = dt.Rows[0]["SoToTrinh"].ToString();
            this.DataSource = dt;

            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);

            thanhly.iID = iID_ToTrinh;
            DataTable dt2 = thanhly.SelectOne();


            txtTongSL.Text = dt.Compute("SUM(SoLuong)", "").ToString();
            if (dt2.Rows.Count > 0)
            {
                txtTenToTrinh.Text ="Về việc: "+ dt2.Rows[0]["TenToTrinh"].ToString();
                
            }
            MemoryStream stream;
            clsPD_Duyet clsPD = new clsPD_Duyet();
            DataTable dtPD = clsPD.ThongTin_PheDuyet("ToTrinhThanhLySauDeNghi", iID_ToTrinh);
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
                    picture2.Image = Image.FromStream(stream);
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
                    picture3.Image = Image.FromStream(stream);
                }
            }
            DataRow[] dr4 = dtPD.Select("ThuTuDuyet = 4");
            if (dr4.Length > 0)
            {
                lblDuyet4.Text = dr4[0]["TenDayDu"].ToString();
                lblDuyet4CV.Text = dr4[0]["TenChucVu"].ToString();
                if (dr4[0]["ChuKy"] != null && dr4[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr4[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picture4.Image = Image.FromStream(stream);
                }
            }

        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }

        public byte[] MyData { get; set; }
    }
}
