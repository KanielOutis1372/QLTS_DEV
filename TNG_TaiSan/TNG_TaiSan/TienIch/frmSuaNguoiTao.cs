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
    public partial class frmSuaNguoiTao : Form
    {
        public frmSuaNguoiTao()
        {
            InitializeComponent();
        }

        private void frmSuaNguoiTao_Load(object sender, EventArgs e)
        {
            Lock_Edit(true);
            Load_cbb_Data();
        }
        private void Lock_Edit(bool Block)
        {
            btnCapNhat.Visible = btnLuu.Visible = btnHuy.Visible = btnCapNhat.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;

            btnCapNhat.Visible = btnCapNhat.Enabled = Block;
            btnLuu.Visible = btnLuu.Enabled = btnHuy.Visible = btnHuy.Enabled = fg.AllowEditing = !Block;
        }
        private void Load_cbb_Data()
        {
            //chua lam
        }
        private void Load_fg()
        {
            //chua lam
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            Lock_Edit(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Lock_Edit(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Lock_Edit(true);
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed) return;
            fg[fg.Row, "IsEdit"] = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Load_fg();
            Lock_Edit(true);
        }
    }
}
