using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.CanDoi;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.CanDoi.KeHoachDieuDong
{
    public partial class frmKeHoachDieuDong : Form
    {
        public frmKeHoachDieuDong()
        {
            InitializeComponent();
        }

        private void frmKeHoachDieuDong_Load(object sender, EventArgs e)
        {
            //load chi nhánh
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtCN = clsHT.GetDanhSach_ChiNhanh();
            DataRow dRowCN = dtCN.NewRow();
            dRowCN[0] = "";
            dRowCN[1] = "Tất cả";
            dtCN.Rows.InsertAt(dRowCN, 0);
            cbbChiNhanh.Properties.DataSource = dtCN;
            cbbChiNhanh.EditValue = GlobalModuls.Global.glbMaChiNhanh;
            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;

            cbbViTri.EditValueChanged -= cbbViTri_EditValueChanged;
            LoadCbbViTri();
            cbbViTri.EditValueChanged += cbbViTri_EditValueChanged;


            dtpToday.ValueChanged -= dtpToday_ValueChanged;
            dtpToday.Value = DateTime.Today;
            dtpToday.ValueChanged += dtpToday_ValueChanged;

            LoadFg();
        }

        #region LOAD DATA

        private void LoadCbbViTri()
        {
            //load vị trí
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = new clsMaHang().DanChuyen_DanhSachToMay(Convert.ToString(cbbChiNhanh.EditValue));
            DataRow newRow = dtViTri.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtViTri.Rows.InsertAt(newRow, 0);
            cbbViTri.Properties.DataSource = dtViTri;
            cbbViTri.EditValue = 0;
        }

        private void LoadFg()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var dtNB = new clsMaHang().DieuChuyen_ThietBi_KeHoachDieuDong_NoiBo(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbViTri.EditValue), dtpToday.Value.Date);
            var dtNgoai = new clsMaHang().DieuChuyen_ThietBi_KeHoachDieuDong_Ngoai(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbViTri.EditValue), dtpToday.Value.Date);
            fgKH_NB.SetDataSource(dtNB, true);
            fgKH_Ngoai.SetDataSource(dtNgoai, true);
            Grouping();
            fgKH_NB.AutoSizeRows();
            fgKH_Ngoai.AutoSizeRows();
            fgKH_Ngoai.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS", 2);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        public void Grouping()
        {
            //Cột hiển thị group
            fgKH_NB.Tree.Column = fgKH_NB.Cols["TenTaiSan"].Index;
            fgKH_NB.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgKH_NB.Tree.Show(1);
            //Cột bị group
            fgKH_NB.Subtotal(AggregateEnum.Clear);
            fgKH_NB.Subtotal(AggregateEnum.Count, 2, fgKH_NB.Cols["TenNhomTS"].Index, fgKH_NB.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fgKH_NB.AutoSizeRows();
            fgKH_NB.AllowMerging = AllowMergingEnum.Nodes;
        }
        public void Grouping_fgKH_Ngoai()
        {
            //Cột hiển thị group
            fgKH_Ngoai.Tree.Column = fgKH_Ngoai.Cols["TenTaiSan"].Index;
            fgKH_Ngoai.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgKH_Ngoai.Tree.Show(1);
            //Cột bị group
            fgKH_Ngoai.Subtotal(AggregateEnum.Clear);
            fgKH_Ngoai.Subtotal(AggregateEnum.Count, 2, fgKH_Ngoai.Cols["TenNhomTS"].Index, fgKH_Ngoai.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fgKH_Ngoai.AutoSizeRows();
            fgKH_Ngoai.AllowMerging = AllowMergingEnum.Nodes;
        }

        #endregion LOAD DATA

        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoadCbbViTri();
            LoadFg();
        }

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
            LoadFg();
        }

        private void dtpToday_ValueChanged(object sender, EventArgs e)
        {
            LoadFg();
        }
        #endregion EVENT

        #region BUTTON
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadFg();
        }
        #endregion BUTTON
    }
}