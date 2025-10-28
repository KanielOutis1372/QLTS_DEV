using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using VSCM.Base.Utils;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_SD_Tbi_TheoMaHang : Form
    {
        public frmBaoCao_SD_Tbi_TheoMaHang()
        {
            InitializeComponent();
        }

        private void frmBaoCao_SD_Tbi_TheoMaHang_Load(object sender, EventArgs e)
        {
            DateTime NgayHT = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            dtpTuNgay.Value = NgayHT;
            dtpDenNgay.Value = NgayHT.AddDays(14);
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            XuLyHearder();

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";

            clsDM_NhomTaiSan clsNhom = new clsDM_NhomTaiSan();
            DataTable dtNhom = clsNhom.SelectAll();
            cbbNhomTS.Properties.DataSource = dtNhom;

        }

        private void Load_fg()
        {
            if (cbbNhomTS.EditValue == null)
            {
                MessageBox.Show("Mời chọn nhóm máy");
                return;
            }
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            this.Enabled = false;
            var worker = new BackgroundWorker();

            try
            {
                worker.DoWork += ((sender, e) =>
                {

                });

                worker.RunWorkerCompleted += ((sender, e) =>
                {
                    Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
                    DataTable dtBC = clsBC.XemTheoMaHang(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
                    fg.SetDataSource(dtBC, true);
                    fg.AddSummaryRowAuto();
                    fg.FlexGrid_RemoveZero("Cot1", "Cot14");
                    this.Enabled = true;
                    VSCM.Base.Forms.WaitForm.CloseForm();
                });
                worker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                VSCM.Base.Forms.WaitForm.CloseForm();
                BaseMessages.ShowErrorMessage(ex.Message);
            }
        }

        private void XuLyHearder()
        {

            Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
            DataTable dtBC = clsBC.DanhSachNgay(Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg.Merge(0, 0, "Cot1", "Cot1", dtBC.Rows[0]["ngay1"].ToString());
            fg.Merge(0, 0, "Cot2", "Cot2", dtBC.Rows[0]["ngay2"].ToString());
            fg.Merge(0, 0, "Cot3", "Cot3", dtBC.Rows[0]["ngay3"].ToString());
            fg.Merge(0, 0, "Cot4", "Cot4", dtBC.Rows[0]["ngay4"].ToString());
            fg.Merge(0, 0, "Cot5", "Cot5", dtBC.Rows[0]["ngay5"].ToString());
            fg.Merge(0, 0, "Cot6", "Cot6", dtBC.Rows[0]["ngay6"].ToString());
            fg.Merge(0, 0, "Cot7", "Cot7", dtBC.Rows[0]["ngay7"].ToString());
            fg.Merge(0, 0, "Cot8", "Cot8", dtBC.Rows[0]["ngay8"].ToString());
            fg.Merge(0, 0, "Cot9", "Cot9", dtBC.Rows[0]["ngay9"].ToString());
            fg.Merge(0, 0, "Cot10", "Cot10", dtBC.Rows[0]["ngay10"].ToString());
            fg.Merge(0, 0, "Cot11", "Cot11", dtBC.Rows[0]["ngay11"].ToString());
            fg.Merge(0, 0, "Cot12", "Cot12", dtBC.Rows[0]["ngay12"].ToString());
            fg.Merge(0, 0, "Cot13", "Cot13", dtBC.Rows[0]["ngay13"].ToString());
            fg.Merge(0, 0, "Cot14", "Cot14", dtBC.Rows[0]["ngay14"].ToString());
        }

        private void dtpTuNgay_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

    }
}
