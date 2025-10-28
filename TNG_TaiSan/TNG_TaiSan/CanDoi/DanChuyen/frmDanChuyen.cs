using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.CanDoi;
using C1.Win.C1FlexGrid;
using VSCM.Base.Controls;
using System.Globalization;
using TNG_TaiSan.CanDoi.DanChuyen;
using TNG_TaiSan.BangCanDoi.CanDoi;

namespace TNG_TaiSan.BangCanDoi.MaHang
{
    public partial class frmDanChuyen: Form
    {

        private int idMaHang = 0, iID_ViTri = 0, iID_DanChuyen = 0, iSL_ConThieu = 0, iID_Lenh = 0;
        private DateTime ngayBatDau, ngayKetThuc, currentDate;
        private string sTenViTri = "";
        private DataTable dtMaHang;
        private int iID_NhomTaiSan = -1, iSL_NhuCau = 0, iSL_DaDC = 0;
        private string sTenNhomTaiSan = "";

        private string sMaChiNhanh = "";
        private int iID_NhaCC = 0, iID_LoaiPhieu = 0, iSL = 0, iID_ChungLoaiTS = 0;
        private DateTime dNgayCC_TuNgay, dNgayCC_DenNgay;

        public frmDanChuyen()
        {
            InitializeComponent();

            // phân quyền
            //btnTaoMoi.KiemTraChucNang(4);
            //btnXoa.KiemTraChucNang(5);
        }

        private void frmDanChuyen_Load(object sender, EventArgs e)
        {

            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtCN = clsHT.GetDanhSach_ChiNhanh();
            DataRow dRowCN = dtCN.NewRow();
            dRowCN[0] = "";
            dRowCN[1] = "Tất cả";
            dtCN.Rows.InsertAt(dRowCN, 0);
            cbbChiNhanh.Properties.DataSource = dtCN;
            cbbChiNhanh.EditValue = GlobalModuls.Global.glbMaChiNhanh;
            //cbbChiNhanh.EditValue = "02";
            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;

            //dtpTuNgay.ValueChanged -= dtpTuNgay_ValueChanged;
            //dtpDenNgay.ValueChanged -= dtpDenNgay_ValueChanged;
            DateTime tuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime tuNgay_Temp = tuNgay;
            //tuNgay = tuNgay.AddMonths(-1);
            tuNgay = tuNgay.AddDays(-7);
            //DateTime tuNgay = DateTime.Now;
            DateTime denNgay = tuNgay_Temp.AddMonths(7).AddDays(-1);
            dtpTuNgay.Value = tuNgay;
            dtpDenNgay.Value = denNgay;
            //dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            //dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;

            //Load_fg();
            TimeLineMaHangChuyen();
            fgDC_NhomTS_HienThi();

            btnTaoMoi.Enabled = btnSuaDanChuyen.Enabled = btnXoa.Enabled = false;
            cbChuaDu.Checked = cbDaDu.Checked = cbThua.Checked = cbChuCoSL.Checked = true;
            fgDC_NhomTS.AutoSizeRows();

            fgDC_NhomTS_HienThi();
        }

        #region XỬ LÝ HIỂN THỊ 

        private void fgDC_NhomTS_HienThi()
        {
            fgDC_NhomTS.Merge(0, 1, "ID_NhomTaiSan", "ID_NhomTaiSan", "ID_NhomTaiSan");
            fgDC_NhomTS.Merge(0, 1, "STT", "STT", "STT");
            fgDC_NhomTS.Merge(0, 1, "TenNhomTaiSan", "TenNhomTaiSan", "Tên nhóm tài sản");
            fgDC_NhomTS.Merge(0, 1, "TenLoaiMay", "TenLoaiMay", "Tên nhóm công nghệ");
            fgDC_NhomTS.Merge(0, 1, "PAXuLy", "PAXuLy", "Phương án xử lý");

            fgDC_NhomTS.Merge(1, 1, "SL_NhuCau", "SL_NhuCau", "Nhu cầu");
            fgDC_NhomTS.Merge(1, 1, "TongNhuCau", "TongNhuCau", "Tổng nhu cầu");
            fgDC_NhomTS.Merge(1, 1, "SL_HienCo", "SL_HienCo", "Tổng hiện có trên tổ");
            fgDC_NhomTS.Merge(1, 1, "SoSanh", "SoSanh", "+/-");

            fgDC_NhomTS.Merge(1, 1, "SL_DaDanChuyen", "SL_DaDanChuyen", "Đã dàn chuyền");

            fgDC_NhomTS.Merge(1, 1, "SL_Mua", "SL_Mua", "Mua");
            fgDC_NhomTS.Merge(1, 1, "SL_Thue", "SL_Thue", "Thuê");
            fgDC_NhomTS.Merge(1, 1, "SL_Muon", "SL_Muon", "Mượn");

            fgDC_NhomTS.Merge(0, 0, "SL_NhuCau", "SoSanh", "Số lượng");
        }

        private void fg_HienThi()
        {
            fg.Merge(0, 1, "ID", "ID", "ID");
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenViTri", "TenViTri", "Tổ may");
        }
       
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fgDanChuyen_TBi.Tree.Column = fgDanChuyen_TBi.Cols["TenTaiSan"].Index;
            fgDanChuyen_TBi.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgDanChuyen_TBi.Tree.Show(1);

