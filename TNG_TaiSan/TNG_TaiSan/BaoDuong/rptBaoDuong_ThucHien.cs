using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DataDynamics.ActiveReports;
using DataDynamics.ActiveReports.Document;
using TNG_TaiSan;
using System.Data;

namespace TNG_TaiSan.BaoDuong
{

    public partial class rptBaoDuong_ThucHien : DataDynamics.ActiveReports.ActiveReport
    {
        int STT = 1;
        int iID;
        public rptBaoDuong_ThucHien(int _iID)
        {
            InitializeComponent();
            iID = _iID;
        }

        private void rptBoSung_DeNghi_ReportStart(object sender, EventArgs e)
        {
            PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            PageSettings.Orientation = PageOrientation.Portrait;
            PageSettings.Margins.Bottom = (float)0.4;
            PageSettings.Margins.Top = (float)0.4;
            PageSettings.Margins.Left = (float)0.2;
            PageSettings.Margins.Right = (float)0.1;
            textBox2.Border.RightStyle = BorderLineStyle.Solid;
            //imgLogo.Image = GlobalModuls.Functions.Get_Logo();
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

        private void rptBoSung_DeNghi_DataInitialize(object sender, EventArgs e)
        {
            DateTime NgayLamViec = GlobalModuls.Global.NgayLV();     
            txtNgayThangNam.Text = "Thái Nguyên, ngày " + NgayLamViec.Day + " tháng " + NgayLamViec.Month + " năm " + NgayLamViec.Year;
            //txtNguoiLap.Text = GlobalModuls.Global.glbUTenDayDu.ToString();

            clsBD_BaoCaoThucHienBaoDuong ngaybc = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dtNgay = ngaybc.GetOne(iID);
            txtNgayBatDau.Text = "Ngày bắt đầu bảo dưỡng : " + string.Format(" {0:dd}/{0:MM}/{0:yyyy}", DateTime.Parse(dtNgay.Rows[0]["TuNgay"].ToString()));
            txtNgayDuKien.Text = "Ngày dự kiến bảo dưỡng xong : " + string.Format(" {0:dd}/{0:MM}/{0:yyyy}", DateTime.Parse(dtNgay.Rows[0]["DenNgay"].ToString()));
            txtDonVi.Text = "Đơn vị : " + dtNgay.Rows[0]["TenDayDuCN"].ToString();
            txtSoPhieu.Text = "Số phiếu: " + iID;

            clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = baocao.ChiTiet(iID);
            this.DataSource = dt;

            foreach (DataRow dr in dt.Rows)
            {
                if (string.IsNullOrEmpty(dr["ThoiGianHoanThanh"].ToString()))
                {
                    txtNgayXacNhan.Text ="Ngày xác nhận bảo dưỡng xong : "+ "Vẫn còn thiết bị chưa xác nhận bảo dưỡng xong.";
                    return;
                }
            }

            DataView dv = dt.DefaultView;
            dv.RowFilter = "ThoiGianHoanThanh = MAX(ThoiGianHoanThanh)";
            //DataRow[] dr1 = dt.Select("maxDate = MAX(ThoiGianHoanThanh)");            
            txtNgayXacNhan.Text = "Ngày xác nhận bảo dưỡng xong : " + string.Format(" {0:dd}/{0:MM}/{0:yyyy}", DateTime.Parse(dv[0]["ThoiGianHoanThanh"].ToString()));  
        }
    }
}
