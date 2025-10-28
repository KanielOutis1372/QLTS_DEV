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
    public partial class frmBaoCao_ThueMuonThietBi : Form
    {
        public frmBaoCao_ThueMuonThietBi()
        {
            InitializeComponent();
        }

        private void frmBaoCao_ThueMuonThietBi_Load(object sender, EventArgs e)
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            var data = cls.BaoCao_ThueMuonThietBi();
            fgTheoChiNhanh.SetDataSource(data, true);
            fgTheoChiNhanh.AddSummaryRowAuto();

            var data2 = cls.BaoCao_ThueMuonThietBi_TheoNhaCungCap();
            fgNhaCungCap.SetDataSource(data2, true);
            fgNhaCungCap.AddSummaryRowAuto();

        }

        private void fgTheoChiNhanh_DoubleClick(object sender, EventArgs e)
        {
            if (fgTheoChiNhanh.Row < 0)
            {
                MessageBox.Show("Hãy chọn chi nhánh cần xem");
                return;
            }
            string maCN = fgTheoChiNhanh.GetData(fgTheoChiNhanh.Row, "MaChiNhanh").ToString();
            frmBaoCao_ThueMuonTheoChiNhanh frm = new frmBaoCao_ThueMuonTheoChiNhanh();
            frm.maChiNhanh = maCN;
            frm.ShowDialog();
        }
    }
}
