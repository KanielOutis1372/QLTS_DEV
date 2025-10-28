using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.SuaChua.BaoCao
{
    public partial class frmSC_BaoCao_TheoNhomTS : Form
    {
        public frmSC_BaoCao_TheoNhomTS()
        {
            InitializeComponent();
        }

        private void frmSC_BaoCao_TheoNhomTS_Load(object sender, EventArgs e)
        {

        }

        private void dtpTuNgay_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
        private void Load_fg()
        {
            if (dtpTuNgay.EditValue == null || dtpDenNgay.EditValue == null || cbbChiNhanh.EditValue == null)
                return;

        }
    }
}
