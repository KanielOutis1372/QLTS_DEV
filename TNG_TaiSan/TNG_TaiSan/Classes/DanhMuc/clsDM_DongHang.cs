using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.DanhMuc
{
    class clsDM_DongHang
    {
        public DataTable DongHang_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DongHang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DongHang_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DongHang_Delete(Int32 ID_DongHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DongHang",
                    Value = ID_DongHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DongHang_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DongHang_Delete::Error occured.", ex);
            }
        }

        public DataTable DongHang_ThemSua(Int32 ID_DongHang, String Ten_DongHang, Boolean IsSuDung, Int32 PhanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DongHang",
                    Value = ID_DongHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Ten_DongHang",
                    Value = Ten_DongHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@IsSuDung",
                    Value = IsSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DongHang_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DongHang_ThemSua::Error occured.", ex);
            }
        }
    
    }
}
