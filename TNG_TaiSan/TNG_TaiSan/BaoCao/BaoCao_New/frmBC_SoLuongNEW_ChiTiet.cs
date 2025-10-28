using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_SoLuongNEW_ChiTiet : Form
    {
        public string MaChiNhanh ;
        public int idLoaiTaiSan = 0;
        public frmBC_SoLuongNEW_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmBC_SoLuongNEW_ChiTiet_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_ChoDonViNgoaiMuon(MaChiNhanh, idLoaiTaiSan);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.AutoSizeRows();
        }

        private void Load_fgCT() {
            if (fg.Row < 0)
            {
                return;
            }
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_ChoDonViNgoaiMuon_ChiTiet(MaChiNhanh, idLoaiTaiSan, fg.GetIntValue(fg.Row, "ID_DonViNgoai_TT"));
            fg_CT.SetDataSource(dt, true);
            fg_CT.AddSummaryRowAuto();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fgCT();
        }
    }
}
