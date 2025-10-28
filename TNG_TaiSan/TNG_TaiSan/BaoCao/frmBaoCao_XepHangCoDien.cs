using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCao_XepHangCoDien : Form
    {
        public frmBaoCao_XepHangCoDien()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBaoCao_XepHangCoDien_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhGui.Properties.DataSource = dt;

            // Load từ ngày đến ngày 
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

        }
        private void Load_fg() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.XepHangCoDien(Convert.ToString(cbbChiNhanhGui.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg.SetDataSource(dt, true);
            fg.FlexGrid_RemoveZero("Diem_BD", "TongDiem");

            CellStyle s0 = fg.Styles.Add("D");
            s0.BackColor = Color.Yellow;
            s0.ForeColor = Color.Black;
            

            CellStyle s1 = fg.Styles.Add("E");
            s1.BackColor = Color.OrangeRed;
            s1.ForeColor = Color.Black;

            CellStyle s2 = fg.Styles.Add("A");
            s2.BackColor = Color.LightSeaGreen;
            s2.ForeColor = Color.Black;

            CellStyle s3 = fg.Styles.Add("B");
            s3.BackColor = Color.LightGreen;
            s3.ForeColor = Color.Black;

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetDataDisplay(i, "XepHang") == "A")
                {
                    fg.Rows[i].Style = s2;
                }
                if (fg.GetDataDisplay(i, "XepHang") == "B")
                {
                    fg.Rows[i].Style = s3;
                }
                if (fg.GetDataDisplay(i,"XepHang") == "D")
                {
                    fg.Rows[i].Style = s0;
                }
                if (fg.GetDataDisplay(i, "XepHang") == "E")
                {
                    fg.Rows[i].Style = s1;
                }
            }
        }

        private void cbbChiNhanhGui_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
