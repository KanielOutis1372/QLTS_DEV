using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmSuDungTaiSan : Form
    {
        public frmSuDungTaiSan()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            fgTiLe.AutoSizeRow(0);
        }

        private void frmSuDungTaiSan_Load(object sender, EventArgs e)
        {
            dtpNgay.Value = DateTime.Now;

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"];
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void Load_fg() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.SuDungTaiSan(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpNgay.Value));
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            Grouping_fg();
            fg.AddSummaryRowAuto();
        }

        private void Load_TongSoMay() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.TongSoMay(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpNgay.Value));
            lblTongSoMay.Text = dt.Rows[0]["SL_TrenCruyen"].ToString();
            lblMaySuDung.Text = dt.Rows[0]["SL_SuDung"].ToString();
            lblTyLe.Text = dt.Rows[0]["Tyle"].ToString();
        }

        private void Load_TyLe() {
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.TyLe(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpNgay.Value));
            fgTiLe.SetDataSource(dt, true);
            fgTiLe.AddSummaryRowAuto();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_TongSoMay();
            Load_TyLe();
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_TongSoMay();
            Load_TyLe();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenViTri"].Index, fg.Cols["TenViTri"].Index, 1, "Vị trí: {0}" );
            fg.AllowMerging = AllowMergingEnum.Nodes;
            fg.SetSTT(true);
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Load_TongSoMay();
            Load_TyLe();
        }

        private void fgTiLe_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }   
    }
}
