using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsSC_NoiDung_SC_Append
    {
        public DataTable NoiDungSC_Delete(Int64 id_YC, Int64 id_NoiDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id_YC",
                    Value = id_YC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id_NoiDung",
                    Value = id_NoiDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_NoiDungSC_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_NoiDungSC_Delete::Error occured.", ex);
            }
        }
    

        public DataTable SelectAll_By_idYC(Int64 lid_YC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lid_YC",
                    Value = lid_YC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_NoiDung_SC_SelectAll_By_idYC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_NoiDung_SC_SelectAll_By_idYC::Error occured.", ex);
            }
        }

        public DataTable SC_NoiDung_SC_Insert(Int64 lid_YC, Int64 lid_NoiDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lid_YC",
                    Value = lid_YC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lid_NoiDung",
                    Value = lid_NoiDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_NoiDung_SC_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_NoiDung_SC_Insert::Error occured.", ex);
            }
        }
    
    }
}
