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
    public partial class rptBienBanKiemKe_TaiSan : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int idKK;
        public rptBienBanKiemKe_TaiSan(int idKiemKe)
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            idKK = idKiemKe;
        }

        private void rptBienBanKiemKe_ThietBi_ReportStart(object sender, EventArgs e)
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

        private void rptBienBanKiemKe_ThietBi_DataInitialize(object sender, EventArgs e)
        {
            DataTable dtKK = new clsKho_KiemKe().KiemKe_ThongTin_v2(idKK);
            lblChiNhanh.Text = "Chi nhánh: " + dtKK.Rows[0]["TenDayDu"].ToString();
            txtSoBB.Text = "Số biên bản: " + dtKK.Rows[0]["SoBienBan"].ToString();
            if (dtKK.Rows[0]["Logo"] != DBNull.Value)
            {
                byte[] logoBytes = (byte[])dtKK.Rows[0]["Logo"];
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
            DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_TaiSanKiemKe(idKK);
            this.DataSource = listChiTiet;

            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("BienBanKiemKe", idKK.ToString());
            for (int i = 0; i < danhSachDuyet.Rows.Count; i++)
            {
                string sName = "lblChucVuDuyet" +  (i+1);
                string sChucVu = danhSachDuyet.Rows[i]["ChucVu"].ToString();
                switch (sName)
                {
                    case "lblChucVuDuyet1":
                        lblCVDuyet1.Visible = lblTT1.Visible = true;
                        lblCVDuyet1.Text = sChucVu.ToUpper();
                        break;
                    case "lblChucVuDuyet2":
                        lblCVDuyet1.Visible = lblTT2.Visible = true;
                        lblCVDuyet1.Text = sChucVu.ToUpper();
                        break;
                    case "lblChucVuDuyet3":
                        lblCVDuyet1.Visible = lblTT3.Visible = true;
                        lblCVDuyet1.Text = sChucVu.ToUpper();
                        break;
                    case "lblChucVuDuyet4":
                        lblCVDuyet1.Visible = lblTT4.Visible = true;
                        lblCVDuyet1.Text = sChucVu.ToUpper();
                        break;
                }
            }
            txtNgayThangNam.Text = "Ngày " + DateTime.Now.Day + " tháng " + DateTime.Now.Month + " năm " + DateTime.Now.Year;  

            //Classes.clsBienBan_GiamDinh bienban = new Classes.clsBienBan_GiamDinh();
            //DataTable dtbb = bienban.ChiTietBienBanGiamDinh(BienBan_ID);
            //this.DataSource = dtbb;

            //foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
            //    if (!Fields.Contains(Fields[_lb.DataField]))
            //        Fields.Add(_lb.DataField);
            //lblTongSL.Text = dtbb.Compute("SUM(SoLuong)", "").ToString();

            //DataTable dt = bienban.ThongTinBienBanGD(BienBan_ID);
            //if (dt.Rows.Count > 0)
            //{
            //    txtSoBB.Text = "Số: " + dt.Rows[0]["SoBienBan"].ToString();
            //    lblChiNhanh.Text = dt.Rows[0]["TenDayDuChiNhanh"].ToString();
            //    txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", (DateTime)dt.Rows[0]["NgayTao"]);
            //}

            //clsPD_Duyet clsPD = new clsPD_Duyet();
            //DataTable dtPD = clsPD.ThongTin_PheDuyet("BienBanGiamDinh", BienBan_ID);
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
            //DataRow[] dr4 = dtPD.Select("ThuTuDuyet = 4");
            //if (dr4.Length > 0)
            //{
            //    lblDuyet4a.Text = dr4[0]["TenDayDu"].ToString();
            //    lblDuyet4.Text = dr4[0]["TenDayDu"].ToString();
            //    lblDuyet4CV.Text = dr4[0]["TenChucVu"].ToString();
            //    if (dr4[0]["ChuKy"] != null && dr4[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr4[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet4.Image = Image.FromStream(stream);
            //    }
            //}
        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
        }

    }
}
