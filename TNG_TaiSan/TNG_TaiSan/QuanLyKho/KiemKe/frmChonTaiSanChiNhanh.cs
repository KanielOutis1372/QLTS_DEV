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
using TNG_TaiSan.DanhMuc;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmChonTaiSanChiNhanh : Form
    {
        public List<ListChon_TaiSanKiemKe> lstTaiSan = new List<ListChon_TaiSanKiemKe>();
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
       public string maChiNhanhQL = "";
        #region LOAD FORM
        public frmChonTaiSanChiNhanh()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            fg.Cols.Frozen = fg.Cols["Chon"].Index + 1;
        }
        private void frmChonTaiSanChiNhanh_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanhQL();
            Load_ccbChiNhanhSD();
            Load_ccbLoaiTaiSan();
        }
        public void Load_ccbChiNhanhQL()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0); 
            cbbChiNhanhQL.Properties.DataSource = dt;
            cbbChiNhanhQL.Tag = 0;
            cbbChiNhanhQL.EditValue = maChiNhanhQL; 
        }
        public void Load_ccbChiNhanhSD()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanhSD.Properties.DataSource = dt;
            cbbChiNhanhSD.Tag = 0;
            cbbChiNhanhSD.EditValue = maChiNhanhQL; 
        }
        
        public void Load_ccbLoaiTaiSan()
        {
             
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            DataTable dtTS = loaiTS.DanhSach();
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.Tag = 0;
            cbbLoaiTaiSan.EditValue = 0; 
        }
        public void Load_ccbNhomTaiSan()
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
       
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_ccbNhomTaiSan();
        }
        private void cbbNhomTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion

        #region LOAD DỮ LIỆU
        private void cbbChiNhanhQL_EditValueChanged(object sender, EventArgs e)
        {
             
        }
        private void cbbChiNhanhSD_EditValueChanged(object sender, EventArgs e)
        {
           
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        { 
            Load_fg();
        }
        private void Load_fg()
        {
            if (cbbChiNhanhQL.EditValue == null | cbbChiNhanhSD.EditValue == null)
            {
                return;
            }
            string cnQuanLy = cbbChiNhanhQL.EditValue.ToString();
            string cnSuDung= cbbChiNhanhSD.EditValue.ToString();
        
            int loaiTaiSan = 0;
            if (cbbLoaiTaiSan.EditValue != null)
            {
                loaiTaiSan = (int)cbbLoaiTaiSan.EditValue;
            }
            int nhomTaiSan = 0;
            if (cbbNhomTaiSan.EditValue != null)
            {
                nhomTaiSan = (int)cbbNhomTaiSan.EditValue;
            }
            DataTable dt = new clsKho_KiemKe().ChonTaiSan(cnQuanLy,cnSuDung,loaiTaiSan,nhomTaiSan);
            
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.AddSummaryRowAuto(); 
        }

        #endregion

        #region CHỌN
        private void btnChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var chon = new ListChon_TaiSanKiemKe();
                    chon.idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                    chon.tenTaiSan = fg.GetDataDisplay(i, "TenTaiSan");
                    chon.hangSX = fg.GetDataDisplay(i, "TenHangSX");
                    chon.soThe = fg.GetDataDisplay(i, "SoThe_TaiSan");
                    chon.kyHieu = fg.GetDataDisplay(i, "KyHieu");
                    chon.soMay = fg.GetDataDisplay(i, "soMay");
                    chon.chiNhanhQL = fg.GetDataDisplay(i, "CN_QuanLy");
                    chon.chiNhanhSD = fg.GetDataDisplay(i, "CN_SuDung");
                    chon.tenViTri = fg.GetDataDisplay(i, "TenViTri");
                    chon.tinhTrang = fg.GetDataDisplay(i, "TinhTrang");
                    chon.trangThai = fg.GetDataDisplay(i, "TrangThai");
                    chon.nguonGoc = fg.GetDataDisplay(i, "NguonGoc");
                    lstTaiSan.Add(chon);
                }
            }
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
        #endregion
        
        
    }
    public class ListChon_TaiSanKiemKe
    {
        public int idTaiSan { get; set; }
        public string tenTaiSan { get; set; }
        public string hangSX { get; set; }
        public string soThe { get; set; } 
        public string kyHieu { get; set; } 
        public string soMay { get; set; }
        public string chiNhanhQL { get; set; }
        public string chiNhanhSD { get; set; } 
        public string tenViTri { get; set; }
        public string tinhTrang { get; set; }
        public string trangThai { get; set; } 
        public string nguonGoc { get; set; } 
    } 
}
