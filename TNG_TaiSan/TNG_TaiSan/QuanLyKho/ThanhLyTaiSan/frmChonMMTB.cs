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

namespace TNG_TaiSan.QuanLyKho.ThanhLyTaiSan
{
    public partial class frmChonMMTB : Form
    {
        public string sMaChiNhanh_TT;
        public DataTable dtDaCo = null;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<MMTB> lstTaiSanSelected = new List<MMTB>();
        public frmChonMMTB()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenMay);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter.AddFilterControl(txtSoThe);
            fg.Cols.Frozen = fg.Cols["Chon"].Index + 1;
        }

        private void frmChonMMTB_Load(object sender, EventArgs e)
        {
            cbbLoaiTS.EditValueChanged -= cbbLoaiTS_EditValueChanged;
            cbbNhomTS.EditValueChanged -= cbbNhomTS_EditValueChanged;
            Load_ccbLoaiTS();
            LoadCbbNhomTS();
            Load_fg();
            cbbLoaiTS.EditValueChanged += cbbLoaiTS_EditValueChanged;
            cbbNhomTS.EditValueChanged += cbbNhomTS_EditValueChanged;
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            int[] idsToRemove = { 9, 11, 12, 13, 15 };

            var rowsToDelete = dtTS.AsEnumerable()
                .Where(row => idsToRemove.Contains(row.Field<int>("ID_LoaiTaiSan")))
                .ToList();

            foreach (var row in rowsToDelete)
            {
                dtTS.Rows.Remove(row);
            }

            cbbLoaiTS.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow["TenLoai"] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTS.EditValue = 0;
        }

        private void Load_fg() {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            DataTable dt = cls.ToTrinhThanhLy_TaiSan_DanhSachLuuKho(sMaChiNhanh_TT, Convert.ToInt32(cbbLoaiTS.EditValue.ToString())
                                                                    , Convert.ToInt32(cbbNhomTS.EditValue.ToString()));
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.AutoSizeRows();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadCbbNhomTS();
            Load_fg();
        }

        private void LoadCbbNhomTS()
        {
            if (cbbLoaiTS.EditValue != null)
            {
                clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
                DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTS.EditValue);
                DataRow newRow = dt.NewRow();
                newRow[0] = 0;
                newRow["TenNhomTS"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);
                cbbNhomTS.Properties.DataSource = dt;
                cbbNhomTS.Tag = 0;
                cbbNhomTS.Tag = 1;
                cbbNhomTS.EditValue = 0;
            }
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

        private void btnChon_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void xuLyChonTS(RowColEventArgs e)
        {
            int  iDTaiSan = fg.GetIntValue(e.Row, "ID_TaiSan");
            if (fg.GetBoolValue(e.Row, "Chon"))
            {
                int iD_ChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
                string sTenChungLoai = fg.GetDataDisplay(e.Row, "TenTaiSan");
                string sTenMay = fg.GetDataDisplay(e.Row, "TenMay");
                string sTenHangSX = fg.GetDataDisplay(e.Row, "TenHangSX");
                string sKyHieu = fg.GetDataDisplay(e.Row, "KyHieu");
                string sDVT = fg.GetDataDisplay(e.Row, "DonViTinh");
                string sSoMay = fg.GetDataDisplay(e.Row, "SoMay");
                string SoTheTaiSan = fg.GetDataDisplay(e.Row, "SoThe_TaiSan");
                lstTaiSanSelected.Add(new MMTB(iDTaiSan, iD_ChungLoaiTS, sTenChungLoai, sTenMay, sTenHangSX,
                                                   sKyHieu, sDVT, sSoMay,  SoTheTaiSan, "", 1, 1));
            }
            else
            {
                lstTaiSanSelected.RemoveAll(item => item.iDTaiSan == iDTaiSan);
            }
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            xuLyChonTS(e);
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
    public class MMTB {
        public int iDTaiSan { get; set; }
        public int iD_ChungLoaiTS { get; set; }
        public string sTenChungLoai { get; set; }
        public string sTenMay { get; set; }
        public string sTenHangSX { get; set; }
        public string sKyHieu { get; set; }
        public string sDVT { get; set; }
        public string sSoMay { get; set; }
        public string SoTheTaiSan { get; set; }
        public string GhiChu { get; set; }
        public int iSoLuong { get; set; }
        public int iSL_TonKho { get; set; }


        public MMTB(int _iDTaiSan, int _iD_ChungLoaiTS, string _sTenChungLoai, string _sTenMay, string _sTenHangSX, string _sKyHieu, 
             string _sDVT, string _SoMay ,  string _SoTheTaiSan, string _sGhiChu, int _iSoLuong, int _iSL_TonKho)
        {
            this.iDTaiSan = _iDTaiSan;
            this.iD_ChungLoaiTS = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenChungLoai;
            this.sTenMay = _sTenMay;
            this.sTenHangSX = _sTenHangSX;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.sSoMay = _SoMay;
            this.SoTheTaiSan = _SoTheTaiSan;
            this.GhiChu = _sGhiChu;
            this.iSoLuong = _iSoLuong;
            this.iSL_TonKho = _iSL_TonKho;
        }

        public MMTB() { }
    }
}
