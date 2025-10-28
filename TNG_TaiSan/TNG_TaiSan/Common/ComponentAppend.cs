using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VSCM.Base.Controls;
using C1.Win.C1FlexGrid;
using System.Windows.Forms;
using System.Drawing;
using TNG_TaiSan.Classes;
using System.Data;

namespace TNG_TaiSan
{
    public static class ComponentAppend
    {
        public static void Merge(this ucFlexGrid FG, int startRow, int endRow, string startColumnName, string endColumnName, string lable)
        {
            FG.AllowMergingFixed = AllowMergingEnum.Custom;
            CellRange ra1 = FG.GetCellRange(startRow, FG.Cols[startColumnName].Index, endRow, FG.Cols[endColumnName].Index);
            ra1.Data = lable;
            FG.MergedRanges.Add(ra1);
        }
        public static void GroupData(this ucFlexGrid FG, string groupColumnName, string viewColumnName, string lable)
        {
            //Cột hiển thị group
            FG.Tree.Column = FG.Cols[viewColumnName].Index;
            FG.Tree.Style = TreeStyleFlags.SimpleLeaf;
            FG.Tree.Show(1);
            //Cột bị group
            FG.Subtotal(AggregateEnum.Clear);
            FG.Subtotal(AggregateEnum.Count, 1, FG.Cols[groupColumnName].Index, FG.Cols[groupColumnName].Index, 1, lable + " {0}");
            FG.AutoSizeRows();
            FG.AllowMerging = AllowMergingEnum.Nodes;
        }
        public static void DeleteSelectedRows(this ucFlexGrid FG) // dung trong form them moi
        {
            for (int i = FG.Rows.Count - 1; i > 0; i--)
            {
                if (FG.Rows[i].Selected == true)
                {
                    FG.RemoveItem(i);
                }
            }
            FG.SetSTT();
        }
        public static void DeleteAllRows(this ucFlexGrid FG) // dung trong form them moi
        {
            for (int i = FG.Rows.Count - 1; i > 0; i--)
            {
                FG.RemoveItem(i);
            }
            FG.SetSTT();
        }
        public static void HideSelectedRows(this ucFlexGrid FG) // dung trong form cap nhat
        {
            //for (int i = FG.Rows.Fixed; i < FG.Rows.Count; i++)
            //{
            //    if (FG.Rows[i].Selected == true)
            //    {
            //        FG[i, "IsDelete"] = true;
            //        FG.Rows[i].Visible = false;
            //    }
            //}
            for (int i = FG.Rows.Count - 1; i > 0; i--)
            {
                if (FG.Rows[i].Selected == true)
                {
                    FG[i, "IsDelete"] = true;
                    FG.Rows[i].Visible = false;
                }
            }
            FG.SetSTT();
        }
        public static void HideAllRows(this ucFlexGrid FG) // dung trong form cap nhat
        {
            for (int i = FG.Rows.Fixed; i < FG.Rows.Count; i++)
            {
                FG[i, "IsDelete"] = true;
                FG.Rows[i].Visible = false;
            }
            FG.SetSTT();
        }
        public static void ChangeColorStatus(this ucFlexGrid FG, string colName, string checkbyCollumn, string backCollumn, string foreCollumn) // dung trong form cap nhat
        {
            //Nếu có 2 cột cùng tên checkbyCollumn hàm sẽ bị lỗi.
            //Color will apply in colName column
            //use checkbyCollumn to check status
            //backCollumn is background color of column
            //foreCollum is ForeColor of column
            //both checkbyCollumn, backCollumn, and foreCollum need to be exist in FG and get data from Database
            //because of FG will apply the last setting of each style so we have to check and create one style for each case
            var listStringCheck = new List<string>();
            for (int i = FG.Rows.Fixed; i < FG.Rows.Count; i++)
            {
                CellRange col;
                if (colName == "")
                {
                    col = FG.GetCellRange(i, 1, i, FG.Cols.Count);
                }
                else
                {
                    col = FG.GetCellRange(i, FG.Cols[colName].Index, i, FG.Cols[colName].Index);
                }
                if (FG.Rows[i].IsNode)
                {
                    continue;
                }
                try
                {
                    var stringToCheck = Convert.ToString(FG.GetDataDisplay(i, checkbyCollumn));

                    var arr = listStringCheck.ToArray();
                    if (arr.Length == 0)
                    {
                        listStringCheck.Add(stringToCheck);
                        string mauNen, mauChu = "";
                        System.Drawing.Color mybackColor = Color.White;
                        System.Drawing.Color myforeColor = Color.White;
                        if (IsHex(FG.GetData(i, backCollumn).ToString()))
                        {
                            mauNen = "#" + FG.GetData(i, backCollumn);
                            mybackColor = System.Drawing.ColorTranslator.FromHtml(mauNen);
                        }
                        else
                        {
                            //mybackColor = (System.Drawing.Color)FG.GetData(i, backCollumn);
                            mybackColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, backCollumn).ToString());
                        }
                        if (IsHex(FG.GetData(i, foreCollumn).ToString()))
                        {
                            mauChu = "#" + FG.GetData(i, foreCollumn);
                            myforeColor = System.Drawing.ColorTranslator.FromHtml(mauChu);
                        }
                        else
                        {
                            //myforeColor = (System.Drawing.Color)FG.GetData(i, foreCollumn);
                            myforeColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, foreCollumn).ToString());
                        }

