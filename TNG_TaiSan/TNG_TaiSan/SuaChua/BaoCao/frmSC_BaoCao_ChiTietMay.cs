using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.SuaChua.BaoCao
{
    public partial class frmSC_BaoCao_ChiTietMay : Form
    {
        public string Machinhanh;
        public int idChungLoaiTS;
        public DateTime tuNgay, denNgay;
        public frmSC_BaoCao_ChiTietMay()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmSC_BaoCao_ChiTietMay_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            clsBaoCaoSuaChua cls = new clsBaoCaoSuaChua();
            DataTable dt = cls.BaoCaoThucHienSuaChua_ChiTiet(Machinhanh, idChungLoaiTS, tuNgay, denNgay);
            fg.SetDataSource(dt, true);

            CellStyle cs0 = fg.Styles.Add("BOLD");
            cs0.BackColor = Color.Yellow;

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetDataDisplay(i, "TH_ThoiGianBatDau") == "")
                {
                    fg.Rows[i].Style = cs0;
                }
            }
            fg.AddSummaryRowAuto();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
