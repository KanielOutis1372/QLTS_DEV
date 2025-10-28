using C1.Win.C1FlexGrid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;

namespace TNG_TaiSan.Classes
{
    public static class Common
    {
        public static string MaChiNhanh_DangNhap = "";
        public static string MaBoPhan_DangNhap = "";
        public static string TenChiNhanh = "";
        public static string TenPhongBan = "";
        public static string HoTen = "";
        public static bool isPQLTB = false;
        public static DataTable dtDVTThoiGian = new DataTable();
        
        public enum LoaiTaiLieu
        {
            AllFile,
            VanBan,
            PDF,
            Video,
            Images
        }
        public enum TrangThai
        {
            DangLap = 0,
            TrinhDuyet = 1,
            PheDuyet1 = 2,
            HuyDuyet1 = 3,
            PheDuyet2 = 4,
            HuyDuyet2 = 5,
            PheDuyet3 = 6,
            HuyDuyet3 = 7,
            PheDuyet4 = 8,
            HuyDuyet4 = 9,
            HuyDuyetALL = 10
        }
        public enum LoaiToTrinh
        {
            BoSung = 0,
            Muon = 1,
            Thue = 2,
            Tra = 3,
            ThanhLy = 4
        }
        public enum ChucNang
        {
            DM_ChungLoaiTaiSan,
            ToTrinh
        }
        public enum TrangThai_TS
        {
            TrongKho = 0,
            DangHoatDong = 1,
            DangBaoDuong = 2,
            Hong = 3,
            DangSuaChua = 4
        }
        public enum LoaiNhapKho
        {
            NhapMuaMoi = 0,
            NhapMuon = 1,
            NhapThue = 2,
            NhapTra = 3,
            NhapBaoHanh = 4,
            NhapNgungSuDung = 5
        }
        public static void GetInfo_byUser()
        {
            var cls = new clsHeThong_Append();
            DataTable dt = cls.GetThongTinDangNhap(GlobalModuls.Global.glbUName);
            foreach (DataRow item in dt.Rows)
            {
                MaChiNhanh_DangNhap = item["MaChiNhanh"].ToString();
                MaBoPhan_DangNhap = item["MaBoPhan"].ToString();
                TenChiNhanh = item["TenChiNhanh"].ToString();
                TenPhongBan = item["TenBoPhan"].ToString();
                HoTen = item["HoTen"].ToString();
                if (MaChiNhanh_DangNhap == "17" && MaBoPhan_DangNhap == "1702")
                {
                    isPQLTB = true;
                }
                return;
            }
        }
        public static void GetDVT_TheoThoiGian()
        {
            var cls = new clsHeThong_Append();
            dtDVTThoiGian = cls.GetDVT_ThoiGian();
        }

        #region // màu sắc trạng thái duyệt
        // đang lập
        public static Color Back_DangLap = Color.White;
        public static Color Fore_DangLap = Color.Black;

        // trình duyệt
        public static Color Back_TrinhDuyet = Color.Orange;
        public static Color Fore_TrinhDuyet = Color.Black;

        // đã duyệt toàn bộ
        public static Color Back_DaDuyet = Color.PaleTurquoise;
        public static Color Fore_DaDuyet = Color.Black;

        // hủy duyệt
        public static Color Back_HuyDuyet = Color.Red;
        public static Color Fore_HuyDuyet = Color.White;
        #endregion
    }
}
