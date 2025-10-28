using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsDM_PhanNhomChungLoai : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(Int32 idChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoaiTS",
                    Value = idChungLoaiTS
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_PhanNhomChungLoai_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_PhanNhomChungLoai_DanhSach::Error occured.", ex);
            }
        }
        public void Xoa(Int32 idChungLoaiTS, Int32 idNhom)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoaiTS",
                    Value = idChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhom",
                    Value = idNhom
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_DM_PhanNhomChungLoai_Xoa", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_PhanNhomChungLoai_Xoa::Error occured.", ex);
            }
        }

    }
}
