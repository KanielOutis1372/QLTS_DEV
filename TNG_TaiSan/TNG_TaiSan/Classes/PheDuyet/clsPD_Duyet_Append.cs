using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;


namespace TNG_TaiSan
{
    public partial class clsPD_Duyet : clsDBInteractionTaiSan
    {
        public DataTable ThongTin_PheDuyet(String sTenBangThongTin, Int32 iID_ThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenBangThongTin",
                    Value = sTenBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ThongTin",
                    Value = iID_ThongTin
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_ThongTin_PheDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_ThongTin_PheDuyet::Error occured.", ex);
            }
        }
    }
}
