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
namespace TNG_TaiSan.BaoCao.ThietBi.BC_LuanChuyen_v2
{
    public partial class frmBCLuanChuyen_Nhap : Form
    {
        public int idLoaiTS, idNhomTS;
        public string machinhanh;
        public string PhanLoai;
        public DateTime TuNgay, DenNgay;
        public frmBCLuanChuyen_Nhap()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            fg_CT.AutoSizeRow(0);
            fg_MuonDVN.AutoSizeRow(0);
            fg_ThueDVN.AutoSizeRow(0);
        }

        private void frmBCLuanChuyen_Nhap_Load(object sender, EventArgs e)
        {

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable chiNhanhXem = cls.Select_WMaChiNhanh(machinhanh);
            if (chiNhanhXem.Rows.Count > 0)
            {
                if (PhanLoai == "MuonNoiBo")
                {
                    fg.Merge(0, 0, "TenChiNhanh", "TenChiNhanh", "DS chi nhánh cho  " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " mượn MMTB");
                    Load_fgMuonNoiBo();
                }
                if (PhanLoai == "MuonNgoai")
                {
                    fg.Merge(0, 0, "TenChiNhanh", "TenChiNhanh", "DS đơn vị ngoài cho " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " mượn");
                    fg_CT.Merge(0, 0, "NgayXuat", "NgayXuat", "Ngày nhập");
                    fg_CT.Merge(0, 0, "SoPhieuXuat", "SoPhieuXuat", "Số phiếu nhập");
                    Load_fgMuonDNV();
                    tab.TabPages.Remove(tabMuon);
                    tab.TabPages.Remove(tabThueDVN);
                }
                if (PhanLoai == "ThueNgoai")
                {
                    fg.Merge(0, 0, "TenChiNhanh", "TenChiNhanh", "DS đơn vị ngoài cho " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " thuê");
                    fg_CT.Merge(0, 0, "NgayXuat", "NgayXuat", "Ngày nhập");
                    fg_CT.Merge(0, 0, "SoPhieuXuat", "SoPhieuXuat", "Số phiếu nhập");
                    Load_fgThueDNV();
                    tab.TabPages.Remove(tabMuon);
                    tab.TabPages.Remove(TabMuonDVN);
                }
            }
            Load_DuLieu();
        }

        private void Load_DuLieu()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCao_LuanChuyenCacChiNhanhNhap_v4(machinhanh, idLoaiTS, idNhomTS, PhanLoai, TuNgay, DenNgay);
            fg.SetDataSource(dt);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("SoLuongChoMuon", "SoLuongChoMuon");
        }

        private void Load_fgCT() {
            if (fg.Row < 0)
            {
                return;
            }
            string maChiNhanhMuon = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.ThietBiChoMuon_v3(machinhanh, maChiNhanhMuon, idLoaiTS, idNhomTS, PhanLoai, TuNgay, DenNgay);
            fg_CT.SetDataSource(data, true);
        }

        private void Load_fgMuonNoiBo()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_Muon_v2(machinhanh, idLoaiTS, idNhomTS);
            fg_Muon.SetDataSource(dt, true);

        }

        private void Load_fgMuonDNV() {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_MuonDVN_v2(machinhanh, idLoaiTS, idNhomTS, TuNgay, DenNgay);
            fg_MuonDVN.SetDataSource(dt, true);
        }

        private void Load_fgThueDNV()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_ThueDVN_v2(machinhanh, idLoaiTS, idNhomTS, TuNgay, DenNgay);
            fg_ThueDVN.SetDataSource(dt, true);
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fgCT();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
            Functions.Fg_ClearAll(fg_CT);
            Functions.Fg_ClearAll(fg_Muon);
        }
    }
}
