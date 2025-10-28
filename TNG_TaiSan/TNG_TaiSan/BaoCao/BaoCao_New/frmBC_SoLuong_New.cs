using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_SoLuong_New : Form
    {

        public int iLoaiTaiSan = 0;
        public frmBC_SoLuong_New()
        {
            InitializeComponent();
            XuLyHienThi();
            XuLyHienThi2();
            fg_TT.AutoSizeRows();
            fg_QL.AutoSizeRows();
        }

        private void frmBC_SoLuong_New_Load(object sender, EventArgs e)
        {
            Load_Tree();
        }

        #region tab 1: BC theo đơn vị sử dụng
        private void XuLyHienThi()
        {
            fg_TT.Merge(0, 1, "STT", "STT", "STT");
            fg_TT.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            fg_TT.Merge(0, 0, "CuaChiNhanh", "Tong_SL", "Tổng SL hiện có tại chi nhánh");
            fg_TT.Merge(1, 1, "CuaChiNhanh", "CuaChiNhanh", "Sở hữu của chi nhánh");
            fg_TT.Merge(1, 1, "MuonNB", "MuonNB", "Mượn nội bộ");
            fg_TT.Merge(1, 1, "MuonDVN", "MuonDVN", "Mượn đơn vị ngoài");
            fg_TT.Merge(1, 1, "ThueDVN", "ThueDVN", "Thuê đơn vị ngoài");
            fg_TT.Merge(1, 1, "Tong_SL", "Tong_SL", "Tổng");

            fg_TT.Merge(0, 0, "Tot", "Tong_TinhTrang", "Tình trạng chất lượng");
            fg_TT.Merge(1, 1, "Tot", "Tot", "Tốt");
            fg_TT.Merge(1, 1, "Hong", "Hong", "Hỏng");
            fg_TT.Merge(1, 1, "Kem", "Kem", "Kém");
            fg_TT.Merge(1, 1, "Tong_TinhTrang", "Tong_TinhTrang", "Tổng");

            fg_TT.Merge(0, 0, "Dang_SD", "Tong_TrangThai", "Tình trạng sử dụng");
            fg_TT.Merge(1, 1, "Dang_SD", "Dang_SD", "Đang sử dụng");
            fg_TT.Merge(1, 1, "Khong_SD", "Khong_SD", "Không sử dụng");
            fg_TT.Merge(1, 1, "Mat", "Mat", "Mất");
            fg_TT.Merge(1, 1, "ChoThanhLy", "ChoThanhLy", "Chờ thanh lý");
            fg_TT.Merge(1, 1, "Tong_TrangThai", "Tong_TrangThai", "Tổng");
        }

        private void Load_fg(int idLoaiTS)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_TheoDonViSuDung(idLoaiTS);
            fg_TT.SetDataSource(dt, true);
            fg_TT.AddSummaryRowAuto();
            fg_TT.FlexGrid_RemoveZero("CuaChiNhanh", "Tong_TrangThai");
            fg_TT.AutoSizeRows();
        }
        private void Load_fg_ChiTiet(int idLoaiTS, string loaiChiTiet, string maChiNhanh)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_TheoDonViQuanLy_ChiTiet(maChiNhanh, idLoaiTS, loaiChiTiet);
            fg_DonViQuanLy_ChiTiet.SetDataSource(dt, true);
            fg_DonViQuanLy_ChiTiet.AutoSizeRows();
            fg_DonViQuanLy_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS", 2);
        }


        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_DonViQuanLy_ChiTiet.Tree.Column = fg_DonViQuanLy_ChiTiet.Cols["SoThe_TaiSan"].Index;
            fg_DonViQuanLy_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_DonViQuanLy_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_DonViQuanLy_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_DonViQuanLy_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_DonViQuanLy_ChiTiet.Cols["TenNhomTS"].Index, fg_DonViQuanLy_ChiTiet.Cols["TenNhomTS"].Index, 1, "{0}");
            fg_DonViQuanLy_ChiTiet.AutoSizeRows();
            fg_DonViQuanLy_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        } 

        #endregion

        #region tab 2: BC theo đơn vị quản lý
        private void XuLyHienThi2()
        {
            fg_QL.Merge(0, 1, "STT", "STT", "STT");
            fg_QL.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            fg_QL.Merge(0, 0, "TaiChiNhanh", "Tong_SL", "Vị trí sử dụng");
            fg_QL.Merge(1, 1, "TaiChiNhanh", "TaiChiNhanh", "Tại chi nhánh");
            fg_QL.Merge(1, 1, "ChoMuonNB", "ChoMuonNB", "Cho mượn nội bộ");
            fg_QL.Merge(1, 1, "ChoDVN_Muon", "ChoDVN_Muon", "Cho mượn đơn vị ngoài");
            fg_QL.Merge(1, 1, "Tong_SL", "Tong_SL", "Tổng");

            fg_QL.Merge(0, 0, "Tot", "Tong_TinhTrang", "Tình trạng chất lượng");
            fg_QL.Merge(1, 1, "Tot", "Tot", "Tốt");
            fg_QL.Merge(1, 1, "Hong", "Hong", "Hỏng");
            fg_QL.Merge(1, 1, "Kem", "Kem", "Kém");
            fg_QL.Merge(1, 1, "Tong_TinhTrang", "Tong_TinhTrang", "Tổng");

            fg_QL.Merge(0, 0, "Dang_SD", "Tong_TrangThai", "Tình trạng sử dụng");
            fg_QL.Merge(1, 1, "Dang_SD", "Dang_SD", "Đang sử dụng");
            fg_QL.Merge(1, 1, "Khong_SD", "Khong_SD", "Không sử dụng");
            fg_QL.Merge(1, 1, "Mat", "Mat", "Mất");
            fg_QL.Merge(1, 1, "ChoThanhLy", "ChoThanhLy", "Chờ thanh lý");
            fg_QL.Merge(1, 1, "Tong_TrangThai", "Tong_TrangThai", "Tổng");
        }

        private void Load_fg2(int idLoaiTS)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_TheoDonViQuanLy(idLoaiTS);
            fg_QL.SetDataSource(dt, true);
            fg_QL.AddSummaryRowAuto();
            fg_QL.FlexGrid_RemoveZero("TaiChiNhanh", "Tong_TrangThai");
            fg_QL.AutoSizeRows();
        }

        private void Load_fg2_ChiTiet(int idLoaiTS, string loaiChiTiet, string maChiNhanh)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCSoLuong_TheoDonViSuDung_ChiTiet(maChiNhanh,idLoaiTS,loaiChiTiet);
            fg_DonViSuDung_ChiTiet.SetDataSource(dt, true);
            fg_DonViSuDung_ChiTiet.AutoSizeRows();
            fg_DonViSuDung_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS", 2);
        }
        #endregion

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_Tree();
        }

        private void Load_Tree()
        {
            treeView1.Nodes.Clear();
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dtTreeCat = cls.BCSoLuong_TongSoLuongTheoLoaiTS();
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenLoai"].ToString() + " (" + row["Tong"].ToString() + ")";
                node.Tag = row["ID_LoaiTaiSan"].ToString();
                treeView1.Nodes.Add(node);
            }
            Functions.Fg_ClearAll(fg_QL);
            Functions.Fg_ClearAll(fg_TT);
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var tag = e.Node.Tag.ToString().Split('-');
            int clickedId = 0;
            if (tag.Count() == 1)
            {
                clickedId = Convert.ToInt32(tag[0]);
                Load_fg(clickedId);
                Load_fg2(clickedId);
                iLoaiTaiSan = clickedId;
            }
        }

        private void ClearBackColor()
        {
            TreeNodeCollection nodes = treeView1.Nodes;
            foreach (TreeNode n in nodes)
            {
                n.BackColor = Color.White;
                n.ForeColor = Color.Black;
            }
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            ClearBackColor();
            e.Node.BackColor = Color.Yellow;
            //// code mới
        }


        private void fg_TT_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (fg_TT.RowSel > 2)
            {
                var mouseEventArgs = e as MouseEventArgs;
                if (mouseEventArgs == null) return;
                var hitTestInfo = fg_TT.HitTest(mouseEventArgs.X, mouseEventArgs.Y);
                if (hitTestInfo.Row < 0 || hitTestInfo.Column < 0) return;
                var loaiChiTiet = fg_TT.Cols[hitTestInfo.Column].Name;
                // Lấy chỉ số của hàng đã chọn
                var selectedRowIndex = fg_TT.RowSel;

                // Lấy dữ liệu từ các cột của hàng đã chọn
                var maChiNhanh = fg_TT[selectedRowIndex, "MaChiNhanh"].ToString();

                Load_fg2_ChiTiet(iLoaiTaiSan, loaiChiTiet, maChiNhanh);

                // Xử lý dữ liệu hoặc hiển thị thông báo

            }
            else
            {
                MessageBox.Show("Không có hàng nào được chọn.");
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void fg_QL_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (fg_QL.RowSel > 2)
            {
                var mouseEventArgs = e as MouseEventArgs;
                if (mouseEventArgs == null) return;
                var hitTestInfo = fg_QL.HitTest(mouseEventArgs.X, mouseEventArgs.Y);
                if (hitTestInfo.Row < 0 || hitTestInfo.Column < 0) return;
                var loaiChiTiet = fg_QL.Cols[hitTestInfo.Column].Name;
                // Lấy chỉ số của hàng đã chọn
                var selectedRowIndex = fg_QL.RowSel;

                // Lấy dữ liệu từ các cột của hàng đã chọn
                var maChiNhanh = fg_QL[selectedRowIndex, "MaChiNhanh"].ToString();

                Load_fg_ChiTiet(iLoaiTaiSan, loaiChiTiet, maChiNhanh);

                // Xử lý dữ liệu hoặc hiển thị thông báo

            }
            else
            {
                MessageBox.Show("Không có hàng nào được chọn.");
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
    }
}
