using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.PhanQuyen
{
    public partial class frmPQ_chucvu : HeThong.FormBaseTNG
    {
        int clickedId = 0;
        DataRow[] dr;
        string maNVCu = "";
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable dtallByUser = new DataTable();
        DataTable dtTreeCat = new DataTable();
        public frmPQ_chucvu()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenChucVu);
            //btnLuu.KiemTraChucNang(364);
        }

        private void frmPQ_chucvu_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg()
        {
            clsDM_ChucVu_Append cls = new clsDM_ChucVu_Append();
            DataTable dt = cls.DanhSachChucVuTheoHeThong();
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
            treeView2.Nodes.Clear();
        }

        private void fg_AfterRowChange(object sender, C1.Win.C1FlexGrid.RangeEventArgs e)
        {
            if (fg.Row >= fg.Rows.Fixed)
            {
                LoadDaPhanQuyen(fg.GetDataDisplay(fg.Row, "MaChucVu").ToString());
            }
        }

        private void LookupChecks(TreeNodeCollection nodes, List<TreeNode> list)
        {
            foreach (TreeNode node in nodes)
            {
                list.Add(node);

                LookupChecks(node.Nodes, list);
            }
        }

        private void fg_Loaddata(int TreenodeTag)
        {
            var cls = new clsPQ_PhanQuyen();
            DataTable dt = cls.SelectAllWithThongTinNhanVien(TreenodeTag);
            fg.SetDataSource(dt, true);
        }

        private void LoadDaPhanQuyen(string maCV)
        {
            maNVCu = maCV;
            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
            dtallByUser = cls.GetDaPhanQuyen_ChucNang_ByMaChucVu(maCV);

            clsPQ_ChucNang cls2 = new clsPQ_ChucNang();
            dtTreeCat = cls2.GetAll();

            TreeNode node2 = null;
            treeView2.Nodes.Clear();
            Addtreenode(node2, null, treeView2, 2);
        }

        private void Addtreenode(TreeNode parentNode, string parent, TreeView tree, int tv)
        {
            if (parent != null)
            {
                //lay cac ban ghi co idCapCha = parent
                dr = dtTreeCat.Select("idCapCha = " + parent);
            }

            else
            {
                //lay cac ban ghi co level = 1 lam node goc
                dr = dtTreeCat.Select("Level = 1");
            }
            foreach (DataRow dtr in dr)
            {
                TreeNode node = new TreeNode();
                node.Text = dtr["TenChucNang"].ToString();
                string childnode = dtr["ID"].ToString();

                if (parentNode == null || String.IsNullOrEmpty(parent))
                {
                    Addtreenode(node, childnode, tree, tv);
                    tree.Nodes.Add(node);
                    node.Tag = dtr["ID"].ToString();
                    if (tv == 2)
                    {
                        foreach (DataRow dr2 in dtallByUser.Rows)
                        {
                            if (Convert.ToInt32(node.Tag) == Convert.ToInt32(dr2["ID"]))
                            {
                                node.Checked = true;
                            }
                        }
                    }
                }
                else
                {
                    Addtreenode(node, childnode, tree, tv);
                    parentNode.Nodes.Add(node);
                    node.Tag = dtr["ID"].ToString();
                    if (tv == 2)
                    {
                        foreach (DataRow dr2 in dtallByUser.Rows)
                        {
                            if (Convert.ToInt32(node.Tag) == Convert.ToInt32(dr2["ID"]))
                            {
                                node.Checked = true;
                            }
                        }
                    }
                }
            }
            //tree.ExpandAll();
        }

        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            foreach (TreeNode node in treeNode.Nodes)
            {
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    // If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                    this.CheckAllChildNodes(node, nodeChecked);
                }
            }
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            var list = new List<TreeNode>();
            LookupChecks(treeView2.Nodes, list);
            bool thaydoi = false;
            foreach (TreeNode item in list)
            {
                bool check = false;
                if (item.Checked)
                {
                    foreach (DataRow dr2 in dtallByUser.Rows)
                    {
                        if (Convert.ToInt32(item.Tag) == Convert.ToInt32(dr2["ID"].ToString()))
                        {
                            check = true;
                        }
                    }
                    if (!check)
                    {
                        clsHeThong_Append HT = new clsHeThong_Append();
                        int iIdChucNang = Convert.ToInt32(item.Tag);
                        string sMaChucVu = fg.GetDataDisplay(fg.Row, "MaChucVu").ToString();
                        HT.ThemNhanVienChoChucNang(iIdChucNang, sMaChucVu);
                        thaydoi = true;
                    }
                }
                bool test = item.Checked;
                if (!item.Checked)
                {
                    foreach (DataRow dr2 in dtallByUser.Rows)
                    {
                        if (Convert.ToInt32(item.Tag) == Convert.ToInt32(dr2["ID"].ToString()))
                        {
                            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
                            int iIdChucNang = Convert.ToInt32(item.Tag);
                            string sMaChucVu = fg.GetDataDisplay(fg.Row, "MaChucVu").ToString();
                            clsDM_ChucVu_Append chucvu = new clsDM_ChucVu_Append();
                            DataTable dtCV = chucvu.DanhSacPQTheoChucVu(sMaChucVu);
                            if (dtCV.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dtCV.Rows)
                                {
                                    string sMaNhanVien = dr["maNhanVien"].ToString();
                                    cls.Xoa(iIdChucNang, sMaNhanVien);
                                }
                            }
                            thaydoi = true;
                        }
                    }
                }
            }
            try
            {
                if (thaydoi)
                {
                    new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                    LoadDaPhanQuyen(fg.GetDataDisplay(fg.Row, "MaChucVu").ToString());
                }
                else
                    new Alert().ShowWarning("Không có thay đổi.");
            }
            catch
            {
                new Alert().ShowWarning("Đã xảy ra lỗi, không thể lưu.");
            }
        }

        private void treeView2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Select the clicked node
                treeView2.SelectedNode = treeView2.GetNodeAt(e.X, e.Y);

            }
        }

        private void treeView2_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // The code only executes if the user caused the checked state to change.
            if (e.Action != TreeViewAction.Unknown)
            {
                if (e.Node.Nodes.Count > 0)
                {
                    /* Calls the CheckAllChildNodes method, passing in the current 
                    Checked value of the TreeNode whose checked state changed. */
                    this.CheckAllChildNodes(e.Node, e.Node.Checked);
                }
            }
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }
    }
}
