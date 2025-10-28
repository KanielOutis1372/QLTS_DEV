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
namespace TNG_TaiSan.DonHang.ToTrinh
{
    public partial class frmToTrinh_Sua : Form
    {
        public int iID_Totrinh = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public List<ListPhuTung> lstPhuTungDaChon = new List<ListPhuTung>();
        public frmToTrinh_Sua()
        {
            InitializeComponent();
            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);

            fg.AutoSizeRow(0);
        }

        private void frmToTrinh_Sua_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh(); 
            Load_ccbLoaiDonHang(); 
            Load_ThongTin_ToTrinh();

            // thêm data từ fg vào list
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                string sTenTaiSan = fg.GetDataDisplay(i, "TenTaiSan");
                string sKyHieu = fg.GetDataDisplay(i, "KyHieu");
                string sDVT = fg.GetDataDisplay(i, "DonViTinh");
                string sTenHangSX = fg.GetDataDisplay(i, "TenHangSX");
                decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                DateTime? NgayThueDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayThueDuKien"))
                                            ? (DateTime?)null
                                            : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayThueDuKien"));
                DateTime? NgayTraDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayTraDuKien"))
                                            ? (DateTime?)null
                                            : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayTraDuKien"));
                decimal dThoiGianThue = fg.GetDecimalValue(i, "ThoiGianThue");
                decimal dTG_TT = fg.GetDecimalValue(i, "TG_TT");
                decimal dThanhTien = fg.GetDecimalValue(i, "ThanhTien");
                string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                lstPhuTungDaChon.Add(new ListPhuTung(iID_ChungLoaiTS, sTenTaiSan, sKyHieu, sDVT, sTenHangSX,
                                              dDonGia, 0, "", dSoLuong, NgayThueDuKien, NgayTraDuKien, dThoiGianThue, dTG_TT, dThanhTien, sGhiChu));
            }
        }

        #region Load dữ liệu

        private void Load_cbbNhaCungCap()
        {
            int iID_LoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString());
            switch(iID_LoaiDonHang) {
                case 13:
                case 14:
                    Classes.clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
                    DataTable dtncc = ncc.DanhSach();
                    cbbDonViChoMuon.Properties.DataSource = dtncc;
                    break;
                case 385:
                    clsToTrinh NhaCungCap = new clsToTrinh();
                    //DataTable dtTS = NhaCungCap.DanhSachNhaCungCapTheoLoai(Convert.ToInt32(cbbLoaiDonHang.EditValue));
                    //layoutControlItem8.Text = "CN cho thuê *";
                    //cbbDonViChoMuon.Properties.DataSource = dtTS;
                    break;
            }
        } 

        private void Load_ThongTin_ToTrinh()
        {
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dtTT = toTrinh.ToTrinh_SelectOne(iID_Totrinh);
            if (dtTT.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = dtTT.Rows[0]["MaChiNhanh_Gui"].ToString();
                cbbLoaiDonHang.EditValue = Convert.ToInt32(dtTT.Rows[0]["iddmLoaiDonHang"]);
                Load_cbbNhaCungCap();
                txtSoToTrinh.Text = dtTT.Rows[0]["SoToTrinh"].ToString();
                dtpNgay.Value = Convert.ToDateTime(dtTT.Rows[0]["NgayLap"]);
                txtTenToTrinh.Text = dtTT.Rows[0]["TenToTrinh"].ToString();
                txtNoiDung.Text = dtTT.Rows[0]["NoiDung"].ToString();
                cbbDonViChoMuon.EditValue = dtTT.Rows[0]["idNhaCungCap"].ToString() == "" ? 0 : Convert.ToInt32(dtTT.Rows[0]["idNhaCungCap"].ToString());

                DataTable dtChiTiet = new DataTable();
                dtChiTiet = toTrinh.Select_ChiTiet_WID_ToTrinh(iID_Totrinh);  
                fg.SetDataSource(dtChiTiet, true); 
            }
            Load_cbbNhaCungCap();
        }

        private void TinhTongTien()
        {
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    fg.SetData(i, "ThanhTien",
                        Convert.ToDouble(Convert.ToDouble(fg.GetData(i, "DonGia")) *
                        Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                }
            }
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14 | Convert.ToInt32(cbbLoaiDonHang.EditValue) == 385)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    fg.SetData(i, "ThanhTien",
                        Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                        Convert.ToDouble(fg.GetData(i, "ThoiGianThue")) *
                        Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                }
            }
            fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        }

        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
        }

        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dt;
        }
         
        private void Load_ViTriCot()
        {
            fg.Cols["CungCapDuKien_DenNgay"].Visible = false;
            fg.Cols["CungCapDuKien_TuNgay"].Visible = false;
            fg.Cols["NgayThueDuKien"].Visible = false;
            fg.Cols["NgayTraDuKien"].Visible = false;
            fg.Cols["ThoiGianThue"].Visible = false;
            fg.Cols["TG_TT"].Visible = false; 
            
            switch (Convert.ToInt32(cbbLoaiDonHang.EditValue))
            {
                case 13: //mua
                    { 
                        break;
                    }
                case 14: //thuê ngoài
                    {
                        fg.Cols["NgayThueDuKien"].Visible = true;
                        fg.Cols["NgayTraDuKien"].Visible = true;
                        fg.Cols["ThoiGianThue"].Visible = true;
                        break;
                    }
                case 385: //thuê nội bộ
                    {
                        fg.Cols["NgayThueDuKien"].Visible = true;
                        fg.Cols["NgayTraDuKien"].Visible = true;
                        fg.Cols["ThoiGianThue"].Visible = true;
                        break;
                    }
            } 
            fg.AutoSizeRows();
        }
          

        private void Tinh_Tong()
        {
            if (fg.Rows.Count > fg.Rows.Fixed)
            {
                if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13)
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode)
                            continue;
                        fg.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                    }
                }
                if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14)
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode)
                            continue;
                        fg.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg.GetData(i, "ThoiGianThue")) *
                            Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                    }
                }
            }
            fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        }
        #endregion

        #region button
        private void btnLuaChon_Click(object sender, EventArgs e)
        { 
            frmLuachonChungLoai frmluaChon = new frmLuachonChungLoai();  
            if (frmluaChon.ShowDialog() == DialogResult.OK)
            {
                // đổ data đã chọn lên fg chi tiết
                foreach (var item in frmluaChon.lstPhuTung)
                {
                    int irow = fg.Rows.Count;
                    fg.Rows.Add();
                    fg.SetData(irow, "ID_ChungLoaiTS", item.idChungLoai);
                    fg.SetData(irow, "TenTaiSan", item.sTenChungLoai);
                    fg.SetData(irow, "KyHieu", item.sKyHieu);
                    fg.SetData(irow, "DonViTinh", item.sDVT);
                    fg.SetData(irow, "TenHangSX", item.tenhangSX);
                    fg.SetData(irow, "SoLuong", item.iSoLuong);
                    fg.SetData(irow, "DonGia", item.dDonGia);
                    fg.SetData(irow, "ThanhTien", item.ThanhTien);
                }
                fg.SetSTT();
            }
            fg.AutoSizeRows();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingUpdate();
        }

        private void HandlingUpdate()
        {
            try
            {
                if (string.IsNullOrEmpty(cbbChiNhanh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanh.Focus();
                    return;
                }
                
                if (string.IsNullOrEmpty(txtSoToTrinh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Số tờ trình", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoToTrinh.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtTenToTrinh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tên dự án", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenToTrinh.Focus();
                    return;
                } 
                if (string.IsNullOrEmpty(cbbLoaiDonHang.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Loại đơn hàng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbLoaiDonHang.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(dtpNgay.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Ngày lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgay.Focus();
                    return;
                }
                if (fg.Rows.Count <= fg.Rows.Fixed)
                {
                    MessageBox.Show("Yêu cầu chọn chủng loại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    if (fg.GetDecimalValue(i, "SoLuong") <= 0 || fg.GetDataDisplay(i, "SoLuong") == "")
                    {
                        MessageBox.Show("Sô lượng <= 0 hoặc đang trống tại dòng " + (fg.GetIntValue(i, "STT")), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14 || Convert.ToInt32(cbbLoaiDonHang.EditValue) == 385) // thuê ngoài/ thuê nội bộ
                    {
                        if (fg.GetDecimalValue(i, "ThoiGianThue") <= 0 || fg.GetDataDisplay(i, "ThoiGianThue") == "")
                        {
                            MessageBox.Show("Thời gian thuê <= 0 hoặc đang trống tại dòng " + (fg.GetIntValue(i, "STT")), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                #region LƯU TỜ TRÌNH
                clsToTrinh toTrinh = new clsToTrinh();
                string sTenToTrinh = txtTenToTrinh.Text;
                DateTime daNgayLap = dtpNgay.Value;
                string sNoiDung = txtNoiDung.Text;
                string NguoiSua = GlobalModuls.Global.glbUName;
                DateTime NgaySua = DateTime.Now;
                int iID_NhaCC = string.IsNullOrEmpty(cbbDonViChoMuon.EditValue.ToString())
                                                        ? 0
                                                        : Convert.ToInt32(cbbDonViChoMuon.EditValue);

                toTrinh.ToTrinh_Update(iID_Totrinh, sTenToTrinh, daNgayLap, sNoiDung, NguoiSua, NgaySua);
                #endregion

                #region LƯU TỜ TRÌNH CHI TIẾT
                clsToTrinh_ChiTiet toTrinh_CT = new clsToTrinh_ChiTiet();
                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add("ID_ToTrinh", typeof(int));
                dt.Columns.Add("ID_ChungLoaiTS", typeof(int));
                dt.Columns.Add("SoLuong", typeof(double));
                dt.Columns.Add("DonGia", typeof(double));
                dt.Columns.Add("GhiChu", typeof(string));
                dt.Columns.Add("ID_NhaCC", typeof(int));
                dt.Columns.Add("ThoiGianThue", typeof(double));
                dt.Columns.Add("NgayThueDuKien", typeof(DateTime));
                dt.Columns.Add("NgayTraDuKien", typeof(DateTime));

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    int iID = fg.GetIntValue(i, "ID");
                    int iID_ToTrinh = fg.GetIntValue(i, "ID_ToTrinh");
                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    double dSoLuong = Convert.ToDouble(fg.GetDecimalValue(i, "SoLuong"));
                    double dDonGia = Convert.ToDouble(fg.GetDecimalValue(i, "DonGia"));
                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    double dThoiGianThue = fg.GetDataDisplay(i, "TG_TT") == "" ? 0 : Convert.ToDouble(fg.GetDecimalValue(i, "TG_TT"));
                    DateTime? daNgayThueDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayThueDuKien"))
                                                        ? (DateTime?)null
                                                        : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayThueDuKien"));
                    DateTime? daNgayTraDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayTraDuKien"))
                                                    ? (DateTime?)null
                                                    : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayTraDuKien"));
                    dt.Rows.Add(iID, iID_Totrinh, iID_ChungLoaiTS, dSoLuong, dDonGia, sGhiChu, iID_NhaCC, dThoiGianThue, daNgayThueDuKien, daNgayTraDuKien);
                }

                if (dt.Rows.Count > 0)
                {
                    toTrinh.ToTrinh_ChiTiet_Update_V2(iID_Totrinh, dt);
                }

                #endregion
                new Alert().ShowSuccess("Lưu thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new Alert().ShowWarning("Lưu thất bại");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {

        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }
        #endregion

        #region sự kiện
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            try
            {
                if (fg.GetIntValue(e.Row, "SoLuong") < 0)
                {
                    MessageBox.Show("Số lượng <= 0!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    fg.SetData(e.Row, "SoLuong", 1);
                }

                if (fg.GetIntValue(e.Row, "DonGia") < 0)
                {
                    MessageBox.Show("Đơn giá < 0!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    fg.SetData(e.Row, "DonGia", 0);
                }

                /// tự động tính thời gian thuê máy
                var a = Convert.ToDateTime(fg.GetData(e.Row, "NgayThueDuKien"));
                var b = Convert.ToDateTime(fg.GetData(e.Row, "NgayTraDuKien"));
                double ThangThue = 0.0;
                double ThangThueTT = 0.0;
                if (a.Date != b.Date)
                {
                    ThangThueTT = TinhSoThang(a, b);
                    ThangThue = TinhSoThangLamTron(a, b);
                }

                fg.SetData(e.Row, "ThoiGianThue", ThangThue);
                fg.SetData(e.Row, "TG_TT", ThangThueTT);

                int iID_LoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString());
                decimal dSoLuong = fg.GetDecimalValue(e.Row, "SoLuong");
                decimal dDonGia = fg.GetDecimalValue(e.Row, "DonGia");
                switch (iID_LoaiDonHang)
                {
                    case 13: // mua
                        decimal dThanhTien = dSoLuong * dDonGia;
                        fg.SetData(e.Row, "ThanhTien", dThanhTien);
                        break;
                    case 14: // mượn
                    case 385: // thuê mội bộ
                        decimal dTG_TT = fg.GetDecimalValue(e.Row, "TG_TT");
                        decimal dThanhTienThueMuon = dSoLuong * dTG_TT * dDonGia;
                        fg.SetData(e.Row, "ThanhTien", dThanhTienThueMuon);
                        break;
                }
            }
            catch { }
            
        }

        public double TinhSoThang(DateTime startDate, DateTime endDate)
        {
            // Tính số năm và tháng
            int years = endDate.Year - startDate.Year;
            int months = endDate.Month - startDate.Month + (years * 12);

            // Tính phần ngày
            int daysInStartMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
            int daysInEndMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);

            // Tính tỷ lệ ngày trong tháng đầu
            double startMonthFraction = (double)(daysInStartMonth - startDate.Day + 1) / daysInStartMonth;

            // Tính tỷ lệ ngày trong tháng cuối
            double endMonthFraction = (double)endDate.Day / daysInEndMonth;

            // Điều chỉnh số tháng với phần thập phân
            double totalMonths = months + startMonthFraction + endMonthFraction - 1;

            return totalMonths;
        }

        public double TinhSoThangLamTron(DateTime startDate, DateTime endDate)
        {
            // Tính số năm và tháng
            int years = endDate.Year - startDate.Year;
            int months = endDate.Month - startDate.Month + (years * 12);

            // Tính phần ngày
            int daysInStartMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
            int daysInEndMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);

            // Tính tỷ lệ ngày trong tháng đầu
            double startMonthFraction = (double)(daysInStartMonth - startDate.Day + 1) / daysInStartMonth;

            // Tính tỷ lệ ngày trong tháng cuối
            double endMonthFraction = (double)endDate.Day / daysInEndMonth;

            // Điều chỉnh số tháng với phần thập phân
            double totalMonths = months + startMonthFraction + endMonthFraction - 1;

            return Math.Round(totalMonths, 2);
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "IsDelete"] = true;
                fg.Rows[i].Visible = false;
            }
        }

        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Load_ViTriCot();
        }
        #endregion
    }
}
