using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBC_ThietBi_DanhSachTBNhuCau : Form
    {
        private DataTable dt;
        private string m_MaChiNhanh, m_ID_LoaiMay;

        public frmBC_ThietBi_DanhSachTBNhuCau(DataTable dtSource, string MaChiNhanh, string ID_LoaiMay)
        {
            InitializeComponent();
            dt = dtSource;
            m_MaChiNhanh = MaChiNhanh;
            m_ID_LoaiMay = ID_LoaiMay;
        }

        private void frmBC_ThietBi_DanhSachTBNhuCau_Load(object sender, EventArgs e)
        {
            LoadFg();
        }

        private void LoadFg()
        {
            fg.BeginUpdate();

            var dv = new DataView(dt);
            dv.RowFilter = "1=1";
            if (m_MaChiNhanh != "" && m_MaChiNhanh != "0") dv.RowFilter += " AND MaChiNhanh = '" + m_MaChiNhanh + "'";
            if (m_ID_LoaiMay != "" && m_ID_LoaiMay != "0") dv.RowFilter += " AND ID_LoaiMay = " + m_ID_LoaiMay;
           
            fg.SetDataSource(dv.ToTable());

            fg.AddSummaryRowAuto();
            fg.AutoSizeRows();
            fg.EndUpdate();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            fg.Filter("MaHang", txtTimKiem.Text);
        }
        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
