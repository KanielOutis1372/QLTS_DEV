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
    public partial class frmThem_ChucNang : Form
    {
        public frmThem_ChucNang()
        {
            InitializeComponent();
        }

        private void frmThem_ChucNang_Load(object sender, EventArgs e)
        {

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenCN.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên chức năng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCN.Focus();
                return;
            }
            clsHD_SuDung huongdan = new clsHD_SuDung();
            huongdan.sTenChucNang = txtTenCN.Text;
            huongdan.Insert();

            new Alert().ShowSuccess("Thêm chức năng thành công");
            this.Close();
        }

        
    }
}
