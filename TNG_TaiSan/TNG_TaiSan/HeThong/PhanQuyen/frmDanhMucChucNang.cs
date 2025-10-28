using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TNG_TaiSan.PhanQuyen;
using System.IO;
using System.Data.OleDb;
using TNG_TaiSan.TroGiup.ThemNhanh;
//using TNG_TaiSan.HeThong.PhanQuyen.ChucNangBoSung;
//using TNG_TaiSan.HeThong.PhanQuyen;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucChucNang : Form
    {
        int clickedId = 0;
        DataRow[] dr;
        string maNVCu = "";
        DataTable dtTreeCat = new DataTable();
        DataTable dtall = new DataTable();
        DataTable dtallByUser = new DataTable();
        public frmDanhMucChucNang()
        {
            InitializeComponent();
        }

        private void frmDanhMucChucNang_Load(object sender, EventArgs e)
        {
            LoadData();
            treeView1.Font = new Font("Arial", 10);
            //treeView2.Font = new Font("Arial", 10);
        }

        private void LoadData()
        {
            clsPQ_ChucNang cls = new clsPQ_ChucNang();
            dtall = dtTreeCat = cls.GetAll();
            TreeNode node1 = null;
            treeView1.Nodes.Clear();
            Addtreenode(node1, null, treeView1, 1);
        }

        private void fg_Loaddata(int TreenodeTag)
        {
            var cls = new clsPQ_PhanQuyen();
            DataTable dt = cls.SelectAllWithThongTinNhanVien(TreenodeTag);
            fg_nhanvien.SetDataSource(dt, true);
            fg_nhanvien.AllowEditing = false;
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
                node.Text = dtr["TenChucNang"].ToString() + " (" + dtr["ID"].ToString() + ")";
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
        }

        private void treeView1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Select the clicked node
                treeView1.SelectedNode = treeView1.GetNodeAt(e.X, e.Y);

                if (treeView1.SelectedNode != null)
                {
                    contextMenuStrip1.Show(treeView1, e.Location);
                }
            }
        }

        private void thêmChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                DataRow[] dr = dtall.Select("ID = " + clickedId.ToString());
                DataRow row = dr[0];
                if (Convert.ToInt32(row["Level"]) == 3)
                {
                    MessageBox.Show("Đây là mục chức năng nhỏ nhất, không thể thêm chức năng con.", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    var them = new DanhMuc.frmDanhMucChucNang_ChiTiet();
                    them.levelCha = Convert.ToInt32(row["Level"]);
                    them.iIDCapCha = Convert.ToInt32(row["ID"]);
                    if (them.ShowDialog() == DialogResult.OK)
                    {
                        new Alert().ShowSuccess("Đã thêm mới thành công");
                        LoadData();
                    }
                }
            }
        }

        private void sửaThôngTinChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var them = new DanhMuc.frmDanhMucChucNang_ChiTiet();
            them.iIDChucNang = Convert.ToInt32(treeView1.SelectedNode.Tag);
            if (them.ShowDialog() == DialogResult.OK)
            {
                new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                LoadData();
            }
        }

        private void xóaChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                // Root node's Parent property is null, so do check
                if (treeView1.SelectedNode.Nodes.Count > 0)
                {
                    MessageBox.Show("Chức năng này còn mục con nên không thể xóa", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    if (MessageBox.Show("Bạn chắc chắn muốn xóa chức năng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        clsPQ_ChucNang cls = new clsPQ_ChucNang();
                        int iID = Convert.ToInt32(treeView1.SelectedNode.Tag);
                        cls.PQ_ChucNang_Delete(iID);

                        clsPQ_PhanQuyen cls2 = new clsPQ_PhanQuyen();
                        int iIdChucNang = Convert.ToInt32(treeView1.SelectedNode.Tag);
                        cls2.DeleteWidChucNangLogic(iIdChucNang);
                        new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                        LoadData();
                    }
                }
            }
        }

        private void thêmMụcChứcNăngGốcLv1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var them = new DanhMuc.frmDanhMucChucNang_ChiTiet();
            if (them.ShowDialog() == DialogResult.OK)
            {
                new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                LoadData();
            }
        }

        private void tảiLạiDữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var frm = new DanhMuc.frmDanhMucChucNang_ChiTiet();
            frm.ShowDialog();
            LoadData();
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            int idCu = clickedId;
            clickedId = Convert.ToInt32(e.Node.Tag);
            fg_Loaddata(clickedId);
            //if (idCu == clickedId)
            //{
            //    //Do nothing
            //}
            //else
            //treeView2.Nodes.Clear();
            ////treeView1.SelectedNode.BackColor = Color.Blue;
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void thêmNgườiDùngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null)
            {
                MessageBox.Show("Hãy chọn mục trong Danh Mục Chức Năng trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var frm = new DanhMuc.frmDanhMucChucNang_ThemNguoiDung();
            frm.tenChucNang = treeView1.SelectedNode.Text;
            frm.iIDChucNang = clickedId;

            var clsAdd = new clsPQ_PhanQuyen();
            DataTable dtCheck = clsAdd.SelectAllWidChucNangLogic(clickedId, 0);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frm.lstND)
                {
                    bool daCo = false;
                    foreach (DataRow dr in dtCheck.Rows)
                    {
                        if (dr["maNhanVien"].ToString() == item.temp_maNhanVien)
                        {
                            daCo = true;
                        }
                    }
                    if (!daCo)
                    {
                        clsAdd.iIdChucNang = Convert.ToInt32(treeView1.SelectedNode.Tag);
                        clsAdd.sMaNhanVien = item.temp_maNhanVien;
                        clsAdd.Insert();
                    }
                }
                //LoadData();
                fg_Loaddata(clickedId);
            }
        }

        private void tảiLạiDữLiệuToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void LookupChecks(TreeNodeCollection nodes, List<TreeNode> list)
        {
            foreach (TreeNode node in nodes)
            {
                list.Add(node);

                LookupChecks(node.Nodes, list);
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

        // NOTE   This code can be added to the BeforeCheck event handler instead of the AfterCheck event.
        // After a tree node's Checked property is changed, all its child nodes are updated to the same value.
        private void node_AfterCheck(object sender, TreeViewEventArgs e)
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
        public class tempUser
        {
            public string temp_maNhanVien { get; set; }
        }

        private void thêm4ChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                DataRow[] dr = dtall.Select("ID = " + clickedId.ToString());
                DataRow row = dr[0];
                if (Convert.ToInt32(row["Level"]) == 3)
                {
                    MessageBox.Show("Đây là mục chức năng nhỏ nhất, không thể thêm chức năng con.", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    var them = new DanhMuc.frmDanhMucChucNang_ChiTiet();
                    them.levelCha = Convert.ToInt32(row["Level"]);
                    them.iIDCapCha = Convert.ToInt32(row["ID"]);
                    them.them4cn = true;
                    if (them.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }

                }
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void fg_nhanvien_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg_nhanvien.HideSelectedRows();

                for (int i = fg_nhanvien.Rows.Fixed; i < fg_nhanvien.Rows.Count; i++)
                {
                    if (fg_nhanvien.GetBoolValue(i,"IsDelete") == true)
                    {
                        var clsPQ = new clsPQ_PhanQuyen();
                        clsPQ.iIdChucNang = Convert.ToInt32(treeView1.SelectedNode.Tag);
                        clsPQ.sMaNhanVien = fg_nhanvien.GetDataDisplay(i, "MaNhanVien").ToString();
                        clsPQ.Delete();
                    }
                }

                
                fg_Loaddata(Convert.ToInt32(treeView1.SelectedNode.Tag));
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "Excell|*.xls;*.xlsx;";
            DialogResult dr = od.ShowDialog();
            if (dr == DialogResult.Abort)
                return;
            if (dr == DialogResult.Cancel)
                return;
            string _path = od.FileName.ToString();

            try
            {

                //  ExcelConn(_path);
                string constr = string.Format(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=""Excel 12.0 Xml;HDR=YES;""", _path);
                OleDbConnection Econ = new OleDbConnection(constr);
                string Query = string.Format("Select [TenDangNhap] FROM [{0}]", "Sheet1$");
                OleDbCommand Ecom = new OleDbCommand(Query, Econ);
                Econ.Open();

                DataSet ds = new DataSet();
                OleDbDataAdapter oda = new OleDbDataAdapter(Query, Econ);
                Econ.Close();
                oda.Fill(ds);
                DataTable Exceldt = ds.Tables[0];

                var clsAdd = new clsPQ_PhanQuyen();
                DataTable dtCheck = clsAdd.SelectAllWidChucNangLogic(clickedId, 0);

                for (int i = Exceldt.Rows.Count - 1; i >= 0; i--)
                {
                    bool daCo = false;
                    if (Exceldt.Rows[i]["TenDangNhap"] == DBNull.Value)
                    {
                        //Exceldt.Rows[i].Delete();
                        continue;
                    }
                    foreach (DataRow drow in dtCheck.Rows)
                    {
                        if (drow["maNhanVien"].ToString() == Exceldt.Rows[i]["TenDangNhap"].ToString())
                        {
                            daCo = true;
                        }
                    }
                    if (!daCo)
                    {
                        clsAdd.iIdChucNang = Convert.ToInt32(treeView1.SelectedNode.Tag);
                        clsAdd.sMaNhanVien = Exceldt.Rows[i]["TenDangNhap"].ToString();
                        clsAdd.Insert();
                    }
                }
                fg_Loaddata(clickedId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Data has not been Imported due to :{0}", ex.Message),
                    "Not Imported", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void fg_nhanvien_Click(object sender, EventArgs e)
        {

        }

        private void btnThemNhanh_Click(object sender, EventArgs e)
        {
            frmThemNhanhNguoiDungChucNang frm = new frmThemNhanhNguoiDungChucNang();
            frm.Show();
        }

        private void btnThemNhanh2_Click(object sender, EventArgs e)
        {
            frmPQChucVu frm = new frmPQChucVu();
            frm.Show();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadData();
            Functions.Fg_ClearAll(fg_nhanvien);
        }
    }
}
