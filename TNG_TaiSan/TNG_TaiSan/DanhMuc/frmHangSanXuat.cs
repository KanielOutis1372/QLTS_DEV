using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmHangSanXuat : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        List<int> lst = new List<int>();
        public frmHangSanXuat()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtHangSx);

            //btnCapNhat.KiemTraChucNang(381);
            //btnLuu.KiemTraChucNang(381);
            //btnXoa.KiemTraChucNang(382);
        }

        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            LockEdit(true);
            LoadDanhSach();
        }

        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void LoadDanhSach()
        {
            clsDM_HangSanXuat cls = new clsDM_HangSanXuat();
            DataTable dt = cls.DanhSach();
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();

            fg.Rows.Insert(fg.Rows.Count);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDM_HangSanXuat cls = new clsDM_HangSanXuat();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    if (fg.GetDataDisplay(i, "TenHangSX").Trim() == "")
                    {
                        MessageBox.Show("Điền tên hãng sản xuất trước khi lưu!!!!");
                        return;
                    }
                    int idHangSanXuat = fg.GetIntValue(i, "ID_HangSanXuat");
                    string sTenHangSX = fg.GetDataDisplay(i, "TenHangSX").Trim();
                    string sTenVietTat = fg.GetDataDisplay(i, "TenVietTat").Trim();
                    string sXuatXu = fg.GetDataDisplay(i, "XuatXu").Trim();
                    cls.ThemSua(idHangSanXuat, sTenHangSX, sTenVietTat, sXuatXu);
                }
            }
            LoadDanhSach();
            new Alert().ShowSuccess("Cập nhật thành công");
            LockEdit(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa hãng " + fg.GetDataDisplay(fg.Row, "TenHangSX"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_HangSanXuat cls = new clsDM_HangSanXuat();
                    cls.Xoa(fg.GetIntValue(fg.Row, "ID_HangSanXuat"));
                    LoadDanhSach();
                    new Alert().ShowWarning("Xóa thành công");
                }
            }
           
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
                fg.Row = fg.Rows.Count - 1;
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
    }
}
