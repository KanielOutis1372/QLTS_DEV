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
    public partial class frmChungLoaiTS_them : Form
    {
        int m_idAnh = -1, m_idChungLoai = -1;
        string pathOfimg = "";
        int idLoaiTS = 0;
        public frmChungLoaiTS_them()
        {
            InitializeComponent();
        }

        #region LOAD DATA
        private void frmChungLoaiTS_them_Load(object sender, EventArgs e)
        {
            cbbNhomTS.Properties.DataSource = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(idLoaiTS); 
            cbbHangSanXuat.Properties.DataSource = new clsDM_HangSanXuat().DanhSach();
            clsDanhMucChung clsDVT = new clsDanhMucChung();
            DataTable dtDVT = clsDVT.DanhSachTheoNhom("DonViTinh");
            cbbDonViTinh.Properties.DataSource = dtDVT;
            ckSuDung.Checked = true;
        }
        #endregion

        #region button
        private void btnLuu_Click(object sender, EventArgs e)
        {
            int stt = 0;
            if (cbbNhomTS.EditValue == null && string.IsNullOrWhiteSpace(txtTenTaiSan.Text) && cbbDonViTinh.EditValue == null)
            {
                MessageBox.Show("Hãy điền đầy đủ thông tin vào các mục có dấu *", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
                int iID_NhomTaiSan = Convert.ToInt32(cbbNhomTS.EditValue);
                int iID_HangSanXuat = string.IsNullOrWhiteSpace(cbbHangSanXuat.Text) ? -1 : Convert.ToInt32(cbbHangSanXuat.EditValue);
                string sKyHieu = txtKyHieu.Text.Trim();
                string sTenTaiSan = txtTenTaiSan.Text.Trim();
                string sDonViTinh = cbbDonViTinh.Text;
                string sQuiCach = txtQuyCach.Text.Trim();
                string sGhiChu = txtGhiChu.Text;
                string sNguoiTao = GlobalModuls.Global.glbUName;
                DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                bool bTonTai = true;
                bool bSuDung = ckSuDung.Checked;
                int iNamSanXuat = string.IsNullOrWhiteSpace(txtNam.Text) ? -1 : Convert.ToInt32(txtNam.Text);
                DataTable dt = cls.ThemMoi(iID_NhomTaiSan, iID_HangSanXuat, sKyHieu, sTenTaiSan, sDonViTinh
                          , sQuiCach, sGhiChu, sNguoiTao, daNgayTao, bTonTai, bSuDung, iNamSanXuat);
                #region lưu ảnh
                //if (dt.Rows.Count > 0)
                //{
                //    int id_ChungLoai = Convert.ToInt32(dt.Rows[0]["New_id"]);
                //    var clsa = new clsHeThong_Append();
                //    if (imgChungLoai.Image == null)
                //    {
                //        if (m_idAnh > 0)
                //        {
                //            clsa.Delete_HinhAnh_wChucNang(m_idAnh);
                //        }
                //    }
                //    else
                //    {
                //        if (m_idAnh > 0)
                //        {
                //            clsa.Update_HinhAnh_wChucNang(m_idAnh, pathOfimg, "");
                //        }
                //        else
                //        {
                //            clsa.Insert_HinhAnh_wChucNang(Common.ChucNang.DM_ChungLoaiTaiSan.ToString(), id_ChungLoai, "", pathOfimg, "");
                //        }
                //    }
                //}
                #endregion
            }
            new Alert().ShowSuccess("Thêm mới thành công");
        }
        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog of = new OpenFileDialog();
            of.Multiselect = false;
            of.Filter = "Image Files (*.bmp;*.jpg;*.jpeg,*.png)|*.BMP;*.JPG;*.JPEG;*.PNG";
            if (of.ShowDialog() == DialogResult.OK)
            {
                byte[] imageArray = System.IO.File.ReadAllBytes(of.FileName);
                pathOfimg = Convert.ToBase64String(imageArray);
                imgChungLoai.ImageLocation = of.FileName;
            }
        }
        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            imgChungLoai.Image = null;
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChungLoaiTS_them_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        private void txtNam_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép phím số và phím điều khiển (như Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Chặn không cho nhập
            }
        }
    }
}
