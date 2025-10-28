using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong.ThoiGianDinhMuc
{
    public partial class frmThem_TGBD_DinhMuc : Form
    {
        public int idLoaiTS, idnhomts = 0;
        public frmThem_TGBD_DinhMuc()
        {
            InitializeComponent();
        }

        private void frmThem_TGBD_DinhMuc_Load(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            cbbNhomTaiSan.Properties.DataSource = nhomTS.DanhSachTheoLoaiTS(idLoaiTS);
            cbbNhomTaiSan.Tag = 0;
            cbbNhomTaiSan.Tag = 1;
            cbbNhomTaiSan.EditValue = idnhomts;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbbNhomTaiSan.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin nhóm tài sản");
                cbbNhomTaiSan.Focus();
            }
            clsBD_ThoiGianDinhMuc model = new clsBD_ThoiGianDinhMuc();
            int iID_NhomTaiSan = (int)cbbNhomTaiSan.EditValue;
            int iThoiGian_Nam = Convert.ToInt32(spnSoNam.EditValue);
            int iThoiGian_Thang = Convert.ToInt32(spnSoThang.EditValue);
            int iThoiGian_Ngay = Convert.ToInt32(spnSoNgay.EditValue);
            string sNoiDung_BaoDuong = txtNoiDung.Text;
            model.ThemMoi(iID_NhomTaiSan, iThoiGian_Nam, iThoiGian_Thang, iThoiGian_Ngay, sNoiDung_BaoDuong);
            new Alert().ShowSuccess("Lưu thành công");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close(); 
        }
    }
}
