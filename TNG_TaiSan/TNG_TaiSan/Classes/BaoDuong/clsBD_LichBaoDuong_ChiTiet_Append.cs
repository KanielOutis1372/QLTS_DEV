using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_LichBaoDuong_ChiTiet : clsDBInteractionTaiSan
	{

        public DataTable TongHopSoLuong(Int32 idLichBaoDuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLichBaoDuong",
                    Value = idLichBaoDuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_TongHopSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_TongHopSoLuong::Error occured.", ex);
            }
        }
    
        public DataTable LichSuBaoDuong(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_LichSuBaoDuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_LichSuBaoDuong::Error occured.", ex);
            }
        }

	}
}
