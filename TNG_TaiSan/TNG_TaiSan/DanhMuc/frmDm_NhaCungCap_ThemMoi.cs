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
    public partial class frmDm_NhaCungCap_ThemMoi : Form
    {
        public frmDm_NhaCungCap_ThemMoi()
        {
            InitializeComponent();
        }

        private void frmDm_NhaCungCap_ThemMoi_Load(object sender, EventArgs e)
        {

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
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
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
            string sNguoiTao = GlobalModuls.Global.glbUName;
            DateTime daNgayTao = GlobalModuls.Global.NgayLV();

            cls.ThemMoi(maso, sTenDayDu, sTenVietTat, sTenTiengAnh, sMaSoThue, sSoDangKyKinhDoanh, sSoDienThoai,
                        sEmail, sDiaChi, sWebsite, sNguoiDaiDien, sSoTaiKhoan, sNganHang, sNguoiTao, daNgayTao);
            
            new Alert().ShowSuccess("Lưu thành công");
            this.Close();
        }
    }
}
