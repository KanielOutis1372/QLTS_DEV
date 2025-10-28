using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.KeToan;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.KeToan.ChotKhauHaoThang
{
    public partial class frmKT_ChotKhauHaoThang : Form
    {
        public frmKT_ChotKhauHaoThang()
        {
            InitializeComponent();
        }

        private void frmKT_ChotKhauHaoThang_Load(object sender, EventArgs e)
        {
            Load_cbbChiNhanh();
            DateTime tuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime denNgay = tuNgay.AddMonths(3).AddDays(-1);
            dtpTuNgay.Value = tuNgay;
            dtpDenNgay.Value = denNgay;
            LoadDanhSachChotKhauHao();
        }

        private void Load_cbbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
        }

        private void LoadDanhSachChotKhauHao()
        {
            if (cbbChiNhanh.EditValue == null
                | dtpTuNgay.Text == ""
                | dtpDenNgay.Text == "") return;
            
            string maChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            clsKeToanTaiSan cls = new clsKeToanTaiSan();
            DataTable dt = cls.DanhSachChotKhauHao(maChiNhanh, tuNgay, denNgay);
            fg_DanhSachChotKhauHao.SetDataSource(dt, true);
            fg_DanhSachChotKhauHao.AddSummaryRowAuto();
        }
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTietChotKhauHao.Tree.Column = fg_ChiTietChotKhauHao.Cols["TenTaiSan"].Index;
            fg_ChiTietChotKhauHao.Tree.Style = TreeStyleFlags.SimpleLeaf;
            //Cột bị group
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Clear);
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 0, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["NguyenGia"].Index, "Loại: {0}");
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 0, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["KhauHao"].Index, "Loại: {0}");
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 0, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["TenDanhMuc"].Index, fg_ChiTietChotKhauHao.Cols["ConLai"].Index, "Loại: {0}");
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 1, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["NguyenGia"].Index, "Loại: {0}");
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 1, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["KhauHao"].Index, "Loại: {0}");
            fg_ChiTietChotKhauHao.Subtotal(AggregateEnum.Sum, 1, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["TenLoai"].Index, fg_ChiTietChotKhauHao.Cols["ConLai"].Index, "Loại: {0}");
            
            //fg.AllowMerging = AllowMergingEnum.Nodes;
            fg_ChiTietChotKhauHao.Tree.Show(1);
            //cột tổng cộng
            fg_ChiTietChotKhauHao.AddSummaryRowAuto();
            fg_ChiTietChotKhauHao.FlexGrid_RemoveZero("KyKhauHao", "ConLai");

        }
        private void LoadDanhSachChotKhauHaoChiTiet()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsKeToanTaiSan cls = new clsKeToanTaiSan();
            DataTable dt = cls.DanhSachChotKhauHaoChiTiet(fg_DanhSachChotKhauHao.GetIntValue(fg_DanhSachChotKhauHao.Row, "ID_ChotKhauHao"));
            fg_ChiTietChotKhauHao.SetDataSource(dt, true);
            Grouping_fg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSachChotKhauHao();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSachChotKhauHao();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSachChotKhauHao();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSachChotKhauHao();
        }

        private void fg_DanhSachChotKhauHao_Click(object sender, EventArgs e)
        {
            if (fg_DanhSachChotKhauHao.Row < fg_DanhSachChotKhauHao.Rows.Fixed)
            {
                fg_ChiTietChotKhauHao.ClearRows();
                return;
            }

            if (fg_DanhSachChotKhauHao.Rows[fg_DanhSachChotKhauHao.Row].IsNode == true)
            {
                return;
            }
            LoadDanhSachChotKhauHaoChiTiet();
        }

    }
}
