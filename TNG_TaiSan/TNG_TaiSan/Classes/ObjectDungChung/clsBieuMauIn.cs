using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public class clsBieuMauIn
    {
        public DataTable ThongTinNhanVen_ByChucVu(String sMaChucVu, String sTenChucVu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChucVu",
                    Value = sMaChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenChucVu",
                    Value = sTenChucVu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_ThongTinNhanVen_ByChucVu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_ThongTinNhanVen_ByChucVu::Error occured.", ex);
            }
        }

        public DataTable ThongTin_ChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_ThongTin_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_ThongTin_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable Get_LoaiTaiSan(String sLoaiPhieu, Int32 iID_Phieu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sLoaiPhieu",
                    Value = sLoaiPhieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Phieu",
                    Value = iID_Phieu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BieuMauIn_Get_LoaiTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BieuMauIn_Get_LoaiTaiSan::Error occured.", ex);
            }
        }
    
    }
}
