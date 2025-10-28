using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.DanhMuc
{
    class clsDM_KhachHang
    {
        public DataTable DM_KhachHang_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhachHang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhachHang_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DM_KhachHang_Delete(Int32 iID_KhachHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_KhachHang",
                    Value = iID_KhachHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhachHang_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhachHang_Delete::Error occured.", ex);
            }
        }

        public DataTable DM_KhachHang_ThemSua(Int32 ID_KhachHang, String TenDayDu, String TenVietTat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhachHang",
                    Value = ID_KhachHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenVietTat",
                    Value = TenVietTat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhachHang_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhachHang_ThemSua::Error occured.", ex);
            }
        }
    }
}
