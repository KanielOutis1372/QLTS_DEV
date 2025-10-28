using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCao_SD_Tbi_ChiTiet : Form
    {
        public string machinhanh;
        public int idNhomTS;
        public DateTime tungay, denngay;
        public frmBaoCao_SD_Tbi_ChiTiet()
        {
            InitializeComponent();
            fg_hienco.AutoSizeRow(0);
            fg_dangSD.AutoSizeRow(0);
        }

        private void frmBaoCao_SD_Tbi_ChiTiet_Load(object sender, EventArgs e)
        {
            Load_fg_hienco();
            Load_fg_dangSD();
        }

        private void Load_fg_hienco()
        {
            Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
            DataTable dt = clsBC.BaoCaoSuDung_TaiSabHienCo(idNhomTS, machinhanh);
            fg_hienco.SetDataSource(dt, true);
            fg_hienco.AddSummaryRowAuto();
        }

        private void Load_fg_dangSD()
        {
            Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
            DataTable dt = clsBC.BaoCaoSuDung_TaiSanDangSD(idNhomTS, machinhanh);
            fg_dangSD.SetDataSource(dt, true);
            fg_dangSD.AddSummaryRowAuto();
        }

        

        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            Load_fg_hienco();
            Load_fg_dangSD();
            
        }
    }
}
