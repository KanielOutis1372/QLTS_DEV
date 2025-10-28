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
    public partial class frmDM_DongHang : Form
    {
        public frmDM_DongHang()
        {
            InitializeComponent();
            btnCapNhat.KiemTraChucNang(353);
            btnLuu.KiemTraChucNang(353);
            btnHuy.KiemTraChucNang(353);
            btnXoa.KiemTraChucNang(354);
        }

        private void frmDM_DongHang_Load(object sender, EventArgs e)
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
            clsDM_DongHang cls = new clsDM_DongHang();
            DataTable dt = cls.DongHang_DanhSach();
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
        }
        #endregion

        #region BUTTON
        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var cls = new clsDM_DongHang();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    if (fg.GetDataDisplay(i, "Ten_DongHang") == "")
                    {
                        MessageBox.Show("Mời thêm dòng hàng trước khi lưu!!!");
                        return;
                    }
                    int idDongHang = fg.GetIntValue(i, "ID");
                    string tenDongHang = fg.GetDataDisplay(i, "Ten_DongHang");
                    bool isSuDung = true;
                    int phanLoai = 1;
                    cls.DongHang_ThemSua(idDongHang, tenDongHang, isSuDung, phanLoai);
                }
            }
            LoadDanhSach();
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa dòng hàng \"" + fg.GetDataDisplay(fg.Row, "Ten_DongHang") + "\"", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_DongHang cls = new clsDM_DongHang();
                    int idDongHang = fg.GetIntValue(fg.Row, "ID");
                    cls.DongHang_Delete(idDongHang);
                }
            }
            LoadDanhSach();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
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
