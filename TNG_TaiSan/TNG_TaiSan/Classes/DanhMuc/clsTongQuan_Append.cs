using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes
{
    public class clsTongQuan_Append : clsDBInteractionTaiSan
    {
        public DataTable TongQuanMMTB(Int32 idchungloai, String machinhanh, Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchungloai",
                    Value = idchungloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongQuanMMTB", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongQuanMMTB::Error occured.", ex);
            }
        }
    
    
    
    }
}
