using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBCKetQua_DieuChuyen_CDChiTiet : Form
    {
        public DateTime tungay, denngay;
        public string machinhanh;
        public frmBCKetQua_DieuChuyen_CDChiTiet()
        {
            InitializeComponent();
        }

        private void frmBCKetQua_DieuChuyen_CDChiTiet_Load(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void Load_DanhSach() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCao_KQ_DieuChuyen_CanDoi_ChiTiet(tungay, denngay, machinhanh);
            fg_DanhSach.SetDataSource(dt, true);
            fg_DanhSach.AddSummaryRowAuto();
        }

        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            Load_fg_ChiTiet();
            Load_fg_DanhSachThe();
        }

        private void Load_fg_ChiTiet()
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dt = xuat.ChiTietPhieuXuat(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            fg_ChiTiet.SetDataSource(dt, true);
            fg_ChiTiet.AutoSizeRows();
            Grouping_fg();
            fg_ChiTiet.AddSummaryRowAuto();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void Load_fg_DanhSachThe()
        {
            Functions.Fg_ClearAll(fgTheTaiSan);
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            DataTable dtTheTS = new DataTable();

            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dtChiTiet = xuat.ChiTietPhieuXuat(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            foreach (DataRow dr in dtChiTiet.Rows)
            {
                clsKho_PhieuXuat taisan = new clsKho_PhieuXuat();
                DataTable dt = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                if (dt.Rows.Count > 0)
                    dtTheTS.Merge(dt);
            }
            if (dtTheTS.Rows.Count > 0)
            {
                fgTheTaiSan.SetDataSource(dtTheTS, true);
                //fg_TheTS.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
            }
            fgTheTaiSan.AutoSizeRows();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
            Functions.Fg_ClearAll(fg_ChiTiet);
            Functions.Fg_ClearAll(fgTheTaiSan);
        }

    }
}
