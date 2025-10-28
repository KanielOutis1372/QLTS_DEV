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
    public partial class clsDM_HangSanXuat : clsDBInteractionTaiSan
    {
        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_HangSanXuat_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_HangSanXuat_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ThemSua(Int32 ID_HangSX, String TenHangSX, String TenVietTat, String XuatXu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangSX",
                    Value = ID_HangSX
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenHangSX",
                    Value = TenHangSX
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenVietTat",
                    Value = TenVietTat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@XuatXu",
                    Value = XuatXu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_HangSanXuat_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_HangSanXuat_ThemSua::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iID_HangSanXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_HangSanXuat",
                    Value = iID_HangSanXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_HangSanXuat_Delete_Append", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_HangSanXuat_Delete_Append::Error occured.", ex);
            }
        }
    
    }
}
