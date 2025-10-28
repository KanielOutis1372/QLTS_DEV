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

namespace TNG_TaiSan.QuanLyKho.KhoTaiSan
{
    public partial class frmLuaChonTaiSan_TrongKho : Form
    {
        public int idKho = 0;
        public int idLoaiTS = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<LuaChon_TaiSanTrongKho> lstChungLoai = new List<LuaChon_TaiSanTrongKho>();
        public DataTable dtDaCo = null;
        public frmLuaChonTaiSan_TrongKho()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
            fg.AutoSizeRow(0);
        }

        private void frmLuaChonTaiSan_Load(object sender, EventArgs e)
        {
            if (idKho == 0)
            {
                MessageBox.Show("Chưa có thông tin kho cần chọn tài sản");
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }
            Load_ccbLoaiTS();
        }

        private void Load_ccbLoaiTS()
        {
            DataTable dtTS = new DataTable();
            dtTS.Columns.Add("ID_LoaiTaiSan");
            dtTS.Columns.Add("TenLoai");
            DataRow dRow = dtTS.NewRow();
            dRow["ID_LoaiTaiSan"] = 9;
            dRow["TenLoai"] = "Phụ tùng/ VTK";
            dtTS.Rows.Add(dRow);
            cbbLoaiTS.Properties.DataSource = dtTS;
            cbbLoaiTS.EditValue = 9;  
        }

        private void Load_fg()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsKho_TaiSan taiSan = new clsKho_TaiSan();
            DataTable data = new DataTable();
            data = taiSan.Kho_PhieuXuat_DanhSach_PhuTung(idKho, Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(data, true);
            m_oFilter.SetDataSource(data);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg.ApplyFilters();
            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg.FlexGrid_RemoveZero("SL_TaiSan", "SL_TaiSan");
            fg.Tree.Show(3);

            //if (dtDaCo != null && dtDaCo.Rows.Count > 0)
            //{
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        foreach (DataRow dr in dtDaCo.Rows)
            //        {
            //            if (Convert.ToInt32(dr["ID_ChungLoaiTS"]) == fg.GetIntValue(i, "ID_ChungLoaiTS"))
            //            {
            //                fg.SetData(i, "Chon", true);
            //            }
            //        }
            //    }

            //    lstChungLoai.Clear();
            //    foreach (DataRow dr in dtDaCo.Rows)
            //    {
            //        int idChungLoaiTS = Convert.ToInt32(dr["ID_ChungLoaiTS"].ToString());
            //        string tenTaiSan = dr["TenTaiSan"].ToString();
            //        string tenHangSX = dr["TenHangSX"].ToString();
            //        string kyHieu = dr["KyHieu"].ToString();
            //        string dvt = dr["DonViTinh"].ToString();
            //        decimal soLuongSD = Convert.ToDecimal(dr["SoLuong"].ToString());
            //        decimal soLuongTon = Convert.ToDecimal(dr["SL_TrongKho"].ToString());
            //        string sGhiChu = dr["GhiChu"].ToString();
            //        lstChungLoai.Add(new LuaChon_TaiSanTrongKho(idChungLoaiTS, tenTaiSan, tenHangSX, kyHieu, dvt, soLuongSD, soLuongTon, sGhiChu));
            //    }
            //}


            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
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
            Load_fg();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            if (btnSelectAll.Text == "&Chọn tất cả")
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (!fg.Rows[i].IsNode)
                        fg[i, "Chon"] = true;
                }
                btnSelectAll.Text = "&Bỏ chọn";
                btnSelectAll.Image = Properties.Resources.ico_Abort;
            }
            else
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (!fg.Rows[i].IsNode)
                        fg[i, "Chon"] = false;
                }
                btnSelectAll.Text = "&Chọn tất cả";
                btnSelectAll.Image = Properties.Resources.ico_Check;
            }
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
                decimal soLuongSD = 1;
                decimal soLuongTon = fg.GetDecimalValue(e.Row, "SoLuongTon");
                lstChungLoai.Add(new LuaChon_TaiSanTrongKho(idChungLoaiTS, tenTaiSan, tenHangSX, kyHieu, dvt, soLuongSD, soLuongTon, ""));
            }
            else
            {
                lstChungLoai.RemoveAll(item => item.iID_ChungLoai == idChungLoaiTS);
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

    }
    public class LuaChon_TaiSanTrongKho
    {
        public int iID_ChungLoai { get; set; }
        public string sTenChungLoai { get; set; }
        public string tenhangSX { get; set; }
        public string sKyHieu { get; set; }
        public string sDVT { get; set; }
        public decimal SoLuongSD { get; set; }
        public decimal SoLuongTon { get; set; }
        public string GhiChu { get; set; }

        public LuaChon_TaiSanTrongKho(int _iD_ChungLoaiTS, decimal _SoLuongSD) {
            this.iID_ChungLoai = _iD_ChungLoaiTS;
            this.SoLuongSD = _SoLuongSD;
        }
        public LuaChon_TaiSanTrongKho(int _iD_ChungLoaiTS, string _sTenTaiSan, string _sTenHangSX,  
            string _sKyHieu, string _sDVT, decimal _SoLuongSD, decimal _SoLuongTon, string _sGhiChu)
        {
            this.iID_ChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.tenhangSX = _sTenHangSX;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.SoLuongSD = _SoLuongSD;
            this.SoLuongTon = _SoLuongTon;
            this.GhiChu = _sGhiChu;
        }
        public LuaChon_TaiSanTrongKho() { }
    }
}
