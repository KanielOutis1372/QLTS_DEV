using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmLuaChonPhuTung_TheoChiNhanh : Form
    {
        public string machinhanh;
        public List<listPhuTung> lstPhuTung = new List<listPhuTung>();
        public List<listPhuTung> lstPhuTungSelected = new List<listPhuTung>();
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmLuaChonPhuTung_TheoChiNhanh()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
            fg.AutoSizeRow(0);
        }

        private void frmLuaChonPhuTung_TheoChiNhanh_Load(object sender, EventArgs e)
        {
            fg.AllowEditing = true;
            cbbThang.SelectedIndexChanged -= cbbThang_SelectedIndexChanged;
            cbbChiNhanh_CapPhat.EditValueChanged -= cbbChiNhanh_CapPhat_EditValueChanged;
            cbbKho.EditValueChanged -= cbbKho_EditValueChanged;
            cbbLoaiTaiSan.EditValueChanged -= cbbLoaiTaiSan_EditValueChanged;
            for (int i = 1; i <= 12; i++)
            {
                cbbThang.Items.Add(i);
            }
            cbbThang.Tag = 0;
            cbbThang.SelectedText = DateTime.Now.Month.ToString();
            cbbThang.Tag = 1;

            DataTable dtCN = new clsHeThong_Append().ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dtCN.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dtCN.Rows.InsertAt(dRow, 0);
            cbbChiNhanh_CapPhat.Properties.DataSource = dtCN;
            cbbChiNhanh_CapPhat.EditValue = machinhanh;

            //clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            //DataTable dtTS = taiSan.DanhSach();
            //DataRow newRow = dtTS.NewRow();
            //newRow[0] = 0;
            //newRow[1] = "Tất cả";
            //dtTS.Rows.InsertAt(newRow, 0);
            //cbbLoaiTaiSan.Properties.DataSource = dtTS;
            //cbbLoaiTaiSan.EditValue = 0;

            Load_cbbLoaiTaiSan();

            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(machinhanh);
            DataRow newRow = dt.NewRow();
            //newRow[0] = 0;
            //newRow[1] = "Tất cả";
            //dt.Rows.InsertAt(newRow, 0);
            cbbKho.Properties.DataSource = dt;
            //cbbKho.Tag = 0;
            //cbbKho.Tag = 1;
            //if (dt.Rows.Count > 0)
            //{
            //    cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            //}

            cbbThang.SelectedIndexChanged += cbbThang_SelectedIndexChanged;
            cbbChiNhanh_CapPhat.EditValueChanged += cbbChiNhanh_CapPhat_EditValueChanged;
            cbbKho.EditValueChanged += cbbKho_EditValueChanged;
            cbbLoaiTaiSan.EditValueChanged += cbbLoaiTaiSan_EditValueChanged;

            //Load_fg();
        }

        public void Load_cbbLoaiTaiSan()
        {
            ////Loại tài sản chỉ lấy phụ tùng và vật tư khác
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            DataTable dtTS = new DataTable();
            dtTS.Columns.Add("ID_LoaiTaiSan", typeof(int));
            dtTS.Columns.Add("TenLoai", typeof(string));
            DataTable dtCheck = loaiTS.DanhSach();
            DataRow newRow = dtCheck.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtCheck.Rows.InsertAt(newRow, 0);
            foreach (DataRow dr in dtCheck.Rows)
            {
                if (Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 0
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 9
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 10
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 11
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 12
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 13
                    || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 15)
                {
                    DataRow row = dtTS.NewRow();
                    row["ID_LoaiTaiSan"] = dr["ID_LoaiTaiSan"];
                    row["TenLoai"] = dr["TenLoai"];
                    dtTS.Rows.Add(row);
                }
            }
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = 0;
        }

        private void Load_fg()
        {
            //clsSC_YeuCau yeucau = new clsSC_YeuCau();
            //DataTable dt = yeucau.DanhSachPhuTung(machinhanh, Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbThang.Text));
            //fg.SetDataSource(dt, true);
            if (cbbKho.Text == "") { 
                MessageBox.Show("Chọn kho cấp phát !!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsSC_YeuCau yeucau = new clsSC_YeuCau();
            DataTable dt = yeucau.PhuTung_VatTuKhac(machinhanh, Convert.ToInt32(cbbKho.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbThang.Text));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("SL_TonKho", "SL_XuatTrongThang");

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                foreach (var item in lstPhuTungSelected)
                {
                    if (item.idChungLoai == fg.GetIntValue(i, "ID_ChungLoaiTS"))
                    {
                        fg.SetData(i, "Chon", true);
                        fg.SetData(i, "KhoiLuong", item.soLuong);
                    }
                }
            }
            VSCM.Base.Forms.WaitForm.CloseForm();

        }

        private void btnChonALL_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                fg[i, "Chon"] = true;
            }
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"Chon") == true)
                {
                    fg[i, "Chon"] = false;
                }
                
            }
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            lstPhuTung.Clear();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    listPhuTung chon = new listPhuTung();
                    chon.idChungLoai = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    chon.tenPhuTung = fg.GetDataDisplay(i, "TenTaiSan");
                    chon.kyHieu = fg.GetDataDisplay(i, "KyHieu");
                    chon.soLuong = fg.GetDecimalValue(i, "KhoiLuong");
                    chon.donViTinh = fg.GetDataDisplay(i, "DonViTinh");
                    chon.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    chon.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
                    lstPhuTung.Add(chon);
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.GetDecimalValue(e.Row, "KhoiLuong") > 0)
            {
                fg.SetData(e.Row, "Chon", true);
            }
            else
            {
                fg.SetData(e.Row, "Chon", false);
            }

            //if (fg.GetDecimalValue(e.Row, "SL_TonKho") == fg.GetDecimalValue(e.Row, "SL_XuatTrongThang")
            //    && fg.GetDecimalValue(e.Row, "SL_TonKho") == fg.GetDecimalValue(e.Row, "KhoiLuong")) return;

            //if (fg.GetDecimalValue(e.Row, "SL_TonKho") - fg.GetDecimalValue(e.Row, "SL_XuatTrongThang") - fg.GetDecimalValue(e.Row, "KhoiLuong") < 0)
            //{
            //    fg.SetData(e.Row, "KhoiLuong", fg.GetDecimalValue(e.Row, "SL_TonKho"));
            //    fg.SetData(e.Row, "Chon", false);
            //    MessageBox.Show("Vượt số lượng tồn!!!");
            //}

            if (fg.GetDecimalValue(e.Row, "KhoiLuong") > fg.GetDecimalValue(e.Row, "SL_TonKho"))
            {
                fg.SetData(e.Row, "KhoiLuong", fg.GetDecimalValue(e.Row, "SL_TonKho"));
                if (fg.GetDecimalValue(e.Row, "SL_TonKho") > 0) fg.SetData(e.Row, "Chon", true);
                else fg.SetData(e.Row, "Chon", false);
                MessageBox.Show("Vượt số lượng tồn!!!");
            }
            //if (fg.GetDecimalValue(e.Row, "KhoiLuong") > fg.GetDecimalValue(e.Row, "SL_TonKho") && fg.GetDecimalValue(e.Row, "SL_TonKho") > 0)
            //{
            //    fg.SetData(e.Row, "KhoiLuong", fg.GetDecimalValue(e.Row, "SL_TonKho"));
            //    fg.SetData(e.Row, "Chon", false);
            //}
            //if (fg.GetDecimalValue(e.Row, "SL_TonKho") < 0)
            //{
            //    fg.SetData(e.Row, "KhoiLuong", 0);
            //    fg.SetData(e.Row, "Chon", false);
            //}

            //if (fg.GetDecimalValue(e.Row, "SL_TonKho") > 0) {
            //    fg.SetData(e.Row, "Chon", true);
            //}

            
            //fg.SetData(e.Row, "Chon", true);
        }

        private void cbbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbChiNhanh_CapPhat_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(machinhanh);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }

            Load_fg();
        }
    }

    public class listPhuTung {
        public int idChungLoai { get; set; }
        public string tenPhuTung { get; set; }
        public string kyHieu { get; set; }
        public string donViTinh { get; set; }
        public decimal soLuong { get; set; }
        public string sGhiChu { set; get; }
        public int iID_Kho { set; get; }

        public listPhuTung() { }

        public listPhuTung(int idChungLoai, decimal soLuong) {
            this.idChungLoai = idChungLoai;
            this.soLuong = soLuong;
        }
    }
}
