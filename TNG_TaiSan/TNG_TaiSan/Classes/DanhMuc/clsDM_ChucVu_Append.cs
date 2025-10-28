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
    public class clsDM_ChucVu_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHUCVU_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHUCVU_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ThemSua(String MaChucVu, String TenChucVu, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChucVu",
                    Value = MaChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChucVu",
                    Value = TenChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHUCVU_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHUCVU_ThemSua::Error occured.", ex);
            }
        }

        public DataTable Xoa(String MaChucVu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChucVu",
                    Value = MaChucVu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHUCVU_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHUCVU_Xoa::Error occured.", ex);
            }
        }

        public DataTable DanhSacPQTheoChucVu(String smaChucVu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaChucVu",
                    Value = smaChucVu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_DanhSacPQTheoChucVu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_DanhSacPQTheoChucVu::Error occured.", ex);
            }
        }

        public DataTable DanhSachChucVuTheoHeThong()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachChucVuTheoHeThong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachChucVuTheoHeThong::Error occured.", ex);
            }
        }
    
    }
}
