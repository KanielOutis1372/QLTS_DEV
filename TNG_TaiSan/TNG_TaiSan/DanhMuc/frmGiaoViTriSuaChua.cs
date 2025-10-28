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

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmGiaoViTriSuaChua : Form
    {
        DataTable dtTreeCat = new DataTable();
        private string maChiNhanh = "";
        public frmGiaoViTriSuaChua()
        {
            InitializeComponent();
            //btnThemNhanVienDuyet.KiemTraChucNang(391);
        }

        private void frmViTriTaiSan_Load(object sender, EventArgs e)
        {
            LoadTreeView();
        }

        private void LoadTreeView()
        {
            var cls = new clsViTri_NhanSuSuaChua();
            dtTreeCat = new clsViTri().DanhMucViTri(GlobalModuls.Global.glbUName);
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChiNhanh"].ToString();
                DataTable dtTreeCon = cls.ViTri_GiaoSuaChua(row["MaChiNhanh"].ToString());
                foreach (DataRow rowcon in dtTreeCon.Rows)
                {
                    TreeNode nodecon = new TreeNode();
                    nodecon.Text = rowcon["TenViTri"].ToString() + ": " + rowcon["TongSoNhanSu"].ToString() + "NS";
                    nodecon.Tag = rowcon["ID"].ToString();
                    node.Nodes.Add(nodecon);
                }
                treeView1.Nodes.Add(node);
            }
        }

        private void Load_fg(int TreenodeTag)
        {
            var vitri = new clsViTri_NhanSuSuaChua();
            int idVitri = TreenodeTag;
            if (idVitri != 0)
            {
                DataTable dt = vitri.NhanSuSuaChua_TheoViTri(idVitri);
                fg.SetDataSource(dt, true);

                var viTriChiNhanh = new clsViTri();
                DataTable dtVT = viTriChiNhanh.ViTri_SelectOne(idVitri);
                if (dtVT.Rows.Count > 0)
                {
                    if (dtVT.Rows[0]["MaChiNhanh"].ToString() != maChiNhanh)
                    {
                        Load_cbbNhanVien(idVitri);
                        maChiNhanh = dtVT.Rows[0]["MaChiNhanh"].ToString();
                    }
                }
            }
        }

        private void Load_cbbNhanVien(int idVitri)
        {
            clsViTri_NhanSuSuaChua chung = new clsViTri_NhanSuSuaChua();
            DataTable dtChung = chung.DanhSachNhanSu_TheoChiNhanh(idVitri);
            cbbNhanVien.Properties.DataSource = dtChung;
            cbbNhanVien.EditValue = null;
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

        private void xóaChứcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                //clsViTri vitri = new clsViTri();
                //vitri.iID = Convert.ToInt32(treeView1.SelectedNode.Tag);
                //vitri.Delete();
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            int clickedId = Convert.ToInt32(e.Node.Tag);
            Load_fg(clickedId);
            Load_cbbNhanVien(clickedId);
        }

        private void btnThemNhanVienDuyet_Click(object sender, EventArgs e)
        {
            if (cbbNhanVien.EditValue == null | treeView1.SelectedNode == null)
            {
                new Alert().ShowInfo("hãy chọn vị trí và nhân sự cần giao");
                return;
            }
            try
            {
                int clickedId = Convert.ToInt32(treeView1.SelectedNode.Tag);
                var vitri = new clsViTri_NhanSuSuaChua();
                int iID_ViTri = clickedId;
                string sMaNS = Convert.ToString(cbbNhanVien.EditValue);
                vitri.NhanSuSuaChua_Insert(iID_ViTri, sMaNS, false);
                new Alert().ShowSuccess("Cập  nhật thành công");
                Load_fg(clickedId);
            }
            catch {
                new Alert().ShowWarning("Cập  nhật thất bại");
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (e.KeyCode == Keys.Delete)
            {
                if (MessageBox.Show("Xóa thông tin nhân sự này???") == DialogResult.OK)
                {
                    int clickedId = Convert.ToInt32(treeView1.SelectedNode.Tag);
                    var vitri = new clsViTri_NhanSuSuaChua();
                    int iID_ViTri = clickedId;
                    string sMaNS = fg.GetDataDisplay(fg.Row, "MaNS");
                    vitri.NhanSuSuaChua_Delete(iID_ViTri, sMaNS);
                    Load_fg(clickedId);
                }
            }
        }

        private void fg_ValidateEdit(object sender, C1.Win.C1FlexGrid.ValidateEditEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (fg.Cols[e.Col].Name == "isNhomTruong")
            {
                var vitri = new clsViTri_NhanSuSuaChua();
                int clickedId = Convert.ToInt32(treeView1.SelectedNode.Tag);
                int iID_ViTri = Convert.ToInt32(treeView1.SelectedNode.Tag);
                string sMaNS = fg.GetData(fg.Row, "MaNS").ToString();
                bool bIsNhomTruong = !fg.GetBoolValue(e.Row, "isNhomTruong");
                vitri.NhanSuSuaChua_Update(iID_ViTri, sMaNS, bIsNhomTruong);
                new Alert().ShowSuccess("Cập nhật thành công");
            }

        }

        private void tảiLạiDữLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            LoadTreeView();
        }
    }
}
