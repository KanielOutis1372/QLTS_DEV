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
namespace TNG_TaiSan.BaoCao.ThietBi.BC_TheoDoiDieuChuyen
{
    public partial class frmTheoDoiDieuChuyen : Form
    {
        public frmTheoDoiDieuChuyen()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            fgCT.AutoSizeRow(0);
            fg2.AutoSizeRow(0);
            fgCT2.AutoSizeRow(0);
        }

        private void frmTheoDoiDieuChuyen_Load(object sender, EventArgs e)
        {
            int startYear = 2010; // Năm bắt đầu
            int nowYear = DateTime.Now.Year;
            int endYear = nowYear + 5 * 1; // Năm kết thúc, cách 5 năm so với năm hiện tại
            int yearCount = endYear - startYear + 1;
            string[] years = new string[yearCount];
            for (int i = 0; i < yearCount; i++)
            {
                years[i] = (startYear + i).ToString();
            }
            Array.Reverse(years);
            cbbNam.Items.AddRange(years);
            cbbNam.Text = Convert.ToString(nowYear);

            // Load chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow nRow = dtXuat.NewRow();
            nRow[0] = "";
            nRow[1] = "Tất cả";
            dtXuat.Rows.InsertAt(nRow, 0);
            cbbChiNhanh_Xuat.Properties.DataSource = dtXuat;
            cbbChiNhanh_Xuat.Tag = 0;
            cbbChiNhanh_Xuat.Tag = 1;
            cbbChiNhanh_Xuat.EditValue = "";
        }

        #region mượn nội bộ
        private void Load_fg() {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dt = cls.TheoDoiDieuChuyenNoiBo(Convert.ToString(cbbChiNhanh_Xuat.EditValue), Convert.ToInt32(cbbNam.Text));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();

            CellStyle cs0 = fg.Styles.Add("cs0");
            cs0.BackColor = Color.Red;
            CellStyle cs1 = fg.Styles.Add("cs1");
            cs1.BackColor = Color.Yellow;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                int CheckTime = fg.GetIntValue(i, "CheckTime");
                if (CheckTime < 0)
                {
                    fg.Rows[i].Style = cs0;
                }
                if (CheckTime == 5)
                {
                    fg.Rows[i].Style = cs1;
                }
            }
        }

        private void Load_ChiTiet() {
            if (fg.Row < 0)
            {
                return;
            }
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dtCT = cls.TheoDoiDieuChuyenNoiBo_chiTiet(fg.GetIntValue(fg.Row, "ID_PhieuXuat"));
            fgCT.SetDataSource(dtCT, true);
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_ChiTiet();
        }
        #endregion

        private void Load_fg2() {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dt = cls.TheoDoiDieuChuyenMuonNgoai(Convert.ToString(cbbChiNhanh_Xuat.EditValue), Convert.ToInt32(cbbNam.Text));
            fg2.SetDataSource(dt, true);
            fg2.AddSummaryRowAuto();

            CellStyle cs0 = fg2.Styles.Add("cs0");
            cs0.BackColor = Color.Red;
            CellStyle cs1 = fg2.Styles.Add("cs1");
            cs1.BackColor = Color.Yellow;
            for (int i = fg2.Rows.Fixed; i < fg2.Rows.Count; i++)
            {
                int CheckTime = fg2.GetIntValue(i, "CheckTime");
                if (CheckTime < 0)
                {
                    fg2.Rows[i].Style = cs0;
                }
                if (CheckTime == 5)
                {
                    fg2.Rows[i].Style = cs1;
                }
            }
        }

        private void Load_CT2() {
            if (fg2.Row < 0)
            {
                return;
            }
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dtCT = cls.TheoDoiDieuChuyenMuonNgoai_ChiTiet(fg2.GetIntValue(fg2.Row, "ID_PhieuNhap"));
            fgCT2.SetDataSource(dtCT, true);
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_fg2();
            Functions.Fg_ClearAll(fgCT);
        }

        private void cbbChiNhanh_Xuat_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_fg2();
            Functions.Fg_ClearAll(fgCT);
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Load_fg2();
            Functions.Fg_ClearAll(fgCT);
            Functions.Fg_ClearAll(fgCT2);
        }

        private void fg2_Click(object sender, EventArgs e)
        {
            Load_CT2();
        }
    }
}
