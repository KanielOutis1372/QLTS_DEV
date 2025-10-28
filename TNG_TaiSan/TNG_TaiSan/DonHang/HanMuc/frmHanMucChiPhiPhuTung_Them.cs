using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
namespace TNG_TaiSan.DonHang.HanMuc
{
    public partial class frmHanMucChiPhiPhuTung_Them : Form
    { 
        public frmHanMucChiPhiPhuTung_Them()
        {
            InitializeComponent();
        } 

        private void frmHanMucChiPhi_Them_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh();
        }

        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;

            var dtnow = GlobalModuls.Global.NgayLV();
            spnNam.EditValue = dtnow.Year;
            spnThang.EditValue = dtnow.Month;
            spnTyLe.EditValue = 0.32;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbbChiNhanh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Mã chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanh.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(spnThang.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tháng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    spnThang.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(spnNam.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Năm", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    spnNam.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(spnDoanhSo.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Doanh số", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    spnDoanhSo.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(spnTyLe.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tỷ lệ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    spnTyLe.Focus();
                    return;
                }
                clsPT_HanMucChiPhi hanMuc = new clsPT_HanMucChiPhi();
                hanMuc.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                hanMuc.iThang = Convert.ToInt32(spnThang.EditValue);
                hanMuc.iNam = Convert.ToInt32(spnNam.EditValue);
                hanMuc.fDoanhSo = Convert.ToDouble(spnDoanhSo.Value);
                hanMuc.fTyLe = Convert.ToDouble(spnTyLe.Value);
                hanMuc.fHanMucChiPhi = hanMuc.fDoanhSo * hanMuc.fTyLe / 100;
                hanMuc.Insert();
                this.Close();
            }
            catch { }
        }
    }
}
