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
    public partial class clsPQ_QuanLyKho_Append : clsDBInteractionTaiSan
    {
        public DataTable PQKho_GetAll(Int32 iidKho, String smaNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidKho",
                    Value = iidKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = smaNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_QuanLyKho_GetAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_QuanLyKho_GetAll::Error occured.", ex);
            }
        }
    }
}
