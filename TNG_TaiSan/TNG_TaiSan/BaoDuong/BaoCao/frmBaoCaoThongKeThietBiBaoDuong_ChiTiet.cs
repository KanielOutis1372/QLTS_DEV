using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong.BaoCao
{
    public partial class frmBaoCaoThongKeThietBiBaoDuong_ChiTiet : Form
    {
        public string Machinhanh, DanhDau;
        public int idChungLoaiTS;
        public DateTime tuNgay, denNgay;
        public frmBaoCaoThongKeThietBiBaoDuong_ChiTiet()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBaoCaoThongKeThietBiBaoDuong_ChiTiet_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            var chiNhanhXem = cls.Select_WMaChiNhanh(Machinhanh);
            if (DanhDau == "Tong")
            {
                this.Text += "Số lượng thiết bị hiện có tại chi nhánh:  " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
            }
            if (DanhDau == "DenHan")
            {
                this.Text += "Số lượng thiết bị đến hạn bảo dưỡng chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() ;
            }
            if (DanhDau == "CanBD")
            {
                this.Text += "Số lượng thiết bị đã tạo lịch bảo dưỡng chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() ;
            }
            if (DanhDau == "DaBD")
            {
                this.Text += "Số lượng thiết bị đã bảo dưỡng chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() ;
            }
            if (DanhDau == "ChoBD")
            {
                this.Text += "Số lượng thiết bị chờ bảo dưỡng chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() ;
            }

            Load_fg();
        }

        private void Load_fg()
        {
            clsBD_BaoCaoThucHienBaoDuong cls = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = cls.BaoCaoThucHienBaoDuong_ChiTiet_v2(Machinhanh, idChungLoaiTS, tuNgay, denNgay, DanhDau);
            fg.SetDataSource(dt, true);

            //CellStyle cs0 = fg.Styles.Add("BOLD");
            //cs0.BackColor = Color.Yellow;

            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetDataDisplay(i, "ThoiGianBatDau") == "")
            //    {
            //        fg.Rows[i].Style = cs0;
            //    }
            //}

            fg.AddSummaryRowAuto();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

    }
}
