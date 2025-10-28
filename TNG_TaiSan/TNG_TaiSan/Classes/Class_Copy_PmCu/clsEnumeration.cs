using System;
using System.Collections.Generic;
using System.Text;

namespace TNG_TaiSan
{
    public class clsEnumeration
    {
        public enum SuggestionRelation
        {
            Giong = 0,
            Khac = 1,
            BoQua = 2
        }

        /// <summary>
        /// Enum chứa MaChiNhanh, với text là text chi nhánh của phần mềm
        /// Bravo để phục vụ quá trình đồng bộ theo text
        /// </summary>
        public enum DongBo_DM_ChiNhanh
        {
            [StringValue("Chi Nhánh May Việt Đức")]
            VietDuc	            = 02,
            [StringValue("Chi Nhánh May Việt Thái")]
            VietThai	        = 03,
            [StringValue("Chi Nhánh May Sông công 1")]
            SongCong1	        = 04,
            [StringValue("Chi Nhánh May Sông công 2")]
            SongCong2	        = 05,
            [StringValue("Chi Nhánh May Phú bình 1")]
            PhuBinh1	        = 06,
            [StringValue("Chi Nhánh Giặt|Chi Nhánh Sản Xuất Bao Bì")]
            CN_Giat_BaoBi	    = 08,
            [StringValue("Chi Nhánh May Sông công 3")]
            SongCong3	        = 12,
            [StringValue("Chi Nhánh May Phú bình 2")]
            PhuBinh2	        = 14,
            [StringValue("Chi Nhánh May Sông Công 4")]
            SongCong4	        = 15,
            [StringValue("")]
            PhongMau	        = 16,
            [StringValue("Văn phòng công ty|Khối kinh doanh")]
            VanPhongCongTy	    = 17,
            [StringValue("Chi Nhánh Thêu|Chi Nhánh Sản Xuất Bông")]
            CN_Theu_Bong	    = 18,
            [StringValue("")]
            CongTyCPThoiTrang   = 19,
            [StringValue("")]
            TNGF	            = 20,
            [StringValue("")]
            PhuBinh3	        = 21,
            [StringValue("")]
            VP_CongTy_SongCong	= 23,
            [StringValue("")]
            VP_CongTy_PhuBinh	= 24,
            [StringValue("")]
            PhongMau2	        = 25,
            [StringValue("")]
            PhongMau1	        = 26,
            [StringValue("")]
            PhuBinh4	        = 27,
            [StringValue("")]
            DoiVanTai	        = 28,
            [StringValue("")]
            DaiTu	            = 29
        }

        public enum LoaiTaiSan : int
        {
            TatCa = -1,
            ThietBi = 0,
            PhuTung = 1,
            ThietBi_ATNN = 2
        }

        public enum LoaiDeNghi : int
        {
            BoSung_ThietBi = 0,
            BoSung_PhuTung = 1
        }

        public enum LoaiDeNghi_DieuChuyen : byte
        {
            //1: Mượn đơn vị ngoài, 2: Cho mượn nội bộ, 3: Cho đơn vị ngoài mượn, 4: Trả lại thiết bị nội bộ, 5: Trả thiết bị đơn vị ngoài
            MuonDonViNgoai = 1,
            ChoMuonNoiBo = 2,
            ChoDonViNgoaiMuon = 3,
            TraLaiNoiBo = 4,
            TraLaiDonViNgoai = 5,
            ThueDonViNgoai = 6,
            TraThueDonViNgoai = 7
        }

        public enum TrangThaiPheDuyet : int
        {
            DangLap = 0,
            TrinhDuyet = 1,
            XacNhan = 2,
            HuyPD = 3,   //Tất cả các trạng thái hủy phê duyệt thì đều về 3 nhưng hiển thị nút thì giống với đang lập
            PheDuyet1 = 4,
            PheDuyet2 = 5,
            PheDuyet3 = 7
        }

        public enum TrangThaiXacNhan : int
        {
            DangLap = 0,
            TrinhDuyet = 1,            
            HuyPD = 2,   //Tất cả các trạng thái hủy phê duyệt thì đều về 3 nhưng hiển thị nút thì giống với đang lập
            XacNhan1 = 3,
            XacNhan2 = 4,
            XacNhan3 = 5
        }

        public enum LoaiKiemKe : int
        {
            KiemKe_DotXuat = 0,
            KiemKe_DinhKy = 1,
            KiemKe_PhuTung = 2
        }

        public enum TrangThaiTaiSan : int
        {
            ChoPhanBo =	0,
            DangHoatDong =	1,
            KhongHoatDong =	2,
            DangBaoDuong =	3,
            DangSuaChua =	4,
            ChoThanhLy =	5,
            Mat =	9,
            DaThanhLy =	10
        }

        public enum TrangThaiTaiSan_MuonNgoai : int
        {
            ThemMoi = 0,
            DangMuon = 1,
            DaTra = 2,
            DangThue = 3
        }
    }
}
