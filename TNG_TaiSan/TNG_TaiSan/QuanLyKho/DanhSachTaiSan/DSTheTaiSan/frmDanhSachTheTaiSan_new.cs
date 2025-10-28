using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.QR;
using TNG_TaiSan.DanhSachTaiSan;
using C1.Win.C1FlexGrid;
namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan.DSTheTaiSan
{
    public partial class frmDanhSachTheTaiSan_new : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDanhSachTheTaiSan_new()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
            fg.AutoSizeRow(0);

            //if (GlobalModuls.Global.glbUName == "Admin")
            //{
            //    btnImport.Visible = true;
            //}
            //else
            //{
            //    btnImport.Visible = false;
            //}
            fg.Cols.Frozen = fg.Cols["TenTaiSan"].Index + 1;
        }

        private void frmDanhSachTheTaiSan_new_Load(object sender, EventArgs e)
        {
            cbbLoaiTaiSan.EditValueChanged -= cbbLoaiTaiSan_EditValueChanged;
            cbbNhomTS.EditValueChanged -= cbbNhomTS_EditValueChanged;
            cbbCNQuanLy.EditValueChanged -= cbbCNQuanLy_EditValueChanged;
            cbbNguonGoc.EditValueChanged -= cbbNguonGoc_EditValueChanged;
            Load_ccbLoaiTS();
            Load_ccbNhomTS();
            Load_cbbChiNhanh();
            Load_cbbNguonGoc();
            Load_TreeChiNhanh_ver2();
            cbbLoaiTaiSan.EditValueChanged += cbbLoaiTaiSan_EditValueChanged;
            cbbNhomTS.EditValueChanged += cbbNhomTS_EditValueChanged;
            cbbCNQuanLy.EditValueChanged += cbbCNQuanLy_EditValueChanged;
            cbbNguonGoc.EditValueChanged += cbbNguonGoc_EditValueChanged;
        }

        #region Load dữ liệu
        private void Load_ccbLoaiTS()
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
            cbbNhomTS.EditValue = 0;
        }

        private void Load_cbbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.EditValue = "";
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

        public DataTable dtTreeCon;

        private void Load_TreeChiNhanh()
        {
            treeView1.Nodes.Clear();
            clsTaiSan cls = new clsTaiSan();
            DataTable dtTreeCat = cls.TongSoLuongTheoChiNhanh(Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                  Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cbbNguonGoc.EditValue), Convert.ToString(cbbCNQuanLy.EditValue));
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChiNhanh"].ToString() + " (" + row["TongSoMay"].ToString() + ")";
                node.Tag = row["MaChiNhanh"].ToString();
                dtTreeCon = new clsViTri().TenViTri_TheoMaChiNhanh_v3(row["MaChiNhanh"].ToString(), Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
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
            Functions.Fg_ClearAll(fg);
        }

        private void Load_TreeChiNhanh_ver2()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            treeView1.Nodes.Clear();
            clsTaiSan cls = new clsTaiSan();
            DataTable dtTreeCat = cls.TongSoLuongTheoChiNhanh_v2(Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                  Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cbbNguonGoc.EditValue), Convert.ToString(cbbCNQuanLy.EditValue));
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenChiNhanh"].ToString() + " (" + row["TongSoMay"].ToString() + ")";
                node.Tag = "CN-" + row["MaChiNhanh"].ToString();

                var dtTreeLv2 = cls.TaiSan_TongSoLuongTheoKhuVucCuaChiNhanhTong(Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                                                Convert.ToInt32(cbbNhomTS.EditValue), 
                                                                                Convert.ToInt32(cbbNguonGoc.EditValue), 
                                                                                row["MaChiNhanh"].ToString(),
                                                                                Convert.ToString(cbbCNQuanLy.EditValue));
                foreach (DataRow rowLv2 in dtTreeLv2.Rows)
                {
                    TreeNode nodeConLv2 = new TreeNode();
                    nodeConLv2.Text = rowLv2["TenChiNhanh"].ToString() + " (" + rowLv2["TongSoMay"].ToString() + ")";
                    var mcn = rowLv2["MaChiNhanh"].ToString();
                    switch (mcn)
                    {
                        case "02":
                        case "03":
                        case "04":
                        case "05":
                        case "06":
                        case "07":
                        case "08":
                            nodeConLv2.Tag = "CN-" + rowLv2["MaChiNhanh"].ToString();
                            break;
                        default:
                            nodeConLv2.Tag = "VT-" + row["MaChiNhanh"].ToString() + "-" + rowLv2["MaChiNhanh"].ToString();
                            break;
                    }

                    var dtTreeLv3 = new clsViTri().TenViTri_TheoMaChiNhanh_v3(rowLv2["MaChiNhanh"].ToString(), Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
                    foreach (DataRow rowLv3 in dtTreeLv3.Rows)
                    {
                        TreeNode nodeConLv3 = new TreeNode();
                        nodeConLv3.Text = rowLv3["TenViTri"].ToString() + "(" + rowLv3["TongSoMay"].ToString() + ")";
                        nodeConLv3.Tag = "VT-" + mcn + "-" + rowLv3["ID"].ToString();
                        if (node.Tag.ToString() == "") continue;
                        nodeConLv2.Nodes.Add(nodeConLv3);
                    }

                    if (row["MaChiNhanh"].ToString() == "") continue;
                    node.Nodes.Add(nodeConLv2);
                }
                
                treeView1.Nodes.Add(node);
            }
            Functions.Fg_ClearAll(fg);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_fg(string MaChiNhanhTT)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = new DataTable();
            //if (cbbCNQuanLy.EditValue.ToString() == "")
            //{
                dt = cls.DanhSachTaiSan_TheoChiNhanh(Convert.ToString(cbbCNQuanLy.EditValue),
                                                    MaChiNhanhTT,
                                                    Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                    Convert.ToInt32(cbbNhomTS.EditValue),
                                                    Convert.ToInt32(cbbNguonGoc.EditValue));
            //}
            //else
            //{
            //    dt = cls.DanhSachTaiSan_TheoChiNhanh_v3(Convert.ToString(cbbCNQuanLy.EditValue),MaChiNhanhTT, Convert.ToInt32(cbbLoaiTaiSan.EditValue)
            //                  , Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cbbNguonGoc.EditValue));
            //}
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.AutoSizeRows();
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                var CheckTrung = fg.GetIntValue(i, "CheckTrung");
                if (CheckTrung >=  2)
                {
                    CellStyle cs0 = fg.Styles.Add("DaDuyet");
                    cs0.BackColor = Color.LightBlue;
                    fg.SetCellStyle(i, fg.Cols["SoMay"].Index, cs0);
                }
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_fgViTri(string maChiNhanh, int idvitri)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsViTri vitri = new clsViTri();
            DataTable dt = vitri.DanhSachTaiSan_TheoViTri_v2_new(maChiNhanh, idvitri,
                                                                Convert.ToInt32(cbbLoaiTaiSan.EditValue),
                                                                Convert.ToInt32(cbbNhomTS.EditValue),
                                                                Convert.ToString(cbbCNQuanLy.EditValue));
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            fg.AddSummaryRowAuto();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_fg_LichSuNhap()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsTaiSan taisan = new clsTaiSan();
            DataTable dt = taisan.LichSuNhapKho(fg.GetIntValue(fg.Row, "ID_TaiSan"));
            fg_LichSuNhap.SetDataSource(dt, true);
        }

        private void Load_fg_LichSuXuat()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsTaiSan taisan = new clsTaiSan();
            DataTable dt = taisan.LichSuXuat(fg.GetIntValue(fg.Row, "ID_TaiSan"));
            fg_LichSuXuat.SetDataSource(dt, true);
        }

        private void Load_fgLichSuBaoDuong()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsTaiSan taisan = new clsTaiSan();
            DataTable dt = taisan.LichSuBaoDuong(fg.GetIntValue(fg.Row, "ID_TaiSan"));
            fg_LichSuBaoDuong.SetDataSource(dt, true);
        }

        private void Load_fgLichSuSuaChua()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsTaiSan taisan = new clsTaiSan();
            DataTable dt = taisan.LichSuSuaChua(fg.GetIntValue(fg.Row, "ID_TaiSan"));
            fg_LichSuSuaChua.SetDataSource(dt, true);
        }
        #endregion

        #region sự kiện
        private void fg_Click(object sender, EventArgs e)
        {
            Load_fg_LichSuNhap();
            Load_fg_LichSuXuat();
            Load_fgLichSuBaoDuong();
            Load_fgLichSuSuaChua();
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

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
            {
                Load_ccbNhomTS();
            }
            Load_TreeChiNhanh_ver2();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh_ver2();
        }

        private void cbbNguonGoc_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh_ver2();
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh_ver2();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row > 0)
            {
                int idTaiSan = fg.GetIntValue(fg.Row, "ID_TaiSan");
                if (idTaiSan == 0)
                {
                    return;
                }
                var frm = new frmChiTietTaiSan(idTaiSan);
                frm.ShowDialog();
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            // Old
            //var tag = e.Node.Tag.ToString().Split('-');
            //string maChiNhanh = tag[0];
            //int clickedId = 0;
            //if (tag.Count() == 1)
            //{
            //    Load_fg(maChiNhanh);
            //    //Load_fgViTri(maChiNhanh, clickedId);
            //}
            //else
            //{
            //    clickedId = Convert.ToInt32(tag[1]);
            //    Load_fgViTri(maChiNhanh, clickedId);
            //}
            //ClearBackColor(maChiNhanh, clickedId);
            //e.Node.BackColor = Color.Yellow;

            //new
            var tag = e.Node.Tag.ToString().Split('-');
            var prefix = tag[0];
            if (prefix == "CN")
            {
                string sMaChiNhanh = tag[1];
                Load_fg(sMaChiNhanh);
            }
            if (prefix == "VT")
            {
                string sMaChiNhanh = tag[1];
                int iIDViTri = Convert.ToInt32(tag[2].ToString());
                Load_fgViTri(sMaChiNhanh, iIDViTri);
            }
        }
        string MaChiNhanh_Node = "";
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            //var tag = e.Node.Tag.ToString().Split('-');
            //string maChiNhanh = "";
            //int clickedId = 0;
            //if (tag.Count() == 1)
            //{
            //    maChiNhanh = tag[0];
            //    MaChiNhanh_Node = tag[0];
            //    Load_fg(maChiNhanh);
            //}
            //else
            //{
            //    clickedId = Convert.ToInt32(tag[1]);
            //    Load_fgViTri(maChiNhanh, clickedId);
            //}
            //ClearBackColor(maChiNhanh, clickedId);
            //e.Node.BackColor = Color.Yellow;
        }
        #endregion

        #region button
        private void btnQRCode_Click(object sender, EventArgs e)
        {
            frmTaiSanInQRCode frm = new frmTaiSanInQRCode();
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.MaChiNhanh = MaChiNhanh_Node;
            frm.Show();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_TreeChiNhanh_ver2();
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            frmImport_TaiSan frm = new frmImport_TaiSan();
            frm.Show();
        }

        private void thêmChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            try
            {
                clsTaiSan cls = new clsTaiSan();
                int idTaiSan = fg.GetIntValue(fg.Row, "ID_TaiSan");
                string NguoiSua = GlobalModuls.Global.glbUName;
                DateTime NgaySua = DateTime.Now;
                cls.UpDateTonTai_v2(idTaiSan, NguoiSua, NgaySua);
                Load_TreeChiNhanh();
                new Alert().ShowSuccess("Xóa tài sản thành công!!");
            }
            catch 
            {
                new Alert().ShowWarning("Xóa tài sản thất bại!!");
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmThemMoiTheTaiSan frm = new frmThemMoiTheTaiSan();
            frm.Show();
        }
        #endregion

    }
}
