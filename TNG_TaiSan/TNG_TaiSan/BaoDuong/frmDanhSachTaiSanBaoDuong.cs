using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DanhSachTaiSan;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmDanhSachTaiSanBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        public frmDanhSachTaiSanBaoDuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_TaiSan);
            m_oFilter.AddFilterControl(txtTenTaiSan);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter.AddFilterControl(txtSoMay);
            fg_TaiSan.AutoSizeRow(0);
            fg_LichSu.AutoSizeRow(0); 
        }

        private void frmDanhSachTaiSanBaoDuong_Load(object sender, EventArgs e)
        {
            Load_ccbLoaiTS();
            Load_cbbNguonGoc();
            Load_ccbChiNhanh();
        }

        private void Load_ccbChiNhanh() {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            //cbbChiNhanh.EditValue = ""; 
        }
        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dt = taiSan.SelectAll();
            DataRow dRow = dt.NewRow();
            dRow[0] = 0;
            dRow[1] = "Tất cả";
            dRow[2] = 0;
            dt.Rows.InsertAt(dRow, 0);
            cbbLoaiTaiSan.Properties.DataSource = dt;
            cbbLoaiTaiSan.EditValue = 3;
        }
        private void Load_cbbNguonGoc()
        {
            clsDanhMucChung cls = new clsDanhMucChung();
            DataTable dt = cls.Select_ID_TenDanhMuc_By_MaDanhMuc("TaiSan_NguonGoc");
            DataRow dRow = dt.NewRow();
            dRow[0] = 0;
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbNguonGoc.Properties.DataSource = dt;
            cbbNguonGoc.EditValue = 0;
        }
        private void Load_fg_TaiSan() {
            if (cbbChiNhanh.EditValue == null)
            {
                return;
            }

            clsBaoDuong_Append baoDuong = new clsBaoDuong_Append();
            DataTable dt = baoDuong.Get_DanhSachTaiSan_PhanQuyen(Convert.ToString(cbbChiNhanh.EditValue),
                                                        Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                        Convert.ToInt32(cbbNguonGoc.EditValue),
                                                        txtTenTaiSan.Text.Trim(), GlobalModuls.Global.glbUName);
            fg_TaiSan.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_TaiSan.ApplyFilters();
            Grouping_fg();
            fg_TaiSan.AddSummaryRowAuto();
        }

        public void Grouping_fg()
        {
            
            //Cột hiển thị group
            fg_TaiSan.Tree.Column = fg_TaiSan.Cols["TenTaiSan"].Index;
            fg_TaiSan.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_TaiSan.Tree.Show(1);
            //Cột bị group
            fg_TaiSan.Subtotal(AggregateEnum.Clear);
            fg_TaiSan.Subtotal(AggregateEnum.Count, 2, fg_TaiSan.Cols["TenNhomTS"].Index, fg_TaiSan.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_TaiSan.AutoSizeRows();
            fg_TaiSan.AllowMerging = AllowMergingEnum.Nodes; 
        }
        private void Load_fg_LichSu()
        {
            if (fg_TaiSan.Row < 0 || fg_TaiSan.Rows[fg_TaiSan.Row].IsNode == true)
            {
                return;
            }
            clsBD_LichBaoDuong_ChiTiet chiTiet = new clsBD_LichBaoDuong_ChiTiet();
            DataTable dtLichSu = chiTiet.LichSuBaoDuong(fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_TaiSan"));
            fg_LichSu.SetDataSource(dtLichSu, true);
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_TaiSan();
        }

        private void fg_TaiSan_Click(object sender, EventArgs e)
        {
            if (fg_TaiSan.Row < 0 || fg_TaiSan.Rows[fg_TaiSan.Row].IsNode == true)
            {
                return;
            }
            Load_fg_LichSu();
        }

        private void xtraTabControl1_Click(object sender, EventArgs e)
        {

        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_TaiSan();
        }

        private void fg_TaiSan_DoubleClick(object sender, EventArgs e)
        {
            if (fg_TaiSan.Row > 0)
            {
                var frm = new frmChiTietTaiSan(fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_TaiSan"));
                frm.ShowDialog();
            }
        }

        private void cbbNguonGoc_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_TaiSan();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            Load_fg_TaiSan();
        }
        
    }
}
