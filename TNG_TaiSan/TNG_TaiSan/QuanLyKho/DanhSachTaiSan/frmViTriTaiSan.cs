using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmViTriTaiSan : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable dtTreeCat = new DataTable();
        public frmViTriTaiSan()
        {

            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);

            //thêmChứcNăngConToolStripMenuItem.KiemTraChucNangMN(265);
            //sửaThôngTinChứcNăngToolStripMenuItem.KiemTraChucNangMN(265);
            //xóaChứcNăngToolStripMenuItem.KiemTraChucNangMN(265);
            fg.Cols.Frozen = fg.Cols["TenMay"].Index + 1;
        }

        private void frmViTriTaiSan_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 0;
        }
        public DataTable dtTreeCon;
        private void LoadTreeView()
        {
            clsViTri cls = new clsViTri();
            dtTreeCat = cls.DanhMucViTri_PhanQuyenTheoChiNhanh_v2(GlobalModuls.Global.glbUName, Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChiNhanh"].ToString() + "(" + row["tong"].ToString() + ")";
                node.Tag = row["MaChiNhanh"].ToString();
                dtTreeCon = cls.TenViTri_TheoMaChiNhanh_v2(row["MaChiNhanh"].ToString(), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
                foreach (DataRow rowcon in dtTreeCon.Rows)
                {
                    TreeNode nodecon = new TreeNode();
                    nodecon.Text = rowcon["TenViTri"].ToString() + "(" + rowcon["TongSoMay"].ToString() + ")";
                    nodecon.Tag = node.Tag + "-" + rowcon["ID"].ToString();
                    if (node.Tag.ToString() == "") continue;
                    node.Nodes.Add(nodecon);
                }
                treeView1.Nodes.Add(node);
            }
        }

        private void Load_DuLieu()
        {
            treeView1.Nodes.Clear();
            LoadTreeView();
            Functions.Fg_ClearAll(fg);
        }

        private void Load_fg(string maChiNhanh, int id)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsViTri vitri = new clsViTri();
            int idvitri = id;
            DataTable dt = vitri.DanhSachTaiSan_TheoViTri_v2_new(maChiNhanh, idvitri, Convert.ToInt32(cbbLoaiTaiSan.EditValue), 0, "");
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS", 2);
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                var sonam = fg.GetIntValue(i, "SoNamSD");
                if (sonam >= 11)
                {
                    CellStyle cs3 = fg.Styles.Add("Duyet2");
                    cs3.BackColor = Color.Red;
                    fg.SetCellStyle(i, fg.Cols["SoNamSD"].Index, cs3);
                }
                var trangthai = fg.GetIntValue(i, "iddmTrangThai");
                var tinhtrang = fg.GetIntValue(i, "iddmTinhTrang");
                if (tinhtrang == 158) // hong
                {
                    CellStyle cs3 = fg.Styles.Add("hong");
                    cs3.BackColor = Color.Yellow;
                    fg.SetCellStyle(i, fg.Cols["TinhTrang"].Index, cs3);
                }
                if (tinhtrang == 120) // kem
                {
                    CellStyle cs3 = fg.Styles.Add("kem");
                    cs3.BackColor = Color.Red;
                    fg.SetCellStyle(i, fg.Cols["TinhTrang"].Index, cs3);
                }
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
            //cột tổng cộng
            fg.AddSummaryRowAuto();
        }

        private void thêmChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null)
            {
                return;
            }
            var tag = treeView1.SelectedNode.Tag.ToString().Split('-');
            frmViTriTaiSan_ThemMoi frm = new frmViTriTaiSan_ThemMoi();
            frm.machinhanh = tag[0];
            frm.ShowDialog();
        }

        private void sửaThôngTinChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null)
            {
                return;
            }
            var tag = treeView1.SelectedNode.Tag.ToString().Split('-');
            int clickedId = Convert.ToInt32(tag[1]);
            frmViTriTaiSan_CapNhat frm = new frmViTriTaiSan_CapNhat();
            frm.idvitri = Convert.ToInt32(clickedId);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DuLieu();
                new Alert().ShowSuccess("Đã lưu thay đổi thành công.");

            }

        }

        private void xóaChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null)
            {
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var tag = treeView1.SelectedNode.Tag.ToString().Split('-');
                int clickedId = Convert.ToInt32(tag[1]);
                clsViTri vitri = new clsViTri();
                vitri.ViTri_Xoa(clickedId);
                new Alert().ShowSuccess("Đã xoá thay đổi thành công.");
                Load_DuLieu();
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var tag = e.Node.Tag.ToString().Split('-');
            string maChiNhanh = tag[0];
            int clickedId = 0;
            if (tag.Count() == 1)
            {
                Load_fg(maChiNhanh, clickedId);
            }
            if (tag.Count() == 2)
            {
                clickedId = Convert.ToInt32(tag[1]);
                Load_fg(maChiNhanh, clickedId);
            }
            //ClearBackColor(maChiNhanh, clickedId);
            //e.Node.BackColor = Color.Yellow;
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            ClearBackColor();
            e.Node.BackColor = Color.Yellow;
        }

        private void ClearBackColor()
        {
            TreeNodeCollection nodes = treeView1.Nodes;
            foreach (TreeNode n in nodes)
            {
                ClearRecursive(n);
            }
        }

        private void ClearRecursive(TreeNode treeNode)
        {
            foreach (TreeNode tn in treeNode.Nodes)
            {
                tn.BackColor = Color.White;
                tn.ForeColor = Color.Black;
                ClearRecursive(tn);
            }
        }

        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //}
            //frmCapNhatViTri_TaiSan frm = new frmCapNhatViTri_TaiSan();
            //frm.idTaiSan = fg.GetIntValue(fg.Row, "ID_TaiSan");
            //frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            //frm.idvitri = fg.GetIntValue(fg.Row, "ID_ViTri");
            //if (frm.ShowDialog() == DialogResult.OK)
            //{
            //    Load_fg("", 0);
            //}

        }

        private void tảiLạiDữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
        }

        private void treeView1_Click(object sender, EventArgs e)
        {

        }

        private void btnBaoCaoViTri_Click(object sender, EventArgs e)
        {
            BaoCao.frmBaoCaoViTri frm = new BaoCao.frmBaoCaoViTri();
            frm.ShowDialog();
        }

        private void btnSoMayTrongKho_Click(object sender, EventArgs e)
        {
            frmSoMayTrongKho_Main frm = new frmSoMayTrongKho_Main();
            frm.ShowDialog();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            LoadTreeView();
            Load_DuLieu();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
        }
    }
}
