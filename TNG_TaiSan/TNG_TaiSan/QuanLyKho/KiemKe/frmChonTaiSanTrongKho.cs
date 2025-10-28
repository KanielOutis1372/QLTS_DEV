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

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmChonTaiSanTrongKho : Form
    {
        #region INIT
        public int idKho = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<LuaChon_TaiSanTrongKho> lstTaiSan = new List<LuaChon_TaiSanTrongKho>();

        public frmChonTaiSanTrongKho()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            fg.AutoSizeRow(0);
            fg.Cols.Frozen = fg.Cols["Chon"].Index + 1;
        }
        #endregion

        #region LOAD DỮ LIỆU
        private void frmChonTaiSanTrongKho_Load(object sender, EventArgs e)
        {
            if (idKho == 0)
            {
                MessageBox.Show("Chưa có thông tin kho cần chọn tài sản");
                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }
            Load_ccbLoaiTaiSan();
        }
       
        public void Load_ccbLoaiTaiSan()
        {
            
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            DataTable dtTS = loaiTS.DanhSach();
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTS.Properties.DataSource = dtTS;
            cbbLoaiTS.Tag = 0;
            cbbLoaiTS.EditValue = 0;
        }
        public void Load_ccbNhomTaiSan()
        {
            if (cbbLoaiTS.EditValue == null)
            {
                cbbNhomTS.Properties.DataSource = null;
                return;
            }
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTS.EditValue);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.Tag = 0;
            cbbNhomTS.Tag = 1;
            cbbNhomTS.EditValue = 0;
        }
        private void Load_fg()
        { 
            clsKho_TaiSan kho = new clsKho_TaiSan();
            DataTable dt = kho.DanhSach(idKho, Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_ccbNhomTaiSan();
            Load_fg();
        }
        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion


        #region BUTTON CLICK
        private LuaChon_TaiSanTrongKho SelectedRow(int rowIndex)
        {
            if (rowIndex < 0)
            {
                return null;
            }
            LuaChon_TaiSanTrongKho taisan = new LuaChon_TaiSanTrongKho();
            taisan.ID_ChungLoaiTS = fg.GetIntValue(rowIndex, "ID_ChungLoaiTS");
            taisan.ID_TaiSan = fg.GetIntValue(rowIndex, "ID_TaiSan");
            taisan.ChungLoai = fg.GetDataDisplay(rowIndex, "TenTaiSan");
            taisan.TenHangSX = fg.GetDataDisplay(rowIndex, "TenHangSX");
            taisan.KyHieu = fg.GetDataDisplay(rowIndex, "KyHieu");
            taisan.DonViTinh = fg.GetDataDisplay(rowIndex, "DonViTinh");
            taisan.SoLuong = fg.GetIntValue(rowIndex, "SoLuong");
            taisan.SL_TaiSan = 0;// Giá trị kiểm kê
            return taisan;
        }
        private void btnChon_Click(object sender, EventArgs e)
        {
            lstTaiSan = new List<LuaChon_TaiSanTrongKho>();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon"))
                {
                    LuaChon_TaiSanTrongKho taisan = SelectedRow(i);
                    if (taisan != null)
                    {
                        lstTaiSan.Add(taisan);
                    }
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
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
        #endregion


    }
    public class LuaChon_TaiSanTrongKho
    {
        public int ID_TaiSan { get; set; }
        public int ID_ChungLoaiTS { get; set; }
        public string ChungLoai { get; set; }
        public string KyHieu { get; set; }
        public string TenHangSX { get; set; }
        public string DonViTinh { get; set; }
        public int SL_TaiSan { get; set; }
        public int SoLuong { get; set; }
    }
}
