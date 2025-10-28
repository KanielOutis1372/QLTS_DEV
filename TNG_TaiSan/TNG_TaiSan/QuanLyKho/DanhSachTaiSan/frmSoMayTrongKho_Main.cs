using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmSoMayTrongKho_Main : Form
    {
        public frmSoMayTrongKho_Main()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmSoMayTrongKho_Main_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.DanhSachSoLuongMay_TrongKho();
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            frmSoMayTrongKho frm = new frmSoMayTrongKho();
            frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            frm.ShowDialog();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
