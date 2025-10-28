using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.CanDoi;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.CanDoi.DanChuyen
{
    public partial class frmKhoThietTBi : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public string sMaChiNhanh = "";
        public int iID_NhomTaiSan = 0, iSL_ConThieu = 0,  iID_DanChuyen = 0;
        private int iSL_DaChon = 0;
        private List<ListChon> pickList = new List<ListChon>();
        public frmKhoThietTBi()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
            fg.AutoSizeRow(0);
        }

        private void frmKhoThietTBi_Load(object sender, EventArgs e)
        {
            cbbLoaiTaiSan.EditValueChanged -= cbbLoaiTaiSan_EditValueChanged;
            cbbNhomTS.EditValueChanged -= cbbNhomTS_EditValueChanged;
            cbbNguonGoc.EditValueChanged -= cbbNguonGoc_EditValueChanged;
            Load_ccbLoaiTS();
            Load_ccbNhomTS();
            Load_cbbChiNhanh();
            Load_cbbNguonGoc();
            Load_TreeChiNhanh();
            lblSL_ConThieu.Text = iSL_ConThieu.ToString();
            lblSL_DaChon.Text = "0";
            cbbLoaiTaiSan.EditValueChanged += cbbLoaiTaiSan_EditValueChanged;
            cbbNhomTS.EditValueChanged += cbbNhomTS_EditValueChanged;
            cbbNguonGoc.EditValueChanged += cbbNguonGoc_EditValueChanged;
        }

        #region LOAD DATA

        private void XuLyHienThiColor()
        {
            if (iSL_ConThieu < iSL_DaChon)
            {
                lblSL_DaChon.ForeColor = Color.Gray;
                lblTrangThai.Text = "( Đang thừa!!! )";
                lblTrangThai.ForeColor = Color.Gray;
            }
            else if (iSL_ConThieu == iSL_DaChon)
            {
                lblSL_DaChon.ForeColor = Color.LimeGreen;
                lblTrangThai.Text = "( Đã đủ!!! )";
                lblTrangThai.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblSL_DaChon.ForeColor = Color.Red;
                lblTrangThai.Text = "( Thiếu!! Chọn thêm tài sản! )";
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 3;
        }

        private void Load_ccbNhomTS()
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow["TenNhomTS"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.Tag = 0;
            cbbNhomTS.Tag = 1;
            cbbNhomTS.EditValue = iID_NhomTaiSan;
        }
        
        private void Load_cbbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = sMaChiNhanh;
        }

        private void Load_cbbNguonGoc()
        {
            clsDanhMucChung cls = new clsDanhMucChung();
            DataTable dt = cls.DanhSachTheoNhom("TaiSan_NguonGoc");
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNguonGoc.Properties.DataSource = dt;
            cbbNguonGoc.EditValue = 0;
        }

        private DataTable dtTreeCon;
        
        private void Load_TreeChiNhanh()
        {
            treeView1.Nodes.Clear();
            DataTable dtTreeCat = new clsMaHang().DanhSachTongTaiSan_KhongNhuCau(Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                  Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cbbNguonGoc.EditValue), sMaChiNhanh, iID_DanChuyen);
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChiNhanh"].ToString() + " (" + row["TongSoMay"].ToString() + ")";
                node.Tag = row["MaChiNhanh"].ToString();
                dtTreeCon = new clsMaHang().DanhSachTaiSan_ViTri_ChiNhanh_KhongNhuCau(row["MaChiNhanh"].ToString(), 
                    Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue), iID_DanChuyen);
                foreach (DataRow rowcon in dtTreeCon.Rows)
                {
                    TreeNode nodecon = new TreeNode();
                    nodecon.Text = rowcon["TenViTri"].ToString() + "(" + rowcon["TongSoMay"].ToString() + ")";
                    nodecon.Tag = node.Tag + "-" + rowcon["ID"].ToString();
                    node.Nodes.Add(nodecon);
                }
                treeView1.Nodes.Add(node);
            }
            Functions.Fg_ClearAll(fg);
        }

        private void Load_fg(string MaChiNhanhTT)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            DataTable dt = new clsMaHang().DanhSachTaiSan_TheoChiNhanh_KhongNhuCau(MaChiNhanhTT,
                                                Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                Convert.ToInt32(cbbNhomTS.EditValue),
                                                Convert.ToInt32(cbbNguonGoc.EditValue),
                                                iID_DanChuyen);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                foreach (var item in pickList)
                {
                    int iIDTS = fg.GetIntValue(i, "ID_TaiSan");
                    if (item.iID_TaiSan == iIDTS) fg.SetCellCheck(i, fg.Cols["isChon"].Index, CheckEnum.Checked);
                }
                //var CheckTrung = fg.GetIntValue(i, "CheckTrung");
                //if (CheckTrung >= 2)
                //{
                //    CellStyle cs0 = fg.Styles.Add("DaDuyet");
                //    cs0.BackColor = Color.LightBlue;
                //    fg.SetCellStyle(i, fg.Cols["SoMay"].Index, cs0);
                //}
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_fgViTri(string maChiNhanh, int idvitri)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            DataTable dt = new clsMaHang().DanhSachTaiSan_ViTri_TheoChiNhanh_KhongNhuCau(maChiNhanh, idvitri,
                                                                Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                                Convert.ToInt32(cbbNhomTS.EditValue),
                                                                iID_DanChuyen);
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            fg.AddSummaryRowAuto();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void ClearBackColor(string MaChiNhanh, int idViTri)
        {
            TreeNodeCollection nodes = treeView1.Nodes;
            if (MaChiNhanh != "" && idViTri == 0)
            {
                foreach (TreeNode tn in nodes)
                {
                    tn.BackColor = Color.White;
                    tn.ForeColor = Color.Black;
                }
            }
            else
            {
                foreach (TreeNode n in nodes)
                {
                    ClearRecursive(n);
                }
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


        #endregion LOAD DATA

        #region EVENT
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh();
        }

        private void cbbNguonGoc_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh();
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var tag = e.Node.Tag.ToString().Split('-');
            string maChiNhanh = tag[0];
            int clickedId = 0;
            if (tag.Count() == 1)
            {
                Load_fg(maChiNhanh);
                //Load_fgViTri(maChiNhanh, clickedId);
            }
            else
            {
                clickedId = Convert.ToInt32(tag[1]);
                Load_fgViTri(maChiNhanh, clickedId);
            }
            ClearBackColor(maChiNhanh, clickedId);
            e.Node.BackColor = Color.Yellow;
        }
        
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (pickList.Count == 0)
            {
                MessageBox.Show("Chưa chọn tài sản nào !!!");
                return;
            }
            //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            foreach(var i in pickList) {
                new clsMaHang().DanChuyen_ThietBi_InsertTaiSan(i.iID_DanChuyen, i.iID_TaiSan);
            }
            new Alert().ShowSuccess("Thêm thiết bị vào chuyền thành công!");
            //VSCM.Base.Forms.WaitForm.CloseForm();
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (fg.Cols[e.Col].Name == "isChon")
            {
                int iID_TaiSan = fg.GetIntValue(e.Row, "ID_TaiSan");
                if (fg.GetBoolValue(e.Row, "isChon"))
                {
                    pickList.Add(new ListChon(iID_DanChuyen, iID_TaiSan));
                }
                else
                {
                    pickList.RemoveAll(item => item.iID_DanChuyen == iID_DanChuyen && item.iID_TaiSan == iID_TaiSan);
                }
            }
            iSL_DaChon = pickList.Count();
            lblSL_DaChon.Text = iSL_DaChon.ToString();
            XuLyHienThiColor();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private int CountCheckedRows(C1FlexGrid fg, string columnName)
        {
            int checkedCount = 0;
            int columnIndex = fg.Cols[columnName].Index;

            for (int i = 1; i < fg.Rows.Count; i++)
            {
                // Check if the checkbox is checked
                if (fg.GetCellCheck(i, columnIndex) == CheckEnum.Checked)
                {
                    checkedCount++;
                }
            }

            return checkedCount;
        }
    
        #endregion EVENT
        
    }

    public class ListChon
    {
        public int iID_DanChuyen;
        public int iID_TaiSan;

        public ListChon(int iID_DanChuyen, int iID_TaiSan) {
            this.iID_DanChuyen = iID_DanChuyen;
            this.iID_TaiSan = iID_TaiSan;
        }
    }
}
