using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmSC_CapNhatYeuCau : Form
    {
        public long idYeuCau = 0;
        public frmSC_CapNhatYeuCau()
        {
            InitializeComponent();
        }

        private void frmSC_CapNhatYeuCau_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;

            Load_ThongTin();
        }

        private void Load_ThongTin()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dtyc = cls.SC_YeuCau_SelectOne(idYeuCau);
            if (dtyc.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = dtyc.Rows[0]["MaChiNhanh"].ToString();
                cbbViTri.EditValue = dtyc.Rows[0]["ID_ViTri"];
                cbbNhanVien.EditValue = dtyc.Rows[0]["NhanVienYeuCau"];
                dateThoiGian.EditValue = dtyc.Rows[0]["ThoiGianYeuCau"];
                txtMoTaLoi.Text = dtyc.Rows[0]["MoTaLoi"].ToString();
                cbbTaiSan.EditValue = dtyc.Rows[0]["ID_TaiSan"];
            }
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //Get vị trí
            if (cbbChiNhanh.EditValue == null) return;
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.ViTriTaiSan_byChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbViTri.Properties.DataSource = dt;
            cbbViTri.Tag = 0;
            cbbViTri.Tag = 1;

            //Get nhân viên
            clsDanhMucChung chung = new clsDanhMucChung();
            DataTable dtChung = chung.DanhSachNhanVien_TheoMaChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbNhanVien.Properties.DataSource = dtChung;
            cbbNhanVien.Tag = 0;
            cbbNhanVien.Tag = 1;

            //Get tài sản
            clsTaiSan taiSan = new clsTaiSan();
            DataTable dtTaiSan = taiSan.TaiSanChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbTaiSan.Properties.DataSource = dtTaiSan;
            cbbTaiSan.Tag = 0;
            cbbTaiSan.Tag = 1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {


                var model = new clsSC_YeuCau();
                if (string.IsNullOrEmpty(cbbChiNhanh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanh.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbViTri.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Bộ phận", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbViTri.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbNhanVien.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Nhân viên", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbNhanVien.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(dateThoiGian.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Thời gian", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dateThoiGian.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbTaiSan.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tài sản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbTaiSan.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtMoTaLoi.Text))
                {
                    MessageBox.Show("Thiếu thông tin: @sMoTaLoi", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMoTaLoi.Focus();
                    return;
                }
                string sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
                int iID_ViTri = Convert.ToInt32(cbbViTri.EditValue);
                string sNhanVienYeuCau = cbbNhanVien.EditValue.ToString();
                DateTime daThoiGianYeuCau = Convert.ToDateTime(dateThoiGian.EditValue);
                string sMoTaLoi = txtMoTaLoi.Text;
                model.SC_YeuCau_Update(idYeuCau, sMaChiNhanh, iID_ViTri, sNhanVienYeuCau, daThoiGianYeuCau, sMoTaLoi);
                new Alert().ShowSuccess("Cập nhật thành công!!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new Alert().ShowWarning("Cập nhật thất bại!!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
