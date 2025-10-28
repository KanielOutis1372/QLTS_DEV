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
    public partial class frmBaoCaoViTri_ChiTietMayChuaQuet : Form
    {
        public string machinhanh;
        public int idLoaiTS;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmBaoCaoViTri_ChiTietMayChuaQuet()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
            fg.AutoSizeRow(0);
        }

        private void frmBaoCaoViTri_ChiTietMayChuaQuet_Load(object sender, EventArgs e)
        {
            clsViTri cls = new clsViTri();
            DataTable dt = cls.BaoCaoViTri_DanhSachMMTBChuaQuet(machinhanh, idLoaiTS);
            fg.SetDataSource(dt,true);
        }
    }
}
