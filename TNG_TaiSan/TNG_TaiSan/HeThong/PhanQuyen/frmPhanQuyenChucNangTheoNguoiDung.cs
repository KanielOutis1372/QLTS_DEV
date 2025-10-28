using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using System.Threading;

namespace TNG_TaiSan.PhanQuyen
{
    public partial class frmPhanQuyenChucNangTheoNguoiDung : Form
    {
        int clickedId = 0;
        DataRow[] dr;
        string maNVCu = "";
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable dtallByUser = new DataTable();
        DataTable dtTreeCat = new DataTable();
        public frmPhanQuyenChucNangTheoNguoiDung()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_nhanvien);
            m_oFilter.AddFilterControl(txtMaNS);
            m_oFilter.AddFilterControl(txtTenDangNhap);
            m_oFilter.AddFilterControl(txtHoTen);
            treeView2.Font = new Font("Arial", 10);
            //btnLuu.KiemTraChucNang(374);

        }

        private void frmPhanQuyenChucNangTheoNguoiDung_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtCn = cls.DanhSachChiNhanhTheoHeThong();
            DataTable dt = new DataTable();
            dt.Columns.Add("MaChiNhanh", typeof(string));
            dt.Columns.Add("TenChiNhanh", typeof(string));
            dt.Rows.Add(new Object[] { "", "Tất cả" });
            dt.Merge(dtCn, true);

            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }

        #region load dữ liệu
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
            fg_nhanvien.SetDataSource(dt, true);
        }

        private void LoadDaPhanQuyen(string maNV)
        {
            maNVCu = maNV;
            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
            dtallByUser = cls.GetDaPhanQuyen_ChucNang_ByUser(maNV, 0);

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
        #endregion

        #region button
        private void tảiLạiDữLiệuToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (fg_nhanvien.Row < fg_nhanvien.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn người dùng trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                LoadDaPhanQuyen(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString());
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            string sMaChiNhanh, sMaBoPhan, sMaNhanVien, sHoTen, sTenDangNhap = "";
            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
            if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            {
                sMaChiNhanh = "";
            }
            else
            {
                sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (Convert.ToString(cbbBoPhan.EditValue) == "")
            {
                sMaBoPhan = "";
            }
            else
            {
                sMaBoPhan = cbbBoPhan.EditValue.ToString();
            }
            if (!string.IsNullOrEmpty(txtMaNS.Text))
            {
                sMaNhanVien = txtMaNS.Text.Trim() + "";
            }
            else
            {
                sMaNhanVien = "";
            }
            if (!string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                sTenDangNhap = txtTenDangNhap.Text.Trim() + "";
            }
            else
            {
                sTenDangNhap = "";
            }
            if (!string.IsNullOrEmpty(txtHoTen.Text))
            {
                sHoTen = txtHoTen.Text.Trim() + "";
            }
            else
            {
                sHoTen = "";
            }

            int iIdChucNang = 0;
            DataTable dt = cls.TimKiemNhanVien(sMaChiNhanh, sMaBoPhan, sMaNhanVien, sTenDangNhap, sHoTen, iIdChucNang);
            fg_nhanvien.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_nhanvien.ApplyFilters();
            fg_nhanvien.AutoSizeRows();
            fg_nhanvien.AllowEditing = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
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
                        clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
                        int iIdChucNang = Convert.ToInt32(item.Tag);
                        string sMaNhanVien = fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString();
                        string sGhiChu = "";
                        cls.Them(iIdChucNang, sMaNhanVien, sGhiChu);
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
                            string sMaNhanVien = fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString();
                            cls.Xoa(iIdChucNang, sMaNhanVien);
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
                    LoadDaPhanQuyen(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString());
                }
                else
                    new Alert().ShowWarning("Không có thay đổi.");
            }
            catch
            {
                new Alert().ShowWarning("Đã xảy ra lỗi, không thể lưu.");
            }
        }
        #endregion

        #region sự kiện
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

        private void fg_nhanvien_Click(object sender, EventArgs e)
        {

        }

        private void fg_nhanvien_AfterRowChange(object sender, C1.Win.C1FlexGrid.RangeEventArgs e)
        {
            if (fg_nhanvien.Row >= fg_nhanvien.Rows.Fixed)
            {
                LoadDaPhanQuyen(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString());
            }
        }

        private void treeView2_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                // Select the clicked node
                treeView2.SelectedNode = treeView2.GetNodeAt(e.X, e.Y);

                if (treeView2.SelectedNode != null)
                {
                    contextMenuStrip3.Show(treeView2, e.Location);
                }
            }
        }

        private void luuThayDoiToolStripMenuItem_Click(object sender, EventArgs e)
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
                        try
                        {
                            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
                            cls.iIdChucNang = Convert.ToInt32(item.Tag);
                            cls.sMaNhanVien = fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString();
                            cls.sGhiChu = null;
                            cls.Insert();
                            thaydoi = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi: " + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
                bool test = item.Checked;
                if (!item.Checked)
                {
                    foreach (DataRow dr2 in dtallByUser.Rows)
                    {
                        if (Convert.ToInt32(item.Tag) == Convert.ToInt32(dr2["ID"].ToString()))
                        {
                            try
                            {
                                clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
                                cls.iIdChucNang = Convert.ToInt32(item.Tag);
                                cls.sMaNhanVien = fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString();
                                cls.Delete();
                                thaydoi = true;
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi: " + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }
                }
            }
            if (thaydoi)
            {
                new Alert().ShowSuccess("Đã lưu thay đổi thành công.");
                LoadDaPhanQuyen(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap").ToString());
            }
            else
                new Alert().ShowWarning("Không có thay đổi.");

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dtBp = cls.DanhSachBoPhan_TheoHeThong(cbbChiNhanh.EditValue.ToString());

            DataTable dt2 = new DataTable();
            dt2.Columns.Add("MaBoPhan", typeof(string));
            dt2.Columns.Add("TenBoPhan", typeof(string));
            dt2.Rows.Add(new Object[] { "", "Tất cả" });
            dt2.Merge(dtBp, true);
            cbbBoPhan.Tag = 0;
            cbbBoPhan.Properties.DataSource = dt2;
            cbbBoPhan.Tag = 1;
            cbbBoPhan.EditValue = "";
        }
        #endregion
    }
}
