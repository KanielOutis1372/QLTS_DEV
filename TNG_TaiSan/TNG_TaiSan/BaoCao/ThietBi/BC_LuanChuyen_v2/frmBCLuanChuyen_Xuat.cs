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
    public partial class frmBCLuanChuyen_Xuat : Form
    {
        public int idLoaiTS, idNhomTS;
        public string machinhanh;
        public string PhanLoai;
        public DateTime TuNgay, DenNgay;
        public frmBCLuanChuyen_Xuat()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            fg_ChoMuon.AutoSizeRow(0);
        }

        private void frmBCLuanChuyen_Xuat_Load_1(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable chiNhanhXem = cls.Select_WMaChiNhanh(machinhanh);
            if (chiNhanhXem.Rows.Count > 0)
            {
                if (PhanLoai == "ChoMuonNoiBo")
                {
                    fg.Merge(0, 0, "TenChiNhanh", "TenChiNhanh", "DS chi nhánh mượn MMTB của " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString());
                    Load_fgChoMuonNoiBo();
                    tab.TabPages.Remove(tabDonVingoai);
                }
                if (PhanLoai == "ChoMuonNgoai")
                {
                    fg.Merge(0, 0, "TenChiNhanh", "TenChiNhanh", "DS đơn vị ngoài " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " cho mượn");
                    Load_fgChoDVNMuon();
                    tab.TabPages.Remove(tabChoMuon);
                }
            }
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fg_CT();
        }

        private void Load_fg()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable data = new DataTable();
            data = clsBaoCao.BaoCao_LuanChuyenCacChiNhanh_v4(machinhanh, idLoaiTS, idNhomTS, PhanLoai, TuNgay, DenNgay);
            fg.SetDataSource(data);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("SoLuongChoMuon", "SoLuongChoMuon");
        }

        private void Load_fg_CT()
        {
            if (fg.Row < 0)
            {
                return;
            }
            string maChiNhanhMuon = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.ThietBiChoMuon_v3(machinhanh, maChiNhanhMuon, idLoaiTS, idNhomTS, PhanLoai, TuNgay, DenNgay);
            fg_CT.SetDataSource(data, true);
        }

        private void Load_fgChoDVNMuon()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_ChoDVNMuon_v2(machinhanh, idLoaiTS, idNhomTS, TuNgay, DenNgay);
            fg_DVN.SetDataSource(dt, true);

        }
        private void Load_fgChoMuonNoiBo()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_ChoMuon_v2(machinhanh, idLoaiTS, idNhomTS);
            fg_ChoMuon.SetDataSource(dt, true);

        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fg_CT);
            Functions.Fg_ClearAll(fg_ChoMuon);
        }
    }
}
