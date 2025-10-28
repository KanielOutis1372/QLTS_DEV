using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.KeHoach
{
    public class clsKHDT_DuAn_Append : clsDBInteractionTaiSan
    {
        public DataTable KHDT_DanhSachDuAn(Int32 nam, Int32 ID_KeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KeHoachNam",
                    Value = ID_KeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DanhSachDuAn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DanhSachDuAn::Error occured.", ex);
            }
        }
    
        public DataTable KHDT_DongBoDuAn(Int32 nam, Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DongBoDuAn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DongBoDuAn::Error occured.", ex);
            }
        }
    
        public DataTable CapNhatDuAn(Int32 idChiTiet, Int32 idDuAn, Int32 nguon)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChiTiet",
                    Value = idChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuAn",
                    Value = idDuAn
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguon",
                    Value = nguon
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_CapNhatDuAn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_CapNhatDuAn::Error occured.", ex);
            }
        }
        public DataTable TongHop_TheoDuAn_v2(Int32 nam, String maChiNhanh, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_TongHop_TheoDuAn_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_TongHop_TheoDuAn_v2::Error occured.", ex);
            }
        }
    
    }
}
