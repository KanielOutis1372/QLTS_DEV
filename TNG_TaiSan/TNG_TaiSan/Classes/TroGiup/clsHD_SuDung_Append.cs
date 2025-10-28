using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsHD_SuDung : clsDBInteractionTaiSan
	{
        public DataTable ChucNangCon(Int32 idChucNang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChucNang",
                    Value = idChucNang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HD_SuDung_ChiTiet_ChucNangCon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HD_SuDung_ChiTiet_ChucNangCon::Error occured.", ex);
            }
        }

        public DataTable MoTa(Int32 idchucnang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchucnang",
                    Value = idchucnang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HD_SuDung_MoTa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HD_SuDung_MoTa::Error occured.", ex);
            }
        }
    
	}
}
