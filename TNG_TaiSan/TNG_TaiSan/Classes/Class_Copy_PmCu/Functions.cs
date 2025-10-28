using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Drawing;
using TNG_SYSDB;
using System.Data.SqlClient;
using C1.Win.C1FlexGrid;
using System.Windows.Forms;
using System.Collections.Specialized;
using C1.Win.C1List;
using System.IO;

namespace TNG_TaiSan
{
    public class Functions
    {
        public static DataTable dtQuyen = null;
        public static int iLoaiChiNhanh_Of_User = 1; //0: xí nghiệp, 1: công ty
        public static string sMaChiNhanh_Of_User = "0";
        public static string sTenChiNhanh_Of_User = "";
        public static string sMaBoPhan_Of_User = "0";
        public static string sMaLoaiNghiepVu_Of_User = "0";
        public static string sMaChucVu_Of_User = "";
        public static string sTenDayDu = "";
        public static string sFTP_RootDirectory = "TaiSan";
        public static Color Mau_DangLap_BackColor = Color.White;
        public static Color Mau_DangLap_ForeColor = Color.Black;

        public static Color Mau_TrinhDuyet_BackColor = Color.Wheat;
        public static Color Mau_TrinhDuyet_ForeColor = Color.Black;

        public static Color Mau_XacNhan_BackColor = Color.Orange;

        public static Color Mau_PheDuyet1_BackColor = Color.PaleGreen;

        public static Color Mau_PheDuyet2_BackColor = Color.PaleTurquoise;
        public static Color Mau_PheDuyet2_ForeColor = Color.Black;

        public static Color Mau_HuyPheDuyet_BackColor = Color.Red;
        public static Color Mau_HuyPheDuyet_ForeColor = Color.White;
        public static string sMaChiNhanh_CongTy = "17";

        public static string sFilePath_QuyTrinh = "BHD_QuyTrinh";
        public static string sFilePath_BieuMau = "BHD_BieuMau";

        public static string sThuMuc_Download = "C:\\QuanLyTaiSan_Files";

        public static string sMa_LoaiTaiLieu_BienAp_SoDo = "BienAp_SoDo";

