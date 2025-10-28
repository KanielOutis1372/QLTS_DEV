using System;
using System.Collections.Generic;
using System.Linq;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsSC_DanhMucNoiDung_Append : clsDBInteractionTaiSan
    {
        public DataTable GetOne(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhMucNoiDung_GetOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhMucNoiDung_GetOne::Error occured.", ex);
            }
        }
        public DataTable GetAll(Boolean bSuDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhMucNoiDung_GetAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhMucNoiDung_GetAll::Error occured.", ex);
            }
        }
        public DataTable Update_UnUsed(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhMucNoiDung_Update_UnUsed", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhMucNoiDung_Update_UnUsed::Error occured.", ex);
            }
        }

        public DataTable DanhSach_NoiDung_GhiChu()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_DanhSach_NoiDung_GhiChu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_DanhSach_NoiDung_GhiChu::Error occured.", ex);
            }
        }
        public DataTable Update_DanhSach_NoiDung_SuaChua()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Update_DanhSach_NoiDung_SuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Update_DanhSach_NoiDung_SuaChua::Error occured.", ex);
            }
        }
        //Get nội dung sửa chữa by ID yêu cầu (form chi tiết báo cáo sửa chữa)
        public DataTable NoiDungSC_By_IDyeucau(Int64 lid_YC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lid_YC",
                    Value = lid_YC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_Get_NoiDungSC_By_IDyeucau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_Get_NoiDungSC_By_IDyeucau::Error occured.", ex);
            }
        }

        public DataTable SC_DanhMucNoiDung_Insert(String sTenCongViec, String sMoTa, Boolean bSuDung, Int32 iThuTuHienThi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenCongViec",
                    Value = sTenCongViec
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuHienThi",
                    Value = iThuTuHienThi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhMucNoiDung_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhMucNoiDung_Insert::Error occured.", ex);
            }
        }
        public DataTable SC_DanhMucNoiDung_Update(Int64 lID, String sTenCongViec, String sMoTa, Boolean bSuDung, Int32 iThuTuHienThi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenCongViec",
                    Value = sTenCongViec
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuHienThi",
                    Value = iThuTuHienThi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhMucNoiDung_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhMucNoiDung_Update::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoIDYeuCau(Int64 lid_YC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lid_YC",
                    Value = lid_YC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_NoiDung_SC_DanhSachTheoIDYeuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_NoiDung_SC_DanhSachTheoIDYeuCau::Error occured.", ex);
            }
        }
    
    
    }
}
