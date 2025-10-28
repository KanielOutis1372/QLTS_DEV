using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc.NhanSuCoDien
{
    public partial class frmNhanSu_CoDien_Sua : Form
    {
        public int idnhansu = 0;
        public frmNhanSu_CoDien_Sua()
        {
            InitializeComponent();
        }

        private void frmNhanSu_CoDien_Sua_Load(object sender, EventArgs e)
        {
            //clsHeThong_Append cls = new clsHeThong_Append();
            //DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dt;

            Load_ThongTin();
        }

        private void Load_ThongTin() {
            clsDM_NhanSuCoDien codien = new clsDM_NhanSuCoDien();
            DataTable dt = codien.DM_NhanSuCoDien_SelectOne(idnhansu);
            if (dt.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"].ToString();
                cbbNhanVien.EditValue = dt.Rows[0]["MaNS"].ToString();
                txtSDT.Text = dt.Rows[0]["SDT"].ToString();
                Check_Hoatdong.Checked = Convert.ToBoolean( dt.Rows[0]["IsHoatDong"]);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_NhanSuCoDien codien = new clsDM_NhanSuCoDien();
            DataTable dt = codien.DanhSachNhanSu(Convert.ToString(cbbChiNhanh.EditValue));
            cbbNhanVien.Properties.DataSource = dt;
            cbbNhanVien.EditValue = null;
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbNhanVien.Text))
            {
                MessageBox.Show("Thiếu thông tin: Họ tên", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhanVien.Focus();
                return;
            }

            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }

            if (string.IsNullOrEmpty(Check_Hoatdong.Text))
            {
                MessageBox.Show("Thiếu thông tin: Hoạt động", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Check_Hoatdong.Focus();
                return;
            }
            clsDM_NhanSuCoDien nhansu = new clsDM_NhanSuCoDien();
            DataTable dt = nhansu.DM_NhanSuCoDien_SelectOne(idnhansu);
            if (dt.Rows.Count > 0)
            {
                string sMaNS = Convert.ToString(cbbNhanVien.EditValue);
                string sHoTen = cbbNhanVien.Text;
                string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                string sSDT = Convert.ToString(txtSDT.Text);
                bool bIsHoatDong = Check_Hoatdong.Checked;
                nhansu.DM_NhanSuCoDien_Update(idnhansu, sMaNS, sHoTen, sMaChiNhanh, sSDT, bIsHoatDong);
                new Alert().ShowSuccess("Cập nhật thành công");
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
