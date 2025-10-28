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

namespace TNG_TaiSan.Classes.BaoCao
{

    public partial class rptBienBan_ThanhLy : DataDynamics.ActiveReports.ActiveReport
    {
        int STT, iloai, ilan, iloaiTS;
        string sMaChiNhanh;
        public rptBienBan_ThanhLy(string  machinhanh, int loai, int lan, int loaiTS)
        {
            InitializeComponent();
            sMaChiNhanh = machinhanh;
            iloai = loai;
            ilan = lan;
            iloaiTS = loaiTS;
        }

        private void rptBienBan_ThanhLy_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            //PageSettings.Margins.Bottom = (float)0.4;
            //PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
            txtNam.Border.RightStyle = BorderLineStyle.Solid;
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

        private void rptBienBan_ThanhLy_DataInitialize(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            if (sMaChiNhanh == "")
            {
                lblChiNhanh.Text = "Toàn công ty";
            }
            else
            {
                var chiNhanhXem = cls.Select_WMaChiNhanh(sMaChiNhanh);
                lblChiNhanh.Text = "Chi nhánh " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
            }

            if (iloai == 1)
            {
                txtTen.Text = "BẢNG TỔNG HỢP TÀI SẢN ĐỀ NGHỊ THANH LÝ";
                txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", DateTime.Now);
                clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
                DataTable dtct = clsBaoCao.TaiSanDeNghiThanhLy_v3(sMaChiNhanh, 1,ilan, iloaiTS);
                this.DataSource = dtct;
            }
            if (iloai == 2)
            {
                txtTen.Text = "BẢNG TỔNG HỢP TÀI SẢN ĐỀ NGHỊ GIỮ LẠI";
                txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", DateTime.Now);
                clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
                DataTable dtct = clsBaoCao.TaiSanDeNghiThanhLy_v3(sMaChiNhanh, 2, ilan, iloaiTS);
                this.DataSource = dtct;
            }
            if (iloai == 3)
            {
                txtTen.Text = "BẢNG TỔNG HỢP TÀI SẢN ĐỀ NGHỊ ĐIỀU CHUYỂN";
                txtNgayThangNam.Text = string.Format("Ngày {0:dd} tháng {0:MM} năm {0:yyyy}", DateTime.Now);
                clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
                DataTable dtct = clsBaoCao.TaiSanDeNghiThanhLy_v3(sMaChiNhanh, 3, ilan, iloaiTS);
                this.DataSource = dtct;
            }
            
            
        }

        private void reportHeader1_Format(object sender, EventArgs e)
        {

        }
        }
    }

