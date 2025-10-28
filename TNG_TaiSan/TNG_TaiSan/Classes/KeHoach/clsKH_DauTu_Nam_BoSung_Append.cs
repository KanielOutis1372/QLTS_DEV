using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKH_DauTu_Nam_BoSung : clsDBInteractionTaiSan
	{
        public DataTable ThemMoi(Int32 idKeHoachNam, Int32 Nam, Int32 idLoaiKeHoach, String MaChiNhanh, Int32 ID_NhomTaiSan, Int32 ID_NoiDung, Int32 ID_HangMuc, Double SoLuong, Double DonGia, Int32 idLoaiDonGia, Double TyGiaVND, Int32 idChungLoai, Boolean IsDauTu, Int32 idDuAn, String GhiChu, Boolean isTinhKhauHao)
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
                    ParameterName = "@idLoaiKeHoach",
                    Value = idLoaiKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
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
                    ParameterName = "@IsDauTu",
                    Value = IsDauTu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuAn",
                    Value = idDuAn
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isTinhKhauHao",
                    Value = isTinhKhauHao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_BoSung_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_BoSung_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable CapNhat(Int32 id, Int32 Nam, Int32 idLoaiKeHoach, String MaChiNhanh, Int32 ID_NhomTaiSan, Int32 ID_NoiDung, Int32 ID_HangMuc, Double SoLuong, Double DonGia, Int32 idLoaiDonGia, Double TyGiaVND, Int32 idChungLoai, Boolean IsDauTu, Int32 idDuAn, String GhiChu, Boolean isTinhKhauHao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiKeHoach",
                    Value = idLoaiKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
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
                    ParameterName = "@IsDauTu",
                    Value = IsDauTu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuAn",
                    Value = idDuAn
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isTinhKhauHao",
                    Value = isTinhKhauHao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_BoSung_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_BoSung_CapNhat::Error occured.", ex);
            }
        }
    
	}
}
