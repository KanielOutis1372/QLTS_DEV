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

namespace TNG_TaiSan.DonHang.LapDonDatHang
{

    public partial class rptDonHangThue : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int m_ID_DonDatHang;
        public rptDonHangThue(int ID_DonDatHang)
        {
            InitializeComponent();
            m_ID_DonDatHang = ID_DonDatHang;
        }

        private void rptDonHang_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.2;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
            //txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", GlobalModuls.Global.NgayLV());
            

            //var clsQLTB = new clsBieuMauIn();
            ////DataTable dtQLTB = clsQLTB.ThongTinNhanVen_ByChucVu("", "TP QLTB");
            ////lblPhongQLTB.Text = dtQLTB.Rows[0]["TenDayDu"].ToString();
            //var cls = new clsBieuMauIn();
            //DataTable dtlts = cls. m_ID_DonDatHang);
            //if(dtlts.Rows.Count > 0)
            //{
            //    txtTenPhieuNhap.Text = "PHIẾU NHẬP KHO " +dtlts.Rows[0]["TenLoai"].ToString().ToUpper();
            //    sMa_ChiNhanh = dtlts.Rows[0]["MaChiNhanh_Gui"].ToString();
            //    txtTenChiNhanh.Text = dtlts.Rows[0]["TenDayDu"].ToString();
            //    txtNgayNhapKho.Text = string.Format("Nhập kho ngày {0:dd} tháng {0:MM} năm {0:yyyy}", (DateTime)dtlts.Rows[0]["NgayNhap"]);
            //}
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

        private void rptDonHang_DataInitialize(object sender, EventArgs e)
        {
            clsDonDatHang ddh = new clsDonDatHang();
            DataTable dt = ddh.DonDatHang_ChiTiet(m_ID_DonDatHang);
            DataTable chiTiet = ddh.ThongTinDonHang(m_ID_DonDatHang);
            if (chiTiet.Rows.Count > 0)
            {
                txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", (DateTime)chiTiet.Rows[0]["NgayDatHang"]);
                txtSo.Text = "Số: " + chiTiet.Rows[0]["So_DonDatHang"].ToString();
                txtNhaCungCap.Text = chiTiet.Rows[0]["TenNCC"].ToString();
            }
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
            txtTenChiNhanh.Text = dt.Rows[0]["DiaChi"].ToString();
            
            this.DataSource = dt;
            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);

            clsPD_Duyet clsPD = new clsPD_Duyet();
            DataTable dtPD = clsPD.ThongTin_PheDuyet("DonDatHang", m_ID_DonDatHang);
            DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 1");
            //byte[] MyData = new byte[0];
            //MemoryStream stream;
            //if (dr1.Length > 0)
            //{
            //    //lblDuyet1.Text = dr1[0]["TenDayDu"].ToString();
            //    lblDuyet1a.Text = dr1[0]["TenDayDu"].ToString();
            //    lblDuyet1CV.Text = dr1[0]["TenChucVu"].ToString();
            //    if (dr1[0]["ChuKy"] != null && dr1[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr1[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet1.Image = Image.FromStream(stream);
            //    }
            //}
            //if (dr1.Length > 0)
            //{
            //    //lblDuyet1.Text = dr1[0]["TenDayDu"].ToString();
            //    lblDuyet1a.Text = dr1[0]["TenDayDu"].ToString();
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
            //    //lblDuyet2.Text = dr2[0]["TenDayDu"].ToString();
            //    lblDuyet2a.Text = dr2[0]["TenDayDu"].ToString();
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
            //    //lblDuyet3.Text = dr3[0]["TenDayDu"].ToString();
            //    lblDuyet3a.Text = dr3[0]["TenDayDu"].ToString();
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
            //    //lblDuyet4.Text = dr4[0]["TenDayDu"].ToString();
            //    lblDuyet4a.Text = dr4[0]["TenDayDu"].ToString();
            //    lblDuyet4CV.Text = dr4[0]["TenChucVu"].ToString();
            //    if (dr4[0]["ChuKy"] != null && dr4[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr4[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet4.Image = Image.FromStream(stream);
            //    }
            //}
        }
    }
}
