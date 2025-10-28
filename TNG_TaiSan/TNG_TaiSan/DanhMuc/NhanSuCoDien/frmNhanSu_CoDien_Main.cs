using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc.NhanSuCoDien
{
    public partial class frmNhanSu_CoDien_Main : Form
    {
        public frmNhanSu_CoDien_Main()
        {
            InitializeComponent();
            fgViTri.AutoSizeRow(0);
            //btnThemMoi.KiemTraChucNang(372);
            //btnCapNhat.KiemTraChucNang(372);
            //btnXoa.KiemTraChucNang(373);
        }

        private void frmNhanSu_CoDien_Main_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
        }

        #region Load dữ liệu
        private void Load_fg() {
            clsDM_NhanSuCoDien codien = new clsDM_NhanSuCoDien();
            DataTable dt = codien.DanhSachCoDien_TheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue), GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt, true);
            Functions.Fg_ClearAll(fgViTri);
        }

        private void Load_ViTriSuaChua() {
            if (fg.Row < 0)
            {
                Functions.Fg_ClearAll(fgViTri);
                return;
            }
            clsDM_NhanSuCoDien codien = new clsDM_NhanSuCoDien();
            string manhansu = fg.GetDataDisplay(fg.Row, "MaNS");
            string machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            DataTable dt = codien.DanhSachViTriSuaChua(machinhanh, manhansu);
            fgViTri.SetDataSource(dt, true);
            fgViTri.FlexGrid_RemoveZero("SL_NhanSu", "SL_NhanSu");

        }
        #endregion

        #region button
        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
            
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmNhanSu_CoDien_Them frm = new frmNhanSu_CoDien_Them();
            frm.ShowDialog();
            Load_fg();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn nhân sự bạn muốn cập nhật");
                return;
            }
            frmNhanSu_CoDien_Sua frm = new frmNhanSu_CoDien_Sua();
            frm.idnhansu = fg.GetIntValue(fg.Row, "ID");
            frm.ShowDialog();
            Load_fg();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn nhân sự bạn muốn Xoá");
                return;
            }
            clsDM_NhanSuCoDien codien = new clsDM_NhanSuCoDien();
            codien.DM_NhanSuCoDien_Delete(fg.GetIntValue(fg.Row, "ID"));
            new Alert().ShowSuccess("Xoá thành công");
            Load_fg();
        }
        #endregion

        #region sự kiện
        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            //e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //}
            //frmNhanSu_CoDien_Sua frm = new frmNhanSu_CoDien_Sua();
            //frm.idnhansu = fg.GetIntValue(fg.Row, "ID");
            //if (frm.ShowDialog() == DialogResult.OK)
            //{
            //    Load_fg();
            //}
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_ViTriSuaChua();
        }

        private void fgViTri_ValidateEdit(object sender, C1.Win.C1FlexGrid.ValidateEditEventArgs e)
        {
            if (fgViTri.Cols[e.Col].Name == "ischon")
            {
                if (fg.Row < 0)
                {
                    return;
                }
                clsViTri_NhanSuSuaChua vitri = new clsViTri_NhanSuSuaChua();
                int idvitri = fgViTri.GetIntValue(e.Row, "ID");
                string manhansu = fg.GetData(fg.Row, "MaNS").ToString();
                vitri.spLuaChonGiaoViTriSuaChua(idvitri, manhansu);
                new Alert().ShowSuccess("Cập nhật thành công");
            }
            if (fgViTri.Cols[e.Col].Name == "isNhomTruong" && fgViTri.GetBoolValue(e.Row, "ischon") == true)
            {
                clsViTri_NhanSuSuaChua vitri = new clsViTri_NhanSuSuaChua();
                int iID_ViTri = fgViTri.GetIntValue(e.Row, "ID");
                string sMaNS = fg.GetData(fg.Row, "MaNS").ToString();
                bool bIsNhomTruong = !fgViTri.GetBoolValue(e.Row, "isNhomTruong");
                vitri.NhanSuSuaChua_Update(iID_ViTri, sMaNS, bIsNhomTruong);
                new Alert().ShowSuccess("Cập nhật thành công");
            }
        }

        private void fgViTri_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    clsViTri_NhanSuSuaChua vitri = new clsViTri_NhanSuSuaChua();
            //    int idvitri = fgViTri.GetIntValue(fgViTri.Row, "ID");
            //    string manhansu = fg.GetData(fg.Row, "MaNS").ToString();
            //    vitri.spLuaChonGiaoViTriSuaChua(idvitri, manhansu);
            //    new Alert().ShowSuccess("Xoá thành công");
            //    Load_ViTriSuaChua();
            //}
            
        }

        private void fgViTri_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            
        }

        private void fgViTri_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {

            //if (fgViTri.GetBoolValue(fgViTri.Row, "ischon") == false)
            //{
            //    fgViTri.SetData(fgViTri.Row, "isNhomTruong", false);
            //}
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion
    }
}
