using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_ThueMuon_New : Form
    {

        private int idLoaiTS;
        private string[] maChiNhanhArr;
        private string maCN;
        private int id_ncc;

        public frmBC_ThueMuon_New()
        {
            InitializeComponent();
            Load_TreeBCThueMuon();
            XuLyHienThiThueMuon();
            XuLyHienThiThueMuonCT();

            fg_ThueMuon.AutoSizeRows();
            fg_ThueMuonCT.AutoSizeRows();
        }

        private void btnTaiDuLieu_BCThueMuon_Click(object sender, EventArgs e)
        {
            Load_TreeBCThueMuon();
        }

        #region load tree view báo cáo tổng số lượng thuê mượn

        private void ClearBackColor()
        {
            TreeNodeCollection nodes = treeViewBC_ThueMuon.Nodes;
            foreach (TreeNode n in nodes)
            {
                n.BackColor = Color.White;
                n.ForeColor = Color.Black;
            }
        }

        private void treeViewBC_ThueMuon_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            ClearBackColor();
            e.Node.BackColor = Color.Yellow;
        }

        private void Load_TreeBCThueMuon()
        {
            treeViewBC_ThueMuon.Nodes.Clear();
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dtTreeCat = cls.BCThueMuon_TongSoLuongTheoLoaiTS();
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenLoai"].ToString() + " (" + row["Tong"].ToString() + ")";
                node.Tag = row["ID_LoaiTaiSan"].ToString();
                treeViewBC_ThueMuon.Nodes.Add(node);
            }
            Functions.Fg_ClearAll(fg_ThueMuon);
            Functions.Fg_ClearAll(fg_ThueMuonCT);
        }

        private void treeViewBC_ThueMuon_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var tag = e.Node.Tag.ToString().Split('-');
            int clickedId = 0;
            if (tag.Count() == 1)
            {
                clickedId = Convert.ToInt32(tag[0]);

                //save idLoaiTS
                idLoaiTS = clickedId;

                Load_fg_ThueMuon(clickedId);
            }
        }

        private void Load_fg_ThueMuon(int clickedId)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCThueMuon(idLoaiTS);
            fg_ThueMuon.SetDataSource(dt, true);
            fg_ThueMuon.AddSummaryRowAuto();
            
            fg_ThueMuon.FlexGrid_RemoveZero("DangMuon", "TongSLTaiSanMuonThue");

            //get maCN from dt
            int countRows = dt.Rows.Count;
            if (dt != null && countRows > 0)
            {
                maChiNhanhArr = new String[countRows];
                for (int i = 0; i < countRows; i++)
                {
                    maChiNhanhArr[i] = dt.Rows[i]["MaChiNhanh"].ToString();
                }
            }
        }

        #endregion load tree view báo cáo tổng số lượng thuê mượn

        #region BC thuê mượn

        private void XuLyHienThiThueMuon()
        {
            fg_ThueMuon.Merge(0, 1, "STT", "STT", "STT");
            fg_ThueMuon.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            fg_ThueMuon.Merge(0, 0, "DangMuon", "SL_HanTraMuon", "Số lượng thiết bị mượn");
            fg_ThueMuon.Merge(1, 1, "DangMuon", "DangMuon", "Đang mượn");
            fg_ThueMuon.Merge(1, 1, "SL_HanTraMuon", "SL_HanTraMuon", "Sắp đến hạn trả mượn");

            fg_ThueMuon.Merge(0, 0, "DangThue", "SL_HanTraThue", "Số lượng thiết bị thuê");
            fg_ThueMuon.Merge(1, 1, "DangThue", "DangThue", "Đang thuê");
            fg_ThueMuon.Merge(1, 1, "SL_HanTraThue", "SL_HanTraThue", "Sắp đến hạn trả thuê");

            fg_ThueMuon.Merge(0, 1, "TongSLTaiSanMuonThue", "TongSLTaiSanMuonThue", "Tổng số lượng tài sản mượn + thuê");
        }

        private void fg_ThueMuon_Click(object sender, EventArgs e)
        {
            int rowIndex = fg_ThueMuon.MouseRow;
            int colIndex = fg_ThueMuon.MouseCol;

            if (rowIndex >= 3 && colIndex >= 0)
            {
                //object cellData = fg_ThueMuon[rowIndex, 2];
                //maCN = maChiNhanhArr[rowIndex - 3];
                maCN = fg_ThueMuon.GetDataDisplay(fg_ThueMuon.RowSel, "MaChiNhanh");
                string nameCol = fg_ThueMuon.Cols[fg_ThueMuon.ColSel].Name;
                Load_fg_ThueMuonCT(maCN, idLoaiTS);
            }
        }


        #endregion BC thuê mượn

        #region BC thuê mượn chi tiết

        private void XuLyHienThiThueMuonCT()
        {
            fg_ThueMuonCT.Merge(0, 1, "STT", "STT", "STT");
            fg_ThueMuonCT.Merge(0, 1, "ID_NhaCC", "ID_NhaCC", "ID_NhaCC");
            fg_ThueMuonCT.Merge(0, 1, "TenDayDu", "TenDayDu", "Nhà cung cấp");

            fg_ThueMuonCT.Merge(1, 1, "SoLuongChoThue", "SoLuongChoThue", "Đang cho thuê");
            fg_ThueMuonCT.Merge(1, 1, "SL_HanChoThue", "SL_HanChoThue", "Sắp hết hạn cho thuê");
            fg_ThueMuonCT.Merge(0, 0, "SoLuongChoThue", "SL_HanChoThue", "Số lượng thiết bị cho thuê");

            fg_ThueMuonCT.Merge(1, 1, "SoLuongChoMuon", "SoLuongChoMuon", "Đang cho mượn");
            fg_ThueMuonCT.Merge(1, 1, "SL_HanChoMuon", "SL_HanChoMuon", "Sắp hết hạn cho mượn");
            fg_ThueMuonCT.Merge(0, 0, "SoLuongChoMuon", "SL_HanChoMuon", "Số lượng thiết bị cho mượn");

            fg_ThueMuonCT.Merge(0, 1, "Tong_TS_ChoThueMuon", "Tong_TS_ChoThueMuon", "Tổng số lượng tài sản cho mượn + thuê");

        }

        private void Load_fg_ThueMuonCT(string maCN, Int32 idLoaiTS)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = cls.BCThueMuon_TheoDonViNgoai(maCN, idLoaiTS);
            fg_ThueMuonCT.AutoSizeRows();
            fg_ThueMuonCT.SetDataSource(dt, true);
            fg_ThueMuonCT.AddSummaryRowAuto();
            fg_ThueMuonCT.FlexGrid_RemoveZero("SoLuongChoMuon", "Tong_TS_ChoThueMuon");
        }

        private void fg_ThueMuonCT_DoubleClick(object sender, EventArgs e)
        {
            int rowIndex = fg_ThueMuonCT.MouseRow;
            int colIndex = fg_ThueMuonCT.MouseCol;

            if (rowIndex >= 3 && colIndex >= 0)
            {
                //object cellData = fg_ThueMuonCT[rowIndex, 2];
                //id_ncc = Int32.Parse(cellData.ToString());
                id_ncc = fg_ThueMuonCT.GetIntValue(fg_ThueMuonCT.RowSel, "ID_NhaCC");
                string nameCol = fg_ThueMuonCT.Cols[fg_ThueMuonCT.ColSel].Name;

                if (nameCol == "SoLuongChoMuon")
                {
                    //MessageBox.Show("Call frm muon");
                    var frm = new frmBC_ChiTietTS();
                    frm.maCN = maCN;
                    frm.idLoaiTS = idLoaiTS;
                    frm.idDonViNgoai = id_ncc;
                    frm.typeFrmTS_CT = 1;
                    frm.ShowDialog();
                }

                if (nameCol == "SoLuongChoThue")
                {
                    //MessageBox.Show("Call frm thue");
                    var frm = new frmBC_ChiTietTS();
                    frm.maCN = maCN;
                    frm.idLoaiTS = idLoaiTS;
                    frm.idDonViNgoai = id_ncc;
                    frm.typeFrmTS_CT = 2;
                    frm.ShowDialog();
                }

                //if (value_col_slct != null)
                //{
                //    //MessageBox.Show("Call frm thue");
                //    var frm = new frmBC_ChiTietTS();
                //    frm.maCN = maCN;
                //    frm.idLoaiTS = idLoaiTS;
                //    frm.idDonViNgoai = id_ncc;
                //    frm.typeFrmTS_CT = 2;
                //    frm.ShowDialog();
                //}

                //if (value_col_slcm != null)
                //{
                //    //MessageBox.Show("Call frm muon");
                //    var frm = new frmBC_ChiTietTS();
                //    frm.maCN = maCN;
                //    frm.idLoaiTS = idLoaiTS;
                //    frm.idDonViNgoai = id_ncc;
                //    frm.typeFrmTS_CT = 1;
                //    frm.ShowDialog();
                //}
            }
        }

        #endregion BC thuê mượn chi tiết

    }
}
