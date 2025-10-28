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
    public partial class frmSC_TayNgheGioi_BaoCao : Form
    {
        public frmSC_TayNgheGioi_BaoCao()
        {
            InitializeComponent();
        }

        private void frmSC_TayNgheGioi_BaoCao_Load(object sender, EventArgs e)
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.HoiThiTayNghe();
            cbbNhomTaiSan1.Properties.DataSource = dt;
            cbbNhomTaiSan1.EditValue = 65;

            cbbNhomTS2.Properties.DataSource = dt;
            cbbNhomTS2.EditValue = 47;

            cbbNhom3.Properties.DataSource = dt;
            cbbNhom3.EditValue = 8;

            cbbNhomTS4.Properties.DataSource = dt;
            cbbNhomTS4.EditValue = 66;

        }

        private void Load_fg_1()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.BaoCaoTayNghe(Convert.ToInt32(cbbNhomTaiSan1.EditValue));
            fg_1.SetDataSource(dt, true);
        }

        private void Load_fg_2()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.BaoCaoTayNghe(Convert.ToInt32(cbbNhomTS2.EditValue));
            fg2.SetDataSource(dt, true);
        }

        private void Load_fg_3()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.BaoCaoTayNghe(Convert.ToInt32(cbbNhom3.EditValue));
            fg3.SetDataSource(dt, true);
        }

        private void Load_fg_4()
        {
            clsSC_YeuCau cls = new clsSC_YeuCau();
            DataTable dt = cls.BaoCaoTayNghe(Convert.ToInt32(cbbNhomTS4.EditValue));
            fg4.SetDataSource(dt, true);
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_1();
            Load_fg_2();
            Load_fg_3();
            Load_fg_4();
        }

        private void cbbNhomTaiSan1_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_1();
        }

        private void cbbNhomTS2_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_2();
        }

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            Load_fg_2();
        }

        private void cbbNhom3_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_3();
        }

        private void btnLoad3_Click(object sender, EventArgs e)
        {
            Load_fg_3();
        }

        private void cbbNhomTS4_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_4();
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            Load_fg_4();
        }
    }
}
