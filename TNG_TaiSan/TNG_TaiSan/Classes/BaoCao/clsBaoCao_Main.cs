using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;


namespace TNG_TaiSan.Classes.BaoCao
{
    public class clsBaoCao_Main : clsDBInteractionTaiSan
    {
        public DataTable DanhSachChoDuyet(Boolean isDaDuyet, DateTime ngay, String manhanvien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDaDuyet",
                    Value = isDaDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ngay",
                    Value = ngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@manhanvien",
                    Value = manhanvien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachChoDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachChoDuyet::Error occured.", ex);
            }
        }
    
    }
}
