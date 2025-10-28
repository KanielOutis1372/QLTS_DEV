using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;

namespace TNG_TaiSan
{
    public partial class clsTaiLieuDinhKem : clsDBInteractionTaiSan
    {

        public DataTable SelectWMa_TaiLieu_And_Ma_LoaiTaiLieu(String sMa_TaiLieu, String sMa_LoaiTaiLieu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMa_TaiLieu",
                    Value = sMa_TaiLieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMa_LoaiTaiLieu",
                    Value = sMa_LoaiTaiLieu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiLieuDinhKem_SelectWMa_TaiLieu_And_Ma_LoaiTaiLieu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiLieuDinhKem_SelectWMa_TaiLieu_And_Ma_LoaiTaiLieu::Error occured.", ex);
            }
        }
        public DataTable Update_TonTai(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiLieuDinhKem_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiLieuDinhKem_Update_TonTai::Error occured.", ex);
            }
        }
    }
}
