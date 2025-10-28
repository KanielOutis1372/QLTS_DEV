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
    public partial class frmDm_NhaCungCap_CapNhat : Form
    {
        public int idnhacc;
        public frmDm_NhaCungCap_CapNhat()
        {
            InitializeComponent();
        }

        private void frmDm_NhaCungCap_CapNhat_Load(object sender, EventArgs e)
        {
            clsDM_NhaCungCap nhacc = new clsDM_NhaCungCap();
            DataTable dt = nhacc.NhaCungCap_SelectOne(idnhacc);
            if (dt.Rows.Count > 0)
            {
                txtTenDayDu.Text = dt.Rows[0]["TenDayDu"].ToString();
                txtTenVietTat.Text = dt.Rows[0]["TenVietTat"].ToString();
                txtTenTA.Text = dt.Rows[0]["TenTiengAnh"].ToString();
                txtDiaChi.Text = dt.Rows[0]["DiaChi"].ToString();
                txtSDT.Text = dt.Rows[0]["SoDienThoai"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtWeb.Text = dt.Rows[0]["Website"].ToString();
                txtSoDky.Text = dt.Rows[0]["SoDangKyKinhDoanh"].ToString();
                txtThue.Text = dt.Rows[0]["MaSoThue"].ToString();
                txtNganHang.Text = dt.Rows[0]["NganHang"].ToString();
                txtSTK.Text = dt.Rows[0]["SoTaiKhoan"].ToString();
                txtNguoiDD.Text = dt.Rows[0]["NguoiDaiDien"].ToString();
            }
            
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenDayDu.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên đầy đủ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDayDu.Focus();
                return;
            }
            clsDM_NhaCungCap nhacc = new clsDM_NhaCungCap();
            DataTable dt = nhacc.NhaCungCap_SelectOne(idnhacc);
            if (dt.Rows.Count > 0)
            {
                string maso = txtMaSo.Text;
                string sTenDayDu = txtTenDayDu.Text;
                string sTenVietTat = txtTenVietTat.Text;
                string sTenTiengAnh = txtTenTA.Text;
                string sMaSoThue = txtThue.Text;
                string sSoDangKyKinhDoanh = txtSoDky.Text;
                string sSoDienThoai = txtSDT.Text;
                string sEmail = txtEmail.Text;
                string sDiaChi = txtDiaChi.Text;
                string sSoTaiKhoan = txtSTK.Text;
                string sNganHang = txtNganHang.Text;
                string sWebsite = txtWeb.Text;
                string sNguoiDaiDien = txtNguoiDD.Text;
                string sNguoiSua = GlobalModuls.Global.glbUName;
                DateTime daNgaySua = GlobalModuls.Global.NgayLV();

                nhacc.CapNhat(idnhacc,maso, sTenDayDu, sTenVietTat, sTenTiengAnh, sMaSoThue, sSoDangKyKinhDoanh, sSoDienThoai,
                        sEmail, sDiaChi, sWebsite, sNguoiDaiDien, sSoTaiKhoan, sNganHang, sNguoiSua, daNgaySua);
            }

            new Alert().ShowSuccess("Lưu thành công");
            this.Close();
            
        }
    }
}
