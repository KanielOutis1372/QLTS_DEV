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

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmTongHopCongSuatMay : Form
    {
        public frmTongHopCongSuatMay()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            fgCT.AutoSizeRow(0);
        }

        private void frmTongHopCongSuatMay_Load(object sender, EventArgs e)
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

        private void Load_fg() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCaoTongHopCongSuatMay(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void Load_fgCT()
        {
            if (fg.Row < 0)
            {
                return;
            }
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCaoTongHopCongSuatMay_ChiTiet(fg.GetDataDisplay(fg.Row, "MaChiNhanh"), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgCT.SetDataSource(dt, true);
            fgCT.AddSummaryRowAuto();
        }


        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fgCT);
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //}
            //frmTongHopCongSuatMay_ChiTiet frm = new frmTongHopCongSuatMay_ChiTiet();
            //frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            //frm.ShowDialog();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fgCT);
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fgCT();
        }
    }
}
