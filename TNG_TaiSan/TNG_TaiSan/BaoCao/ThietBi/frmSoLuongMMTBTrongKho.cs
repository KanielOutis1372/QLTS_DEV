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

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmSoLuongMMTBTrongKho : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmSoLuongMMTBTrongKho()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenPhuTung);
        }

        private void frmSoLuongMMTBTrongKho_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = 3;
            //XuLyHienThi();
        }

        private void XuLyHienThi()
        {
            DataTable chiNhanhs = new clsHeThong_Append().GetDanhSach_ChiNhanh();
            int vitri = fg.Cols["Tong"].Index + 1;
            int col = 0;
            foreach (DataRow drr in chiNhanhs.Rows)
            {
                fg.Cols.Insert(vitri + col);
                fg.Cols[vitri + col].DataType = typeof(decimal);
                fg.Cols[vitri + col].Format = "N0"; //
                fg.Cols[vitri + col].Width = 60;
                fg.Cols[vitri + col].Name = drr["MaChiNhanh"].ToString();
                fg[1, vitri + col] = "Hiện có";
                fg.Merge(0, 1, drr["MaChiNhanh"].ToString(), drr["MaChiNhanh"].ToString(), drr["TenChiNhanh"].ToString());
                col++;
            }
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenNhomTS", "TenNhomTS", "Nhóm TS");
            fg.Merge(0, 1, "DVT", "DVT", "ĐVT");
            fg.Merge(0, 1, "Tong", "Tong", "Tổng");
        }

        private void Load_fg()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.TongHopSLMMTB_TrongKho(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("Tong", "VPCT");
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
