using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmSC_PhuTung_ThemMoi : Form
    {
        public string machinhanh = "";
        public int iId_YeuCau = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public DataTable dtDaCo = null;
        public frmSC_PhuTung_ThemMoi()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);

            fg.AutoSizeRow(0);
        }

        private void frmSC_PhuTung_ThemMoi_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 12; i++)
            {
                cbbThang.Items.Add(i);
            }
            cbbThang.Tag = 0;
            cbbThang.SelectedText = DateTime.Now.Month.ToString();
            cbbThang.Tag = 1;
            Load_cbbLoaiTaiSan();
            
        }

        private void Load_fg() {
            clsSC_YeuCau yeucau = new clsSC_YeuCau();
            DataTable dt = yeucau.DanhSachPhuTung(machinhanh, Convert.ToInt32(cbbLoaiTaiSan.EditValue), 0);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        public void Load_cbbLoaiTaiSan()
        {
            ////Loại tài sản chỉ lấy phụ tùng và vật tư khác
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            //DataTable dtTS = new DataTable();
            //dtTS.Columns.Add("ID_LoaiTaiSan", typeof(int));
            //dtTS.Columns.Add("TenLoai", typeof(string));
            DataTable dtCheck = loaiTS.DanhSach();
            //foreach (DataRow dr in dtCheck.Rows)
            //{
            //    if (Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 5 || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 9)
            //    {
            //        DataRow row = dtTS.NewRow();
            //        row["ID_LoaiTaiSan"] = dr["ID_LoaiTaiSan"];
            //        row["TenLoai"] = dr["TenLoai"];
            //        dtTS.Rows.Add(row);
            //    }
            //}
            cbbLoaiTaiSan.Properties.DataSource = dtCheck;
            cbbLoaiTaiSan.EditValue = 9;
        }

        private void btnChonALL_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "ischon") == true)
                {
                    fg[i, "Chon"] = true;
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetBoolValue(i, "Chon") == true)
                    {
                        clsSC_CapPhuTung phutung = new clsSC_CapPhuTung();
                        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        string sDonViTinh = fg.GetDataDisplay(i, "DonViTinh");
                        double fSoLuong = 1;
                        double dSL_YC = Convert.ToDouble(fg.GetData(i, "SL_YeuCau"));
                        if (dSL_YC == 0) {
                            MessageBox.Show("Số lượng yêu cầu đang trống dòng " + (i - 1));
                            return;
                        }
                        if (Convert.ToDouble(fg.GetData(i, "KhoiLuongDaCap")) > 0)
                        {
                            fSoLuong = Convert.ToDouble(fg.GetData(i, "KhoiLuongDaCap"));
                        }
                        if (dSL_YC < fSoLuong) {
                            MessageBox.Show("Số lượng cấp vượt quá số lượng yêu cầu tại dòng " + (i - 1));
                            return;
                        }
                        string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        DateTime NgayCap = DateTime.Now;
                        phutung.SC_CapPhuTung_Insert(iId_YeuCau, iID_ChungLoaiTS, sGhiChu, dSL_YC, fSoLuong, NgayCap);
                    }
                }
                new Alert().ShowSuccess("Thêm mới phụ tùng thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new Alert().ShowWarning("Thêm mới phụ tùng thất bại");
            }
        }

        private void cbbNhomTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.GetDecimalValue(e.Row, "KhoiLuongDaCap") > fg.GetDecimalValue(e.Row, "SL_TrongKho") )
            {
                MessageBox.Show("Không được cấp vượt quá số lượng trong kho!!!");
                fg.SetData(e.Row, "KhoiLuongDaCap", fg.GetDecimalValue(e.Row, "SL_TrongKho"));
            }
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "ischon") == true)
                {
                    fg[i, "Chon"] = false;
                }
            }
        }
    }

}