            //Cột bị group
            fgDanChuyen_TBi.Subtotal(AggregateEnum.Clear);
            fgDanChuyen_TBi.Subtotal(AggregateEnum.Count, 2, fgDanChuyen_TBi.Cols["TenNhomTaiSan"].Index, fgDanChuyen_TBi.Cols["TenNhomTaiSan"].Index, 1, "Nhóm: {0}");
            fgDanChuyen_TBi.AutoSizeRows();
            fgDanChuyen_TBi.AllowMerging = AllowMergingEnum.Nodes;
        }

        public void Grouping_fg2()
        {
            //Cột hiển thị group
            fgLenh.Tree.Column = fgLenh.Cols["TenTaiSan"].Index;
            fgLenh.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgLenh.Tree.Show(1);
            //Cột bị group
            fgLenh.Subtotal(AggregateEnum.Clear);
            fgLenh.Subtotal(AggregateEnum.Count, 2, fgLenh.Cols["TenNhomTaiSan"].Index, fgLenh.Cols["TenNhomTaiSan"].Index, 1, "Nhóm: {0}");
            fgLenh.AutoSizeRows();
            fgLenh.AllowMerging = AllowMergingEnum.Nodes;
        }

        #endregion XỬ LÝ HIỂN THỊ 

        #region LOAD DATA

        private void Load_fg()
        {
            fg.ClearRows();
            var dt = new clsMaHang().DanChuyen_DanhSachToMay(Convert.ToString(cbbChiNhanh.EditValue));
            fg.SetDataSource(dt, true);
            
            //fg.AutoSizeRows();
            fg_HienThi();
            LoadFg_cols();
            fg.Cols.Frozen = 3;
        }

        private void LoadViTri(DataTable dt)
        {
            fg.ClearRows();
            var uniqueValues = dt.AsEnumerable()
                             .Select(row => new 
                             { 
                                 ID_ViTri = row.Field<int>("ID_ViTri"), 
                                 TenViTri = row.Field<string>("TenViTri") 
                             })
                             .Distinct()
                             .ToList();

            // Tạo một DataTable mới để chứa kết quả duy nhất
            DataTable uniqueDt = new DataTable();
            uniqueDt.Columns.Add("ID", typeof(int));
            uniqueDt.Columns.Add("TenViTri", typeof(string));

            // Thêm các hàng duy nhất vào DataTable mới
            foreach (var item in uniqueValues)
            {
                uniqueDt.Rows.Add(item.ID_ViTri, item.TenViTri);
            }

            fg.SetDataSource(uniqueDt, true);

            fg_HienThi();
            LoadFg_cols();
            fg.Cols.Frozen = 3;
        }

        private void ClearMergesExceptFirstTwoRowsAndThreeColumns()
        {
            // Xóa các vùng gộp ngoại trừ 2 dòng đầu tiên và 3 cột đầu tiên
            for (int i = 0; i < fg.MergedRanges.Count; i++)
            {
                var range = fg.MergedRanges[i];

                // Kiểm tra xem phần gộp bắt đầu từ dòng thứ 3 và cột thứ 4 trở đi
                if (range.r1 >= 2 && range.c1 >= 3)
                {
                    fg.MergedRanges.RemoveAt(i);
                    i--; // Điều chỉnh chỉ số sau khi xóa một phần tử
                }
            }

            int startCol = 3; // Chỉ số cột bắt đầu xóa
            for (int col = fg.Cols.Count - 1; col >= startCol; col--)
            {
                fg.Cols.Remove(col);
            }
        }

        private void LoadFg_cols_old()
        {
            // Get start and end dates
            ClearMergesExceptFirstTwoRowsAndThreeColumns();

            DateTime startDate = dtpTuNgay.Value.Date;
            DateTime endDate = dtpDenNgay.Value.Date;

            // Define the starting column index for date columns
            int startColIndex = 3;

            // Set default cell size
            int cellSize = 22; // Set this to your desired size for a square cell

            // Define styles for Sundays
            CellStyle sundayStyle = fg.Styles.Add("Sunday");
            sundayStyle.BackColor = Color.DarkBlue;
            sundayStyle.ForeColor = Color.White;

            // Define style for today's date
            CellStyle todayStyle = fg.Styles.Add("Today");
            todayStyle.BackColor = Color.Yellow;
            todayStyle.ForeColor = Color.Black;

            DateTime currentDate = startDate;
            int startMonthColIndex = -1;

            // Track the start and end date of the current month
            DateTime monthStartDate = new DateTime(currentDate.Year, currentDate.Month, 1);
            DateTime monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);

            while (currentDate <= endDate)
            {
                // Adjust month start and end dates if necessary
                if (currentDate < monthStartDate)
                {
                    monthStartDate = new DateTime(currentDate.Year, currentDate.Month, 1);
                }

                if (currentDate > monthEndDate)
                {
                    monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);
                }

                // Add new column
                fg.Cols.Count++;
                int colIndex = fg.Cols.Count - 1;

                // Set width for cell
                fg.Cols[colIndex].Width = cellSize;
                fg.Cols[colIndex].Name = currentDate.ToString("dd/MM/yyyy");


                // Set the date for the second row
                fg[1, colIndex] = currentDate.Day;

                // Apply Sunday style if the current date is Sunday
                if (currentDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    fg.SetCellStyle(1, colIndex, sundayStyle);
                }

                // Apply today style if the current date is today
                if (currentDate.Date == DateTime.Today)
                {
                    fg.SetCellStyle(1, colIndex, todayStyle);
                }

