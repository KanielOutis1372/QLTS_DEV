using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmChonTaiSanChiNhanh : Form
    {
        public List<LuaChon_TaiSanChiNhanh> lstTaiSan = new List<LuaChon_TaiSanChiNhanh>();
        public string maChiNhanhSD = "";
        public string maChiNhanhQL = "";
        public string tenChiNhanh = "";
        public int idLoaiTS = 0;
        public bool isTra = false;
        public int idChungLoai { set; get; }
        public DataTable dtDaCo = null;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmChonTaiSanChiNhanh()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoThe);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);
            fg.Cols.Frozen = fg.Cols["Chon"].Index + 1;
        }

        private void frmChonTaiSanChiNhanh_Load_1(object sender, EventArgs e)
        {
            this.Text += " chi nhánh " + tenChiNhanh;
            //Loại tài sản
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            DataTable dtTS = loaiTS.DanhSach();
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.Tag = 0;
            cbbLoaiTaiSan.Tag = 1;
            cbbLoaiTaiSan.EditValue = idLoaiTS;
        }


        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue == null)
            {
                cbbNhomTaiSan.Properties.DataSource = null;
                return;
            }
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTaiSan.Properties.DataSource = dt;
            cbbNhomTaiSan.Tag = 0;
            cbbNhomTaiSan.Tag = 1;
            cbbNhomTaiSan.EditValue = 0;
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue == null)
            {
                new Alert().ShowInfo("Hãy chọn loại tài sản");
                cbbLoaiTaiSan.Focus();
                return;
            }
            if (cbbNhomTaiSan.EditValue == null)
            {
                new Alert().ShowInfo("Hãy chọn nhóm tài sản");
                cbbNhomTaiSan.Focus();
                return;
            }
            Load_fg();
        }
        private void Load_fg()
        {
            if (cbbLoaiTaiSan.EditValue == null | cbbNhomTaiSan.EditValue == null)
            {
                return;
            }
            clsTaiSan kho = new clsTaiSan();
            DataTable dt = kho.ChonTaiSanDieuChuyen_v2(maChiNhanhSD, maChiNhanhQL, Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTaiSan.EditValue));
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.AddSummaryRowAuto();

            if (dtDaCo != null && dtDaCo.Rows.Count > 0)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    foreach (DataRow dr in dtDaCo.Rows)
                    {
                        if (Convert.ToInt32(dr["ID_TaiSan"]) == fg.GetIntValue(i, "ID_TaiSan"))
                        {
                            fg.SetData(i, "Chon", true);
                        }
                    }
                }
            }
        }
        private void btnChon_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cbbNhomTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        private void xuLyChonTS(RowColEventArgs e)
        {
            int iDTaiSan = fg.GetIntValue(e.Row, "ID_TaiSan");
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
                lstTaiSan.Add(new LuaChon_TaiSanChiNhanh(iDTaiSan, iD_ChungLoaiTS, sTenChungLoai, sTenMay, sTenHangSX,
                                                   sKyHieu, sDVT, sSoMay, SoTheTaiSan));
            }
            else
            {
                lstTaiSan.RemoveAll(item => item.iDTaiSan == iDTaiSan);
            }
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            xuLyChonTS(e);
        }
    }
    public class LuaChon_TaiSanChiNhanh
    {
        public int iDTaiSan { get; set; }
        public int iD_ChungLoaiTS { get; set; }
        public string sTenChungLoai { get; set; }
        public string sTenMay { get; set; }
        public string sTenHangSX { get; set; }
        public string sKyHieu { get; set; }
        public string sDVT { get; set; }
        public string sSoMay { get; set; }
        public string SoTheTaiSan { get; set; }

        public LuaChon_TaiSanChiNhanh(int _iDTaiSan, int _iD_ChungLoaiTS, string _sTenChungLoai, string _sTenMay, string _sTenHangSX, string _sKyHieu, 
             string _sDVT, string _SoMay ,  string _SoTheTaiSan)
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
        }

        public LuaChon_TaiSanChiNhanh() { }
    }
}
