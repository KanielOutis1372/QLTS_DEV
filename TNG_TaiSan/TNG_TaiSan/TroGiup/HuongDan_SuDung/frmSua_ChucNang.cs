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
    public partial class frmSua_ChucNang : Form
    {
        public int idchucnang = 0;
        public frmSua_ChucNang()
        {
            InitializeComponent();
        }

        private void frmSua_ChucNang_Load(object sender, EventArgs e)
        {
            clsHD_SuDung huongdan = new clsHD_SuDung();
            huongdan.iID = idchucnang;
            huongdan.SelectOne();

            txtTenCN.Text = huongdan.sTenChucNang.Value;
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
            huongdan.iID = idchucnang;
            DataTable dt = huongdan.SelectOne();
            if (dt.Rows.Count > 0)
            {
                huongdan.sTenChucNang = txtTenCN.Text;
                huongdan.Update();
            }
            
            new Alert().ShowSuccess("Sửa chức năng thành công");
            this.Close();
        }

        
    }
}
