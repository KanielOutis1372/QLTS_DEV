using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_SuDungTBi_ChiTiet : Form
    {
        public string machinhanh;
        public DateTime tungay, denngay;
        public frmBaoCao_SuDungTBi_ChiTiet()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBaoCao_SuDungTBi_ChiTiet_Load(object sender, EventArgs e)
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCao_SuDungThietBi(machinhanh, tungay, denngay);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
