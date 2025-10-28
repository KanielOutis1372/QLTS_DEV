using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.TroGiup.HuongDan_SuDung
{
    public partial class frmThem_ChucNangCon : Form
    {
        public frmThem_ChucNangCon()
        {
            InitializeComponent();
        }

        private void frmThem_ChucNangCon_Load(object sender, EventArgs e)
        {
            clsHD_SuDung huongdan = new clsHD_SuDung();
            DataTable dt = huongdan.SelectAll();
            cbbChucNangCha.Properties.DataSource = dt;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChucNangCha.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chức năng cha", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChucNangCha.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTenCN.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên chức năng cong", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCN.Focus();
                return;
            }
            clsHD_SuDung_ChiTiet huongdan = new clsHD_SuDung_ChiTiet();
            huongdan.iID_ChucNang = Convert.ToInt32(cbbChucNangCha.EditValue);
            huongdan.sTenChucNang_Con = txtTenCN.Text;
            huongdan.Insert();

            new Alert().ShowSuccess("Thêm thành công");

            txtTenCN.Text = "";
        }

        private void frmThem_ChucNangCon_KeyUp(object sender, KeyEventArgs e)
        {
            
        }
    }
}
