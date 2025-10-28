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
    public partial class frmSua_TGBD_DinhMuc : Form
    {
        public int ID_DinhMuc = 0;
        public frmSua_TGBD_DinhMuc()
        {
            InitializeComponent();
        }
        private void frmSua_TGBD_DinhMuc_Load(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            cbbNhomTaiSan.Properties.DataSource = nhomTS.DanhSachTheoLoaiTS(0);
            cbbNhomTaiSan.Tag = 0;
            cbbNhomTaiSan.Tag = 1;
            Load_ThongTin();
        }

        private void Load_ThongTin() {
            clsBD_ThoiGianDinhMuc dinhMuc = new clsBD_ThoiGianDinhMuc();
            DataTable dt = dinhMuc.SelectOne(ID_DinhMuc);
            if (dt.Rows.Count > 0)
            {
                cbbNhomTaiSan.EditValue = Convert.ToInt32( dt.Rows[0]["ID_NhomTaiSan"]);
                spnSoNam.EditValue = Convert.ToInt32(dt.Rows[0]["ThoiGian_Nam"]);
                spnSoThang.EditValue = Convert.ToInt32(dt.Rows[0]["ThoiGian_Thang"]);
                spnSoNgay.EditValue = Convert.ToInt32(dt.Rows[0]["ThoiGian_Ngay"]);
                txtNoiDung.Text = Convert.ToString(dt.Rows[0]["NoiDung_BaoDuong"]);
            }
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
            DataTable dt = model.ThoiGianDinhMuc_Update(ID_DinhMuc, iID_NhomTaiSan, iThoiGian_Nam, iThoiGian_Thang, iThoiGian_Ngay, sNoiDung_BaoDuong);
            this.DialogResult = DialogResult.OK;
            new Alert().ShowSuccess("Cập nhật thành công");
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
