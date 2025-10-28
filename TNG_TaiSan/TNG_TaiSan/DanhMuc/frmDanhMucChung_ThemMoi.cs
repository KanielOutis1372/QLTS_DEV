using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucChung_ThemMoi : DevExpress.XtraEditors.XtraForm
    {
        public frmDanhMucChung_ThemMoi()
        {
            InitializeComponent();
        }
        public frmDanhMucChung_ThemMoi(string maDanhMuc)
        {
            InitializeComponent();
            txtMaDanhMuc.Text = maDanhMuc;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            var danhMuc = new clsDanhMucChung();
            if (string.IsNullOrEmpty(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Chưa nhập mã danh mục", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDanhMuc.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTenDanhMuc.Text))
            {
                MessageBox.Show("Chưa nhập tên danh mục", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDanhMuc.Focus();
                return;
            }
            int idCapCha = 0;
            string sMaDanhMuc = txtMaDanhMuc.Text;
            string sTenDanhMuc = txtTenDanhMuc.Text;
            string mota = "";
            string sGiaTriMacDinh = txtGiatri.Text;
            int iThuTuHienThi = Convert.ToInt32(spnThuTu.EditValue.ToString());
            string sMauNen = ((Color)(colMauNen.EditValue)).Name;
            string sMauChu = ((Color)(colMauChu.EditValue)).Name;
            danhMuc.DanhMucChung_Insert(idCapCha, sMaDanhMuc, sTenDanhMuc, mota, sGiaTriMacDinh, iThuTuHienThi, sMauNen, sMauChu);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void colMauNen_FormatEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.Value = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauChu_FormatEditValue(object sender, DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.Value = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauNen_CustomDisplayText(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.DisplayText = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauChu_CustomDisplayText(object sender, DevExpress.XtraEditors.Controls.CustomDisplayTextEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.DisplayText = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void frmDanhMucChung_ThemMoi_Load(object sender, EventArgs e)
        {

        }
    }
}