using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDM_NhanSuCoDien : clsDBInteractionTaiSan
	{
        public DataTable DanhSachCoDien_TheoChiNhanh(String machinhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_DanhSachCoDien_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_DanhSachCoDien_TheoChiNhanh::Error occured.", ex);
            }
        }
    

        public DataTable UpdateHoatDong(Int32 iID, Boolean ishoatdong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ishoatdong",
                    Value = ishoatdong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_UpdateHoatDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_UpdateHoatDong::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhanSu(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhanSu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhanSu::Error occured.", ex);
            }
        }

        public DataTable DanhSachViTriSuaChua(String machinhanh, String manhansu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@manhansu",
                    Value = manhansu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_DanhSachViTriSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_DanhSachViTriSuaChua::Error occured.", ex);
            }
        }

        public DataTable DM_NhanSuCoDien_Insert(String sMaNS, String sHoTen, String sMaChiNhanh, String sSDT, Boolean bIsHoatDong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNS",
                    Value = sMaNS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sHoTen",
                    Value = sHoTen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSDT",
                    Value = sSDT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bIsHoatDong",
                    Value = bIsHoatDong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_Insert::Error occured.", ex);
            }
        }

        public DataTable DM_NhanSuCoDien_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_SelectOne::Error occured.", ex);
            }
        }

        public DataTable DM_NhanSuCoDien_Update(Int32 iID, String sMaNS, String sHoTen, String sMaChiNhanh, String sSDT, Boolean bIsHoatDong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNS",
                    Value = sMaNS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sHoTen",
                    Value = sHoTen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSDT",
                    Value = sSDT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bIsHoatDong",
                    Value = bIsHoatDong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_Update::Error occured.", ex);
            }
        }

        public DataTable DM_NhanSuCoDien_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhanSuCoDien_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhanSuCoDien_Delete::Error occured.", ex);
            }
        }
    
	}
}
