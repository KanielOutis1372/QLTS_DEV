using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
//using TNG_QLTS;
using System.Data;
using System.IO;

namespace TNG_TaiSan.DonHang.DeNghiTT
{

    public partial class rptPhuTung_DeNghiThanhToan : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        int iID;
        public rptPhuTung_DeNghiThanhToan(int ID)
        {
            InitializeComponent();
            iID = ID;
        }

        private void rptBoSung_DeNghi_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
            txtNguoiLap.Border.RightStyle = BorderLineStyle.Solid;
            txtNhaCungCap.Border.RightStyle = BorderLineStyle.Solid;
            txtTaiKhoanThuHuong.Border.RightStyle = BorderLineStyle.Solid;
            txtNganHang.Border.RightStyle = BorderLineStyle.Solid;
            txtSBienBanNhap.Border.RightStyle = BorderLineStyle.Solid;
            txtGiaTri_DeNghiTT.Border.RightStyle = BorderLineStyle.Solid;
            txtConLai.Border.RightStyle = BorderLineStyle.Solid;
            txtVatTu.Border.RightStyle = BorderLineStyle.Solid;
            txtVatTu.Border.BottomStyle = BorderLineStyle.Solid;
            txtNgayCanThanhToan.Border.RightStyle = BorderLineStyle.Solid;
            txtGhiChu.Border.RightStyle = BorderLineStyle.Solid;
            txtDonViNguoiLap.Border.RightStyle = BorderLineStyle.Solid;
            textBox26.Border.TopStyle = BorderLineStyle.Solid;
            textBox27.Border.TopStyle = BorderLineStyle.Solid;
            //imgLogo.Image = GlobalModuls.Functions.Get_Logo();

            barcode.Text = iID + "";
        }


        private void detail_BeforePrint(object sender, EventArgs e)
        {
            foreach (object obj in detail.Controls)
            {
                if (obj.GetType().Name.ToLower().Contains("textbox"))
                {
                    ((TextBox)obj).Height = detail.Height;
                }
                else if (obj.GetType().Name.ToLower().Contains("picture"))
                {
                    ((Picture)obj).Height = detail.Height;
                }
            }
            txtTTVT.Height = txtVatTu.Height;
            
        }

        private void detail_Format(object sender, EventArgs e)
        {
            //txtSTT.Text = STT.ToString();
            //STT++;
        }

        private void reportFooter1_Format(object sender, EventArgs e)
        {
            pageHeader.Visible = false;
        }

        private void rptBoSung_DeNghi_DataInitialize(object sender, EventArgs e)
        {
            DateTime NgayLamViec = GlobalModuls.Global.NgayLV();
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            DataTable dt = cls.InPhieu(iID);
            if (dt.Rows.Count > 0)
            {

                txtConLai.Text = dt.Rows[0]["GT_ConLai"] + "" == "" ? "Còn lại: " : "Còn lại: " + decimal.Parse(dt.Rows[0]["GT_ConLai"] + "").ToString("N0");
                txtDaTT.Text = dt.Rows[0]["GT_DaThanhToan"] + "" == "" ? "Đã TT: " : "Đã TT: " + decimal.Parse(dt.Rows[0]["GT_DaThanhToan"] + "").ToString("N0");
                txtDonViNguoiLap.Text = dt.Rows[0]["DonViDeNghi"] + "";
                txtGhiChu.Text = dt.Rows[0]["GhiChu"] + "";
                txtThanhToanKiNay.Text = dt.Rows[0]["GT_ThanhToanKyNay"] + "" == "" ? "Thanh Toán Kì Này: " : "Thanh Toán Kì Này: " + decimal.Parse(dt.Rows[0]["GT_ThanhToanKyNay"] + "").ToString("N0");
                txtGiaTri_DeNghiTT.Text = dt.Rows[0]["GT_ThanhToanKyNay"] + "" == "" ? "" : decimal.Parse(dt.Rows[0]["GT_ThanhToanKyNay"] + "").ToString("N0");
                //txtHanMucTT.Text = dt.Rows[0]["HanMuc_TT"] + "" == "" ? "" : decimal.Parse(dt.Rows[0]["GiaTri_DeNghiTT"] + "").ToString("#.##0,00");
                txtNgayCanThanhToan.Text = string.Format(" {0:dd}/{0:MM}/{0:yyyy}", DateTime.Parse(dt.Rows[0]["NgayCanThanhToan"].ToString()));
                txtNganHang.Text = dt.Rows[0]["NganHang"] + "";
               // txtNguoiDeNghi.Text = dt.Rows[0]["NguoiDeNghi"] + "";
                txtNguoiLap.Text = dt.Rows[0]["NguoiDeNghi"] + "";
                //txtNguoiPheDuyet1.Text = dt.Rows[0]["NguoiPD1"] + "";
                //txtNguoiPheDuyet2.Text = dt.Rows[0]["NguoiPD2"] + "";
                txtNhaCungCap.Text = dt.Rows[0]["NhaCungCap"] + "";
                txtSBienBanNhap.Text = "" + dt.Rows[0]["SoPhieuNhap"] + "";
                txtTaiKhoanThuHuong.Text = dt.Rows[0]["SoTaiKhoan"] + " ";
                txtVatTu.Text = dt.Rows[0]["Ten_TaiSan"] + " ";
                txtSoPhieu.Text = "Số phiếu : " + dt.Rows[0]["SoDeNghi"] + " ";
            }

            clsPD_Duyet clsPD = new clsPD_Duyet();
            DataTable dtPD = clsPD.ThongTin_PheDuyet("DeNghiThanhToan", iID);
            byte[] MyData = new byte[0];
            MemoryStream stream;
            DataRow[] dr1 = dtPD.Select("ThuTuDuyet = 1");
            if (dr1.Length > 0)
            {
                txtNguoiDuyet1.Text = dr1[0]["TenDayDu"].ToString();
                //Duyet1.Text = dr1[0]["TenChucVu"].ToString();
                if (dr1[0]["ChuKy"] != null && dr1[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr1[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    Duyet1.Image = Image.FromStream(stream);
                }
            }
            DataRow[] dr2 = dtPD.Select("ThuTuDuyet = 2");
            if (dr2.Length > 0)
            {
                //txtNguoiPheDuyet2.Text = dr2[0]["TenChucVu"].ToString();
                txtNguoiPheDuyet2.Text = dr2[0]["TenDayDu"].ToString();
                if (dr2[0]["ChuKy"] != null && dr2[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr2[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picDuyet1.Image = Image.FromStream(stream);
                }
            }

            DataRow[] dr3 = dtPD.Select("ThuTuDuyet = 3");
            if (dr3.Length > 0)
            {
                //txtNguoiPheDuyet2.Text = dr2[0]["TenChucVu"].ToString();
                txtNguoiPheDuyet3.Text = dr3[0]["TenDayDu"].ToString();
                if (dr3[0]["ChuKy"] != null && dr3[0]["ChuKy"].ToString().Trim() != "")
                {
                    MyData = (byte[])dr3[0]["ChuKy"];
                    stream = new MemoryStream(MyData);
                    picDuyet2.Image = Image.FromStream(stream);
                }
            }

        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
    }
}
