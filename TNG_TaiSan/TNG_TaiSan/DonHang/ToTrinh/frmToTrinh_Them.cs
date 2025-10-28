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
    public partial class frmToTrinh_Them : Form
    {
        public int idLoaiTS = 0;
        public int idLoaiDonHang = 0;
        public string sMaChiNhanh = "";
        public string sMaBoPhan = "";
        public List<ListPhuTung> lstPhuTungDaChon = new List<ListPhuTung>();
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public DataTable data = new DataTable();

        public frmToTrinh_Them()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);
        }

        private void frmToTrinh_Them_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh(); 
            Load_ccbLoaiDonHang();
            dtpNgay.Value = DateTime.Now;
            Load_cbbNhaCungCap(); 
            if (data.Rows.Count > 0)
            {
                fg.SetDataSource(data, true);
            }
            fg.AutoSizeRows();
        } 

        #region Load combobox  
        private void Load_cbbNhaCungCap()
        {
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            DataTable dtncc = ncc.DanhSach();
            cbbDonViChoMuon.Properties.DataSource = dtncc;
        }

        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
            if (sMaChiNhanh != "")
            {
                cbbChiNhanh.EditValue = sMaChiNhanh;
            }
        }

        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dt;
            if (idLoaiDonHang != 0)
            {
                cbbLoaiDonHang.EditValue = idLoaiDonHang; 
            }
            else
            {
                cbbLoaiDonHang.EditValue = dt.Rows[0]["ID"]; 
            } 
        }
        #endregion 

        #region button
        private void btnLuaChon_Click(object sender, EventArgs e)
        { 
            frmLuachonChungLoai frmluaChon = new frmLuachonChungLoai();   
            if (frmluaChon.ShowDialog() == DialogResult.OK)
            {
                // đổ data lên fg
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
                    fg.SetData(irow, "GiaThamKhao", item.dDonGia);
                    fg.SetData(irow, "DonGia", item.dDonGia);
                    fg.SetData(irow, "ThanhTien", item.ThanhTien);
                }
                fg.SetSTT();
            }
            fg.AutoSizeRows();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbbChiNhanh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanh.Focus();
                    return;
                }
               
                if (string.IsNullOrEmpty(txtTenToTrinh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tên dự án", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenToTrinh.Focus();
                    return;
                } 
                if (string.IsNullOrEmpty(dtpNgay.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Ngày lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgay.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbLoaiDonHang.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Loại đơn hàng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbLoaiDonHang.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtSoToTrinh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Số tờ trình", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoToTrinh.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(cbbDonViChoMuon.Text) && Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString()) == 385)
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh muốn thuê", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbDonViChoMuon.Focus();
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

                #region Xu ly to trinh
                clsToTrinh toTrinh = new clsToTrinh();
                int iIddmLoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue);
                int iID_LoaiTaiSan = 0;
                string sSoToTrinh = "[Tự động]";
                string sTenToTrinh = txtTenToTrinh.Text;
                DateTime daNgayLap = dtpNgay.Value;
                string sMaChiNhanh_Gui = Convert.ToString(cbbChiNhanh.EditValue);
                DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                int iIddmTrangThai = 71;
                string sNoiDung = txtNoiDung.Text;
                bool bTonTai = true;
                string Cancu = "";
                int iID_NhaCC = Convert.ToInt32(cbbDonViChoMuon.EditValue);
                string sNguoiTao = GlobalModuls.Global.glbUName;
                DataTable dt = new DataTable();
                dt = toTrinh.ToTrinh_Insert(iIddmLoaiDonHang, iID_LoaiTaiSan, sSoToTrinh, sTenToTrinh, daNgayLap,
                                       sMaChiNhanh_Gui, sNguoiTao, daNgayTao, iIddmTrangThai, sNoiDung, bTonTai, Cancu);
                #endregion

                #region Xu ly chi tiet to trinh
                if (dt.Rows.Count > 0)
                {
                    int idTrinh_new = Convert.ToInt32(dt.Rows[0]["New_ID"]);
                    //toTrinh.UpdateSoToTrinh(idTrinh_new); 
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode)
                            continue;
                        int iID_ToTrinh = idTrinh_new;
                        int iID_ChungLoai = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        double fSoLuong = Convert.ToDouble(fg.GetData(i, "SoLuong"));
                        string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        double fDonGia = Convert.ToDouble(fg.GetData(i, "DonGia"));
                        int iID_DMLoaiDonGia = 0;
                        decimal iThoiGianThue = 0;
                        int iID_LoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue);
                        switch (iID_LoaiDonHang)
                        {
                            case 13: // mua 
                            case 395: // mua
                                toTrinh.ChiTiet_ThemMoi_TTMuaMMTB(iID_ToTrinh, iID_ChungLoai, fSoLuong, sGhiChu, fDonGia, iID_NhaCC);
                                break;
                            case 14: // thuê
                                iThoiGianThue = fg.GetDecimalValue(i, "TG_TT");
                                DateTime daNgayTraDuKien = Convert.ToDateTime(fg.GetData(i, "NgayTraDuKien"));
                                DateTime daNgayThueDuKien = Convert.ToDateTime(fg.GetData(i, "NgayThueDuKien"));
                                toTrinh.ChiTiet_ThemMoi_TTThue(iID_ToTrinh, iID_ChungLoai, fSoLuong, fDonGia, sGhiChu, iID_NhaCC, iThoiGianThue, daNgayThueDuKien, daNgayTraDuKien, iID_DMLoaiDonGia);
                                break;
                        }
                    }
                } 

                #endregion
                new Alert().ShowSuccess("Lưu thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception Err)
            {
                MessageBox.Show("Lưu thất bại, vui lòng điền đầy đủ các thông tin!!!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            int iID_ChungLoaiTS = fg.GetIntValue(fg.RowSel, "ID_ChungLoaiTS");
            lstPhuTungDaChon.RemoveAll(item => item.idChungLoai == iID_ChungLoaiTS);
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }
        #endregion

        #region hàm tính

        private void Tinh_Tong()
        {
            int iID_LoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString());
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                switch (iID_LoaiDonHang)
                {
                    case 13: // mua
                        decimal dThanhTien = dSoLuong * dDonGia;
                        fg.SetData(i, "ThanhTien", dThanhTien);
                        break;
                    case 14: // mượn
                    case 385: // thuê mội bộ
                        decimal dTG_TT = fg.GetDecimalValue(i, "TG_TT");
                        decimal dThanhTienThueMuon = dSoLuong * dTG_TT * dDonGia;
                        fg.SetData(i, "ThanhTien", dThanhTienThueMuon);
                        break;
                }
            }
            //fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        } 

        #endregion

        #region sự kiện

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                //fg.DeleteSelectedRows();
                //fg.SetSTT();
                //Tinh_Tong();
                int iID_ChungLoaiTS = fg.GetIntValue(fg.RowSel, "ID_ChungLoaiTS");
                lstPhuTungDaChon.RemoveAll(item => item.idChungLoai == iID_ChungLoaiTS);
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_ViTriCot();
        }

        private double TinhSoThang(DateTime startDate, DateTime endDate)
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

        private double TinhSoThangLamTron(DateTime startDate, DateTime endDate)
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

        private double CalculateMonths(DateTime start, DateTime end)
        {
            double daysBetween = (end - start).TotalDays;
            double months = daysBetween / 30.4375; // Trung bình 1 tháng có 30.4375 ngày
            return Math.Round(months, 2);
        } 

        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Load_ViTriCot();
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

        private void cbbLoaiDonHang_EditValueChanged_1(object sender, EventArgs e)
        {
            idLoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue);
            Load_ViTriCot();
            Load_cbbNhaCungCap();
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString()) == 385)
            {
                layoutControlItem8.Text = "CN cho thuê *";
            }
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString()) == 13 | Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString()) == 14)
            {
                layoutControlItem8.Text = "Nhà cung cấp";
            }
            Tinh_Tong();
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
                    case 13: // mua MMTB
                    case 395: // mua PT.VTK
                        decimal dThanhTien = dSoLuong * dDonGia;
                        fg.SetData(e.Row, "ThanhTien", dThanhTien);
                        break;
                    case 14: // mượn
                        decimal dTG_TT = fg.GetDecimalValue(e.Row, "TG_TT");
                        decimal dThanhTienThueMuon = dSoLuong * dTG_TT * dDonGia;
                        fg.SetData(e.Row, "ThanhTien", dThanhTienThueMuon);
                        break;
                }

                fg.AutoSizeRows();

                //Tinh_Tong();
                //câp nhật lại dữ liệu các trường trong list đã chọn

                #region update data in list
                var iID_ChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
                var donGia = fg.GetDecimalValue(e.Row, "DonGia");
                var soLuong = fg.GetDecimalValue(e.Row, "SoLuong");
                DateTime ngayThueDuKien = Convert.ToDateTime(fg.GetDataDisplay(e.Row, "NgayThueDuKien"));
                DateTime ngayTraDuKien = Convert.ToDateTime(fg.GetDataDisplay(e.Row, "NgayTraDuKien"));
                var thoiGianThue = fg.GetDecimalValue(e.Row, "ThoiGianThue");
                var TG_TT = fg.GetDecimalValue(e.Row, "TG_TT");
                var thanhTien = fg.GetDecimalValue(e.Row, "ThanhTien");
                string ghiChu = fg.GetDataDisplay(e.Row, "GhiChu");

                var phuTung = lstPhuTungDaChon.FirstOrDefault(p => p.idChungLoai == iID_ChungLoaiTS);
                if (phuTung != null)
                {
                    phuTung.dDonGia = donGia;
                    phuTung.iSoLuong = soLuong;
                    phuTung.NgayThueDuKien = ngayThueDuKien;
                    phuTung.NgayTraDuKien = ngayTraDuKien;
                    phuTung.ThoiGianThueMuon = thoiGianThue;
                    phuTung.ThoiGianThueMuonThucTe = TG_TT;
                    phuTung.ThanhTien = thanhTien;
                    phuTung.GhiChu = ghiChu;
                }
                #endregion
            }
            catch
            {
            }
        }

        #endregion
         
    }
}
