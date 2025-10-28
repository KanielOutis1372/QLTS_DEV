using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;
using System.IO;
using TNG_TaiSan.Enumeration;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class rptPhieuXuatKho : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        int iID_PhieuXuat;
        public string sTenLoaiPhieuXuat;
        public int iIdLoaiPhieuXuatIn;
        public string sNguoiLap;
        public rptPhieuXuatKho(int _iID_PhieuXuat)
        {
            InitializeComponent();
            iID_PhieuXuat = _iID_PhieuXuat;
        }

        private void rptPhieuXuatKho_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.2;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
        }

        private void detail_BeforePrint(object sender, EventArgs e)
        {
            //foreach (TextBox txt in detail.Controls)
            //{
            //    if(va)
            //    txt.Height = detail.Height;
            //}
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

        private void rptPhieuXuatKho_DataInitialize(object sender, EventArgs e)
        {
            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            var dtPX = xuat.ThongTin_PhieuXuat_In(iID_PhieuXuat);
            var dateXuat = (DateTime)dtPX.Rows[0]["NgayXuat"];
            txtNgayXuat1.Text = txtNgayXuat2.Text = "Ngày " + dateXuat.Day + " tháng " + dateXuat.Month + " năm " + dateXuat.Year;
            txtNguoiNhan.Text = dtPX.Rows[0]["NhanVienNhan"].ToString();
            txtChiNhanhNhan.Text = dtPX.Rows[0]["ChiNhanhNhap"].ToString();
            txtLyDo.Text = dtPX.Rows[0]["LyDo"].ToString();
            txtKhoXuat.Text = dtPX.Rows[0]["KhoXuat"].ToString();
            txtChiNhanhXuat.Text = dtPX.Rows[0]["ChiNhanhXuat"].ToString();
            lblSoPhieuXuat.Text = "Số : " + dtPX.Rows[0]["SoPhieuXuat"].ToString();
            txtDiaChi.Text = dtPX.Rows[0]["DiaChi"].ToString();
            if (dtPX.Rows[0]["Logo"] != DBNull.Value)
            {
                byte[] logoBytes = (byte[])dtPX.Rows[0]["Logo"];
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

            var dtChiTiet = xuat.PhieuXuat_ChiTiet_ChiTiet(iID_PhieuXuat);
            this.DataSource = dtChiTiet;

            foreach (DataDynamics.ActiveReports.TextBox _lb in detail.Controls)
                if (!Fields.Contains(Fields[_lb.DataField]))
                    Fields.Add(_lb.DataField);
            
        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
    }
}
