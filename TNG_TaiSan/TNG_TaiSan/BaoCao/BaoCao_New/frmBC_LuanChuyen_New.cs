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

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_LuanChuyen_New : Form
    {
        public frmBC_LuanChuyen_New()
        {
            InitializeComponent();
            XuLyHienThi();
            XuLyHienThi2();
            fg_ChoMuon.AutoSizeRows();
            fg_DiMuon.AutoSizeRows();
        }

        private void frmBC_LuanChuyen_New_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 3;

           
        }

        #region báo cáo cho mượn
        private void XuLyHienThi() {
            int vitri = fg_ChoMuon.Cols["TenChiNhanh"].Index + 1;
            int col = 0;
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable chiNhanhs = cls.DanhSachChiNhanhTheoHeThong();
            foreach (DataRow drr in chiNhanhs.Rows)
            {
                fg_ChoMuon.Cols.Insert(vitri + col);
                fg_ChoMuon.Cols[vitri + col].DataType = typeof(decimal);
                fg_ChoMuon.Cols[vitri + col].Format = "N0"; //
                fg_ChoMuon.Cols[vitri + col].Width = 60;
                fg_ChoMuon.Cols[vitri + col].Name = drr["MaChiNhanh"].ToString();
                fg_ChoMuon[0, vitri + col] = drr["TenChiNhanh"].ToString();
                col++;
            }
        }

        private void Load_fg_ChoMuon() {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable chiNhanhs = cls.DanhSachChiNhanhTheoHeThong();
            fg_ChoMuon.SetDataSource(chiNhanhs, true);
            foreach (DataRow drr1 in chiNhanhs.Rows)
            {
                clsBaoCao_New clsBC = new clsBaoCao_New();
                DataTable dtSoLieu = clsBC.BCLuanChuyen_ChoMuon(drr1["MaChiNhanh"].ToString(),Convert.ToInt32(cbbLoaiTaiSan.EditValue));
                for (int i = fg_ChoMuon.Rows.Fixed; i < fg_ChoMuon.Rows.Count; i++)
                {
                    DataRow[] drr = dtSoLieu.Select(string.Format("MaChiNhanh_QL = '{0}'", fg_ChoMuon.GetDataDisplay(i, "MaChiNhanh")));
                    foreach (DataRow item in drr)
                    {
                        fg_ChoMuon[i, drr1["MaChiNhanh"].ToString()] = item["SoLuong"];
                    }
                }
            }
            fg_ChoMuon.AddSummaryRowAuto();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_ChoMuon();
            Load_fg_DiMuon();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_ChoMuon();
            Load_fg_DiMuon();
        }
        #endregion

        #region báo cáo đi mượn
        private void XuLyHienThi2()
        {
            int vitri = fg_DiMuon.Cols["TenChiNhanh"].Index + 1;
            int col = 0;
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable chiNhanhs = cls.DanhSachChiNhanhTheoHeThong();
            foreach (DataRow drr in chiNhanhs.Rows)
            {
                fg_DiMuon.Cols.Insert(vitri + col);
                fg_DiMuon.Cols[vitri + col].DataType = typeof(decimal);
                fg_DiMuon.Cols[vitri + col].Format = "N0"; //
                fg_DiMuon.Cols[vitri + col].Width = 60;
                fg_DiMuon.Cols[vitri + col].Name = drr["MaChiNhanh"].ToString();
                fg_DiMuon[0, vitri + col] = drr["TenChiNhanh"].ToString();
                col++;
            }
        }

        private void Load_fg_DiMuon()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable chiNhanhs = cls.DanhSachChiNhanhTheoHeThong();
            fg_DiMuon.SetDataSource(chiNhanhs, true);
            foreach (DataRow drr1 in chiNhanhs.Rows)
            {
                clsBaoCao_New clsBC = new clsBaoCao_New();
                DataTable dtSoLieu = clsBC.BCLuanChuyen_DiMuon(drr1["MaChiNhanh"].ToString(), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
                for (int i = fg_DiMuon.Rows.Fixed; i < fg_DiMuon.Rows.Count; i++)
                {
                    DataRow[] drr = dtSoLieu.Select(string.Format("MaChiNhanh_TT = '{0}'", fg_DiMuon.GetDataDisplay(i, "MaChiNhanh")));
                    foreach (DataRow item in drr)
                    {
                        fg_DiMuon[i, drr1["MaChiNhanh"].ToString()] = item["SoLuong"];
                    }
                }
            }
            fg_DiMuon.AddSummaryRowAuto();
        }
        #endregion

        private void fg_ChoMuon_Click(object sender, EventArgs e)
        {
            string maChiNhanh = fg_ChoMuon.GetDataDisplay(fg_ChoMuon.RowSel, "MaChiNhanh");
            int idLoaiTaiSan = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCLuanChuyen_ChiTiet(maChiNhanh,true,idLoaiTaiSan);
            fg_TT.SetDataSource(dt, true);
            fg_TT.AddSummaryRowAuto();
            
        }

        private void fg_DiMuon_Click(object sender, EventArgs e)
        {
            string maChiNhanh = fg_DiMuon.GetDataDisplay(fg_DiMuon.Row, "MaChiNhanh");
            int idLoaiTaiSan = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCLuanChuyen_ChiTiet(maChiNhanh, false, idLoaiTaiSan);
            fg_TT.SetDataSource(dt, true);
            fg_TT.AddSummaryRowAuto();

        }
    }
}
