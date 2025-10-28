using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmDanhSachTaiSan_Main : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<tempTaiSan> lstChon = new List<tempTaiSan>();
        public frmDanhSachTaiSan_Main(bool luaChon = false)
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);

            fg.AutoSizeRow(0);
            fg_LichSuNhap.AutoSizeRow(0);
            fg_LichSuXuat.AutoSizeRow(0);
            fg_LichSuBaoDuong.AutoSizeRow(0);
            fg_LichSuSuaChua.AutoSizeRow(0);

            xoá1DòngToolStripMenuItem.KiemTraChucNangMN(297);
            if (new clsPQ_PhanQuyen().KiemTraPhanQuyen(GlobalModuls.Global.glbUName, 318) == false)
            {
                btnChiTiet.Visible = false;
            }
        }

        private void frmDanhSachTaiSan_Main_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh();
            Load_ccbChiNhanhSD();
            Load_cbbNguonGoc();
            Load_ccbLoaiTS();
            if (GlobalModuls.Global.glbUName == "anhpv")
            {
                btnImport.Visible = true;
            }
            else
            {
                btnImport.Visible = false;
            }
        }

        #region DANH SÁCH TÀI SAN
        private void LoadDanhSach()
        {
            if (string.IsNullOrEmpty(cbbCNQuanLy.Tag.ToString()))
            {
                return;
            }
            if (cbbCNQuanLy.Tag.ToString() == "1")
            {
                var cls = new clsTaiSan();
                DataTable dt = cls.DanhSachTaiSan_TheoChiNhanh_v2(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue),
                    Convert.ToString(cbbCNQuanLy.EditValue), Convert.ToString(cbbCNSuDung.EditValue), Convert.ToInt32(cbbNguonGoc.EditValue));
                fg.SetDataSource(dt, true);
                fg.AddSummaryRowAuto();
                m_oFilter.SetDataSource(dt);
                m_oFilter.Load_AllCombo();
                m_oFilter.FilterGrid();
                fg.ApplyFilters();

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    var sonam = fg.GetIntValue(i, "SoNamSD");
                    if (sonam < 5)
                    {
                        CellStyle cs0 = fg.Styles.Add("DaDuyet");
                        cs0.BackColor = Color.LightBlue;
                        fg.SetCellStyle(i, fg.Cols["SoNamSD"].Index, cs0);
                    }
                    else if (sonam > 5 && sonam < 7)
                    {
                        CellStyle cs2 = fg.Styles.Add("Duyet1");
                        cs2.BackColor = Color.LightYellow;
                        fg.SetCellStyle(i, fg.Cols["SoNamSD"].Index, cs2);
                    }
                    else if (sonam > 12)
                    {
                        CellStyle cs3 = fg.Styles.Add("Duyet2");
                        cs3.BackColor = Color.Red;
                        fg.SetCellStyle(i, fg.Cols["SoNamSD"].Index, cs3);
                    }
                }
            }
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["SoThe_TaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Sum, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }
        #endregion

        #region Load combobox
        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.Get_DanhSach_ChiNhanh_May();
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);

            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.Tag = 0;

            cbbCNQuanLy.EditValue = GlobalModuls.Global.glbMaChiNhanh;
            cbbCNQuanLy.Tag = 1;
        }
        private void Load_ccbChiNhanhSD()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);

            cbbCNSuDung.Properties.DataSource = dt;
            cbbCNSuDung.Tag = 0;
            cbbCNSuDung.EditValue = "";
            cbbCNSuDung.Tag = 1;
        }
        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 3;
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
            cbbNguonGoc.EditValue = 121;
        }

        #endregion

        #region CHI TIẾT

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fg_LichSuNhap();
            Load_fg_LichSuXuat();
            Load_fgLichSuBaoDuong();
            Load_fgLichSuSuaChua();
        }
        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row > 0)
            {
                var frm = new frmChiTietTaiSan(fg.GetIntValue(fg.Row, "ID_TaiSan"));
                frm.ShowDialog();
            }
        }

        private void Load_fg_XuatTra()
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            var data5 = clsBaoCao.ThietBiThueMuon_XuatTra_v2(Convert.ToString(cbbCNQuanLy.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgXuatTra.SetDataSource(data5, true);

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
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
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
            LoadDanhSach();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
            Load_fg_XuatTra();
        }

        private void cbbCNSuDung_EditValueChanged(object sender, EventArgs e)
        {
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_LichSuNhap_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_LichSuXuat_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_LichSuBaoDuong_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_LichSuSuaChua_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void fg_AfterFilter(object sender, EventArgs e)
        {

        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
        }
        #endregion

        #region button
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
            Load_fg_XuatTra();
        }
        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
                foreach (DataRow row in dataExcel.Rows)
                {
                    var cls = new clsTaiSan_Import();
                    cls.sMaChiNhanh = row["MaChiNhanh"].ToString();
                    cls.sTenTaiSan = row["TenTaiSan"].ToString();
                    cls.sSoMay = row["SoMay"].ToString();
                    cls.sKyHieu = row["KyHieu"].ToString();
                    cls.sCCDC = row["CCDC"].ToString();
                    cls.Insert();
                }
                new Alert().ShowSuccess("Import thành công");
            }
            catch
            {
                new Alert().ShowWarning("Import không thành công");
            }
        }
        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            fg.Cols["MaSoKeToan"].Visible = true;
            fg.Cols["TenViTri"].Visible = true;
            fg.Cols["ChiNhanh_QLGoc"].Visible = true;
            fg.Cols["Ngay_CapNhat"].Visible = true;
            btnHuyChiTiet.Visible = true;
            btnChiTiet.Visible = false;
            if (GlobalModuls.Global.glbUName == "haipm" || GlobalModuls.Global.glbUName == "dinhvanhanh")
            {
                fg.Cols["TenBoPhan"].Visible = true;
                fg.Cols["TenLoai"].Visible = true;
            }
            else
            {
                fg.Cols["TenBoPhan"].Visible = false;
                fg.Cols["TenLoai"].Visible = false;
            }
        }

        private void btnHuyChiTiet_Click(object sender, EventArgs e)
        {
            fg.Cols["MaSoKeToan"].Visible = false;
            fg.Cols["TenViTri"].Visible = false;
            fg.Cols["TenBoPhan"].Visible = false;
            fg.Cols["ChiNhanh_QLGoc"].Visible = false;
            fg.Cols["Ngay_CapNhat"].Visible = false;
            btnHuyChiTiet.Visible = false;
            btnChiTiet.Visible = true;
        }
        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            clsTaiSan cls = new clsTaiSan();
            cls.UpDateTonTai_v2(fg.GetIntValue(fg.Row, "ID_TaiSan"), GlobalModuls.Global.glbUName, DateTime.Now);

            LoadDanhSach();
            new Alert().ShowWarning("Xoá thành công!!");
        }
        #endregion

        private void cbbNguonGoc_EditValueChanged(object sender, EventArgs e)
        {

        }


    }
    public class tempTaiSan
    {
        public int idTaiSan { get; set; }
        public int idChungLoai { get; set; }
        public int idNhomTS { get; set; }
        public string tenTaiSan { get; set; }
        public string kyHieu { get; set; }
        public string donViTinh { get; set; }
        public string hangSX { get; set; }
        public string soMay { get; set; }
        public string tenNhomTS { get; set; }
    }
}
