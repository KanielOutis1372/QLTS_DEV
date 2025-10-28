using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.DanhSachTaiSan;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmSoMayTrongKho : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public string machinhanh;
        DataTable dtTreeCon;
        public frmSoMayTrongKho()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);
            fg.AutoSizeRow(0);
        }

        private void frmSoMayTrongKho_Load(object sender, EventArgs e)
        {
            LoadTreeView();
        }
        
        private void LoadTreeView()
        {
            clsViTri cls = new clsViTri();
            dtTreeCon = cls.SoLuongNhomTaiSanTrongKho(machinhanh);
            foreach (DataRow rowcon in dtTreeCon.Rows)
            {
                TreeNode nodecon = new TreeNode();
                nodecon.Text = rowcon["TenNhomTS"].ToString() + "(" + rowcon["TongSL"].ToString() + ")";
                nodecon.Tag = rowcon["ID_NhomTaiSan"];
                treeView1.Nodes.Add(nodecon);
            }
        }

        private void Load_fg() {
            clsViTri vitri = new clsViTri();
            var id = treeView1.SelectedNode.Tag;
            DataTable dt = vitri.DanhSachChungLoai_ThuocNhomTaiSan(Convert.ToInt32( id), machinhanh);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.AutoSizeRows();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Load_fg();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row > 0)
            {
                frmSoMayTrongKho_ChiTietChungLoai frm = new frmSoMayTrongKho_ChiTietChungLoai();
                frm.idtaisan = fg.GetIntValue(fg.Row, "ID_TaiSan");
                frm.ShowDialog();
            }
        }
    }
}

