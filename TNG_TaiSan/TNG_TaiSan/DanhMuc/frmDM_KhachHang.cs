using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.DanhMuc;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_KhachHang : Form
    {
        public frmDM_KhachHang()
        {
            InitializeComponent();
            btnCapNhat.KiemTraChucNang(353);
            btnLuu.KiemTraChucNang(353);
            btnHuy.KiemTraChucNang(353);
            btnXoa.KiemTraChucNang(354);
        }

        private void frmDM_KhachHang_Load(object sender, EventArgs e)
        {
            LockEdit(true);
            LoadDanhSach();
        }

        #region LOAD DỮ LIỆU
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void LoadDanhSach()
        {
            clsDM_KhachHang cls = new clsDM_KhachHang();
            DataTable dt = cls.DM_KhachHang_DanhSach();
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
        }
        #endregion
        
        #region BUTTON

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var cls = new clsDM_KhachHang();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    if (fg.GetDataDisplay(i, "TenDayDu") == "")
                    {
                        MessageBox.Show("Mời thêm khách hàng trước khi lưu!!!");
                        return;
                    }
                    int idKhachHang = fg.GetIntValue(i, "ID_KhachHang");
                    string tenDayDu = fg.GetDataDisplay(i, "TenDayDu");
                    string tenVietTat = fg.GetDataDisplay(i, "TenVietTat");
                    cls.DM_KhachHang_ThemSua(idKhachHang, tenDayDu, tenVietTat);
                }
            }
            LoadDanhSach();
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa khách hàng \"" + fg.GetDataDisplay(fg.Row, "TenDayDu") + "\"", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_KhachHang cls = new clsDM_KhachHang();
                    cls.DM_KhachHang_Delete(fg.GetIntValue(fg.Row, "ID_KhachHang"));
                }
            }
            LoadDanhSach();
        }

        #endregion

        #region SỰ KIỆN

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }
        #endregion

    }
}