                        CellStyle style = FG.Styles.Add(stringToCheck.ToString());
                        style.BackColor = mybackColor;
                        style.ForeColor = myforeColor;

                        col.Style = style;
                    }
                    else
                    {
                        foreach (var item in listStringCheck)
                        {
                            if (stringToCheck == item)
                            {
                                col.Style = FG.Styles[item.ToString()];
                            }
                            else
                            {
                                listStringCheck.Add(stringToCheck);
                                string mauNen, mauChu = "";
                                System.Drawing.Color mybackColor = Color.White;
                                System.Drawing.Color myforeColor = Color.White;
                                if (IsHex(FG.GetData(i, backCollumn).ToString()))
                                {
                                    mauNen = "#" + FG.GetData(i, backCollumn);
                                    mybackColor = System.Drawing.ColorTranslator.FromHtml(mauNen);
                                }
                                else
                                {
                                    mybackColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, backCollumn).ToString());
                                    //mybackColor = (System.Drawing.Color)FG.GetData(i, backCollumn);
                                }
                                if (IsHex(FG.GetData(i, foreCollumn).ToString()))
                                {
                                    mauChu = "#" + FG.GetData(i, foreCollumn);
                                    myforeColor = System.Drawing.ColorTranslator.FromHtml(mauChu);
                                }
                                else
                                {
                                    //myforeColor = (System.Drawing.Color)FG.GetData(i, foreCollumn);
                                    myforeColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, foreCollumn).ToString());
                                }

                                CellStyle style = FG.Styles.Add(stringToCheck.ToString());
                                style.BackColor = mybackColor;
                                style.ForeColor = myforeColor;

                                col.Style = style;
                            }
                        }
                    }
                }
                catch { }
            }
        }
        public static bool IsHex(string hexString)
        {
            var isHex = false;
            if ((hexString ?? string.Empty).Length == 0)
                return false;
            if (hexString.Length > 0 && hexString.Length <= 32)
            {
                hexString = hexString.PadLeft(32, '0');
                Guid guid;
                isHex = Guid.TryParse(hexString, out guid);
            }
            else
            {
                throw new NotImplementedException("Use some other way to check the hex string!");
            }
            return isHex;
        }

        public static void ChangeColorStatus_Row(this ucFlexGrid FG, string checkbyCollumn, string backCollumn, string foreCollumn) // dung trong form cap nhat
        {
            //Nếu có 2 cột cùng tên checkbyCollumn hàm sẽ bị lỗi.
            //Color will apply in colName column
            //use checkbyCollumn to check status
            //backCollumn is background color of column
            //foreCollum is ForeColor of column
            //both checkbyCollumn, backCollumn, and foreCollum need to be exist in FG and get data from Database
            //because of FG will apply the last setting of each style so we have to check and create one style for each case
            var listStringCheck = new List<string>();
            for (int i = FG.Rows.Fixed; i < FG.Rows.Count; i++)
            {
                var col = FG.GetCellRange(i, 0, i, FG.Cols.Count);
                if (FG.Rows[i].IsNode)
                {
                    continue;
                }
                try
                {
                    var stringToCheck = Convert.ToString(FG.GetDataDisplay(i, checkbyCollumn));

                    var arr = listStringCheck.ToArray();
                    if (arr.Length == 0)
                    {
                        listStringCheck.Add(stringToCheck);
                        string mauNen, mauChu = "";
                        System.Drawing.Color mybackColor = Color.White;
                        System.Drawing.Color myforeColor = Color.White;
                        if (IsHex(FG.GetData(i, backCollumn).ToString()))
                        {
                            mauNen = "#" + FG.GetData(i, backCollumn);
                            mybackColor = System.Drawing.ColorTranslator.FromHtml(mauNen);
                        }
                        else
                        {

                            mybackColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, backCollumn).ToString());
                        }
                        if (IsHex(FG.GetData(i, foreCollumn).ToString()))
                        {
                            mauChu = "#" + FG.GetData(i, foreCollumn);
                            myforeColor = System.Drawing.ColorTranslator.FromHtml(mauChu);
                        }
                        else
                        {
                            myforeColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, foreCollumn).ToString());
                        }

                        CellStyle style = FG.Styles.Add(stringToCheck.ToString());
                        style.BackColor = mybackColor;
                        style.ForeColor = myforeColor;

                        col.Style = style;
                    }
                    else
                    {
                        foreach (var item in listStringCheck)
                        {
                            if (stringToCheck == item)
                            {
                                col.Style = FG.Styles[item.ToString()];
                            }
                            else
                            {
                                listStringCheck.Add(stringToCheck);
                                string mauNen, mauChu = "";
                                System.Drawing.Color mybackColor = Color.White;
                                System.Drawing.Color myforeColor = Color.White;
                                if (IsHex(FG.GetData(i, backCollumn).ToString()))
                                {
                                    mauNen = "#" + FG.GetData(i, backCollumn);
                                    mybackColor = System.Drawing.ColorTranslator.FromHtml(mauNen);
                                }
                                else
                                {
                                    mybackColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, backCollumn).ToString());
                                }
                                if (IsHex(FG.GetData(i, foreCollumn).ToString()))
                                {
                                    mauChu = "#" + FG.GetData(i, foreCollumn);
                                    myforeColor = System.Drawing.ColorTranslator.FromHtml(mauChu);
                                }
                                else
                                {
                                    myforeColor = System.Drawing.ColorTranslator.FromHtml(FG.GetData(i, foreCollumn).ToString());
                                }

                                CellStyle style = FG.Styles.Add(stringToCheck.ToString());
                                style.BackColor = mybackColor;
                                style.ForeColor = myforeColor;

                                col.Style = style;
                            }
                        }
                    }
                }
                catch { }
            }
        }

        public static void FlexGrid_AddGrandTotalRow(this ucFlexGrid FG, string groupDisplayColumn, string groupLabel)
        {
            FG.Tree.Column = FG.Cols[groupDisplayColumn].Index;
            FG.Tree.Style = TreeStyleFlags.SimpleLeaf;
            FG.Tree.Show(1);
            //FG.Subtotal(AggregateEnum.Clear);
            List<string> cols = new List<string>();
            for (int i = 0; i < FG.Cols.Count; i++)
            {
                if (FG.Cols[i].Name == "DonGia")
                {
                    continue;
                }
                if (FG.Cols[i].Name == "DonGiaVND")
                {
                    continue;
                }
                if (FG.Cols[i].Name == "DonGiaTrungBinh")
                {
                    continue;
                }
                if (FG.Cols[i].DataType == typeof(int) || FG.Cols[i].DataType == typeof(decimal) || FG.Cols[i].DataType == typeof(double))
                    cols.Add(FG.Cols[i].Name);
            }
            foreach (string col in cols)
            {
                FG.Subtotal(AggregateEnum.Sum, 0, -1, FG.Cols[col].Index, groupLabel);
            }
        }

        public static void FlexGrid_AddGroup(this ucFlexGrid FG, string groupDisplayColumn, string groupColumn, string groupLabel, int totalOn,int groupLevel = 2)
        {
            //groupLevel sẽ làm thay đổi màu của dòng Subtotal
            //Cột hiển thị group
            FG.Tree.Column = FG.Cols[groupDisplayColumn].Index;
            FG.Tree.Style = TreeStyleFlags.SimpleLeaf;
            FG.Tree.Show(1);
            //Cột bị group
            FG.Subtotal(AggregateEnum.Clear);
            FG.Subtotal(AggregateEnum.Sum, groupLevel, FG.Cols[groupColumn].Index, FG.Cols[groupColumn].Index, totalOn, groupLabel);
            FG.AutoSizeRows();
        }

        public static void FlexGrid_RemoveZero(this ucFlexGrid FG, string ColumnStart, string ColumnEnd)
        {
            for (int i = FG.Rows.Fixed; i < FG.Rows.Count; i++)
            {
                for (int j = FG.Cols[ColumnStart].Index; j <= FG.Cols[ColumnEnd].Index; j++)
                {
                    if (FG.GetDecimalValue(i, j) == 0)
                    {
                        FG.SetData(i, j, null);
                    }
                }
            }
        }

        public static void FlexGrid_AddGrandAndSubTotalRow(this ucFlexGrid FG, string groupDisplayColumn, string groupColumn, int groupLevel = 2)
        {
            //This method will apply for columns which has type is decimal or int

            //Cột hiển thị group
            FG.Tree.Column = FG.Cols[groupDisplayColumn].Index;
            FG.Tree.Style = TreeStyleFlags.SimpleLeaf;

            //Cột bị group
            //FG.Subtotal(AggregateEnum.Clear);

            //Lấy danh sách các cột kiểu int hoặc decimal
            List<string> cols = new List<string>();
            for (int i = 0; i < FG.Cols.Count; i++)
            {
                //bỏ qua cột ẩn
                //if (FG.Cols[i].Name == "DonGia")
                //{
                //    continue;
                //}
                if (FG.Cols[i].Name == "DonGiaVND")
                {
                    continue;
                }
                if (FG.Cols[i].Name == "DonGiaTrungBinh")
                {
                    continue;
                }
                if (FG.Cols[i].Name == "DonGiaTrungBinh")
                {
                    continue;
                }
                if (FG.Cols[i].Visible == false) continue;
                if (FG.Cols[i].DataType == typeof(int) || FG.Cols[i].DataType == typeof(decimal) || FG.Cols[i].DataType == typeof(double))
                    cols.Add(FG.Cols[i].Name);
            }
            //thêm dòng tổng cho tất cả các cột trên
            foreach (string col in cols)
            {
                //Grand Total level mặc định = 0
                //FG.Subtotal(AggregateEnum.Sum, groupLevel, 1, FG.Cols[col].Index, "{0}");
                FG.Subtotal(AggregateEnum.Sum, groupLevel, FG.Cols[groupColumn].Index, FG.Cols[groupColumn].Index, FG.Cols[col].Index, "{0}");
                FG.Subtotal(AggregateEnum.Sum, 1, -1, FG.Cols[col].Index, "Tổng ");
            }
            //FG.Subtotal(AggregateEnum.Count, 2, FG.Cols[groupColumn].Index, FG.Cols[groupColumn].Index, FG.Cols["STT"].Index, "Hang muc: {0}");
            //FG.Subtotal(AggregateEnum.Count, 0, -1, FG.Cols["STT"].Index, "Tổng ");
            FG.AutoSizeRows();
            FG.Tree.Show(2);

        }


        public static void GroupBy(this C1FlexGrid grid, string columnName, int level)
        {
            // styles group at level 0
            CellStyle s0 = grid.Styles.Add("Group0");
            s0.BackColor = Color.Gray;
            s0.ForeColor = Color.White;
            s0.Font = new Font(grid.Font, FontStyle.Bold);
            // styles group at level 1
            CellStyle s1 = grid.Styles.Add("Group1");
            s1.BackColor = Color.LightGray;
            s1.ForeColor = Color.Black;

            object current = null;
            for (int r = grid.Rows.Fixed; r < grid.Rows.Count; r++)
            {
                if (!grid.Rows[r].IsNode)
                {
                    var value = grid[r, columnName];
                    if (!object.Equals(value, current))
                    {
                        // value changed: insert node.
                        grid.Rows.InsertNode(r, level);
                        if (level == 0)
                            grid.Rows[r].Style = s0;
                        else if (level == 1)
                            grid.Rows[r].Style = s1;
                        // show group name in first scrollable column.
                        grid[r, grid.Cols.Fixed] = value;
                        // update current value.
                        current = value;
                    }
                }
            }
            //grid.AutoSizeCols();
        }

        public static void KiemTraChucNang(this ucButton button, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;

            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                button.Enabled = false;
            }
            else
            {
                button.Enabled = true;
            }
        }

        public static void KiemTraChucNangDacBiet(this ucButton button, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;

            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                button.Enabled = button.Visible = false;
            }
            else
            {
                button.Enabled = button.Visible = true;
            }
        }

        public static void KiemTraChucNang(this DevExpress.XtraEditors.SimpleButton button, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;

            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                button.Enabled = false;
            }
            else
            {
                button.Enabled = true;
            }
        }

        public static void KiemTraChucNangDacBiet(this DevExpress.XtraEditors.SimpleButton button, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;

            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                button.Enabled = button.Visible = false;
            }
            else
            {
                button.Enabled = button.Visible = true;
            }
        }

        public static void KiemTraChucNang(this Button button, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;
            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                button.Enabled = false;
            }
            else
            {
                button.Enabled = true;
            }
        }
        public static void KiemTraChucNangMN(this ToolStripMenuItem menuItem, int idChucNang) // dung trong form cap nhat
        {
            clsPQ_PhanQuyen phanQuyen = new clsPQ_PhanQuyen();
            var userName = GlobalModuls.Global.glbUName;
            if (phanQuyen.KiemTraPhanQuyen(GlobalModuls.Global.glbUName, idChucNang) == false)
            {
                menuItem.Enabled = false;
            }
            else
            {
                menuItem.Enabled = true;
            }
        }

        public static void SetDanhSachChiNhanhDuocPhanQuyen(this ucSearchLookupEdit cbbCN) //set cho combobox Chi Nhanh
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbCN.Properties.DataSource = dt;
            cbbCN.EditValue = "";
        }

        public static void LoadDataMap_ChatLuong(this ucFlexGrid flex)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.DM_TinhTrangTaiSan_Select();
            flex.Tag = 0;
            flex.BeginUpdate();
            flex.LoadDataMap("ID_TinhTrang", dt, "ID_TinhTrang", "TenTinhTrang", true);
            flex.EndUpdate();
            flex.Tag = 1;

            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuNhap");
        }

        public static void LoadDataMap_TrangThaiSD(this ucFlexGrid flex)
        {
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dt = clsDanhMuc.DanhSachTheoNhom("TaiSan_TrangThai");
            dt.Columns["ID"].ColumnName = "ID_TrangThai";
            flex.Tag = 0;
            flex.BeginUpdate();
            flex.LoadDataMap("ID_TrangThai", dt, "ID_TrangThai", "TenDanhMuc", true);
            flex.EndUpdate();
            flex.Tag = 1;
        }

        public static void LoadDataMap_NguonGoc(this ucFlexGrid flex)
        {
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dt = clsDanhMuc.DanhSachTheoNhom("TaiSan_NguonGoc");
            dt.Columns["ID"].ColumnName = "ID_NguonGoc";
            flex.Tag = 0;
            flex.BeginUpdate();
            flex.LoadDataMap("ID_NguonGoc", dt, "ID_NguonGoc", "TenDanhMuc", true);
            flex.EndUpdate();
            flex.Tag = 1;
        }

        public static void ScrollToRowByID(this ucFlexGrid flex, string colNameID, int targetID)
        {
            for (int i = 1; i < flex.Rows.Count; i++)
            {
                var idValue = flex.GetData(i, colNameID);
                if (idValue != null && Convert.ToInt32(idValue) == targetID)
                {
                    flex.Row = i;                     // Focus vào dòng
                    flex.Select(i, 0);                // Chọn dòng (cột 0 là an toàn)
                    flex.ShowCell(i, 0);              // Cuộn đến dòng
                    break;                                // Thoát vòng lặp khi tìm thấy
                }
            }
        }

        public static void SetDanhSachChiNhanhDuocPhanQuyen_v2(this ucSearchLookupEdit cbbCN) //set cho combobox Chi Nhanh
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbCN.Properties.DataSource = dt;
            cbbCN.EditValue = "";
        }
    }
}
