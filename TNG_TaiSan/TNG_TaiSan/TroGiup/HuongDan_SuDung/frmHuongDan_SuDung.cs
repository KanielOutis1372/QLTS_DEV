using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.TroGiup.HuongDan_SuDung;

namespace TNG_TaiSan.TroGiup.BoHuongDan
{
    public partial class frmHuongDan_SuDung : Form
    {
        public DataTable dtTreeCha, dtTreeCon;
        public frmHuongDan_SuDung()
        {
            InitializeComponent();
            thêmChứcNăngConToolStripMenuItem.KiemTraChucNangMN(264);
            //sửaThôngTinChứcNăngToolStripMenuItem.KiemTraChucNangMN(264);
            //xóaChứcNăngToolStripMenuItem.KiemTraChucNangMN(264);
            //thêmChứcNăngConToolStripMenuItem1.KiemTraChucNangMN(264);
            //sửaChứcNăngConToolStripMenuItem.KiemTraChucNangMN(264);
            //xoáChứcNăngConToolStripMenuItem.KiemTraChucNangMN(264);

        }

        private void frmBoHuongDan_Load(object sender, EventArgs e)
        {
            LoadTreeView();
        }

        #region Load tree view

        private void LoadTreeView()
        {
            clsHD_SuDung huongdan = new clsHD_SuDung();
            dtTreeCha = huongdan.SelectAll();
            foreach (DataRow row in dtTreeCha.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChucNang"].ToString();
                //node.Tag = row["ID"];
                dtTreeCon = huongdan.ChucNangCon(Convert.ToInt32(row["ID"]));
                foreach (DataRow rowcon in dtTreeCon.Rows)
                {
                    TreeNode nodecon = new TreeNode();
                    nodecon.Text = rowcon["TenChucNang_Con"].ToString();
                    nodecon.Tag = rowcon["ID"].ToString() ;
                    node.Nodes.Add(nodecon);
                }
                treeView1.Nodes.Add(node);
            }

        }

        private void Load_DuLieu()
        {

            treeView1.Nodes.Clear();
            LoadTreeView();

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

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Load_MoTa();

        }

        #endregion

        #region button
        private void thêmChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tảiLạiDữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
        }

        private void thêmChứcNăngConToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void sửaChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void xoáChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thêmChứcNăngChaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThem_ChucNang frmThem = new frmThem_ChucNang();
            frmThem.ShowDialog();
            Load_DuLieu();

        }

        private void sửaChắcNăngChaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(treeView1.SelectedNode.Tag);
            if (id < 0)
            {
                MessageBox.Show("Chọn chức năng bạn muốn sửa");
                return;
            }
            frmSua_ChucNang frmSua = new frmSua_ChucNang();
            frmSua.idchucnang = id;
            frmSua.ShowDialog();

            Load_DuLieu();
        }

        private void xoáChứcNăngChaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xoá??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsHD_SuDung huongdan = new clsHD_SuDung();
                huongdan.iID = Convert.ToInt32(treeView1.SelectedNode.Tag);
                huongdan.Delete();

                Load_DuLieu();
            }
        }

        private void thêmChứcNăngConToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmThem_ChucNangCon frm = new frmThem_ChucNangCon();
            frm.ShowDialog();

            Load_DuLieu();
        }

        private void sửaChứcNăngConToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(treeView1.SelectedNode.Tag);
            frmSua_ChucNangCon frm = new frmSua_ChucNangCon();
            frm.idchucnang = id;
            frm.ShowDialog();

            Load_DuLieu();
        }

        private void xoáChứcNăngConToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xoá??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsHD_SuDung_ChiTiet huongdan = new clsHD_SuDung_ChiTiet();
                huongdan.iID = Convert.ToInt32(treeView1.SelectedNode.Tag);
                huongdan.Delete();

                Load_DuLieu();
            }
        }

        private void thêmMôTảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode.Tag == null)
            {
                MessageBox.Show("Chọn chức năng con muốn thêm mô tả");
                return;
            }
            frmThem_MoTa frm = new frmThem_MoTa();
            frm.idchucnang_con = Convert.ToInt32(treeView1.SelectedNode.Tag);
            frm.ShowDialog();
        }

        private void sửaMôTảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSua_MoTa frm = new frmSua_MoTa();
            frm.idchucnang_con = Convert.ToInt32(treeView1.SelectedNode.Tag);
            frm.ShowDialog();
        }
        #endregion

        #region Load mo ta

        private void Load_MoTa()
        {

            clsHD_SuDung huongdan = new clsHD_SuDung();
            DataTable dt = huongdan.MoTa(Convert.ToInt32(treeView1.SelectedNode.Tag));
            if (dt.Rows.Count > 0)
            {
                txtMoTa.Text = dt.Rows[0]["MoTa"].ToString();
            }
        }

        #endregion

        #region Hien thi video YouTube
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            //webBrowser1.Navigate(txtTimKiem.Text);"https://www.youtube.com/embed/L6ZgzJKfERM"
            OnLoad(txtTimKiem.Text);
        }

        protected  void OnLoad(string url)
        { 
            var embed = "<html><head>" +
            "<meta http-equiv=\"X-UA-Compatible\" content=\"IE=Edge\"/>" +
            "</head><body>" +
            "<iframe width= 500 ;height=800  src=\"{0}\"" +
            "frameborder = \"0\" allow = \"autoplay; encrypted-media\" allowfullscreen></iframe>" +
            "</body></html>"; 
            this.webBrowser1.DocumentText = string.Format(embed, url);
        }

        #endregion

    }
}
