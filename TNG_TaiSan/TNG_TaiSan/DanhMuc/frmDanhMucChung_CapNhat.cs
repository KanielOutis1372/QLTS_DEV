using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TNG_TaiSan.Classes;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.Controls;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucChung_CapNhat : DevExpress.XtraEditors.XtraForm
    {
        public int ID = 0;
        clsDanhMucChung danhMuc = new clsDanhMucChung();
        public frmDanhMucChung_CapNhat()
        {
            InitializeComponent();
        }
        private void frmDanhMucChung_CapNhat_Load(object sender, EventArgs e)
        {
            Load_ThongTin();
        }

        private void Load_ThongTin() {
            DataTable dt = danhMuc.DanhMucChung_SelectOne(ID);
            if (dt.Rows.Count > 0)
            {
                txtMaDanhMuc.Text = dt.Rows[0]["MaDanhMuc"].ToString();
                txtTenDanhMuc.Text = dt.Rows[0]["TenDanhMuc"].ToString();
                txtGiatri.Text = dt.Rows[0]["GiaTriMacDinh"].ToString();
                spnThuTu.EditValue = Convert.ToInt32(dt.Rows[0]["ThuTuHienThi"]);
                try
                {
                    //colMauNen.EditValue = ColorTranslator.FromHtml("#" + danhMuc.sMauNen.ToString());
                    colMauChu.EditValue = System.Drawing.ColorTranslator.FromHtml("#" + dt.Rows[0]["MauChu"].ToString().Replace("#", ""));
                    colMauNen.EditValue = System.Drawing.ColorTranslator.FromHtml("#" + dt.Rows[0]["MauNen"].ToString().Replace("#", ""));
                }
                catch { } 
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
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
            danhMuc.DanhMucChung_Update(ID, idCapCha, sMaDanhMuc, sTenDanhMuc, mota, sGiaTriMacDinh, iThuTuHienThi, sMauNen, sMauChu);
            new Alert().ShowSuccess("Cập nhật thành công!!!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void colMauNen_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.DisplayText = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauChu_CustomDisplayText(object sender, CustomDisplayTextEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.DisplayText = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauNen_FormatEditValue(object sender, ConvertEditValueEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.Value = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

        private void colMauChu_FormatEditValue(object sender, ConvertEditValueEventArgs e)
        {
            ColorEdit colorEdit = (sender as ColorEdit);
            e.Value = String.Format("{0:X}", colorEdit.Color.ToArgb());
        }

    }
}