using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;

namespace TNG_TaiSan.Classes
{
    public partial class clsKHDT_LanDonGia_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSachLan(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_DanhSachLan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_DanhSachLan::Error occured.", ex);
            }
        }

        public DataTable LanDonGia_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_DanhSach::Error occured.", ex);
            }
        }
    

        public DataTable ChiTiet_DonGiaNhomTaiSan(Int32 idLanDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDonGia",
                    Value = idLanDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DonGiaNhomTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DonGiaNhomTaiSan::Error occured.", ex);
            }
        }

        public DataTable LanDonGia_ThemMoi(Int32 idKeHoachNam, Int32 Nam, String TenLanDonGia, String NguoiLap, DateTime NgayLap, Int32 iddTrangThai, Boolean TonTai, Int32 idLanDonGiaTruoc)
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
                    ParameterName = "@TenLanDonGia",
                    Value = TenLanDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiLap",
                    Value = NguoiLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLap",
                    Value = NgayLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddTrangThai",
                    Value = iddTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDonGiaTruoc",
                    Value = idLanDonGiaTruoc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_ThemMoi::Error occured.", ex);
            }
        }
    
    

        public DataTable LanDonGia_UpdateTonTai(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_UpdateTonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_UpdateTonTai::Error occured.", ex);
            }
        }

        public DataTable LanDonGia_SelectOne(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_SelectOne::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 id, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable Select_idKeHoachNam(Int32 idKeHoachNam, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_LanDonGia_Select_idKeHoachNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_LanDonGia_Select_idKeHoachNam::Error occured.", ex);
            }
        }


        public DataTable DonGiaNhomTaiSan_ThemMoi(Int32 idLanDonGia, Int32 ID_HangMuc, Int32 Nam, Int32 idNhomTaiSan, Int32 idChungLoai, Double DonGia, Int32 idLoaiDonGia, String GhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDonGia",
                    Value = idLanDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangMuc",
                    Value = ID_HangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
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
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_ThemMoi::Error occured.", ex);
            }
        }
    
    }
}
