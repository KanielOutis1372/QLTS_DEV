using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class frmLapKeHoach_InQRCodeThemMoi : Form
    {
        
        public frmLapKeHoach_InQRCodeThemMoi()
        {
            InitializeComponent();
            
        }

        private void frmLapKeHoach_InQRCodeThemMoi_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            cbbCNQuanLy.Properties.DataSource = dt;
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
          
        }

        
        private void btnLuu_Click(object sender, EventArgs e)
        {
           
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbCNQuanLy.Text))
            {
                MessageBox.Show("Thiếu thông tin: chi nhánh in mã", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbCNQuanLy.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtNguoiLayMa.Text))
            {
                MessageBox.Show("Thiếu thông tin: nhân viên in mã", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNguoiLayMa.Focus();
                return;
            }
            clsTaiSan cls = new clsTaiSan();
            try
            {
                string maChiNhanh_In = Convert.ToString(cbbCNQuanLy.EditValue);
                DateTime NgayLayMa = dtpNgayIn.Value;
                string NguoiLayMa = txtNguoiLayMa.Text;
                DateTime NgayTao = DateTime.Now;
                string GhiChu = txtGhiChu.Text;
                string NguoiTao = GlobalModuls.Global.glbUName;
                cls.LanInQR_Them(maChiNhanh_In, NgayLayMa, NguoiLayMa, NgayTao, GhiChu, NguoiTao);
                new Alert().ShowSuccess("Lưu thành công!!!");
            }
            catch
            {
                new Alert().ShowWarning("Lưu thất bại!!!");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
