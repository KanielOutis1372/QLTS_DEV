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
    public partial class frmDM_LoaiTaiSan : HeThong.FormBaseTNG
    {
        List<int> lst = new List<int>();
        public frmDM_LoaiTaiSan()
        {
            InitializeComponent();
            //btnCapNhat.KiemTraChucNang(353);
            //btnLuu.KiemTraChucNang(353);
            //btnHuy.KiemTraChucNang(353);
            //btnXoa.KiemTraChucNang(354);
        }

        private void frmDM_LoaiTaiSan_Load(object sender, EventArgs e)
        {
            LockEdit(true);
            LoadDanhSach();
        }

        #region Load dữ liệu
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void LoadDanhSach()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsDM_LoaiTaiSan cls = new clsDM_LoaiTaiSan();
            DataTable dt = cls.DanhSach();
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region button
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var cls = new clsDM_LoaiTaiSan();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    if (fg.GetDataDisplay(i, "TenLoai") == "")
                    {
                        MessageBox.Show("Mời thêm tên loại tài sản trước khi lưu!!!");
                        return;
                    }
                    int idLoaiTS = fg.GetIntValue(i, "ID_LoaiTaiSan");
                    string TenLoaiTS = fg.GetDataDisplay(i, "TenLoai");
                    string MaLoai = fg.GetDataDisplay(i, "MaLoai");
                    cls.ThemSua(idLoaiTS, TenLoaiTS, MaLoai);
                }
            }
            LoadDanhSach();
            LockEdit(true);
            new Alert().ShowSuccess("Cập nhật thành công");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa loại tài sản " + fg.GetDataDisplay(fg.Row, "TenLoai"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_LoaiTaiSan cls = new clsDM_LoaiTaiSan();
                    cls.Xoa(fg.GetIntValue(fg.Row, "ID_LoaiTaiSan"));
                }
            }
            LoadDanhSach();
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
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
        #endregion
    }
}
