using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.BaoDuong
{
    class clsBD_LichBaoDuong_v2
    {
        public DataTable BD_LichBaoDuong_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_Delete::Error occured.", ex);
            }
        }
    
    }
}
