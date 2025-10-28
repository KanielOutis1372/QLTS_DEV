using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDM_LoaiKim : clsDBInteractionTaiSan
	{
        public DataTable LoadDanhSach(String machinhanh, String nhanVienXem)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiKim_LoadDanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiKim_LoadDanhSach::Error occured.", ex);
            }
        }
    
	}
}
