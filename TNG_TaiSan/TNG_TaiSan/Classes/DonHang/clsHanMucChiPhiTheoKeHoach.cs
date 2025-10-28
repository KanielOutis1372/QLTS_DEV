using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using TNG_SYSDB;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public class clsHanMucChiPhiTheoKeHoach : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(Int32 nam, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spHanMucMuaTheoKeHoachNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spHanMucMuaTheoKeHoachNam::Error occured.", ex);
            }
        }

        public DataTable LuaChonThietBiTheoKHDT(Int32 nam, String maChiNhanh, Int32 idLoaiTaiSan, Int32 idNhomTaiSan)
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
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spLuaChonThietBiTheoKHDT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spLuaChonThietBiTheoKHDT::Error occured.", ex);
            }
        }

        
    }
}
