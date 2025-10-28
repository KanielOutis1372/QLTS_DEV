using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKHDT_ChiNhanh : clsDBInteractionTaiSan
    {
        public DataTable DanhSachKHDT_ChiNhanh(string maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDanhSachKHDT_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDanhSachKHDT_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable DonGiaNhomTaiSan(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DonGiaNhomTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DonGiaNhomTaiSan::Error occured.", ex);
            }
        }


        public DataTable Update_DonGia(Decimal donGia, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@donGia",
                    Value = donGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_DonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_DonGia::Error occured.", ex);
            }
        }

        public DataTable Update_LoaiDonGia(Int32 idLoaiDonGia, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_LoaiDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_LoaiDonGia::Error occured.", ex);
            }
        }

        public DataTable Update_ChungLoai_DongGia(Int32 idChungLoai, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_ChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_ChungLoai::Error occured.", ex);
            }
        }

        public DataTable Update_KhauHao_ChiNhanh(Int32 id, Boolean isKhauHao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isKhauHao",
                    Value = isKhauHao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiNhanhCT_CapNhatKhauHao", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiNhanhCT_CapNhatKhauHao::Error occured.", ex);
            }
        }
        public DataTable Update_KhauHao_CongTy(Int32 id, Boolean isKhauHao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isKhauHao",
                    Value = isKhauHao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_CongTy_CapNhatKhauHao", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_CongTy_CapNhatKhauHao::Error occured.", ex);
            }
        }
    
        public DataTable Update_GhiChu(String ghiChu, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ghiChu",
                    Value = ghiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_GhiChu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_GhiChu::Error occured.", ex);
            }
        } 
         
        public DataTable DonGiaNhomTaiSan_Update_NhaCungCap(Int32 idNhaCungCap, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhaCungCap",
                    Value = idNhaCungCap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_NhaCungCap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_NhaCungCap::Error occured.", ex);
            }
        }
        public DataTable Xoa(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_Xoa::Error occured.", ex);
            }
        }
    

        public DataTable DonGiaNoiDungDauTu(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DonGiaNoiDungDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DonGiaNoiDungDauTu::Error occured.", ex);
            }
        }
        public DataTable Update_GhiChu(Int32 id, String ghichu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ghichu",
                    Value = ghichu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_Update_GhiChu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_Update_GhiChu::Error occured.", ex);
            }
        }

        public DataTable ThongTinKeHoach(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_ThongTinKeHoach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_ThongTinKeHoach::Error occured.", ex);
            }
        }

        public DataTable LanNhap()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_LanNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_LanNhap::Error occured.", ex);
            }
        }

        public DataTable KiemTraVuotLanTruoc(Int32 idKeHoach, Int32 idChiTiet, Int32 idChungLoai, Double soLuong, Double donGia, Int32 idLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChiTiet",
                    Value = idChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuong",
                    Value = soLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@donGia",
                    Value = donGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_KiemTraVuotLanTruoc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_KiemTraVuotLanTruoc::Error occured.", ex);
            }
        }

        public DataTable TyGia(Int32 idLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TyGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TyGia::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(Int32 idKeHoach, Int32 ID_NhomTaiSan, Int32 ID_NoiDung, Int32 ID_HangMuc, Int32 SoLuong, Double DonGia, Int32 idLoaiDonGia, Double TyGiaVND, Int32 idChungLoai, Int32 idDuAn, Boolean isKhauHao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = ID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NoiDung",
                    Value = ID_NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangMuc",
                    Value = ID_HangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TyGiaVND",
                    Value = TyGiaVND
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuAn",
                    Value = idDuAn
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isKhauHao",
                    Value = isKhauHao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_ThemMoi::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachKeHoach_CN(Int32 nam, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_Chinhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_Chinhanh::Error occured.", ex);
            }
        }

        // làm lại
        public DataTable KHDT_ChiNhanh_ThemMoi(Int32 idKeHoachNam, Int32 Nam, Int32 Lan, String MaChiNhanh, String NguoiTao, DateTime NgayTao, Byte TrangThai, Int32 iddmLoaiKeHoachNam, Boolean tontai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TrangThai",
                    Value = TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmLoaiKeHoachNam",
                    Value = iddmLoaiKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tontai",
                    Value = tontai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable ThemChiTietKeHoachNam(String machinhanh, Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ThemChiTietKeHoachNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ThemChiTietKeHoachNam::Error occured.", ex);
            }
        }
    

        public DataTable NoiDung_DanhSachNoiDung(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_DanhSachNoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_DanhSachNoiDung::Error occured.", ex);
            }
        }

        public DataTable NoiDung_Select_One(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_Select_One::Error occured.", ex);
            }
        }

        public DataTable ChungLoaiTheoNhom(Int32 idKeHoachNam, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_ChungLoaiTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_ChungLoaiTheoNhom::Error occured.", ex);
            }
        }

        public DataTable DonGiaNhomTaiSan_Update_HangMuc(Int32 id, Int32 ID_HangMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangMuc",
                    Value = ID_HangMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Update_HangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Update_HangMuc::Error occured.", ex);
            }
        }


        public DataTable DonGiaNhomTaiSan_Select_One(Int32 idKeHoachNam, Int32 idChungLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_Select_One::Error occured.", ex);
            }
        }

        public DataTable KHDT_ChiNhanh_Select_One(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_Select_One::Error occured.", ex);
            }
        }

        public DataTable ChiNhanhCT_CapNhat(Int32 id, Int32 ID_HangMuc, Int32 ID_NoiDung, Int32 ID_NhomTaiSan, Int32 idChungLoai, Int32 SoLuong, Double DonGia, Int32 idLoaiDonGia, Double TyGiaVND, Int32 idDuAn)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangMuc",
                    Value = ID_HangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NoiDung",
                    Value = ID_NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = ID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TyGiaVND",
                    Value = TyGiaVND
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuAn",
                    Value = idDuAn
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_CapNhat::Error occured.", ex);
            }
        }

        public DataTable CheckLan(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanh_CheckLan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanh_CheckLan::Error occured.", ex);
            }
        }

        public DataTable CheckHanMuc_SLTheoNhom(Int32 idDinhMuc, String machinhanh, Int32 idNhomTS, Int32 idkehoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkehoachNam",
                    Value = idkehoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CheckHanMuc_SLTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CheckHanMuc_SLTheoNhom::Error occured.", ex);
            }
        }

        public DataTable CheckHanMuc_GiaTriNoiDung(String machinhanh, Int32 idNoiDung, Int32 idkehoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNoiDung",
                    Value = idNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkehoachNam",
                    Value = idkehoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CheckHanMuc_GiaTriNoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CheckHanMuc_GiaTriNoiDung::Error occured.", ex);
            }
        }
    
    
    
    
    // combobox 
        public DataTable CCBHangMuc(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_HangMuc_CCBHangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_HangMuc_CCBHangMuc::Error occured.", ex);
            }
        }

        public DataTable DanhSachNoiDung(Int32 idKeHoachNam, Int32 idHangMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHangMuc",
                    Value = idHangMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_DanhSachNoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_DanhSachNoiDung::Error occured.", ex);
            }
        }
    
    
    // hạn mức đâu tư
        public DataTable DanhSachNhomTS_TheoHanMuc(Int32 idHanMuc, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_DanhSachNhomTS_TheoHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_DanhSachNhomTS_TheoHanMuc::Error occured.", ex);
            }
        }


        public DataTable DauTuMoi(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_DauTuMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_DauTuMoi::Error occured.", ex);
            }
        }

        public DataTable CTSC(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_CTSC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_CTSC::Error occured.", ex);
            }
        }

        public DataTable CNTT(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_CNTT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_CNTT::Error occured.", ex);
            }
        }

        public DataTable BHLD(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_BHLD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_BHLD::Error occured.", ex);
            }
        }

        public DataTable May(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_May", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_May::Error occured.", ex);
            }
        }

        public DataTable PhuTro(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_PhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_PhuTro::Error occured.", ex);
            }
        }

        public DataTable Khac(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_Khac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_Khac::Error occured.", ex);
            }
        }
    
    }
}
