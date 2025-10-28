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
    public partial class frmSC_TayNgheGioi : Form
    {
        public frmSC_TayNgheGioi()
        {
            InitializeComponent();
            fg_1.AutoSizeRow(0);
            fg2.AutoSizeRow(0);
        }

        private void frmSC_TayNgheGioi_Load(object sender, EventArgs e)
        {
            Load_cbbNhomTS();
        }

        private void Load_cbbNhomTS() {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.HoiThiTayNghe();
            cbbNhomTaiSan1.Properties.DataSource = dt;

            cbbNhomTaiSan2.Properties.DataSource = dt;
        }

        private void Load_fg1() {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.XepHangTayNgheGioi(Convert.ToInt32(cbbNhomTaiSan1.EditValue));
            fg_1.SetDataSource(dt,true);
        }

        private void Load_fg2()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.XepHangTayNgheGioi(Convert.ToInt32(cbbNhomTaiSan2.EditValue));
            fg2.SetDataSource(dt, true);
        }

        private void cbbNhomTaiSan1_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg1();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg1();
        }

        private void cbbNhomTaiSan2_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg2();
        }

        private void btnLoadDL_2_Click(object sender, EventArgs e)
        {
            Load_fg2();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            frmSC_TayNgheGioi_BaoCao frm = new frmSC_TayNgheGioi_BaoCao();
            frm.ShowDialog();
        }

    }
}