                // Check if it's the start of a new month or the end of the range
                if (currentDate.Day == 1 || currentDate.Month != monthStartDate.Month)
                {
                    // Merge previous month's cells if it exists
                    if (startMonthColIndex != -1)
                    {
                        if (monthStartDate <= endDate && monthEndDate >= startDate)
                        {
                            fg.MergedRanges.Add(fg.GetCellRange(0, startMonthColIndex, 0, colIndex - 1));
                        }
                    }

                    // Set month header
                    fg[0, colIndex] = "Tháng " + currentDate.Month + "/" + currentDate.Year;
                    startMonthColIndex = colIndex;

                    // Update month start and end dates
                    monthStartDate = new DateTime(currentDate.Year, currentDate.Month, 1);
                    monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);
                }

                // Move to the next date
                currentDate = currentDate.AddDays(1);
            }

            // Merge the last month's cells
            if (startMonthColIndex != -1)
            {
                if (monthStartDate <= endDate && monthEndDate >= startDate)
                {
                    fg.MergedRanges.Add(fg.GetCellRange(0, startMonthColIndex, 0, fg.Cols.Count - 1));
                }
            }
        }

        private void LoadFg_cols()
        {
            // Get start and end dates
            ClearMergesExceptFirstTwoRowsAndThreeColumns();

            DateTime startDate = dtpTuNgay.Value.Date;
            DateTime endDate = dtpDenNgay.Value.Date;

            // Define the starting column index for date columns
            int startColIndex = 3;

            // Set default cell size
            int cellSize = 22; // Set this to your desired size for a square cell

            // Define styles for Sundays
            CellStyle sundayStyle = fg.Styles.Add("Sunday");
            sundayStyle.BackColor = Color.DarkBlue;
            sundayStyle.ForeColor = Color.White;

            // Define style for today's date
            CellStyle todayStyle = fg.Styles.Add("Today");
            todayStyle.BackColor = Color.Yellow;
            todayStyle.ForeColor = Color.Black;

            DateTime currentDate = startDate;
            int startMonthColIndex = -1; // Track the starting column index for each month

            // Track the start and end date of the current month
            DateTime monthStartDate = new DateTime(currentDate.Year, currentDate.Month, 1);
            DateTime monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);

            while (currentDate <= endDate)
            {
                // Add new column
                fg.Cols.Count++;
                int colIndex = fg.Cols.Count - 1;

                // Set width for cell
                fg.Cols[colIndex].Width = cellSize;
                fg.Cols[colIndex].Name = currentDate.ToString("dd/MM/yyyy");

                // Set the date for the second row
                fg[1, colIndex] = currentDate.Day;

                // Apply Sunday style if the current date is Sunday
                if (currentDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    fg.SetCellStyle(1, colIndex, sundayStyle);
                }

                // Apply today style if the current date is today
                if (currentDate.Date == DateTime.Today)
                {
                    fg.SetCellStyle(1, colIndex, todayStyle);
                }

                // Check if this is the first column of the month
                if (startMonthColIndex == -1)
                {
                    startMonthColIndex = colIndex; // Set the starting column for the first month
                }

                // Check if we have reached the end of the current month
                if (currentDate.Day == monthEndDate.Day || currentDate == endDate)
                {
                    // Merge columns for the month
                    fg.MergedRanges.Add(fg.GetCellRange(0, startMonthColIndex, 0, colIndex));

                    // Set the month header for the first day of the month
                    fg[0, startMonthColIndex] = "Tháng " + currentDate.Month + "/" + currentDate.Year;

                    // Update the start column index for the next month
                    startMonthColIndex = colIndex + 1;

                    // Move to the next month
                    monthStartDate = monthEndDate.AddDays(1);
                    monthEndDate = monthStartDate.AddMonths(1).AddDays(-1);
                }

                // Move to the next date
                currentDate = currentDate.AddDays(1);
            }

            // Handle the case for the last month range
            if (startMonthColIndex != -1 && currentDate > endDate)
            {
                fg.MergedRanges.Add(fg.GetCellRange(0, startMonthColIndex, 0, fg.Cols.Count - 1));
            }
        }

        private void TimeLineMaHangChuyen()
        {
            //var dt = new clsMaHang().DanChuyen_DanhSach(Convert.ToString(cbbChiNhanh.EditValue), dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
            var dt = new clsMaHang().ERP_DanChuyen_DanhSach(Convert.ToString(cbbChiNhanh.EditValue), dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
            dtMaHang = dt;

            XuLyHienThi_TimeLineDanChuyen(dt);
        }

        private void XuLyHienThi_TimeLineDanChuyen(DataTable dt)
        {
            // xử lý load vi trí tổ may
            LoadViTri(dt);

            CellStyle cs1 = fg.Styles.Add("isMin1");
            cs1.BackColor = Color.Orange;
            cs1.ForeColor = Color.White;

            CellStyle cs2 = fg.Styles.Add("isMin2");
            cs2.BackColor = Color.LimeGreen;
            cs2.ForeColor = Color.White;

            CellStyle cs3 = fg.Styles.Add("isMin3");
            cs3.BackColor = Color.BlueViolet;
            cs3.ForeColor = Color.White;

            CellStyle cs4 = fg.Styles.Add("isMin4");
            cs4.BackColor = Color.Red;
            cs4.ForeColor = Color.White;

            CellStyle cs5 = fg.Styles.Add("isMin5");
            cs5.BackColor = Color.MediumSlateBlue;
            cs5.ForeColor = Color.White;

            CellStyle cs6 = fg.Styles.Add("isMin6");
            cs6.BackColor = Color.Black;
            cs6.ForeColor = Color.White;

            CellStyle cs7 = fg.Styles.Add("isMin7");
            cs7.BackColor = Color.LightGray;
            cs7.ForeColor = Color.White;

            DateTime today = DateTime.Now.Date; // Lấy ngày hiện tại

            for (int iRow = fg.Rows.Fixed; iRow < fg.Rows.Count; iRow++)
            {
                int iIDVT = fg.GetIntValue(iRow, "ID");
                DataRow[] dcvt = dt.Select("ID_ViTri = " + iIDVT);

                for (int item = 0; item < dcvt.Length; item++)
                {
                    DataRow row = dcvt[item];
                    DateTime NgayVao = (DateTime)row["NgayBatDau"];
                    DateTime NgayRa = (DateTime)row["NgayKetThuc"];
                    int doMau = Convert.ToInt32(row["DoMau"]);

                    // Check if there is a next row
                    if (item + 1 < dcvt.Length)
                    {
                        DataRow nextRow = dcvt[item + 1];
                        DateTime nextNgayVao = (DateTime)nextRow["NgayBatDau"];

                        // If the next row's start date is less than the current row's end date
                        if (nextNgayVao <= NgayRa)
                        {
                            // Update the current row's end date to be the next row's start date minus one day
                            NgayRa = nextNgayVao.AddDays(-1);
                        }
                    }
                    if (NgayRa < dtpTuNgay.Value.Date) continue;

                    int posStart = 0;
                    int posEnd = 0;

                    //string nameColStart = fg.Cols[NgayVao.Date.ToString("dd/MM/yyyy")].Name;
                    //string nameColEnd = fg.Cols[NgayRa.Date.ToString("dd/MM/yyyy")].Name;

                    string nameColStart = NgayVao.Date.ToString("dd/MM/yyyy");
                    string nameColEnd = NgayRa.Date.ToString("dd/MM/yyyy");

                    posStart = fg.Cols.IndexOf(nameColStart);
                    if (posStart <= 0)
                    {
                        posStart = fg.Cols.IndexOf("TenViTri") + 1;
                    }
                    posEnd = fg.Cols.IndexOf(nameColEnd);

                    if (NgayVao.Date < dtpTuNgay.Value.Date)
                    {
                        nameColStart = dtpTuNgay.Value.Date.ToString("dd/MM/yyyy");
                    }

                    for (int col = posStart; col <= posEnd; col++)
                    {
                        switch (doMau)
                        {
                            case 1:
                                fg.SetCellStyle(iRow, col, cs1);
                                break;
                            case 2:
                                fg.SetCellStyle(iRow, col, cs2);
                                break;
                            case 3:
                                fg.SetCellStyle(iRow, col, cs3);
                                break;
                            case 4:
                                fg.SetCellStyle(iRow, col, cs4);
                                break;
                            case 5:
                                fg.SetCellStyle(iRow, col, cs5);
                                break;
                            case 6:
                                fg.SetCellStyle(iRow, col, cs6);
                                break;
                            case 7:
                                fg.SetCellStyle(iRow, col, cs7);
                                break;
                        }
                    }

                    fg.Merge(iRow, iRow, nameColStart, nameColEnd, row["MaHang"].ToString().ToUpper());

                    nameColStart = nameColEnd = "";
                }
            }

            // Call Refresh once after the loop to improve performance
            fg.Refresh();


            fg.AllowFiltering = false;
            //fg.AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None;
        }

        private void LoadFg_ChiTiet_NTS(int iID_DanChuyen, int iID_ViTri) 
        {
            fgDC_NhomTS.MergedRanges.Clear();
            //var dt = new clsMaHang().DanChuyen_ChiTiet_NhomTaiSan(iID_DanChuyen);
            var dt = new clsMaHang().ERP_DanChuyen_NhuCauThietBi(iID_DanChuyen, iID_ViTri);

            fgDC_NhomTS.SetDataSource(dt, true);
            //fgDC_NhomTS.AutoSizeRows();
            //fgDC_NhomTS.FlexGrid_RemoveZero("SL_NhuCau", "SL_Muon");
            //fgDC_NhomTS.AddSummaryRowAuto();
            //fgDC_NhomTS_HienThi();

            // đổ nàu đỏ nếu số lượng còn thiếu > 0
            CellStyle styleDC1 = fgDC_NhomTS.Styles.Add("RedStyle");
            styleDC1.BackColor = Color.Orange;
            styleDC1.ForeColor = Color.Black;
            CellStyle styleDC2 = fgDC_NhomTS.Styles.Add("GreyStyle");
            styleDC2.BackColor = Color.Gainsboro;
            styleDC2.ForeColor = Color.Black;

            for (int i = fgDC_NhomTS.Rows.Fixed; i < fgDC_NhomTS.Rows.Count; i++)
            {
                //if (i <= 1) continue;
                int iCol = fgDC_NhomTS.Cols.IndexOf("SoSanh");
                if (fgDC_NhomTS.GetIntValue(i, "SoSanh") < 0) fgDC_NhomTS.SetCellStyle(i, iCol, styleDC1);
                else if(fgDC_NhomTS.GetIntValue(i, "SoSanh") > 0) fgDC_NhomTS.SetCellStyle(i, iCol, styleDC2);
            }
            //fgDC_NhomTS.FlexGrid_AddGrandAndSubTotalRow("TenLoaiMay", "TenNhomTaiSan");

            //MergeCells();

            MergeRows("TenNhomTaiSan");
            MergeRows("TongNhuCau");
            MergeRows("SL_HienCo");
            MergeRows("SL_DaDanChuyen");
            MergeRows("SoSanh");
            MergeRows("SL_Mua");
            MergeRows("SL_Thue");
            MergeRows("SL_Muon");

            fgDC_NhomTS.AutoSizeRows();
            fgDC_NhomTS.FlexGrid_RemoveZero("SL_NhuCau", "SoSanh");
            fgDC_NhomTS_HienThi();

            //AddTotalRow();
            //MergeRows("SL_HienCo");
            //fgDC_NhomTS.FlexGrid_AddGrandAndSubTotalRow("TenLoaiMay", "TenNhomTaiSan", 3);
            //fgDC_NhomTS.FlexGrid_RemoveZero("SL_HienCo", "SL_Muon");
        }

        private void MergeRows(string columnName)
        {
            int columnIndex = fgDC_NhomTS.Cols[columnName].Index;

            // Start from the first data row and go through each row in the grid
            for (int i = fgDC_NhomTS.Rows.Fixed; i < fgDC_NhomTS.Rows.Count; i++)
            {
                int currentValue = fgDC_NhomTS.GetIntValue(i, "ID_NhomTaiSan");
                int startRow = i;

                // Loop through consecutive rows with the same value
                while (i + 1 < fgDC_NhomTS.Rows.Count && currentValue == fgDC_NhomTS.GetIntValue(i + 1, "ID_NhomTaiSan"))
                {
                    i++;
                }

                // If more than one row has the same value, merge them
                if (startRow != i)
                {
                    // Create a CellRange for the rows to be merged
                    C1.Win.C1FlexGrid.CellRange range = fgDC_NhomTS.GetCellRange(startRow, columnIndex, i, columnIndex);
                    fgDC_NhomTS.MergedRanges.Add(range);
                }
            }
        }

        private void AddTotalRow()
        {
            // Insert a new row at the top
            fgDC_NhomTS.Rows.Insert(1);

            // Set the first cell of the new row to "Total"
            fgDC_NhomTS[1, "TenNhomTaiSan"] = "Total";

            // Sum columns with numeric data
            int slNhuTotal = 0, slHienTotal = 0, slDaDCTotal = 0, slThieuTotal = 0, slThuaTotal = 0, slMuaTotal = 0, slThueTotal = 0;

            for (int i = fgDC_NhomTS.Rows.Fixed; i < fgDC_NhomTS.Rows.Count; i++)
            {
                slNhuTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_NhuCau"]);
                slHienTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_HienCo"]);
                slDaDCTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_DaDanChuyen"]);
                slThieuTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_Thua"]);
                slThuaTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_Mua"]);
                slMuaTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_Thue"]);
                slThueTotal += Convert.ToInt32(fgDC_NhomTS[i, "SL_Muon"]);
            }

            // Set the totals in the top row
            fgDC_NhomTS[1, "SL_NhuCau"] = slNhuTotal;
            fgDC_NhomTS[1, "SL_HienCo"] = slHienTotal;
            fgDC_NhomTS[1, "SL_DaDanChuyen"] = slDaDCTotal;
            fgDC_NhomTS[1, "SL_Thua"] = slThieuTotal;
            fgDC_NhomTS[1, "SL_Mua"] = slThuaTotal;
            fgDC_NhomTS[1, "SL_Thue"] = slMuaTotal;
            fgDC_NhomTS[1, "SL_Muon"] = slThueTotal;

            // Optionally apply some styling to the total row
            fgDC_NhomTS.Rows[1].Style = fgDC_NhomTS.Styles["TotalStyle"];
        }

        private void FilterFlex(string sMaChiNhanh)
        {
            if (cbChuaDu.Checked && cbDaDu.Checked && cbThua.Checked && cbChuCoSL.Checked)
            {
                TimeLineMaHangChuyen();
                return;
            }
            //DataTable _dtMaHang = new clsMaHang().DanChuyen_DanhSach(Convert.ToString(cbbChiNhanh.EditValue), dtpTuNgay.Value.Date, dtpDenNgay.Value.Date); // Loại cũ: ĐÓng GÓI
            DataTable _dtMaHang = new clsMaHang().ERP_DanChuyen_DanhSach(Convert.ToString(cbbChiNhanh.EditValue), dtpTuNgay.Value.Date, dtpDenNgay.Value.Date); // Loại mới: ERP
            
            if (!cbChuaDu.Checked && !cbDaDu.Checked && !cbThua.Checked && !cbChuCoSL.Checked)
            {
                // Nếu không có checkbox nào được chọn, không trả về bản ghi nào
                fg.ClearRows();
                return;
            }
            var filteredRows = _dtMaHang.AsEnumerable().Where(row =>
            {
                bool match = false; // Bắt đầu với "false", nghĩa là không có điều kiện nào thỏa mãn

                if (string.IsNullOrEmpty(sMaChiNhanh) || Convert.ToString(row["MaChiNhanh"]) == sMaChiNhanh)
                {
                    // Kiểm tra điều kiện "Chưa đủ"
                    if (cbChuaDu.Checked)
                    {
                        match = match || (Convert.ToInt32(row["SL_DaDC"]) == 1);
                    }

                    // Kiểm tra điều kiện "Đã đủ"
                    if (cbDaDu.Checked)
                    {
                        match = match || ((Convert.ToInt32(row["SL_NhuCau"]) == Convert.ToInt32(row["SL_DaDC"]) + Convert.ToInt32(row["SL_Lenh"])) && Convert.ToInt32(row["SL_NhuCau"]) > 0);
                    }

                    // Kiểm tra điều kiện "Thừa"
                    if (cbThua.Checked)
                    {
                        match = match || Convert.ToInt32(row["SL_NhuCau"]) < (Convert.ToInt32(row["SL_DaDC"]) + Convert.ToInt32(row["SL_Lenh"]));
                    }

                    // Kiểm tra điều kiện "Chưa có Số lượng"
                    if (cbChuCoSL.Checked)
                    {
                        match = match || Convert.ToInt32(row["SL_NhuCau"]) == 0;
                    }
                }
                return match;// Trả về "true" nếu có bất kỳ điều kiện nào thỏa mãn
            });
            if (filteredRows.Any())
            {
                // Chuyển đổi filteredRows thành DataTable
                DataTable filteredTable = filteredRows.CopyToDataTable();

                XuLyHienThi_TimeLineDanChuyen(filteredTable);
            }
        }

        #endregion

        #region BUTTON

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            if (iID_ViTri == 0) { MessageBox.Show("Chọn tổ may!!!"); return; }
            var frm = new frmThaoTac_DanChuyen();
            frm.typeForm = 1;
            frm.Text = "Thêm dàn chuyền";
            frm.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.iIDViTri = iID_ViTri;
            frm.sTenViTri = sTenViTri;
            frm.currentDate = currentDate;
            frm.ShowDialog();
            iID_ViTri = 0;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idMaHang != 0)
            {
                // Hiển thị hộp thoại xác nhận xóa
                DialogResult result = MessageBox.Show(
                    "Xóa dàn chuyền?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Kiểm tra kết quả của hộp thoại
                if (result == DialogResult.Yes)
                {
                    // Thực hiện hành động xóa ở đây
                    new clsMaHang().DanChuyen_XoaMH_ViTri(iID_DanChuyen);
                    new Alert().ShowSuccess("Xóa mã hàng thành công.");
                    idMaHang = 0;
                }
                else return;
            }
            else
            {
                MessageBox.Show("Chọn mã hàng cần xóa !");
                return;
            }
        }
        
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();

            //// Xác định số lượng cột cần xóa
            //int columnsToRemove = fg.Cols.Count - 3;

            //// Xóa các cột từ cột thứ 3 đến hết
            //fg.Cols.RemoveRange(3, columnsToRemove);

            //////Load_fg();
            //LoadFg_cols();
            fg.ClearRows();
            //if (fg.Rows.Count > fg.Rows.Fixed)
            //{
            //    fg.Rows.RemoveRange(fg.Rows.Fixed, fg.Rows.Count - fg.Rows.Fixed);
            //}
            FilterFlex(cbbChiNhanh.EditValue.ToString());
            //TimeLineMaHangChuyen();

            VSCM.Base.Forms.WaitForm.CloseForm();

        }
        
        private void btnSuaDanChuyen_Click(object sender, EventArgs e)
        {
            if (iID_DanChuyen == 0)
            {
                MessageBox.Show("Hãy chọn dàn chuyền!!!");
                return;
            }
            var frm = new frmThaoTac_DanChuyen();
            frm.typeForm = 2;
            frm.Text = "Sửa dàn chuyền";
            frm.iID_DanChuyen = iID_DanChuyen;
            frm.currentDate = currentDate;
            frm.sTenViTri = sTenViTri;
            frm.iIDMaHang = idMaHang;
            frm.dNgayBatDau = ngayBatDau;
            frm.dNgayKetThuc = ngayKetThuc;
            frm.ShowDialog();
            iID_DanChuyen = 0;
        }

        private void btnChonTBCoSan_Click(object sender, EventArgs e)
        {
            var frm = new frmChonMayTrenChuyen();

            if (iID_NhomTaiSan < 0) {
                MessageBox.Show("Chưa chọn nhóm thiết bị !!!");
                return;
            }
            else if (iID_NhomTaiSan == 0)
            {
                frm.Text = "Bỏ thiết bị trên tổ may không nhu cầu";
                frm.typeForm = 2;
                frm.iID_DanChuyen = iID_DanChuyen;
                frm.ShowDialog();
                iID_NhomTaiSan = -1;
                LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            }
            else if (iID_NhomTaiSan > 0)
            {
                frm.Text = "Chọn thiết bị trên tổ may hiện tại thuộc nhu cầu";
                frm.iID_DanChuyen = iID_DanChuyen;
                frm.typeForm = 1;
                frm.iID_NhomTaiSan = iID_NhomTaiSan;
                frm.sTenNhomTaiSan = sTenNhomTaiSan;
                frm.iSL_NhuCau = iSL_NhuCau;
                frm.iSL_DaDC = iSL_DaDC;
                frm.iID_ViTri = iID_ViTri;
                frm.ShowDialog();
                if (frm.isEdit)
                {
                    LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
                    DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
                }
            }
        }

        private void btnChonMayTrongKho_Click(object sender, EventArgs e)
        {
            if (iID_NhomTaiSan <= 0)
            {
                MessageBox.Show("Chưa chọn chi tiết nhóm tài sản cần!!!");
                return;
            }
            var frm = new frmKhoThietTBi();
            frm.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.iID_NhomTaiSan = iID_NhomTaiSan;
            frm.iSL_ConThieu = iSL_ConThieu;
            frm.iID_DanChuyen = iID_DanChuyen;
            frm.ShowDialog();
            iID_NhomTaiSan = -1;
            LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
        }

        private void btnLenh_Click(object sender, EventArgs e)
        {
            if (iID_NhomTaiSan <= 0)
            {
                MessageBox.Show("Hãy chọn nhóm máy!!!");
                return;
            }
            var frm = new frmLenh();
            frm.typeForm = 1;
            frm.Text = "Thêm lệnh";
            frm.iID_DanChuyen = iID_DanChuyen;
            frm.iID_NhomTS = iID_NhomTaiSan;
            frm.ShowDialog();
            iID_NhomTaiSan = -1;
            LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            Lenh_DanhSach(iID_DanChuyen);
        }

        #endregion BUTTON

        #region EVENT
      
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            //while (fg.Cols.Count > 3)
            //{
            //    fg.Cols.Remove(3);
            //}
            //Load_fg();
            fg.ClearRows();
            //if (fg.Rows.Count > fg.Rows.Fixed)
            //{
            //    fg.Rows.RemoveRange(fg.Rows.Fixed, fg.Rows.Count - fg.Rows.Fixed);
            //}
            FilterFlex(cbbChiNhanh.EditValue.ToString());
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            fgDC_NhomTS.ClearRows();
            iID_DanChuyen = 0;
            iID_NhomTaiSan = -1;
            if (fg.MouseRow >= 2 && fg.MouseCol > 0)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                fgDC_NhomTS.ClearRows();
                fgDanChuyen_TBi.ClearRows();
                iID_ViTri = fg.GetIntValue(fg.RowSel, "ID");
                sTenViTri = fg.GetDataDisplay(fg.RowSel, "TenViTri");

                if (fg.ColSel < 3) {
                    VSCM.Base.Forms.WaitForm.CloseForm(); 
                    return; 
                }

                currentDate = Convert.ToDateTime(fg.Cols[fg.ColSel].Name).Date;

                string sMaHang = "";

                // Lấy tọa độ của con trỏ chuột khi click
                Point clickPoint = fg.PointToClient(Cursor.Position);

                // Xác định ô nào được click dựa trên tọa độ
                C1.Win.C1FlexGrid.HitTestInfo hitInfo = fg.HitTest(clickPoint.X, clickPoint.Y);

                // Kiểm tra xem click có phải vào một ô hợp lệ không
                if (hitInfo.Row >= fg.Rows.Fixed && hitInfo.Column >= fg.Cols.Fixed)
                {
                    // Lấy giá trị của ô được click
                    object temp = fg[hitInfo.Row, hitInfo.Column];
                    sMaHang = temp != null ? temp.ToString() : "";
                }

                if (iID_ViTri != 0 && sMaHang != "")
                {
                    string query = String.Format("ID_ViTri = {0} AND MaHang = '{1}'", iID_ViTri, sMaHang);
                    DataRow[] result = dtMaHang.Select(query);
                    if (result.Length > 0)
                    {
                        iID_DanChuyen = (int)result[0]["ID"];
                        //idMaHang = (int)result[0]["ID_MaHang"];
                        ngayBatDau = Convert.ToDateTime(result[0]["NgayBatDau"]);
                        ngayKetThuc = Convert.ToDateTime(result[0]["NgayKetThuc"]);

                        //load tab1
                        //LoadFg_ChiTiet_NTS(iID_DanChuyen); // Loại Cũ: Đóng gói
                        LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri); // Loại Cũ: Đóng gói
                        //load tab 2
                        DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
                        //load tab 3
                        Lenh_DanhSach(iID_DanChuyen);
                    }
                }

                VSCM.Base.Forms.WaitForm.CloseForm();
            }
        }

        private void fgDC_NhomTS_DoubleClick(object sender, EventArgs e)
        {
            var frm = new frmChonMayTrenChuyen();

            if (iID_NhomTaiSan < 0)
            {
                MessageBox.Show("Chưa chọn nhóm thiết bị !!!");
                return;
            }
            else if (iID_NhomTaiSan == 0)
            {
                frm.Text = "Bỏ thiết bị trên tổ may không nhu cầu";
                frm.typeForm = 2;
                frm.iID_DanChuyen = iID_DanChuyen;
                frm.ShowDialog();
                iID_NhomTaiSan = -1;
                LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            }
            else if (iID_NhomTaiSan > 0)
            {
                frm.Text = "Chọn thiết bị trên tổ may hiện tại thuộc nhu cầu";
                frm.iID_DanChuyen = iID_DanChuyen;
                frm.typeForm = 1;
                frm.iID_NhomTaiSan = iID_NhomTaiSan;
                frm.sTenNhomTaiSan = sTenNhomTaiSan;
                frm.iSL_NhuCau = iSL_NhuCau;
                frm.iSL_DaDC = iSL_DaDC;
                frm.iID_ViTri = iID_ViTri;
                frm.ShowDialog();
                LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
                DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
            }
        }

        private void Lenh_DanhSach(int iID_DanChuyen)
        {
            var dt = new clsMaHang().Lenh_DanhSach(iID_DanChuyen);
            fgLenh.SetDataSource(dt, true);
            Grouping_fg2();
            fgLenh.AddSummaryRowAuto();
            fgLenh.AutoSizeRows();
        }

        private void DanChuyen_ThietBi_DanhSach(int iID_DanChuyen)
        {
            var dt = new clsMaHang().DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
            fgDanChuyen_TBi.SetDataSource(dt, true);
            //Grouping_fg();
            fgDanChuyen_TBi.FlexGrid_AddGroup("TenTaiSan", "TenNhomTaiSan", "Nhóm: {0}", 1);
            fgDanChuyen_TBi.AddSummaryRowAuto();
        }

        private void fgDC_NhomTS_Click(object sender, EventArgs e)
        {
            if (fgDC_NhomTS.MouseRow >= 2 && fgDC_NhomTS.MouseCol > 0)
            {
                iID_NhomTaiSan = fgDC_NhomTS.GetIntValue(fgDC_NhomTS.Row, "ID_NhomTaiSan");
                sTenNhomTaiSan = fgDC_NhomTS.GetDataDisplay(fgDC_NhomTS.Row, "TenNhomTaiSan");
                iSL_NhuCau = fgDC_NhomTS.GetIntValue(fgDC_NhomTS.Row, "TongNhuCau");
                iSL_DaDC = fgDC_NhomTS.GetIntValue(fgDC_NhomTS.Row, "SL_DaDanChuyen");
                iSL_ConThieu = fgDC_NhomTS.GetIntValue(fgDC_NhomTS.Row, "SoSanh") * (-1);
            }
        }

        private int iID_TaiSan = 0;

        private void fgDanChuyen_TBi_Click(object sender, EventArgs e)
        {
            if (fgDanChuyen_TBi.MouseRow >= 1 && fgDanChuyen_TBi.MouseCol > 0)
            {
                iID_TaiSan = fgDanChuyen_TBi.GetIntValue(fgDanChuyen_TBi.RowSel, "ID_TaiSan");
            }
        }

        private void thêmChứcNăngConToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (iID_TaiSan == 0)
            {
                MessageBox.Show("Chưa chọn thiết bị!!!");
                return;
            }
            new clsMaHang().DanChuyen_ThietBi_Xoa(iID_DanChuyen, iID_TaiSan);
            new Alert().ShowSuccess("Đã xóa thiết bị khỏi chuyền!!!");
            iID_TaiSan = 0;
            LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            DanChuyen_ThietBi_DanhSach(iID_DanChuyen);
        }

        private void fgLenh_Click(object sender, EventArgs e)
        {
            if (fgLenh.MouseRow >= 3 && fgLenh.MouseCol > 0)
            {
                iID_Lenh = fgLenh.GetIntValue(fgLenh.RowSel, "ID");
                sMaChiNhanh = fgLenh.GetDataDisplay(fgLenh.RowSel, "MaChiNhanh");
                iID_NhaCC = fgLenh.GetIntValue(fgLenh.RowSel, "ID_NhaCC");
                iID_NhomTaiSan = fgLenh.GetIntValue(fgLenh.RowSel, "ID_NhomTaiSan");
                iSL = fgLenh.GetIntValue(fgLenh.RowSel, "SoLuong");
                iID_LoaiPhieu = fgLenh.GetIntValue(fgLenh.RowSel, "ID_LoaiPhieu");
                iID_ChungLoaiTS = fgLenh.GetIntValue(fgLenh.RowSel, "ID_ChungLoaiTS");
                dNgayCC_TuNgay = Convert.ToDateTime(fgLenh.GetDataDisplay(fgLenh.RowSel, "NgayCC_TuNgay"));
                dNgayCC_DenNgay = Convert.ToDateTime(fgLenh.GetDataDisplay(fgLenh.RowSel, "NgayCC_DenNgay"));
            }
        }

        private void ctxXoaLenh_Click(object sender, EventArgs e)
        {
            if (iID_Lenh == 0)
            {
                MessageBox.Show("Hãy chọn lệnh để xóa !!!");
                return;
            }

            DialogResult result = MessageBox.Show("Xóa lệnh?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                new clsMaHang().Lenh_Xoa(iID_Lenh);
                new Alert().ShowSuccess("Đã xóa lệnh thành công !!!");
                iID_Lenh = 0;
                LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
                Lenh_DanhSach(iID_DanChuyen);
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
        }

        private void updateLenh_Click(object sender, EventArgs e)
        {
            if (iID_Lenh == 0)
            {
                MessageBox.Show("Hãy chọn lệnh!!!");
                return;
            }
            var frm = new frmLenh();
            frm.typeForm = 2;
            frm.Text = "Cập nhật lệnh";
            frm.iID_DanChuyen = iID_DanChuyen;
            frm.sMaChiNhanh = sMaChiNhanh;
            frm.iID_Lenh = iID_Lenh;
            frm.iID_NhaCC = iID_NhaCC;
            frm.iID_NhomTS= iID_NhomTaiSan;
            frm.iSoLuong = iSL;
            frm.iID_LoaiPhieu = iID_LoaiPhieu;
            frm.iID_ChungLoaiTS = iID_ChungLoaiTS;
            frm.dNgayCC_TuNgay = dNgayCC_TuNgay;
            frm.dNgayCC_DenNgay = dNgayCC_DenNgay;
            frm.ShowDialog();
            iID_NhomTaiSan = 0;
            LoadFg_ChiTiet_NTS(iID_DanChuyen, iID_ViTri);
            Lenh_DanhSach(iID_DanChuyen);
        }
        
        #endregion EVENT

    }
}

