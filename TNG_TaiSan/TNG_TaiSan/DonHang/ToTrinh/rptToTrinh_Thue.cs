using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using TNG_TaiSan.Classes;
using System.Data;
using System.IO;

namespace TNG_TaiSan.DonHang.ToTrinh
{

    public partial class rptToTrinh_Thue : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int m_ID_TT;
        public string sNCC = "";
        public rptToTrinh_Thue(int idTT)
        {
            InitializeComponent();
            m_ID_TT = idTT;
        }

        private void rptDonHang_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.2;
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

            //txtThanhTien.Text = string.Format("#,00");
        }

        private void detail_BeforePrint(object sender, EventArgs e)
        {
            foreach (TextBox txt in detail.Controls) txt.Height = detail.Height;
        }

        private void rptDonHang_DataInitialize(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            DataTable dt = cls.ToTrinh_SelectOne(m_ID_TT);
            string sSoTT = dt.Rows[0]["SoToTrinh"].ToString();
            var dNgayTao = dt.Rows[0]["NgayTao"];
            if (dt.Rows[0]["Logo"] != DBNull.Value)
            {
                byte[] logoBytes = (byte[])dt.Rows[0]["Logo"];
                if (logoBytes.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(logoBytes))
                    {
                        imgLogo.Image = Image.FromStream(ms);
                        imgLogo.SizeMode = SizeModes.Stretch;
                    }
                }
            }
            else
            {
                imgLogo.Image = null; // hoặc ảnh mặc định nếu không có Logo
            }

            txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
            txtNoiDung.Text = "- Nội dung: " + dt.Rows[0]["NoiDung"].ToString();
            txtTenTT.Text = dt.Rows[0]["TenToTrinh"].ToString().ToUpper();
            if (sNCC != "") textNhaCungCap.Text = sNCC;
            DateTime NgayLamViec = GlobalModuls.Global.NgayLV();
            DataTable dtct = cls.Select_WID_ToTrinh(m_ID_TT);
            this.DataSource = dtct;
            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);

            //lblChiNhanh.Text = "CHI NHÁNH " + dtct.Rows[0]["TenChiNhanh"].ToString();
            //clsPD_Duyet clsPD = new clsPD_Duyet();
            //DataTable dtPD = clsPD.ThongTin_PheDuyet("ToTrinh", m_ID_TT);
            //byte[] MyData = new byte[0];
            //MemoryStream stream;
            //DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 1");
            //if (dr1.Length > 0)
            //{
            //    lblDuyet1.Text = dr1[0]["TenDayDu"].ToString();
            //    lblDuyet1CV.Text = dr1[0]["TenChucVu"].ToString();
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
            //    lblDuyet2CV.Text = dr2[0]["TenChucVu"].ToString();
            //    lblDuyet2.Text = dr2[0]["TenDayDu"].ToString();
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
            //    lblDuyet3.Text = dr3[0]["TenDayDu"].ToString();
            //    lblDuyet3CV.Text = dr3[0]["TenChucVu"].ToString();
            //    if (dr3[0]["ChuKy"] != null && dr3[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr3[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet3.Image = Image.FromStream(stream);
            //    }
            //}

            //DataRow[] dr4 = dtPD.Select("ThuTuDuyet = 4");
            //if (dr4.Length > 0)
            //{
            //    lblDuyet4.Text = dr4[0]["TenDayDu"].ToString();
            //    lblDuyet4CV.Text = dr4[0]["TenChucVu"].ToString();
            //    if (dr4[0]["ChuKy"] != null && dr4[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr4[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picture4.Image = Image.FromStream(stream);
            //    }
            //}
        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
        }
    }

