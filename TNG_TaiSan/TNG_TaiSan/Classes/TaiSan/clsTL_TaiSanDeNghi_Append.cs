using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsTL_TaiSanDeNghi : clsDBInteractionTaiSan
	{
        public DataTable ThemMoi(Int32 idTaiSan, Int32 loaiDeNghi, Boolean bCheck, Int32 idDeNghiCN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiDeNghi",
                    Value = loaiDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bCheck",
                    Value = bCheck
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghiCN",
                    Value = idDeNghiCN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_TaiSanDeNghi_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_TaiSanDeNghi_ThemMoi::Error occured.", ex);
            }
        }
    
    
    
	}
}
