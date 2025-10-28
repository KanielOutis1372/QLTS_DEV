using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using System.IO;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmChungLoai_Sua : Form
    {
        public int iD_ChungLoai = 0;
        public int m_idChungLoai = -1, m_idAnh = -1;
        public string m_idAnh1;
        string pathOfimg = "";

        public frmChungLoai_Sua()
        {
            InitializeComponent();
        }

        private void frmChungLoai_Sua_Load(object sender, EventArgs e)
        {
            Load_combobox();
            Load_ThongTinChungLoai();
        }

        private void Load_combobox()
        {
            cbbNhomTS.Properties.DataSource = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(0);
            cbbHangSanXuat.Properties.DataSource = new clsDM_HangSanXuat().DanhSach();
            clsDanhMucChung clsDVT = new clsDanhMucChung();
            DataTable dtDVT = clsDVT.DanhSachTheoNhom("DonViTinh");
            cbbDonViTinh.Properties.DataSource = dtDVT;
        }

        private void Load_ThongTinChungLoai()
        {
            clsDM_ChungLoaiTS chungLoai = new clsDM_ChungLoaiTS();
            DataTable dt = chungLoai.SelectOne(iD_ChungLoai);
            if (dt.Rows.Count > 0)
            {
                cbbNhomTS.EditValue = dt.Rows[0]["ID_NhomTaiSan"];
                txtTenTaiSan.Text = dt.Rows[0]["TenTaiSan"].ToString();
                txtKyHieu.Text = dt.Rows[0]["KyHieu"].ToString();
                cbbDonViTinh.Text = dt.Rows[0]["DonViTinh"].ToString();
                cbbHangSanXuat.EditValue = dt.Rows[0]["ID_HangSanXuat"];
                txtQuyCach.Text = dt.Rows[0]["QuiCach"].ToString();
                txtNam.Text = dt.Rows[0]["NamSanXuat"].ToString();
                var sudung = dt.Rows[0]["SuDung"];
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int stt = 0;
            if (string.IsNullOrWhiteSpace(cbbNhomTS.Text) || string.IsNullOrWhiteSpace(txtTenTaiSan.Text) || string.IsNullOrWhiteSpace(cbbDonViTinh.Text))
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
                cls.Update(iD_ChungLoai,iID_NhomTaiSan, iID_HangSanXuat, sKyHieu, sTenTaiSan, sDonViTinh
                          , sQuiCach, sGhiChu, sNguoiTao, daNgayTao, bTonTai, bSuDung, iNamSanXuat);
                // lưu ảnh
                //var clsa = new clsHeThong_Append();

                //if (imgChungLoai.Image == null)
                //{
                //    if (m_idAnh > 0)
                //    {
                //        clsa.Delete_HinhAnh_wChucNang(m_idAnh);
                //    }
                //}
                //else
                //{
                //    if (m_idAnh > 0)
                //    {
                //        clsa.Update_HinhAnh_wChucNang(m_idAnh, pathOfimg, "");
                //    }
                //    else
                //    {
                //        clsa.Insert_HinhAnh_wChucNang(Common.ChucNang.DM_ChungLoaiTaiSan.ToString(), cls.iID_ChungLoaiTS.Value, "", pathOfimg, "");
                //    }
                //}

            }
            new Alert().ShowSuccess("Cập nhật thành công");
            this.Close();

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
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

        
    }
}
