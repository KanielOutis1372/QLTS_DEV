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
using TNG_TaiSan.BaoCao.ThietBi.BC_LuanChuyen_v2;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_LuanChuyenThietBi : Form
    {
        public frmBaoCao_LuanChuyenThietBi()
        {
            InitializeComponent();
            fgXuat.AutoSizeRow(0);
            fg_Nhap.AutoSizeRow(0);
        }

        private void frmBaoCao_LuanChuyenThietBi_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 0;

            // Load từ ngày đến ngày 
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

        }

        private void XuLyHienThi()
        {
            //merge
            fgXuat.Merge(0, 1, "STT", "STT", "STT");
            fgXuat.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");
            fgXuat.Merge(0, 1, "SoLuongTaiChiNhanh", "SoLuongTaiChiNhanh", "SL thực tế tại chi nhánh");

            fgXuat.Merge(0, 0, "SoLuongMua", "SL_DCQL_Nhan", "Số lượng nhập");
            fgXuat.Merge(1, 1, "SoLuongMua", "SoLuongMua", "Mua mới");
            fgXuat.Merge(1, 1, "SoLuongMuonNoiBo", "SoLuongMuonNoiBo", "Mượn nội bộ");
            fgXuat.Merge(1, 1, "SoLuongMuonNgoai", "SoLuongMuonNgoai", "Mượn ngoài");
            fgXuat.Merge(1, 1, "SoLuongThueNgoai", "SoLuongThueNgoai", "Thuê ngoài");
            fgXuat.Merge(1, 1, "SL_DCQL_VPCTNhan", "SL_DCQL_VPCTNhan", "Điều chuyển đơn vị QL: VPCT");
            fgXuat.Merge(1, 1, "SL_DCQL_Nhan", "SL_DCQL_Nhan", "Điều chuyển đơn vị QL");

            fgXuat.Merge(0, 0, "SoLuongChoMuon", "SL_DCQL_Xuat", "Số lượng xuất");
            fgXuat.Merge(1, 1, "SoLuongChoMuon", "SoLuongChoMuon", "Cho mượn");
            fgXuat.Merge(1, 1, "SoLuongDaTra", "SoLuongDaTra", "Trả thuê mượn ngoài");
            fgXuat.Merge(1, 1, "SoLuongMat", "SoLuongMat", "Mất");
            fgXuat.Merge(1, 1, "SoLuongThanhLy", "SoLuongThanhLy", "Thanh lý");
            fgXuat.Merge(1, 1, "SL_DCQL_VPCTXuat", "SL_DCQL_VPCTXuat", "Điều chuyển đơn vị QL: VPCT");
            fgXuat.Merge(1, 1, "SL_DCQL_Xuat", "SL_DCQL_Xuat", "Điều chuyển đơn vị QL");
            fgXuat.AutoSizeRows();
            LoadData();
        }

        private void LoadData()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            #region Xuất
            var data = clsBaoCao.BaoCao_LuanChuyenThietBi_Xuatv4(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue)
                                                                , Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fgXuat.SetDataSource(data);
            fgXuat.AddSummaryRowAuto();
            fgXuat.FlexGrid_RemoveZero("SL_QL", "Tong");
            #endregion

            #region Nhập
            var dt = clsBaoCao.BaoCao_LuanChuyenThietBi_Nhapv4(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue)
                    , Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg_Nhap.SetDataSource(dt, true);
            fg_Nhap.AddSummaryRowAuto();
            fg_Nhap.FlexGrid_RemoveZero("SL_QL", "Tong");
            #endregion
        }

        private void fgBaoCao_DoubleClick(object sender, EventArgs e)
        {
            if (fgXuat.Row < 0)
            {
                return;
            }
            string maCN = fgXuat.GetData(fgXuat.Row, "MaChiNhanh").ToString();
            frmBCLuanChuyen_Xuat frm = new frmBCLuanChuyen_Xuat();
            frm.machinhanh = maCN;
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            frm.TuNgay = Convert.ToDateTime(dtpTuNgay.Value);
            frm.DenNgay = Convert.ToDateTime(dtpDenNgay.Value);
            if (fgXuat.Cols[fgXuat.Col].Name == "SL_ChoMuonNoiBo")
            {
                frm.PhanLoai = "ChoMuonNoiBo";
                frm.Show();
            }

            if (fgXuat.Cols[fgXuat.Col].Name == "SL_ChoMuonNgoai")
            {
                frm.PhanLoai = "ChoMuonNgoai";
                frm.Show();
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
            {
                clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
                DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
                DataRow newRow = dt.NewRow();
                newRow[0] = 0;
                newRow["TenNhomTS"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);
                cbbNhomTS.Properties.DataSource = dt;
                cbbNhomTS.Tag = 0;
                cbbNhomTS.Tag = 1;
                cbbNhomTS.EditValue = 0;
            }
            LoadData();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void fg_Nhap_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {

        }

        private void fg_Nhap_DoubleClick(object sender, EventArgs e)
        {
            if (fg_Nhap.Row < 0)
            {
                return;
            }
            string maCN = fg_Nhap.GetData(fg_Nhap.Row, "MaChiNhanh").ToString();
            frmBCLuanChuyen_Nhap frm = new frmBCLuanChuyen_Nhap();
            frm.machinhanh = maCN;
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            frm.TuNgay = Convert.ToDateTime(dtpTuNgay.Value);
            frm.DenNgay = Convert.ToDateTime(dtpDenNgay.Value);
            if (fg_Nhap.Cols[fg_Nhap.Col].Name == "SL_MuonNoiBo")
            {
                frm.PhanLoai = "MuonNoiBo";
                frm.Show();
            }
            if (fg_Nhap.Cols[fg_Nhap.Col].Name == "SL_MuonNgoai")
            {
                frm.PhanLoai = "MuonNgoai";
                frm.Show();
            }
            if (fg_Nhap.Cols[fg_Nhap.Col].Name == "SL_ThueNgoai")
            {
                frm.PhanLoai = "ThueNgoai";
                frm.Show();
            }
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void fg_Nhap_Click(object sender, EventArgs e)
        {

        }
    }
}
