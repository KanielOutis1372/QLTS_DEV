using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.TienIch
{
    public partial class frmCapNhatLoaiBieuMau : Form
    {
        public bool editing = false;
        public frmCapNhatLoaiBieuMau()
        {
            InitializeComponent();
        }

        private void frmCapNhatLoaiBieuMau_Load(object sender, EventArgs e)
        {

        }

        private void ucButton3_Click(object sender, EventArgs e)
        {
            editing = true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            editing = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            editing = false;
        }
        private void LockEdit()
        {
            btnCapNhat.Visible = btnHuy.Visible = btnLuu.Visible = false;
            btnCapNhat.Visible = btnCapNhat.Enabled = !editing;
            btnLuu.Visible = btnLuu.Enabled = btnHuy.Visible = btnHuy.Enabled = editing;
            fg.AllowEditing = editing;
        }
    }
}
