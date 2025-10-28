using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.DonHang.HanMuc
{
    public partial class frmTyGiaDoLa : Form
    {
        public frmTyGiaDoLa()
        {
            InitializeComponent();
        }

        private void btnApDung_Click(object sender, EventArgs e)
        {
            var frm = new frmHanMucChiPhiPhuTung();
            frm.tygiadola = Convert.ToDecimal(txtTyGia.Text);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
