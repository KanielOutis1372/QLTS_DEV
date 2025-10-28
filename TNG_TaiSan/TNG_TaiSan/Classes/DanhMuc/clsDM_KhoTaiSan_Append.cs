using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDM_KhoTaiSan : clsDBInteractionTaiSan
	{
        public DataTable DanhSachKhoTaiSan(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhoTaiSan_DanhSachKhoTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhoTaiSan_DanhSachKhoTaiSan::Error occured.", ex);
            }
        }

        public DataTable pr_DM_KhoTaiSan_ChiNhanh(string maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhoTaiSan_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhoTaiSan_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThemSua(Int32 id, String TenKho, String MaChiNhanh, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenKho",
                    Value = TenKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhoTaiSan_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhoTaiSan_ThemSua::Error occured.", ex);
            }
        }
    
	}
}
