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
    public partial class frmDonDatHang_ThemMoi : Form
    {
        #region INIT
        private int LoaiDonHangThue = 14;
        private int LoaiDonHangMua = 13;
        public frmDonDatHang_ThemMoi()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmLapDonDatHang_ThemMoi_Load(object sender, EventArgs e)
        {
            Load_cbbChiNhanh();
            Load_cbbNhaCC();
            Load_ccbLoaiDonHang();

            //Load_Cols_HienThi();
            fg.AutoSizeRows();
        }

        #endregion

        #region LOAD DATA

        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            //DataRow dRow = dt.NewRow();
            //dRow[0] = "";
            //dRow[1] = "Tất cả";
            //dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            //cbbChiNhanh.EditValue = "";
        }

        private void Load_cbbNhaCC()
        {
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
            DataTable dtNcc = cls.DanhSach();
            cbbNhaCC.Tag = 0;
            cbbNhaCC.Properties.DataSource = dtNcc;
            cbbNhaCC.Tag = 1;
        }

        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            // remove đơn hàng thuê nội bộ
            DataRow[] rows = dt.Select("ID = 385");
            if (rows.Length > 0)
            {
                dt.Rows.Remove(rows[0]); // Chỉ xóa dòng đầu tiên tìm thấy
            }
            cbbLoaiDonHang.Properties.DataSource = dt;
        }

        private void Load_cbbNhaCungCap()
        {
            //clsToTrinh NhaCungCap = new clsToTrinh();
            //DataTable dtTS = NhaCungCap.DanhSachNhaCungCapTheoLoai(Convert.ToInt32(cbbLoaiDonHang.EditValue));
            //cbbNhaCC.Properties.DataSource = dtTS;
        }
        #endregion

        #region BUTTON CLICK
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LuuDuLieu();
        }
        private bool KiemTraDuLieu()
        {
            #region Validate DonHang
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Chi nhánh lập trống!!!.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(dtpNgayDatHang.Text))
            {
                MessageBox.Show("Ngày đặt hàng trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(cbbLoaiDonHang.Text))
            {
                MessageBox.Show("Loại đơn hàng trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(cbbNhaCC.Text))
            {
                MessageBox.Show("Nhà cung cấp trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            #endregion
            #region Validate ChiTiet
            int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;

            var totalRows = fg.Rows.Count;
            // Trừ đi các hàng đặc biệt
            var count = totalRows - 1;
            if (count < 1)
            {
                MessageBox.Show("Danh sách chủng loại/Tài sản trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode == true) continue;
                if (!fg.Rows[i].Visible) continue;

                if (iddmLoaiDonHang == LoaiDonHangThue && (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayThueDuKien")) || string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayTraDuKien"))))
                {
                    MessageBox.Show("Ngày thuê / trả thuê không hợp lệ dòng " + fg.GetIntValue(i, "STT") + "!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (iddmLoaiDonHang == LoaiDonHangThue && (fg.GetDataDisplay(i, "ThoiGianThue") == "" || fg.GetDecimalValue(i, "ThoiGianThue") <= 0))
                {
                    MessageBox.Show("Ngày thuê / trả thuê không hợp lệ dòng  " + fg.GetIntValue(i, "STT") + "!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                //if ((fg.GetDataDisplay(i, "DonGia") == "" || fg.GetDecimalValue(i, "DonGia") <= 0))
                //{
                //    MessageBox.Show("Nhập đơn giá dòng" + (i), "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    return false;
                //}

                if (fg.GetDecimalValue(i, "DonGia") < 0)
                {
                    MessageBox.Show("ĐƠn giá < 0 tại dòng" + fg.GetIntValue(i, "STT") + "!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            #endregion
            return true;
        }

        private void LuuDuLieu()
        {
            try
            {
                if (!KiemTraDuLieu())
                {
                    return;
                }
                #region Luu Dơn Hang
                clsDonDatHang donHang = new clsDonDatHang();
                string tenDonHang = txtTenDonHang.Text.Trim();
                if (string.IsNullOrEmpty(tenDonHang))
                {
                    if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13) 
                        tenDonHang = "Đơn hàng mua MMTB" + " - " + cbbNhaCC.Text + " " + "Tháng " + dtpNgayDatHang.Value.Month;
                    if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 395)
                        tenDonHang = "Đơn hàng mua PT.VTK" + " - " + cbbNhaCC.Text + " " + "Tháng " + dtpNgayDatHang.Value.Month;
                    if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14)
                        tenDonHang = "Đơn hàng thuê MMTB" + " - " + cbbNhaCC.Text + " " + "Tháng " + dtpNgayDatHang.Value.Month;
                }

                DateTime daNgayDatHang = Convert.ToDateTime(dtpNgayDatHang.Text);
                string nguoiTao = GlobalModuls.Global.glbUName;
                DateTime daNgayTao = DateTime.Now;
                int iddmTrangThai = 82;
                bool tonTai = true;
                int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;
                int idLoaiTaiSan = 0;// Cho phép 1 đơn hàng chọn được nhiều khối /loại tài sản
                int idNhaCC = Convert.ToInt32(cbbNhaCC.EditValue);
                string sMaChiNhanh_Lap = cbbChiNhanh.EditValue.ToString();
                DataTable dtInsert = donHang.DonDatHang_Insert(sMaChiNhanh_Lap, tenDonHang, daNgayDatHang, idNhaCC, nguoiTao
                                            , daNgayTao, iddmTrangThai, tonTai, iddmLoaiDonHang, idLoaiTaiSan);
                #endregion

                if (dtInsert.Rows.Count > 0)
                {
                    #region LUU CHITIET
                    int iID_DonDatHang = Convert.ToInt32(dtInsert.Rows[0]["New_ID"]);
                    DataTable dtDonHangCT = new DataTable();
                    dtDonHangCT.Columns.Add("ID_DonDatHang_ChiTiet", typeof(int));
                    dtDonHangCT.Columns.Add("ID_DonDatHang", typeof(int));
                    dtDonHangCT.Columns.Add("ID_ToTrinhCT", typeof(int));
                    dtDonHangCT.Columns.Add("ID_ChungLoaiTS", typeof(int));
                    dtDonHangCT.Columns.Add("SoLuong", typeof(decimal));
                    dtDonHangCT.Columns.Add("DonGia", typeof(decimal));
                    dtDonHangCT.Columns.Add("ThoiGianThue", typeof(decimal));
                    dtDonHangCT.Columns.Add("ThueTuNgay", typeof(DateTime));
                    dtDonHangCT.Columns.Add("ThueDenNgay", typeof(DateTime));
                    dtDonHangCT.Columns.Add("GhiChu", typeof(string));

                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        int iID_ToTrinhCT = fg.GetIntValue(i, "ID_ToTrinhCT");
                        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        decimal soLuong = fg.GetIntValue(i, "SoLuong");
                        decimal donGia = fg.GetDecimalValue(i, "DonGia");
                        // Xử lý thời gian thuê
                        decimal fThoiGianThue = 0;
                        string strThoiGian = fg.GetDataDisplay(i, "ThoiGianThueTT");
                        if (!string.IsNullOrWhiteSpace(strThoiGian))
                        {
                            decimal temp;
                            if (decimal.TryParse(strThoiGian, out temp))
                                fThoiGianThue = temp;
                        }

                        // Xử lý ngày thuê từ
                        object dThueTuNgay = DBNull.Value;
                        string strNgayTu = fg.GetDataDisplay(i, "NgayThueDuKien");
                        DateTime tempTu;
                        if (!string.IsNullOrWhiteSpace(strNgayTu) && DateTime.TryParse(strNgayTu, out tempTu))
                            dThueTuNgay = tempTu;

                        // Xử lý ngày thuê đến
                        object dThueDenNgay = DBNull.Value;
                        string strNgayDen = fg.GetDataDisplay(i, "NgayTraDuKien");
                        DateTime tempDen;
                        if (!string.IsNullOrWhiteSpace(strNgayDen) && DateTime.TryParse(strNgayDen, out tempDen))
                            dThueDenNgay = tempDen;
                        string ghiChu = fg.GetDataDisplay(i, "GhiChu");
                        dtDonHangCT.Rows.Add(0, iID_DonDatHang, iID_ToTrinhCT, iID_ChungLoaiTS, soLuong, donGia, fThoiGianThue, dThueTuNgay, dThueDenNgay, ghiChu);
                    }
                    DataTable dtCheck = donHang.DonHangChiTiet_Insert(dtDonHangCT);
                    if (dtCheck.Rows.Count > 0)
                    {
                        new Alert().ShowSuccess("Tạo đơn hàng thành công!");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    #endregion
                }
            }
            catch
            {
                new Alert().ShowError("Có lỗi xảy ra!");
                return;
            }
        }

        private void btnChonToTrinh_Click(object sender, EventArgs e)
        {
            // Gọi form lựa chọn tờ trinh
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh lập!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue.ToString()) : 0;
            if (idLoaiDonHang == 0)
            {
                MessageBox.Show("Bạn phải chọn loại đơn hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var frmChonToTrinh = new frmChonToTrinh();
            frmChonToTrinh.idLoaidDonHang = idLoaiDonHang;
            frmChonToTrinh.sMaChiNhanh_Lap = cbbChiNhanh.EditValue.ToString();
            if (frmChonToTrinh.ShowDialog() == DialogResult.OK)
            {
                fg.SetDataSource(frmChonToTrinh.dtChiTietTT, true);
            }
            TinhThanhTien();
            fg.SetSTT();
        }
        
        private bool KiemTraTrungChungLoaiTS(int idChungLoai, int soLuong)
        {
            var table = fg.ToDataTable();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (!fg.GetBoolValue(i, "IsDelete") && fg.GetIntValue(i, "ID_ChungLoaiTS") == idChungLoai)
                {
                    fg.SetData(i, "SoLuong", soLuong); // Set lại số lượng lấy từ db
                    return true;
                }
            }
            return false;
        }

        private void AddNewRowOnGrid(string tenTaiSan, int idChungLoai
                                    , int idToTrinhCT, string sSoToTrinh, string kyHieu
                                    , string dvt, int soLuong, decimal donGia
                                    , int idNhaCC, string ghiChu, string tenChiNhanh
                                    , string soToTrinh, DateTime ngayThueDuKien, DateTime NgayTraDuKien
                                    , double ThoiGianThue)
        {
            int irow = fg.Rows.Count;
            fg.Rows.Add();
            fg[irow, "ID_ChungLoaiTS"] = idChungLoai;
            fg[irow, "TenTaiSan"] = tenTaiSan;
            fg[irow, "ID_ToTrinhCT"] = idToTrinhCT;
            fg[irow, "SoToTrinh"] = sSoToTrinh;
            fg[irow, "KyHieu"] = kyHieu;
            fg[irow, "DonViTinh"] = dvt;
            fg[irow, "SoLuong"] = soLuong == 0 ? 1 : soLuong;
            fg[irow, "DonGia"] = donGia;
            fg[irow, "ID_NhaCC"] = idNhaCC;
            fg[irow, "GhiChu"] = ghiChu;
            fg[irow, "TenChiNhanh"] = tenChiNhanh;
            fg[irow, "SoToTrinh"] = soToTrinh;
            int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;

            if (iddmLoaiDonHang == LoaiDonHangThue)
            {
                fg[irow, "NgayThueDuKien"] = ngayThueDuKien;
            }
        }

        #endregion

        #region EVENTS'S CONTROL
        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            var idToTrinhCT = fg.GetIntValue(e.Row, "ID_ToTrinhCT");
            var soLuong = fg.GetDecimalValue(e.Row, "SoLuong");

            clsToTrinh cls = new clsToTrinh();
            DataTable dt = cls.ToTrinh_ChiTiet_SelectOne(idToTrinhCT);
            if (dt.Rows.Count > 0)
            {
                if (soLuong > Convert.ToDecimal(dt.Rows[0]["SoLuong"]))
                {
                    MessageBox.Show("Số lượng không được vượt quá số lượng trình", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    fg.SetData(fg.Row, "SoLuong", Convert.ToDecimal(dt.Rows[0]["SoLuong"]));
                    return;
                }
            }

            if (fg.GetDecimalValue(e.Row, "SoLuong") <= 0)
            {
                MessageBox.Show("Số lượng đặt hàng <= 0 tại dòng" + fg.GetIntValue(e.Row, "STT") + " !!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                fg.SetData(e.Row, "SoLuong", 1);
            }

            if (fg.GetDecimalValue(e.Row, "DonGia") < 0)
            {
                MessageBox.Show("Đơn giá < 0 tại dòng tại dòng" + fg.GetIntValue(e.Row, "STT") + " !!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                fg.SetData(e.Row, "DonGia", 0);
                fg.SetData(e.Row, "ThanhTien", 0);
            }

            double thanhtien = Convert.ToDouble(fg.GetData(e.Row, "DonGia")) * Convert.ToDouble(fg.GetData(e.Row, "SoLuong"));
            fg.SetData(e.Row, "ThanhTien", thanhtien);
            int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;
            if (iddmLoaiDonHang == LoaiDonHangThue)// thuê
            {
                var a = Convert.ToDateTime(fg.GetData(e.Row, "NgayThueDuKien"));
                var b = Convert.ToDateTime(fg.GetData(e.Row, "NgayTraDuKien"));
                double ThangThueTT = 0.0;
                double ThangThue = 0.0;
                if (a.Date != b.Date)
                {
                    ThangThueTT = TinhSoThang(a, b);
                    ThangThue = TinhSoThangLamTron(a, b);
                }

                fg.SetData(e.Row, "ThoiGianThue", ThangThue);
                fg.SetData(e.Row, "ThoiGianThue", ThangThue);

                thanhtien = Convert.ToDouble(fg.GetData(e.Row, "DonGia")) * Convert.ToDouble(fg.GetData(e.Row, "SoLuong")) * ThangThueTT;
                fg.SetData(e.Row, "ThanhTien", thanhtien);
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                //fg.HideSelectedRows();
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }

        private void xoa1DongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.HideSelectedRows();
            fg.SetSTT();
        }


        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg);
            Load_ViTriCot();
            Load_cbbNhaCungCap();
        }

        #region METHOD
        private void Load_Cols_HienThi()
        {
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên chủng loại");
            fg.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fg.Merge(0, 1, "DonViTinh", "DonViTinh", "DVT");
            fg.Merge(1, 1, "SL_TheoToTrinh", "SL_TheoToTrinh", "Theo tờ trình");
            fg.Merge(1, 1, "SL_DaDatHang", "SL_DaDatHang", "Đã đặt hàng");
            fg.Merge(1, 1, "SoLuong", "SoLuong", "Đặt hàng");
            fg.Merge(0, 0, "SL_TheoToTrinh", "SoLuong", "Số lượng");
            fg.Merge(0, 1, "DonGia", "DonGia", "Đơn giá");
            fg.Merge(0, 1, "NgayThueDuKien", "NgayThueDuKien", "Ngày thuê dự kiến");
            fg.Merge(0, 1, "NgayTraDuKien", "NgayTraDuKien", "Ngày kết thúc sử dụng");
            fg.Merge(0, 1, "ThoiGianThue", "ThoiGianThue", "Thời gian thuê (tháng)");
            fg.Merge(0, 1, "ThanhTien", "ThanhTien", "Thành tiền");
            fg.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh đề nghị");
            fg.Merge(0, 1, "GhiChu", "GhiChu", "Ghi chú");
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

            return totalMonths;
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
        private void TinhThanhTien()
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode)
                    continue;
                double thanhtien = Convert.ToDouble(fg.GetData(i, "DonGia")) * Convert.ToDouble(fg.GetData(i, "SoLuong"));
                fg.SetData(i, "ThanhTien", thanhtien);
            }
        }
        private void Load_ViTriCot()
        {
            fg.Cols["ThoiGianThue"].Visible = false;
            fg.Cols["NgayThueDuKien"].Visible = false;
            fg.Cols["NgayTraDuKien"].Visible = false;
            fg.Cols["DonGia"].Visible = true;
            fg.Cols["ThanhTien"].Visible = true;
            int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;

            if (iddmLoaiDonHang == LoaiDonHangThue)// thuê
            {
                fg.Cols["ThoiGianThue"].Visible = true;
                fg.Cols["NgayThueDuKien"].Visible = true;
                fg.Cols["NgayTraDuKien"].Visible = true;
            }
            else if (iddmLoaiDonHang == LoaiDonHangMua) //mua
            {
                fg.Cols["DonGia"].Visible = true;
                fg.Cols["ThanhTien"].Visible = true;
            }
        }

        #endregion


        #endregion

    }
}
