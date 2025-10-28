using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDT_HoSoDuThau : clsDBInteractionTaiSan
	{
        public DataTable DanhSachTheo_idGoiThau(int iidGoiThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidGoiThau",
                    Value = iidGoiThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_HoSoDuThau_DanhSachTheo_idGoiThau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_HoSoDuThau_DanhSachTheo_idGoiThau::Error occured.", ex);
            }
        }

        public DataTable DT_BaoGia(int idHoSoDuThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHoSoDuThau",
                    Value = idHoSoDuThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_BaoGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_BaoGia::Error occured.", ex);
            }
        }

        public DataTable Select_LoaiDonGia()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiDonGia_Select_LoaiDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiDonGia_Select_LoaiDonGia::Error occured.", ex);
            }
        }

        public DataTable LuaChonChaoGia(int idGoiThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idGoiThau",
                    Value = idGoiThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_LuaChonChaoGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_LuaChonChaoGia::Error occured.", ex);
            }
        }
    
	}
}
