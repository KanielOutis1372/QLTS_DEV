using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace TNG_TaiSan
{
    public partial class clsPQ_ChucNang : clsDBInteractionTaiSan
    {
        public DataTable GetAll()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChucNang_GetAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChucNang_GetAll::Error occured.", ex);
            }
        }

        public DataTable SelectAllByLevel(Int32 iLevel, Int32 iErrorCode)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iLevel",
                    Value = iLevel
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iErrorCode",
                    Value = iErrorCode
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChucNang_SelectAllByLevel", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChucNang_SelectAllByLevel::Error occured.", ex);
            }
        }

        public DataTable SelectAllByCapCha(Int32 iIdCapCha, Int32 iErrorCode)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iIdCapCha",
                    Value = iIdCapCha
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iErrorCode",
                    Value = iErrorCode
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChucNang_SelectAllByCapCha", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChucNang_SelectAllByCapCha::Error occured.", ex);
            }
        }

        public DataTable PQ_ChucNang_Insert(Int32 iidCapCha, String sTenChucNang, Int32 iLevel, String sMoTa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidCapCha",
                    Value = iidCapCha
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenChucNang",
                    Value = sTenChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iLevel",
                    Value = iLevel
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_ChucNang_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_ChucNang_Insert::Error occured.", ex);
            }
        }

        public DataTable PQ_ChucNang_Update(Int32 iID, Int32 iidCapCha, String sTenChucNang, Int32 iLevel, String sMoTa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidCapCha",
                    Value = iidCapCha
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenChucNang",
                    Value = sTenChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iLevel",
                    Value = iLevel
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_ChucNang_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_ChucNang_Update::Error occured.", ex);
            }
        }

        public DataTable PQ_ChucNang_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_ChucNang_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_ChucNang_Delete::Error occured.", ex);
            }
        }
    
         
    }
}
