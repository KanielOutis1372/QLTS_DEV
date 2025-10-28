using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCaoViTri : Form
    {
        public frmBaoCaoViTri()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBaoCaoViTri_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 0;
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void Load_fg() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.BaoCaoViTri(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("TongSoMay", "SL_ConLai");
        }

        private void Load_fgChiTiet() {
            clsViTri cls = new clsViTri();
            DataTable dt = cls.TenViTri_TheoMaChiNhanh_v2(fg.GetDataDisplay(fg.Row, "MaChiNhanh"), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg_chitiet.SetDataSource(dt, true);
            fg_chitiet.FlexGrid_AddGrandAndSubTotalRow("TenViTri", "TenBoPhan");
            fg_chitiet.FlexGrid_RemoveZero("TongSoMay", "TongSoMay");
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fg_chitiet);
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fgChiTiet();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (fg.Cols[fg.Col].Name == "SL_ConLai")
            {
                frmBaoCaoViTri_ChiTietMayChuaQuet frm = new frmBaoCaoViTri_ChiTietMayChuaQuet();
                frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
                frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
                frm.Show();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
