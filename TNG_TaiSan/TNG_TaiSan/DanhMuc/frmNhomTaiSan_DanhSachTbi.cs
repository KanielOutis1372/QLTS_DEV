using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmNhomTaiSan_DanhSachTbi : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public int idNhomTS;
        public frmNhomTaiSan_DanhSachTbi()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
        }

        private void frmNhomTaiSan_DanhSachTbi_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.DanhSachTaiSanTheoNhom(idNhomTS);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
