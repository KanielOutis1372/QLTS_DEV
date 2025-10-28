using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DanhMuc;

namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    public partial class frmChonToTrinh : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        private DataTable dtDH;
        public int idLoaidDonHang= 0;
        public string sMaChiNhanh_Lap = "";
        public List<ChiTietToTrinhMua> listChiTietTTMua = new List<ChiTietToTrinhMua>();
        public List<ChiTietToTrinhThue> listChiTietTTThue = new List<ChiTietToTrinhThue>();
        public DataTable dtChiTietTT = new DataTable();
        public frmChonToTrinh()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList.AddFilterControl(txtSoTT);
            m_oLocList.AddFilterControl(txtChiNhanh);
            fg.AutoSizeRow(0);
        }

        private void frmChonToTrinh_Load(object sender, EventArgs e)
        {

            cbbNam.SelectedIndexChanged -= cbbNam_SelectedIndexChanged;
            cbbThang.SelectedIndexChanged -= cbbThang_SelectedIndexChanged;
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            Load_cbbNam();
            Load_cbbThang();
            Load_cbbChiNhanh();
            Load_fg();
            //Load_mapNhaCC();
            cbbNam.SelectedIndexChanged += cbbNam_SelectedIndexChanged;
            cbbThang.SelectedIndexChanged += cbbThang_SelectedIndexChanged;
            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;

            // define dtChiTietTT
            dtChiTietTT.Columns.Add("iddmLoaiDonHang", typeof(int));
            dtChiTietTT.Columns.Add("SoToTrinh", typeof(string));
            dtChiTietTT.Columns.Add("TenChiNhanh", typeof(string));
            dtChiTietTT.Columns.Add("ID_ToTrinhCT", typeof(int));
            dtChiTietTT.Columns.Add("ID_ChungLoaiTS", typeof(int));
            dtChiTietTT.Columns.Add("TenNhaCC", typeof(string));
            dtChiTietTT.Columns.Add("TenTaiSan", typeof(string));
            dtChiTietTT.Columns.Add("KyHieu", typeof(string));
            dtChiTietTT.Columns.Add("DonViTinh", typeof(string));
            dtChiTietTT.Columns.Add("ThoiGianThue", typeof(float));
            dtChiTietTT.Columns.Add("ThoiGianThueTT", typeof(float));
            dtChiTietTT.Columns.Add("NgayThueDuKien", typeof(DateTime));
            dtChiTietTT.Columns.Add("NgayTraDuKien", typeof(DateTime));
            dtChiTietTT.Columns.Add("DonGia", typeof(decimal));
            dtChiTietTT.Columns.Add("SoLuong", typeof(int));
            dtChiTietTT.Columns.Add("GhiChu", typeof(string));
            dtChiTietTT.Columns.Add("ThanhTien", typeof(decimal));
        }

        #region LOAD TỜ TRÌNH

        private void Load_cbbNam()
        {
            var dtnow = GlobalModuls.Global.NgayLV();
            cbbNam.Tag = 0;
            cbbNam.Items.Add(dtnow.AddYears(1).Year);
            cbbNam.Items.Add(dtnow.Year);
            for (int i = 1; i < 10; i++)
            {
                cbbNam.Items.Add(dtnow.AddYears(-i).Year);
            }
            cbbNam.Tag = 1;
            cbbNam.SelectedIndex = 1;
        }

        private void Load_cbbThang()
        {
            for (int i = 1; i <= 12; i++)
            {
                cbbThang.Items.Add(i);
            }
            cbbThang.Tag = 0;
            cbbThang.SelectedText = DateTime.Now.Month.ToString();
            cbbThang.Tag = 1;
        }

        private void Load_fg()
        {
            try
            {
                clsDonDatHang donHang = new clsDonDatHang();
                dtDH = donHang.DanhSachToTrinh(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cbbThang.Text), idLoaidDonHang, sMaChiNhanh_Lap);
                fg.SetDataSource(dtDH, true);
                m_oLocList.SetDataSource(dtDH);
                m_oLocList.Load_AllCombo();
                m_oLocList.FilterGrid();
                fg.ApplyFilters();
                if (fg.Rows.Count == fg.Rows.Fixed) new Alert().ShowInfo("Không có tờ trình nào!!!");
            }
            catch
            {
                MessageBox.Show("Hãy chọn đủ các thông tin cần thiết (*)");
                return;
            }
        }

        private void SetNCCTofg(int idNhaCC)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetIntValue(i, "ID_NhaCC") == 0)
                {
                    fg[i, "ID_NhaCC"] = idNhaCC;
                }
            }
        }

        private void Load_mapNhaCC()
        {
            var dt = new clsDM_NhaCungCap().DanhSach();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_NhaCC", dt, "ID_NhaCC", "TenVietTat", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void Load_cbbChiNhanh()
        {
            //clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            //DataTable dt = cls.DanhSach();
            //cbbChiNhanh.Properties.DataSource = dt;

            //cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen_v3();
        }

        #endregion

        #region BUTTON
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!HandlingValidate()) return;
                GetChiTietToTrinh();
                //new Alert().ShowSuccess("Tạo đơn thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new Alert().ShowError("Đã xảy ra lỗi!!!");
            }
        }
        private void GetChiTietToTrinh()
        {
            List<int> listID_ToTrinh = new List<int>();
            //1. Lấy danh sách tờ trình
            for (int i = 1; i < fg.Rows.Count; i++)
            {
                var chon = fg.GetBoolValue(i, "Chon");
                if (chon == true)
                {
                    var idToTrinh = fg.GetIntValue(i, "ID_ToTrinh");
                    listID_ToTrinh.Add(idToTrinh);
                }
            }
            //2. Lấy chi tiết tờ trình
            foreach (var idToTrinh in listID_ToTrinh)
            {
                DataTable dtData = new clsDonDatHang().NhaCungCap_InToTrinh(idToTrinh);
                foreach (DataRow row in dtData.Rows) dtChiTietTT.ImportRow(row);
            }
        }

        private List<ChiTietToTrinhMua> LayChiTietToTrinhMua(int idToTrinh)
        {
            List<ChiTietToTrinhMua> lst = new List<ChiTietToTrinhMua>();
            DataTable dtData = new clsToTrinh().Select_WID_ToTrinh(idToTrinh);
            if (dtData != null && dtData.Rows.Count > 0)
            {
                foreach (DataRow dr in dtData.Rows)
                {
                    if (string.IsNullOrEmpty(dr["GhiChu"].ToString()))
                    {
                        dr["GhiChu"] = " ";
                    }
                }
                var data = dtData;
                lst = new clsDB_Helper().ConvertDataTable<ChiTietToTrinhMua>(data);
            }
            return lst;
        }

        private List<ChiTietToTrinhThue> LayChiTietToTrinhThue(int idToTrinh)
        {
            List<ChiTietToTrinhThue> lst = new List<ChiTietToTrinhThue>();
            DataTable dtData = new clsDonDatHang().NhaCungCap_InToTrinh(idToTrinh);
            if (dtData != null && dtData.Rows.Count > 0)
            {
                foreach (DataRow dr in dtData.Rows)
                {
                    if (string.IsNullOrEmpty(dr["GhiChu"].ToString()))
                    {
                        dr["GhiChu"] = " ";
                    }
                }
                var data = dtData;
                lst = new clsDB_Helper().ConvertToList<ChiTietToTrinhThue>(data);
            }
            return lst;
        }

        private bool HandlingValidate()
        {
            int iCount = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon"))
                {
                    iCount++;
                    break;
                }
            }
            if (iCount == 0)
            {
                MessageBox.Show("Chưa có tờ trình nào được chọn!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "Chon"] = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                //if (string.IsNullOrEmpty(cbbChiNhanh.EditValue.ToString()))
                //{
                //    MessageBox.Show("Chọn chi nhánh đề nghị!!!", "Thông tin bộ lọc", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    return;
                //}

                Load_fg();
            }
            catch
            {
                MessageBox.Show("Chọn bộ lọc đầy đủ!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        #endregion

        #region EVENT
        List<int> lstChon = new List<int>();

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        //private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        //{
        //    int iID_ToTrinh = fg.GetIntValue(fg.RowSel, "ID_ToTrinh");
        //    int iID_NhaCC_Old = fg.GetIntValue(fg.RowSel, "ID_NhaCC");
        //    bool exists = dtDH.AsEnumerable()
        //                        .Any(row => row.Field<int>("ID_ToTrinh") == iID_ToTrinh
        //                                    && row.Field<int>("ID_NhaCC") != iID_NhaCC_Old);

        //    if (fg.GetBoolValue(fg.RowSel, "Chon"))
        //    {
        //        lstChon.Add(fg.GetIntValue(fg.RowSel, "ID_ToTrinh"));
        //    }
        //    else
        //    {
        //        lstChon.Remove(fg.GetIntValue(fg.RowSel, "ID_ToTrinh"));
        //    }

        //    if (exists)
        //    {
        //        VSCM.Base.Forms.WaitForm.ShowSplashScreen();
        //        // update nhacc trong totrinh
        //        new clsToTrinh().Update_NhaCC_By_ID_ToTrinh(fg.GetIntValue(fg.RowSel, "ID_ToTrinh"), fg.GetIntValue(fg.RowSel, "ID_NhaCC"));
        //        Load_fg();
        //        for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
        //        {
        //            foreach (var item in lstChon)
        //            {
        //                if (fg.GetIntValue(i, "ID_ToTrinh") == item)
        //                {
        //                    fg.SetData(i, "Chon", true);
        //                }
        //            }
        //        }
        //        VSCM.Base.Forms.WaitForm.CloseForm();
        //    }
        //}

        #endregion

    }
}
