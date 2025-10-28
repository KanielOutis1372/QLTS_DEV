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
    public class clsDM_ChiNhanh_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHINHANH_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHINHANH_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ThemSua(String MaChiNhanh, String TenChiNhanh, String TenDayDu, String DiaChi, Int32 STT, string TienTo, byte[] logo)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChiNhanh",
                    Value = TenChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DiaChi",
                    Value = DiaChi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@STT",
                    Value = STT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TienTo",
                    Value = TienTo
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Logo",
                    SqlDbType = SqlDbType.VarBinary,
                    Value = (object)logo ?? DBNull.Value
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHINHANH_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHINHANH_ThemSua::Error occured.", ex);
            }
        }

        public DataTable Xoa(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHINHANH_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHINHANH_Xoa::Error occured.", ex);
            }
        }

        public DataTable DanhSachChiNhanhTheoHeThong()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachChiNhanhTheoHeThong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachChiNhanhTheoHeThong::Error occured.", ex);
            }
        }
        public DataTable SelectOne(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChiNhanh_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChiNhanh_TheoChiNhanh::Error occured.", ex);
            }
        }
    }
}
