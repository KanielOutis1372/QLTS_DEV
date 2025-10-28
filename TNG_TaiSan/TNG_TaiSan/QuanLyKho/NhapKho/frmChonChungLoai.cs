using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DanhMuc;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmChonChungLoai : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public int iID_LoaiPhieuNhap = 0;
        public List<LstChon> lst = new List<LstChon>();
        public DataTable dtDaCo = null;
        public frmChonChungLoai()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
        }

        private void Load_ccbLoaiTS()
        {
            switch (iID_LoaiPhieuNhap)
            {
                case 320: /// Nhập linh kiện sau sửa chữa/bảo hành
                case 381: /// Nhập lại PT/VTK sau sản xuất
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ID_LoaiTaiSan", typeof(int));
                    dt.Columns.Add("TenLoai", typeof(string));
                    DataRow newRow = dt.NewRow();
                    newRow["ID_LoaiTaiSan"] = 9;
                    newRow["TenLoai"] = "Phụ tùng/ VTK";
                    dt.Rows.InsertAt(newRow, 0);
                    cbbLoaiTS.Properties.DataSource = dt;
                    cbbLoaiTS.EditValue = 9;
                    break;
                case 40: /// Nhập mua mới MMTB (Phụ tùng/ vtk)
                    DataTable dtlts = new clsDM_LoaiTaiSan().DanhSach();
                    cbbLoaiTS.Properties.DataSource = dtlts;
                    break;
                default:
                    clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
                    DataTable dtTS = taiSan.DanhSach();
                    int[] idsToRemove = { 9 };

                    // Lặp ngược để xóa tránh lỗi khi xóa trong vòng lặp
                    for (int i = dtTS.Rows.Count - 1; i >= 0; i--)
                    {
                        int id = Convert.ToInt32(dtTS.Rows[i]["ID_LoaiTaiSan"]);
                        if (idsToRemove.Contains(id))
                        {
                            dtTS.Rows.RemoveAt(i);
                        }
                    }
                    cbbLoaiTS.Properties.DataSource = dtTS;
                    cbbLoaiTS.EditValue = 3;
                    break;
            }
        }

        private void Load_fg()
        {
            clsDM_ChungLoaiTS clsCL = new clsDM_ChungLoaiTS();
            DataTable dt = clsCL.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(dt, true);
            Grouping_fg();
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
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
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DanhMuc.frmDM_ChungLoaiTaiSan frm = new DanhMuc.frmDM_ChungLoaiTaiSan();
            frm.ShowDialog();
            Load_fg();
        }

        private void frm_LuaChonChungLoaiTrongKho_Load_1(object sender, EventArgs e)
        {
            Load_ccbLoaiTS();
        }

        private void cbbLoaiTS_EditValueChanged_1(object sender, EventArgs e)
        {
            Load_cboNhomTS();
        }

        private void Load_cboNhomTS()
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai(Convert.ToInt32(cbbLoaiTS.EditValue));
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.EditValue = 0;
        }

        private void btnChon_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            xuLyChonTS(e);
        }

        private void xuLyChonTS(RowColEventArgs e)
        {
            int idChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
            if (fg.GetBoolValue(e.Row, "Chon"))
            {
                string tenTaiSan = fg.GetDataDisplay(e.Row, "TenTaiSan");
                string tenHangSX = fg.GetDataDisplay(e.Row, "TenHangSX");
                string kyHieu = fg.GetDataDisplay(e.Row, "KyHieu");
                string dvt = fg.GetDataDisplay(e.Row, "DonViTinh");
                lst.Add(new LstChon(idChungLoaiTS, tenTaiSan, tenHangSX, kyHieu, dvt));
            }
            else
            {
                lst.RemoveAll(item => item.iID_ChungLoai == idChungLoaiTS);
            }
        }

        private void btnThemChungLoai_Click(object sender, EventArgs e)
        {
            frmChungLoaiTS_them frmChungLoai = new frmChungLoaiTS_them();
            if (frmChungLoai.ShowDialog() == DialogResult.OK)
            {
                Load_fg();
            }
        }
    }
    public class LstChon
    {
        public int iID_ChungLoai { get; set; }
        public string sTenChungLoai { get; set; }
        public string tenhangSX { get; set; }
        public string sKyHieu { get; set; }
        public string sDVT { get; set; }
        public int SoLuong { get; set; }

        public LstChon(int _iD_ChungLoaiTS, int _SoLuongSD) {
            this.iID_ChungLoai = _iD_ChungLoaiTS;
            this.SoLuong = _SoLuongSD;
        }
        public LstChon(int _iD_ChungLoaiTS, string _sTenTaiSan, string _sTenHangSX,  
            string _sKyHieu, string _sDVT)
        {
            this.iID_ChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.tenhangSX = _sTenHangSX;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
        }
        public LstChon() { }
    }
}
