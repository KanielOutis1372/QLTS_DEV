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

namespace TNG_TaiSan.QuanLyKho.NhapKho
{

    public partial class rptPhieuNhap : DataDynamics.ActiveReports.ActiveReport
    {
        int STT;
        int m_iID_PhieuNhap;
        string sMa_ChiNhanh = "";
        DateTime dNgay;
        public int iLoaiPhieuNhapIn;
        public string sSoPhieuNhapIn;
        public string sTenPhieuNhapIn;
        public string sNoiDung;
        public string sDonViMua;
        public string sKhoNhap;
        public string sNguoiLap;
        public int iID_LoaiPhieu;
        public rptPhieuNhap(int ID_PhieuNhap, DateTime Ngay)
        {
            InitializeComponent();
            m_iID_PhieuNhap = ID_PhieuNhap;

            dNgay = Ngay;
        }

        private void rptKiemKe_BienBan_ReportStart(object sender, EventArgs e)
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

        private void rptKiemKe_BienBan_DataInitialize(object sender, EventArgs e)
        {

            txtNgayLap.Text = string.Format("{0:dd}/{0:MM}/{0:yyyy}", GlobalModuls.Global.NgayLV());

            var clsQLTB = new clsBieuMauIn();
            var cls = new clsBieuMauIn();
            DataTable dtlts = cls.Get_LoaiTaiSan("PhieuNhap", m_iID_PhieuNhap);
            if (dtlts.Rows.Count > 0)
            {
                txtTenChiNhanh.Text = dtlts.Rows[0]["DiaChi"].ToString();

                if (dtlts.Rows[0]["Logo"] != DBNull.Value)
                {
                    byte[] logoBytes = (byte[])dtlts.Rows[0]["Logo"];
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
                txtTenPhieuNhap.Text = "PHIẾU NHẬP KHO " + dtlts.Rows[0]["LoaiDonHang"].ToString().ToUpper();
                
                txtSoPhieu.Text = dtlts.Rows[0]["SoPhieuNhap"].ToString();
                txtHoachToan.Text = ((DateTime)dtlts.Rows[0]["NgayTao"]).ToString("dd/MM/yyyy");
                txtKhoNhap.Text = dtlts.Rows[0]["TenKho"].ToString();
                txtNhaCungCap.Text = dtlts.Rows[0]["TenNhaCC"].ToString();
                txtGhiChu.Text = dtlts.Rows[0]["NoiDung"].ToString();

                txtNgayLap.Text = ((DateTime)dtlts.Rows[0]["NgayTao"]).ToString("dd/MM/yyyy");
                txtNguoiLap.Text = dtlts.Rows[0]["NguoiTao"].ToString();
                txtHinhThuc.Text = dtlts.Rows[0]["LoaiDonHang"].ToString();

                //if (iLoaiPhieuNhapIn == 44 || iLoaiPhieuNhapIn == 318)
                //{
                //    txtNhaCungCap.Visible = false;
                //    txtBoPhan.Text = "- Đơn vị điều chuyển: " + (dtlts.Rows[0]["MaChiNhanh"].ToString() == "07" ? "May 1" : "Trực Hưng");
                //    txtNguoiTao.Text = "- Đơn vị tiếp nhận: " + (dtlts.Rows[0]["MaChiNhanh"].ToString() == "07" ? "Trực Hưng" : "May 1");
                //    label9.Text = "- Nội dung: " + sNoiDung;
                //}
                //else
                //{
                //    label9.Text = "- Nội dung: " + sNoiDung;
                //    txtBoPhan.Text = "- Nhà cung cấp: " + sDonViMua;
                //}

            }

            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.Select_WID_PhieuNhap(m_iID_PhieuNhap);

            //DataTable chitiet = new DataTable();
            //foreach (DataRow dr in dt.Rows)
            //{
            //    clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            //    DataTable ct = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
            //    chitiet.Merge(ct);
            //}

            //this.DataSource = chitiet;
            if ((int)dtlts.Rows[0]["iddmLoaiDonHang"] == 395)
            {
                lblKyHieu.Text = "Mã vật tư";
            }
            this.DataSource = dt;
            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);

            clsPD_Duyet clsPD = new clsPD_Duyet();
            DataTable dtPD = clsPD.ThongTin_PheDuyet("PhieuNhap", m_iID_PhieuNhap);
            byte[] MyData = new byte[0];
            MemoryStream stream;

            //DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 2");
            //if (dr1.Length > 0)
            //{
            //    lblDuyetCV.Text = dr2[0]["TenChucVu"].ToString();
            //    lblDuyet2.Text = dr2[0]["TenDayDu"].ToString();
            //    if (dr2[0]["ChuKy"] != null && dr2[0]["ChuKy"].ToString().Trim() != "")
            //    {
            //        MyData = (byte[])dr2[0]["ChuKy"];
            //        stream = new MemoryStream(MyData);
            //        picDuyet2.Image = Image.FromStream(stream);
            //    }
            //}

            //if (iLoaiPhieuNhapIn == 41 || iLoaiPhieuNhapIn == 40 || iLoaiPhieuNhapIn == 324)
            //{


            //    labelky1.Visible = true;
            //    labelht1.Visible = true;
            //    labelky2.Visible = true;
            //    labelht2.Visible = true;
            //    labelky3.Visible = true;
            //    labelht3.Visible = true;
            //    labelky4.Visible = true;
            //    labelht4.Visible = true;
            //    labelky5.Visible = true;
            //    labelht5.Visible = true;
            //    labelky6.Visible = true;
            //    labelht6.Visible = true;
            //}
            //else if (iLoaiPhieuNhapIn == 44 || iLoaiPhieuNhapIn == 318)
            //{
            //    labelky1.Visible = true;
            //    labelht1.Visible = true;
            //    labelky2.Visible = false;
            //    labelht2.Visible = false;
            //    labelky3.Visible = true;
            //    labelht3.Visible = true;
            //    labelky4.Visible = false;
            //    labelht4.Visible = false;
            //    labelky5.Visible = false;
            //    labelht5.Visible = false;
            //    labelky6.Visible = false;
            //    labelht6.Visible = false;
            //}
            //else
            //{
            //    labelky1.Visible = true;
            //    labelht1.Visible = true;
            //    labelky2.Visible = false;
            //    labelht2.Visible = false;
            //    labelky3.Visible = true;
            //    labelht3.Visible = true;
            //    labelky4.Visible = false;
            //    labelht4.Visible = false;
            //    labelky5.Visible = false;
            //    labelht5.Visible = false;
            //    labelky6.Visible = false;
            //    labelht6.Visible = false;

            //}

            //switch (iLoaiPhieuNhapIn)
            //{
            //    case 40:
            //    case 41:
            //    case 324:
            //        labelky1.Text = "NGƯỜI LẬP PHIẾU";
            //        labelky2.Text = "NGƯỜI GIAO HÀNG";
            //        labelky3.Text = "TT CƠ ĐIỆN";
            //        labelky4.Text = "THỦ KHO";
            //        labelky1.Visible = true;
            //        labelky2.Visible = true;
            //        labelky3.Visible = true;
            //        labelky4.Visible = true;
            //        labelky5.Visible = true;
            //        labelky6.Visible = true;
            //        labelht1.Visible = true;
            //        labelht2.Visible = true;
            //        labelht3.Visible = true;
            //        labelht4.Visible = true;
            //        labelht5.Visible = true;
            //        labelht6.Visible = true;
            //        break;
            //    case 44:
            //    case 318:
            //        labelky1.Text = "NGƯỜI LẬP PHIẾU";
            //        labelky2.Text = "TT CƠ ĐIỆN";
            //        labelky3.Text = "GIÁM ĐỐC";
            //        labelky1.Visible = true;
            //        labelky2.Visible = true;
            //        labelky3.Visible = true;
            //        labelht1.Visible = true;
            //        labelht2.Visible = true;
            //        labelht3.Visible = true;
            //        break;
            //    default:
            //        labelky1.Text = "NGƯỜI LẬP PHIẾU";
            //        labelky2.Text = "TT CƠ ĐIỆN";
            //        labelky1.Visible = true;
            //        labelky2.Visible = true;
            //        labelht1.Visible = true;
            //        labelht2.Visible = true;
            //        break;
            //}

        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
    }
}
