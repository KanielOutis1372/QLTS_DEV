using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKHDT_DuTru : clsDBInteractionTaiSan
	{
        public DataTable DanhSach_KeHoach_DuTru(Int32 nam, Int32 loaiKH, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiKH",
                    Value = loaiKH
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DuTru_DanhSach_KeHoach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DuTru_DanhSach_KeHoach::Error occured.", ex);
            }
        }

        public DataTable Update_SoLuong(Int32 soLuong, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuong",
                    Value = soLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DuTru_Update_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DuTru_Update_SoLuong::Error occured.", ex);
            }
        }
    
	}
}
