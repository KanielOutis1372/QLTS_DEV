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

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucKhoTaiSan : HeThong.FormBaseTNG
	{
		public frmDanhMucKhoTaiSan()
		{
			InitializeComponent();
            //btnCapNhat.KiemTraChucNang(343);
            //btnLuu.KiemTraChucNang(343);
            //btnHuy.KiemTraChucNang(343);
		}

        private void frmDanhMucKhoTaiSan_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtXuat = cls.DanhSachChiNhanhTheoHeThong();
            DataRow nRow = dtXuat.NewRow();
            nRow[0] = "";
            nRow[1] = "Tất cả";
            dtXuat.Rows.InsertAt(nRow, 0);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            cbbChiNhanh.EditValue = "";
        }

        #region Danh sách dữ liệu
        private void Load_fg() {
            clsDM_KhoTaiSan kho = new clsDM_KhoTaiSan();
            DataTable dt = kho.DanhSachKhoTaiSan(Convert.ToString(cbbChiNhanh.EditValue));
            if (cbbChiNhanh.EditValue == "")
            {
                fg.SetDataSource(dt, true);
                Grouping_fg();
            }
            else
            {
                fg.SetDataSource(dt, true);
                fg.Rows.Insert(fg.Rows.Count);
            }
            fg.SetSTT();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenKho"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenChiNhanh"].Index, fg.Cols["TenChiNhanh"].Index, 1, "Chi nhánh: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }   

        private void Lock_Edit(bool b) {
            btnCapNhat.Visible =  b;
            btnLuu.Visible = btnHuy.Visible = !b;
            fg.AllowEditing = !b;
        }
        #endregion

        #region button
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "" || cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh cần cập nhật!!!");
                return;
            }
            Lock_Edit(false);
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Lock_Edit(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDM_KhoTaiSan kho = new clsDM_KhoTaiSan();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "TenKho").ToString()))
                    {
                        MessageBox.Show("Vui lòng nhập tên kho dòng " + (i-1).ToString());
                        return;
                    }
                    int iID_DMKhoTS = fg.GetIntValue(i, "ID_DMKhoTS");
                    string sTenKho = fg.GetDataDisplay(i, "TenKho");
                    string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                    bool bTonTai = fg.GetBoolValue(i, "TonTai");
                    kho.ThemSua(iID_DMKhoTS, sTenKho, sMaChiNhanh, bTonTai);
                }
            }
            new Alert().ShowSuccess("Lưu thành công");
            Lock_Edit(true);
            Load_fg();
        }

        private void btnCapNhat_Click_1(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "" || cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh cần cập nhật!!!");
                return;
            }
            Lock_Edit(false);
        }

        private void btnLoadDL_Click_1(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion

        #region sự kiện
        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            //if (btnCapNhat.Visible == true)
            //{
            //    e.Cancel = true;
            //    fg.AllowEditing = false;
            //}
            //else
            //{
            //    fg.AllowEditing = true;
            //}
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
                fg.SetSTT();
            }
            if (e.KeyCode == Keys.Delete)
            {
                MessageBox.Show("Không thể xóa danh mục kho");
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            
            
        }

        private void cbbChiNhanh_EditValueChanged_1(object sender, EventArgs e)
        {
            Load_fg();
            Lock_Edit(true);
        }

        private void fg_AfterEdit_1(object sender, RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion
    }
}
