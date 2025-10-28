using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

namespace TNG_TaiSan
{
    public class ExcelPlugin
    {
        public DataTable GetDataFromDialog()
        {
            var openFileDialog1 = new OpenFileDialog();
            string file = "";
            DataTable dt = new DataTable();
            DataRow row;
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK) // Check if Result == "OK".
            {
                file = openFileDialog1.FileName;
            }
            else
            {
                return null;
            }
            try
            {
                //Create Object for Microsoft.Office.Interop.Excel that will be use to read excel file

                Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();

                Microsoft.Office.Interop.Excel.Workbook excelWorkbook = excelApp.Workbooks.Open(file);

                Microsoft.Office.Interop.Excel._Worksheet excelWorksheet = excelWorkbook.Sheets[1];

                Microsoft.Office.Interop.Excel.Range excelRange = excelWorksheet.UsedRange;

                int rowCount = excelRange.Rows.Count; //get row count of excel data

                int colCount = excelRange.Columns.Count; // get column count of excel data

                //Get the first Column of excel file which is the Column Name

                for (int i = 1; i <= rowCount; i++)
                {
                    for (int j = 1; j <= colCount; j++)
                    {
                        string s = excelRange.Cells[i, j].Value2.ToString();
                        dt.Columns.Add(excelRange.Cells[i, j].Value2.ToString());
                    }
                    break;
                }

                //Get Row Data of Excel

                int rowCounter; //This variable is used for row index number
                for (int i = 2; i <= rowCount; i++) //Loop for available row of excel data
                {
                    row = dt.NewRow(); //assign new row to DataTable
                    rowCounter = 0;
                    for (int j = 1; j <= colCount; j++) //Loop for available column of excel data
                    {
                        //check if cell is empty
                        try
                        {
                            if (excelRange.Cells[i, j] != null && excelRange.Cells[i, j].Value2 != null)
                            {
                                row[j-1] = excelRange.Cells[i, j].Value2.ToString();
                            }
                            else
                            {
                                row[j-1] = "";
                            }
                            rowCounter++;
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    dt.Rows.Add(row); //add row to DataTable

                }

                //close and clean excel process
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Marshal.ReleaseComObject(excelRange);
                Marshal.ReleaseComObject(excelWorksheet);
                //quit apps
                excelWorkbook.Close();
                Marshal.ReleaseComObject(excelWorkbook);
                excelApp.Quit();
                Marshal.ReleaseComObject(excelApp);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public DataTable ImportExcel()
        {
            var openFileDialog1 = new OpenFileDialog();
            string file = "";
            DataTable dt = new DataTable();
            DataRow row;
            DialogResult result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK) // Check if Result == "OK".
            {
                file = openFileDialog1.FileName;
            }
            else
            {
                return null;
            }
            try
            {
                var ds = new DataSet();
                var connectionString = "";
                if (file.EndsWith(".xls"))
                {
                    connectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=\"Excel 8.0;HDR=No;IMEX=1\";", file);
                }
                else if (file.EndsWith(".xlsx"))
                {
                    connectionString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1\";", file);
                }
                var adapter = new OleDbDataAdapter("SELECT * FROM [Sheet1$]", connectionString);

                adapter.Fill(ds, "ExcelTable");
                DataTable dtable = ds.Tables["ExcelTable"];
                return dtable;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void ExportToExcel(DataTable data, string fileName)
        {
            try
            {
                if (data == null || data.Columns.Count == 0)
                    throw new Exception("Lỗi dữ liệu: Dữ liệu trống!\n");

                // load excel, and create a new workbook
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Workbooks.Add();

                // single worksheet
                Microsoft.Office.Interop.Excel._Worksheet workSheet = excelApp.ActiveSheet;

                // column headings
                for (var i = 0; i < data.Columns.Count; i++)
                {
                    workSheet.Cells[1, i + 1] = data.Columns[i].ColumnName;
                }

                // rows
                for (var i = 0; i < data.Rows.Count; i++)
                {
                    // to do: format datetime values before printing
                    for (var j = 0; j < data.Columns.Count; j++)
                    {
                        workSheet.Cells[i + 2, j + 1] = data.Rows[i][j];
                    }
                }

                var saveDialog = new SaveFileDialog();
                saveDialog.FileName = fileName + ".xlsx";
                saveDialog.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm"; ;
                saveDialog.FilterIndex = 2;
                DialogResult result = saveDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string folderName = saveDialog.FileName;
                    try
                    {
                        workSheet.SaveAs(folderName);
                        excelApp.Quit();
                        MessageBox.Show("Export thành công!");
                        DialogResult res = MessageBox.Show("Bạn có muốn mở file mẫu không?", "Xác nhận mở file", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (res == DialogResult.Yes)
                        {
                            // Mở file bằng ứng dụng mặc định (Excel)
                            Process.Start(folderName);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Lỗi đường dẫn: Không thể lưu file tại đường dẫn đã chọn.\n"
                                            + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: \n" + ex.Message);
            }
        }

        public void ExportToExcel(DataTable data, string fileName, List<ChungLoaiTaiSan> danhSachChungLoai)
        {
            Microsoft.Office.Interop.Excel.Application excelApp = null;
            Microsoft.Office.Interop.Excel._Workbook workbook = null;
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

            try
            {
                if (data == null || data.Columns.Count == 0)
                    throw new Exception("Dữ liệu trống!");

                excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = false;
                workbook = excelApp.Workbooks.Add();
                worksheet = (Microsoft.Office.Interop.Excel._Worksheet)workbook.ActiveSheet;

                // Header
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = data.Columns[i].ColumnName;
                }

                // Dữ liệu
                for (int i = 0; i < data.Rows.Count; i++)
                {
                    for (int j = 0; j < data.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = data.Rows[i][j];
                    }
                }

                // Tạo danh sách dropdown ở cột Z (ẩn sau đó)
                int danhSachCol = 26; // Cột Z
                int danhSachStartRow = 1;
                for (int i = 0; i < danhSachChungLoai.Count; i++)
                {
                    worksheet.Cells[danhSachStartRow + i, danhSachCol] = danhSachChungLoai[i].TenTaiSan;
                }

                // Đặt tên vùng
                Microsoft.Office.Interop.Excel.Range dropDownRange = worksheet.Range[
                    worksheet.Cells[danhSachStartRow, danhSachCol],
                    worksheet.Cells[danhSachStartRow + danhSachChungLoai.Count - 1, danhSachCol]
                ];
                dropDownRange.Name = "DanhSachTenTaiSan";

                // Cho Excel xử lý tên vùng
                System.Windows.Forms.Application.DoEvents();
                Thread.Sleep(200);

                // Áp dụng dropdown cho cột "TenTaiSan"
                int tenTaiSanColumnIndex = -1;
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    if (data.Columns[i].ColumnName == "TenTaiSan")
                    {
                        tenTaiSanColumnIndex = i + 1; // Excel 1-based
                        break;
                    }
                }

                if (tenTaiSanColumnIndex > 0)
                {
                    Microsoft.Office.Interop.Excel.Range validationCell = worksheet.Cells[2, tenTaiSanColumnIndex];

                    validationCell.Validation.Delete();
                    validationCell.Validation.Add(
                        Microsoft.Office.Interop.Excel.XlDVType.xlValidateList,
                        Microsoft.Office.Interop.Excel.XlDVAlertStyle.xlValidAlertStop,
                        Microsoft.Office.Interop.Excel.XlFormatConditionOperator.xlBetween,
                        "=DanhSachTenTaiSan"
                    );
                    validationCell.Validation.InCellDropdown = true;
                }

                // Ẩn cột chứa danh sách gốc
                worksheet.Columns[danhSachCol].Hidden = true;

                // Lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.FileName = fileName + ".xlsx";
                saveDialog.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = saveDialog.FileName;
                    workbook.SaveAs(path);
                    workbook.Close();
                    excelApp.Quit();

                    MessageBox.Show("Xuất Excel thành công!");

                    if (MessageBox.Show("Bạn có muốn mở file không?", "Mở file", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Process.Start(path);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
            finally
            {
                // Giải phóng COM object
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null) Marshal.ReleaseComObject(workbook);
                if (excelApp != null) Marshal.ReleaseComObject(excelApp);

                worksheet = null;
                workbook = null;
                excelApp = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }

    public class ChungLoaiTaiSan
    {
        public int ID_ChungLoaiTS { get; set; }
        public string TenTaiSan { get; set; }
    }
}