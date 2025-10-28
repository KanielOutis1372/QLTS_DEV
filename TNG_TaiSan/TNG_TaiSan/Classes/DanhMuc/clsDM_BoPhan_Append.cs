using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;

namespace TNG_TaiSan.Classes
{
    public class clsDM_BoPhan_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSachBoPhan_TheoChiNhanh(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachBoPhan_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachBoPhan_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThemSua(String MaBoPhan, String MaChiNhanh, String TenBoPhan, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = MaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBoPhan",
                    Value = TenBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_BOPHAN_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_BOPHAN_ThemSua::Error occured.", ex);
            }
        }

        public DataTable Xoa(String MaBoPhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = MaBoPhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_BOPHAN_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_BOPHAN_Xoa::Error occured.", ex);
            }
        }

        public DataTable DanhSachBoPhan_TheoHeThong(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachBoPhan_TheoHeThong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachBoPhan_TheoHeThong::Error occured.", ex);
            }
        }
    }
}
