using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong.ThoiGianDinhMuc
{
    public partial class frmThoiGianBaoDuongDinhMuc : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        private int iID_NhomTS = 0;

        public frmThoiGianBaoDuongDinhMuc()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtNhomTS);
            //btnThemMoi.KiemTraChucNang(385);
            //btnCapNhat.KiemTraChucNang(385);
            //btnXoa.KiemTraChucNang(386);
            fgCV.AutoSizeRows();
        }

        #region LOAD DATA
        private void frmThoiGianBaoDuongDinhMuc_Load(object sender, EventArgs e)
        {
            LoadFilter();
            Load_fgCV();
        }

        private void Load_fgCV()
        {
            clsBD_NoiDungBaoDuong noidung = new clsBD_NoiDungBaoDuong();
            DataTable dt = noidung.SelectAll();
            fgCV.SetDataSource(dt, true);
            fgCV.AutoSizeRows();

            if (iID_NhomTS != 0)
            {
                DataTable dtcv = new clsBaoDuong_Append().CongViecBaoDuong_DanhSach_ByID_NhomTS(iID_NhomTS);
                for (int i = fgCV.Rows.Fixed; i < fgCV.Rows.Count; i++)
                {
                    foreach (DataRow row in dtcv.Rows)
                    {
                        if (Convert.ToInt32(row["ID_BD_NoiDungBaoDuong"].ToString()) == fgCV.GetIntValue(i, "ID"))
                        {
                            fgCV.SetData(i, "IsChon", true);
                        }
                    }
                }
            }
        }
        public void LoadFilter()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = 3;
            //Load_fg();

        }
        private void Load_fg()
        {
            if (cbbLoaiTaiSan.EditValue == null)
            {
                return;
            }
            clsBD_ThoiGianDinhMuc bangDinhMuc = new clsBD_ThoiGianDinhMuc();
            DataTable dtKh = bangDinhMuc.pr_BaoDuong_ThoiGianDinhMuc((int)cbbLoaiTaiSan.EditValue);
            fg.SetDataSource(dtKh, true);
            //Grouping_fg();
            m_oFilter.SetDataSource(dtKh);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
        }
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["NoiDung_BaoDuong"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 0, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "{0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmThem_TGBD_DinhMuc frm = new frmThem_TGBD_DinhMuc();
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.ShowDialog();
            Load_fg();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            }
            int ID_DinhMuc = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_DinhMuc"));
            if (ID_DinhMuc == 0)
            {
                frmThem_TGBD_DinhMuc frm = new frmThem_TGBD_DinhMuc();
                frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
                frm.idnhomts = fg.GetIntValue(fg.Row, "ID_NhomTaiSan");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    Load_fg();
                }
            }
            else
            {
                frmSua_TGBD_DinhMuc frmCapNhat = new frmSua_TGBD_DinhMuc();
                frmCapNhat.ID_DinhMuc = ID_DinhMuc;
                if (frmCapNhat.ShowDialog() == DialogResult.OK)
                {
                    Load_fg();
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            }
            if (MessageBox.Show("Xóa danh mục đã chọn?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int ID_DinhMuc = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_DinhMuc"));
                clsBD_ThoiGianDinhMuc model = new clsBD_ThoiGianDinhMuc();
                model.ThoiGianDinhMuc_Delete(ID_DinhMuc);
                new Alert().ShowWarning("Xóa thành công");
            }
            Load_fg();
        }

        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            int ID_DinhMuc = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_DinhMuc"));
            if (ID_DinhMuc == 0)
            {
                frmThem_TGBD_DinhMuc frm = new frmThem_TGBD_DinhMuc();
                frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
                frm.idnhomts = fg.GetIntValue(fg.Row, "ID_NhomTaiSan");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    Load_fg();
                }
            }
            else
            {
                frmSua_TGBD_DinhMuc frmCapNhat = new frmSua_TGBD_DinhMuc();
                frmCapNhat.ID_DinhMuc = ID_DinhMuc;
                if (frmCapNhat.ShowDialog() == DialogResult.OK)
                {
                    Load_fg();
                }
            }
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_BD_TheoNhomMay();
        }

        private void Load_BD_TheoNhomMay()
        {
            try
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                iID_NhomTS = fg.GetIntValue(fg.RowSel, "ID_NhomTaiSan");
                DataTable dt = new clsBaoDuong_Append().CongViecBaoDuong_DanhSach_ByID_NhomTS(iID_NhomTS);
                for (int i = fgCV.Rows.Fixed; i < fgCV.Rows.Count; i++)
                {
                    fgCV.SetData(i, "IsChon", false);
                }
                for (int i = fgCV.Rows.Fixed; i < fgCV.Rows.Count; i++)
                {
                    foreach (DataRow row in dt.Rows) {
                        int iID_BD_NoiDungBaoDuong = Convert.ToInt32(row["ID_BD_NoiDungBaoDuong"].ToString());
                        int iID = fgCV.GetIntValue(i, "ID");
                        if (iID_BD_NoiDungBaoDuong == iID)
                        {
                            fgCV.SetData(i, "IsChon", true);
                        }
                    }
                }
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
            catch (Exception err)
            {
                VSCM.Base.Forms.WaitForm.CloseForm();
                return;
            }
        }

        private void fgCV_AfterEdit(object sender, RowColEventArgs e)
        {
            //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (fgCV.GetBoolValue(e.Row, "IsChon"))
            {
                // insert
                int iID_CV = fgCV.GetIntValue(e.Row, "ID");
                new clsBaoDuong_Append().CongViecBaoDuong_InsertOrDel(iID_NhomTS, iID_CV, true);
                new Alert().ShowSuccess("Đã thêm công việc!");
            }
            else
            {
                //delete
                int iID_CV = fgCV.GetIntValue(e.Row, "ID");
                new clsBaoDuong_Append().CongViecBaoDuong_InsertOrDel(iID_NhomTS, iID_CV, false);
                new Alert().ShowInfo("Đã xóa công việc!");
            }

            Load_fgCV();
            //VSCM.Base.Forms.WaitForm.CloseForm();
        }
    }
}
