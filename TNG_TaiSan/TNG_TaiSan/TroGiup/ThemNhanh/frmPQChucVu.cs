using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.TroGiup.ThemNhanh
{
    public partial class frmPQChucVu : Form
    {
        DataRow[] dr;
        DataTable dtallByUser = new DataTable();
        public frmPQChucVu()
        {
            InitializeComponent();
        }

        private void frmPQChucVu_Load(object sender, EventArgs e)
        {
            clsHeThong_Append HT = new clsHeThong_Append();
            cbbChucVu.Properties.DataSource = HT.DanhSachChucVu();

            TreeNode node2 = null;
            treeView2.Nodes.Clear();
            Addtreenode(node2, null, treeView2, 2);
        }
        private void Addtreenode(TreeNode parentNode, string parent, TreeView tree, int tv)
        {
            clsPQ_ChucNang cls2 = new clsPQ_ChucNang();
            DataTable dtTreeCat = cls2.GetAll();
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

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbbChucVu.EditValue == "")
            {
                MessageBox.Show("Mời chọn chức vụ");
                return;
            }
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
                        HT.ThemNhanVienChoChucNang(Convert.ToInt32(item.Tag), Convert.ToString(cbbChucVu.EditValue));
                        thaydoi = true;
                    }
                }
                bool test = item.Checked;
                
            }
            try
            {
                if (thaydoi)
                {
                    new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                    //LoadDaPhanQuyen(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString());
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

        private void LookupChecks(TreeNodeCollection nodes, List<TreeNode> list)
        {
            foreach (TreeNode node in nodes)
            {
                list.Add(node);

                LookupChecks(node.Nodes, list);
            }
        }
    }
}
