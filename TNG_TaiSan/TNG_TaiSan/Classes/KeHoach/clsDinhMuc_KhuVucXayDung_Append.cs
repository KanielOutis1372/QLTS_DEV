using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDinhMuc_KhuVucXayDung : clsDBInteractionTaiSan
	{
        public DataTable KhuVucXayDung_Them_Sua(Int32 id, String tenKhuVuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenKhuVuc",
                    Value = tenKhuVuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_KhuVucXayDung_Them_Sua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_KhuVucXayDung_Them_Sua::Error occured.", ex);
            }
        }
    
	}
}
