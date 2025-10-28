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
    public partial class frmDM_ChucVu : HeThong.FormBaseTNG
    {
        public frmDM_ChucVu()
        {
            InitializeComponent();
            btnCapNhat.KiemTraChucNang(367);
            btnLuu.KiemTraChucNang(367);
            btnHuy.KiemTraChucNang(367);
            btnXoa.KiemTraChucNang(368);
        }

        private void frmDM_ChucVu_Load(object sender, EventArgs e)
        {
            Load_fg();
            LockEdit(true);
        }

        #region load dữ liệu
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void Load_fg(){
            clsDM_ChucVu_Append cls = new clsDM_ChucVu_Append();
            DataTable dt = cls.DanhSach();
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
        }
        #endregion

        #region button
        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    clsDM_ChucVu_Append cls = new clsDM_ChucVu_Append();
                    string MaChucVu = fg.GetDataDisplay(i, "MaChucVu");
                    string TenChucVu = fg.GetDataDisplay(i, "TenChucVu");
                    bool TonTai = true;
                    cls.ThemSua(MaChucVu, TenChucVu, TonTai);
                }
            }
            new Alert().ShowSuccess("Cập nhật thành công");
            Load_fg();
            LockEdit(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Load_fg();
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn chức vụ muốn xóa!!!");
                return;
            }
            clsDM_ChucVu_Append cls = new clsDM_ChucVu_Append();
            cls.Xoa(fg.GetDataDisplay(fg.Row, "MaChucVu"));
            new Alert().ShowWarning("Xóa thành công!!!");

            Load_fg();
        }
        #endregion

        #region sự kiện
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

        private void fg_MouseClick(object sender, MouseEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            // k dc phép sửa mã chức vụ
            if (btnCapNhat.Visible == false)
            {
                if (fg.GetDataDisplay(fg.Row, "MaChucVu") != "" && fg.GetDataDisplay(fg.Row, "STT") != "")
                {
                    fg.Cols["MaChucVu"].AllowEditing = false;
                }
                else
                {
                    fg.Cols["MaChucVu"].AllowEditing = true;
                }
            }
        }
        #endregion

        
    }
}
