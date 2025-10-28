using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    public partial class frmDonDatHang_Sua : Form
    {
        public int iDonHang = 0;
        public frmDonDatHang_Sua()
        {
            InitializeComponent();
        }
        private void frmLapDonDatHang_Sua_Load(object sender, EventArgs e)
        {
            Load_cbbChiNhanh();
            Load_cbbNhaCC();
            Load_ccbLoaiDonHang();
            Load_ThongTinDonHang();
        }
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
            cbbLoaiDonHang.Properties.DataSource = dt;
            cbbLoaiDonHang.EditValue = dt.Rows[0]["ID"];
        }
       
        private void Load_ThongTinDonHang()
        {
            clsDonDatHang donHang = new clsDonDatHang();
            DataTable dtTT = donHang.DonDatHang_SelectOne(iDonHang);
            if (dtTT.Rows.Count > 0)
            {
                txtSoDonHang.Text = dtTT.Rows[0]["So_DonDatHang"].ToString();
                txtTenDonHang.Text = dtTT.Rows[0]["TenDonHang"].ToString();
                dtpNgayDatHang.Value = Convert.ToDateTime(dtTT.Rows[0]["NgayDatHang"]);
                cbbNhaCC.EditValue = dtTT.Rows[0]["ID_NhaCC"];
                cbbLoaiDonHang.EditValue = dtTT.Rows[0]["iddmLoaiDonHang"];
                cbbChiNhanh.EditValue = dtTT.Rows[0]["MaChiNhanh_Lap"];
                clsDonDatHang cls = new clsDonDatHang();
                DataTable dt = cls.DonDatHang_ChiTiet(iDonHang);
                fg.SetDataSource(dt, true);
                fg.AutoSizeRows();
                TinhThanhTien();
                //fg.AddSummaryRowAuto();
                switch (Convert.ToUInt32(cbbLoaiDonHang.EditValue))
                {
                    case 13:
                    case 395:
                        fg.Cols["ThoiGianThue"].Visible = false;
                        fg.Cols["ThueTuNgay"].Visible = false;
                        fg.Cols["ThueDenNgay"].Visible = false;
                        break;
                    case 14:
                        fg.Cols["ThoiGianThue"].Visible = true;
                        fg.Cols["ThueTuNgay"].Visible = true;
                        fg.Cols["ThueDenNgay"].Visible = true;  
                        break;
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
                if (txtTenDonHang.Text.Trim() == "")
                {
                    MessageBox.Show("Tên đơn hàng trống !!!");
                    return;
                }
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (i == 2) continue;
                    if (fg.GetDecimalValue(i, "SoLuong") >= Decimal.MaxValue
                        | fg.GetDecimalValue(i, "ThanhTien") >= Decimal.MaxValue
                        | fg.GetDecimalValue(i, "DonGia") >= Decimal.MaxValue)
                    {
                        MessageBox.Show("Vượt MAX");
                        return;
                    }
                }
                clsDonDatHang donHang = new clsDonDatHang();
                string sTenDonHang = txtTenDonHang.Text;
                DateTime daNgayDatHang = Convert.ToDateTime(dtpNgayDatHang.Text);
                int iID_NhaCC = Convert.ToInt32(cbbNhaCC.EditValue);
                string NguoiSua = GlobalModuls.Global.glbUName;
                DateTime NgaySua = DateTime.Now;
                donHang.DonDatHang_Update(iDonHang, sTenDonHang, daNgayDatHang, iID_NhaCC, NguoiSua, NgaySua);

                #region UPDATE CHI TIẾT ĐƠN HÀNG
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
                    int iID_DonHangChiTiet = fg.GetIntValue(i, "ID_DonHangCT");
                    int iID_DonDatHang = fg.GetIntValue(i, "ID_DonDatHang");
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
                    string strNgayTu = fg.GetDataDisplay(i, "ThueTuNgay");
                    DateTime tempTu;
                    if (!string.IsNullOrWhiteSpace(strNgayTu) && DateTime.TryParse(strNgayTu, out tempTu))
                        dThueTuNgay = tempTu;

                    // Xử lý ngày thuê đến
                    object dThueDenNgay = DBNull.Value;
                    string strNgayDen = fg.GetDataDisplay(i, "ThueDenNgay");
                    DateTime tempDen;
                    if (!string.IsNullOrWhiteSpace(strNgayDen) && DateTime.TryParse(strNgayDen, out tempDen))
                        dThueDenNgay = tempDen;
                    string ghiChu = fg.GetDataDisplay(i, "GhiChu");
                    dtDonHangCT.Rows.Add(iID_DonHangChiTiet, iID_DonDatHang, iID_ToTrinhCT, iID_ChungLoaiTS, soLuong, donGia, fThoiGianThue, dThueTuNgay, dThueDenNgay, ghiChu);
                }
                DataTable dtCheck = donHang.DonHangChiTiet_Update(dtDonHangCT);
                if (dtCheck.Rows.Count > 0)
                {
                    new Alert().ShowSuccess("Cập nhật đơn hàng thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                #endregion
            }
            catch
            {
                new Alert().ShowError("Cập nhật không thành công!!");
            }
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

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            try
            {
                var idToTrinhCT = fg.GetIntValue(e.Row, "ID_ToTrinhCT");
                var soLuong = fg.GetDecimalValue(e.Row, "SoLuong");
                var iSL_TheoTT = fg.GetDecimalValue(e.Row, "SL_TheoTT");
                if (soLuong <= 0)
                {
                    fg.SetData(e.Row, "SoLuong", fg.GetData(e.Row, "SL_TheoTT"));
                    MessageBox.Show("Số lượng đặt <= 0 tại dòng " + e.Row + " !!!");
                    return;
                }
                if (fg.GetDecimalValue(e.Row, "DonGia") < 0)
                {
                    MessageBox.Show("Đơn giá < 0 tại dòng " + e.Row + " !!!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    fg.SetData(e.Row, "DonGia", 0);
                    fg.SetData(e.Row, "ThanhTien", 0);
                }
                if (soLuong > iSL_TheoTT)
                {
                    fg.SetData(e.Row, "SoLuong", fg.GetData(e.Row, "SL_TheoTT"));
                    MessageBox.Show("Số lượng đặt > số lượng theo tờ trình tại dòng " + e.Row + " !!!");
                    return;
                }
                double thanhtien = Convert.ToDouble(fg.GetData(e.Row, "DonGia")) * Convert.ToDouble(fg.GetData(e.Row, "SoLuong"));
                fg.SetData(e.Row, "ThanhTien", thanhtien);
                int iddmLoaiDonHang = (cbbLoaiDonHang.EditValue != null && !string.IsNullOrEmpty(cbbLoaiDonHang.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiDonHang.EditValue) : 0;
                if (iddmLoaiDonHang == 14)// thuê
                {
                    var a = Convert.ToDateTime(fg.GetData(e.Row, "ThueTuNgay"));
                    var b = Convert.ToDateTime(fg.GetData(e.Row, "ThueDenNgay"));
                    double ThangThueTT = 0.0;
                    double ThangThue = 0.0;
                    if (a.Date != b.Date)
                    {
                        ThangThueTT = TinhSoThang(a, b);
                        ThangThue = TinhSoThangLamTron(a, b);
                    }

                    fg.SetData(e.Row, "ThoiGianThue", ThangThue);
                    fg.SetData(e.Row, "ThoiGianThueTT", ThangThueTT);
                    thanhtien = Convert.ToDouble(fg.GetData(e.Row, "DonGia")) * Convert.ToDouble(fg.GetData(e.Row, "SoLuong")) * ThangThueTT;
                    fg.SetData(e.Row, "ThanhTien", thanhtien);
                }
            }
            catch (OverflowException ex)
            {
                MessageBox.Show("Giá trị quá lớn hoặc quá nhỏ!\nVui lòng điều chỉnh lại!!!", "Lỗi đơn giá", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Đã có lỗi xảy ra!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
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

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {

            try
            {
                if (e.KeyCode == Keys.Delete)
                {
                    fg.RemoveItem(fg.RowSel);
                    fg.SetSTT();
                }
            }
            catch (Exception)
            {
                return;
            }
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                fg.RemoveItem(fg.RowSel);
                fg.SetSTT();
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