        public static string SetThongSoFTP()
        {
            try
            {
                var clss = new clsThongSo_FTP();
                DataTable dt = clss.SelectAll();
                if (dt == null || dt.Rows.Count < 1)
                {
                    return "Chưa thiết lập thông số ftp";
                }
                else
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        GlobalModuls.Global.FTP_Server = item["FTP_Server"].ToString();
                        GlobalModuls.Global.FTP_Port = item["FTP_Port"].ToString();
                        GlobalModuls.Global.FTP_UserName = item["FTP_UserName"].ToString();
                        GlobalModuls.Global.FTP_PassWord = item["FTP_PassWord"].ToString();
                        GlobalModuls.Global.FTP_TaiLieuDinhKem = item["FTP_RootDirectory"].ToString();
                    }
                }
                return "";
            }
            catch (Exception ex)
            {

                throw new Exception("Chưa thiết lập thông số ftp");
            }
        }
        public static int GetQuyen_By_FuncID(string FuncID)
        {
            int Return = -1;
            foreach (DataRow Row in dtQuyen.Select("FuncID='" + FuncID + "'"))
            {
                Return = 0;
                if (Row["Loai"].ToString().ToLower() == "true" || Row["Loai"].ToString() == "1") Return = 1;
                break;
            }
            return Return;
        }

        public static int GetQuyen_Main(string FuncID)
        {
            int Return = -1;
            foreach (DataRow Row in dtQuyen.Select("FuncID_Main = '" + FuncID + "'"))
            {
                Return = 0;
                if (Row["Loai"].ToString().ToLower() == "true" || Row["Loai"].ToString() == "1") Return = 1;
                break;
            }
            return Return;
        }

        public static void FillDataTableAndGrid(DataTable dt, C1FlexGrid fg)
        {                        
            fg.Rows.Count = fg.Rows.Fixed;
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                fg.Rows.Count++;
                i = fg.Rows.Count - 1;
                foreach (Column col in fg.Cols)
                {
                    if (dt.Columns.Contains(col.Name))
                        fg[i, col.Index] = dr[col.Name];
                    if (col.Name == "STT")
                        fg[i, col.Index] = fg.Rows.Count - fg.Rows.Fixed;
                }              
            }
            fg.Tag = 1;
        }

        public static void Fg_ClearAll(C1FlexGrid fg)
        {
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.Rows.Count = fg.Rows.Fixed;

            fg.Row = -1;
            fg.EndUpdate();
            fg.Tag = 1;
        }

        public static bool KiemTraHopLe(string TableName, string ID, string TrangThai_KiemTra, string TenBanGhi)
        {
            //0: Sua, Ghi, Xoa
            //1: Trinh duyet
            //3: Huy Xac nhan
            //4: Xac nhan
            //5: Phe duyet
            bool bReturn = true;
            SqlConnection oConn = new SqlConnection();
            oConn.ConnectionString = GlobalModuls.Global.glbConnectToDatabase_TNG_QLTS;
            oConn.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = oConn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_pkeys";
            cmd.Parameters.AddWithValue("@table_name", TableName);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            string sPrimary_Key = "";
            if (dt.Rows.Count > 0)
            {
                sPrimary_Key = dt.Rows[0]["COLUMN_NAME"].ToString();
            }
            cmd = new SqlCommand();
            cmd.Connection = oConn;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "SELECT TrangThai FROM " + TableName + " WHERE " + sPrimary_Key + " = " + ID;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(TenBanGhi + " này đã bị xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                bReturn = false;
            }
            else
            {
                string TrangThai = dt.Rows[0]["TrangThai"].ToString();
                switch (TrangThai_KiemTra)
                {
                    case "0":
                        if (TrangThai == "4" || TrangThai == "5")
                        {
                            MessageBox.Show(TenBanGhi + " này đã phê duyệt, bạn không được chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            bReturn = false;
                        }
                        break;

                    case "1":
                        if (TrangThai != "0" && TrangThai != "3")
                        {
                            MessageBox.Show(TenBanGhi + " này không ở trạng thái đang lập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            bReturn = false;
                        }
                        break;

                    case "3":
                        if (TrangThai != "1" && TrangThai != "4")
                        {
                            MessageBox.Show(TenBanGhi + " này không ở trạng thái trình duyệt hoặc đã phê duyệt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            bReturn = false;
                        }
                        break;

                    case "4":
                        if (TrangThai != "1" && TrangThai != "5")
                        {
                            MessageBox.Show(TenBanGhi + " này không ở trạng thái trình duyệt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            bReturn = false;
                        }
                        break;

                    case "5":
                        if (TrangThai != "4")
                        {
                            MessageBox.Show(TenBanGhi + " này không ở trạng thái đã xác nhận", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            bReturn = false;
                        }
                        break;
                }
            }
            return bReturn;
        }

        public static void FillComBo_For_Grid(VSCM.Base.Controls.ucFlexGrid fg, string TenCot, DataTable dt)
        {
            ListDictionary DanhSach = new ListDictionary();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DanhSach.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString());
            }
            fg.Cols[TenCot].DataMap = DanhSach;
        }

        public static void FgSearch(C1FlexGrid fg, string ColName1, string ColName2, string Search)
        {
            fg.BeginUpdate();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                fg.Rows[i].Visible = true;
                if (RemoveSign4VietnameseString(fg.GetDataDisplay(i, ColName1).ToLower().Replace(" ", "")).Contains(RemoveSign4VietnameseString(Search.Trim().ToLower().Replace(" ", ""))) ||
                    (ColName2 != "" &&
                     RemoveSign4VietnameseString(fg.GetDataDisplay(i, ColName2).ToLower().Replace(" ", "")).Contains(RemoveSign4VietnameseString(Search.ToLower().Trim().Replace(" ", "")))))
                {
                    continue;
                }

                fg.Rows[i].Visible = false;
            }
            fg.EndUpdate();
        }

        public static DataTable ExecuteQuerry(string strConnect, CommandType cmdType, string Querry)
        {
            SqlConnection oConn = new SqlConnection();
            oConn.ConnectionString = strConnect;
            oConn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = oConn;
            cmd.CommandType = cmdType;
            cmd.CommandText = Querry;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            oConn.Close();
            oConn.Dispose();
            return dt;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cmb"></param>
        /// <param name="CotMa"></param>
        /// <param name="CotTen"></param>
        /// <param name="dataSource"></param>
        /// <param name="isShowAllItem">Có hiển thị tùy chọn tất cả không</param>
        public static void LoadCombo(C1Combo cmb, string CotMa, string CotTen, DataTable dataSource, bool isShowAllItem)
        {
            string MaHienTai = GlobalModuls.Global.GetCode(cmb);
            cmb.Tag = 0;
            cmb.AddItemSeparator = '|';
            cmb.ClearItems();
            if (isShowAllItem)
                cmb.AddItem(string.Format("{0}|{1}", "All", "Tất cả"));            

            foreach (DataRow Row in dataSource.Rows)
            {
                if (cmb.FindStringExact(Row[CotMa].ToString(), 0, 0) == -1)
                    cmb.AddItem(string.Format("{0}|{1}", Row[CotMa], Row[CotTen]));
            }
            cmb.ColumnWidth = 0;
            int index = cmb.FindStringExact(MaHienTai, 0, 0);
            cmb.SelectedIndex = index == -1 ? 0 : index;
            cmb.Tag = 1;
        }

        public static void LoadCombo(C1Combo cmb, string CotMa, string CotTen, DataTable dataSource, string whereCondition, bool isShowAllItem)
        {
            string MaHienTai = GlobalModuls.Global.GetCode(cmb);
            cmb.Tag = 0;
            cmb.AddItemSeparator = '|';
            cmb.ClearItems();
            string Where = CotTen + " <> ''";
            //Where += TaoDieuKienLoc(cmb);

            if (isShowAllItem)
                cmb.AddItem(string.Format("{0}|{1}", "All", "Tất cả"));  
         
            foreach (DataRow Row in dataSource.Select(whereCondition, CotTen + " ASC"))
            {
                if (cmb.FindStringExact(Row[CotMa].ToString(), 0, 0) == -1)
                    cmb.AddItem(string.Format("{0}|{1}", Row[CotMa], Row[CotTen]));
            }
            cmb.ColumnWidth = 0;
            int index = cmb.FindStringExact(MaHienTai, 0, 0);
            cmb.SelectedIndex = index == -1 ? 0 : index;
            cmb.Tag = 1;
        }

        #region VietnameseSigns
        private static readonly string[] VietnameseSigns = new string[]
        {
        "aAeEoOuUiIdDyY",
        "áàạảãâấầậẩẫăắằặẳẵ",
        "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
        "éèẹẻẽêếềệểễ",
        "ÉÈẸẺẼÊẾỀỆỂỄ",
        "óòọỏõôốồộổỗơớờợởỡ",
        "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
        "úùụủũưứừựửữ",
        "ÚÙỤỦŨƯỨỪỰỬỮ",
        "íìịỉĩ",
        "ÍÌỊỈĨ",
        "đ",
        "Đ",
        "ýỳỵỷỹ",
        "ÝỲỴỶỸ"
        };

        public static string RemoveSign4VietnameseString(string str)
        {
            //Tiến hành thay thế , lọc bỏ dấu cho chuỗi
            for (int i = 1; i < VietnameseSigns.Length; i++)
            {
                for (int j = 0; j < VietnameseSigns[i].Length; j++)
                    str = str.Replace(VietnameseSigns[i][j], VietnameseSigns[0][i - 1]);
            }
            return str;
        }
        #endregion

        public static void Download_TaiLieuDinhKem(string DuongDan_File, string Ten_File, bool isOpenNow)
        {
            String FilePath = sThuMuc_Download + @"\" + DuongDan_File;
            if (!Directory.Exists(FilePath))
                 Directory.CreateDirectory(FilePath);

            GlobalModuls.Global.FTP_Download(FilePath, DuongDan_File, Ten_File);

            if (isOpenNow)
            {
                if (!OpenFile(FilePath, Ten_File)) return;
            }
        }

        public static bool OpenFile(string FilePath, string FileName)
        {
            //Nhiệm vụ: mở một file
            System.Diagnostics.Process psi = new System.Diagnostics.Process();
            if (!File.Exists(FilePath + @"\" + FileName)) return false;
            psi.StartInfo.WorkingDirectory = FilePath + @"\";
            psi.StartInfo.FileName = FileName;
            if (!psi.Start()) return false;
            return true;
        }



        /// <param name="FilePath">openFileDialog1.FileName</param>
        /// <returns></returns>
        public static bool UpLoad_TaiLieu(string Ma_TaiLieu, string Ma_LoaiTaiLieu, string FilePath, string TenFile)
        {
            try
            {
                if (FilePath == "")
                {
                    MessageBox.Show("Chưa chọn file upload!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
                //Check directory
                string sTenThuMuc = new clsThongSo_FTP().SelectAll().Rows[0]["FTP_RootDirectory"].ToString().Trim();
                string sMa_LoaiTaiLieu = Ma_LoaiTaiLieu;
                if (!GlobalModuls.Global.FTP_DirectoryExists(Ma_LoaiTaiLieu, sTenThuMuc))
                    if (!GlobalModuls.Global.FTP_MakeDir(Ma_LoaiTaiLieu, sTenThuMuc))
                        return false;
                sTenThuMuc += @"\" + Ma_LoaiTaiLieu;

                if (!GlobalModuls.Global.FTP_DirectoryExists(Ma_TaiLieu, sTenThuMuc))
                {
                    if (!GlobalModuls.Global.FTP_MakeDir(Ma_TaiLieu, sTenThuMuc))
                    {
                        MessageBox.Show(string.Format("Không thể tạo thư mục {0} trên máy chủ tài liệu!", Ma_TaiLieu), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return false;
                    }
                }
                //Upload file
                sTenThuMuc += @"\" + Ma_TaiLieu;
                if (!GlobalModuls.Global.FTP_Upload(FilePath, sTenThuMuc))
                {
                    MessageBox.Show("Tên file không để tiếng việt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                //Create file info
                clsTaiLieuDinhKem_Files cls = new clsTaiLieuDinhKem_Files();
                cls.sMa_LoaiTaiLieu = sMa_LoaiTaiLieu;
                cls.sMa_TaiLieu = Ma_TaiLieu;
                cls.sTenFile = TenFile;
                cls.Delete();
                cls.sTenThuMuc_ChuyenDoi = sTenThuMuc;
                cls.sTenDangNhap_Upload = GlobalModuls.Global.glbUName;
                cls.daNgay_Upload = GlobalModuls.Global.NgayLV();
                cls.Insert();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            return true;
        }

        public enum FileType : byte
        {
            AllFile = 0,
            VanBan = 1,
            PDF = 2,
            Video = 3,
            Images = 4
        }

        public static bool Delete_TaiLieu(string Ma_TaiLieu, string Ma_LoaiTaiLieu, string TenFile, string TenThuMuc_ChuyenDoi)
        {
            try
            {
                //Xóa file vật lý
                if (!GlobalModuls.Global.FTP_Delete(TenFile, TenThuMuc_ChuyenDoi))
                {
                    MessageBox.Show("Không xóa được tài liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
                //Xoá thông tin file trong DB
                clsTaiLieuDinhKem_Files cls = new clsTaiLieuDinhKem_Files();
                cls.sMa_LoaiTaiLieu = Ma_LoaiTaiLieu;
                cls.sMa_TaiLieu = Ma_TaiLieu;
                cls.sTenFile = TenFile;
                cls.Delete();
                //Reload                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            return true;
        }
    }
}
