using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_SuDungTBi : Form
    {
        public frmBaoCao_SuDungTBi()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBaoCao_SuDungTBi_Load(object sender, EventArgs e)
        {
            var dtNow = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay1.Value = new DateTime(dtNow.Year, dtNow.Month, 1);
            dtpDenNgay1.Value = DateTime.Now;
        }

        private void Load_fg() {
            clsBaoCaoThietBi baocao = new clsBaoCaoThietBi();
            DataTable dt = baocao.BaoCaoSuDungThietBi_TbiDaQuet(Convert.ToDateTime(dtpTuNgay1.Value), Convert.ToDateTime(dtpDenNgay1.Value));
            fg.SetDataSource(dt, true);
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            string  machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            if (machinhanh == "00")
            {
                return;
            }
            frmBaoCao_SuDungTBi_ChiTiet frm = new frmBaoCao_SuDungTBi_ChiTiet();
            frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            frm.tungay = Convert.ToDateTime(dtpTuNgay1.Text);
            frm.denngay = Convert.ToDateTime(dtpDenNgay1.Text);
            frm.ShowDialog();
        }

        private void dtpTuNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
