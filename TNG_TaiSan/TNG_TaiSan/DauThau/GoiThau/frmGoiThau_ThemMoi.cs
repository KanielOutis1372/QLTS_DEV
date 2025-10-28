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
    public partial class frmGoiThau_ThemMoi : DevExpress.XtraEditors.XtraForm
    {
        public int idGoiThau = 0;
        public int iDLoaiTS = 0;
        public frmGoiThau_ThemMoi()
        {
            InitializeComponent();
        }

        private void frmGoiThau_ThemMoi_Load(object sender, EventArgs e)
        {
            var danhMuc = new clsDanhMucChung();
            lokTrangThai.Properties.DataSource = new clsDM_Append().DM_Chung_DanhSach("TrangThaiGoiThau");
            lokTrangThai.EditValue = 1;


            for (int i = DateTime.Now.Year; i >= 2020; i--)
            {
                cbbNam.Properties.Items.Add(i);
            }
            cbbNam.SelectedItem = DateTime.Now.Year;

            cbbLoaiTS.EditValue = iDLoaiTS;
            dateTG_PhatHanh.EditValue = (DateTime)DateTime.Now;
            dateTG_MoThau.EditValue = (DateTime)DateTime.Now;
            dateTG_DongThau.EditValue = (DateTime)DateTime.Now;
            Load_ccbLoaiTS();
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
            if (dtpTuNgay.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Áp dụng từ ngày", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTuNgay.Focus();
                return;
            }
            if (dtpDenNgay.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Áp dụng đến ngày", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDenNgay.Focus();
                return;
            }
            goiThau.sTenGoiThau = txtTenGoiThau.Text;
            goiThau.iNam = (int)cbbNam.EditValue;
            goiThau.iID_LoaiTaiSan = Convert.ToInt32( cbbLoaiTS.EditValue);
            goiThau.daThoiGianPhatHanh = (DateTime)dateTG_PhatHanh.EditValue;
            goiThau.daThoiGianMoThau = (DateTime)dateTG_MoThau.EditValue;
            goiThau.daThoiGianDongThau = (DateTime)dateTG_DongThau.EditValue;
            goiThau.iIddmTrangThai = (int)lokTrangThai.EditValue;
            goiThau.daNgayTao = DateTime.Now;
            goiThau.sNguoiTao = GlobalModuls.Global.glbUName;
            goiThau.daApDung_TuNgay = (DateTime)dtpTuNgay.EditValue;
            goiThau.daApDung_DenNgay = (DateTime)dtpDenNgay.EditValue;
            goiThau.iIddmTrangThai = 92;
            goiThau.Insert(); 
            this.DialogResult = DialogResult.OK;
            idGoiThau = (int)goiThau.iID;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        } 
    }
}