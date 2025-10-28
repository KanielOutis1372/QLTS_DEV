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
    public partial class frmBaoCao_LuanChuyenThietBi_DieuChuyen : Form
    {
        public string maChiNhanhGui;
        public string maChiNhanhNhan;
        public int Xuat;
        public frmBaoCao_LuanChuyenThietBi_DieuChuyen()
        {
            InitializeComponent();
        }

        private void frmBaoCao_LuanChuyenThietBi_DieuChuyen_Load(object sender, EventArgs e)
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            if (Xuat == 0)
            {
                DataTable data2 = clsBaoCao.ThietBiDieuChuyen_DonVi_QL(maChiNhanhGui, maChiNhanhNhan);
                fg.SetDataSource(data2, true);
            }
            else
            {
                DataTable data3 = clsBaoCao.ThietBiDieuChuyen_DonVi_QL_Xuat(maChiNhanhGui, maChiNhanhNhan);
                fg.SetDataSource(data3, true);
            }

            fg.AddSummaryRowAuto();
        }
    }
}
