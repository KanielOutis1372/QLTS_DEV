using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmGoiThau_CapNhat : DevExpress.XtraEditors.XtraForm
    {
        public int idGoiThau = 0;
        public byte trangThai;
        public frmGoiThau_CapNhat()
        {
            InitializeComponent();
        }
        private void frmGoiThau_CapNhat_Load(object sender, EventArgs e)
        {
            var goiThau = new clsDT_GoiThau();
            goiThau.iID = idGoiThau;
            DataTable dt =  goiThau.SelectOne();

            this.Text += "Cập nhật : " + dt.Rows[0]["TenGoiThau"].ToString();

            var danhMuc = new clsDanhMucChung();
            lokTrangThai.Properties.DataSource = new clsDM_Append().DM_Chung_DanhSach("TrangThaiGoiThau");
            lokTrangThai.EditValue = goiThau.iIddmTrangThai;

            for (int i = DateTime.Now.Year; i >= 2020; i--)
            {
                cbbNam.Properties.Items.Add(i);
            }
            cbbNam.SelectedItem = (int)goiThau.iNam;
            Load_ccbLoaiTS();

            txtTenGoiThau.Text = goiThau.sTenGoiThau.ToString();
            cbbLoaiTS.EditValue = dt.Rows[0]["ID_LoaiTaiSan"];
            dateTG_PhatHanh.EditValue = (DateTime)goiThau.daThoiGianPhatHanh;
            dateTG_MoThau.EditValue = (DateTime)goiThau.daThoiGianMoThau;
            dateTG_DongThau.EditValue = (DateTime)goiThau.daThoiGianDongThau;
            lokTrangThai.EditValue = (int)goiThau.iIddmTrangThai;
             
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTS.Properties.DataSource = dtTS;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            var goiThau = new clsDT_GoiThau();
            if (string.IsNullOrEmpty(txtTenGoiThau.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên gói thầu", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenGoiThau.Focus();
                return;
            }
            if (dateTG_PhatHanh.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Thời gian phát hành", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTG_PhatHanh.Focus();
                return;
            }
            if (dateTG_MoThau.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Thời gian mở thầu", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTG_MoThau.Focus();
                return;
            }
            if (dateTG_DongThau.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Thời gian đóng thầu", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTG_DongThau.Focus();
                return;
            }
            goiThau.iID = idGoiThau;
            goiThau.sTenGoiThau = txtTenGoiThau.Text;
            goiThau.iNam = (int)cbbNam.EditValue;
            goiThau.daThoiGianPhatHanh = (DateTime)dateTG_PhatHanh.EditValue;
            goiThau.daThoiGianMoThau = (DateTime)dateTG_MoThau.EditValue;
            goiThau.daThoiGianDongThau = (DateTime)dateTG_DongThau.EditValue;
            goiThau.iIddmTrangThai = (int)lokTrangThai.EditValue;
            goiThau.iID_LoaiTaiSan = Convert.ToInt32( cbbLoaiTS.EditValue);
            goiThau.daNgayTao = DateTime.Now;
            goiThau.sNguoiTao = GlobalModuls.Global.glbUName; 
            goiThau.Update();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}