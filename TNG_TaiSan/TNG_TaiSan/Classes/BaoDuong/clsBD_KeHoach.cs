using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan.Classes
{
    public partial class clsBD_KeHoach : clsDBInteractionTaiSan
	{ 
        public DataTable BaoDuong_KeHoach(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_KeHoach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_KeHoach::Error occured.", ex);
            }
        }

        public DataTable BaoDuong_KeHoach_v2(String maChiNhanh, Int32 idLoaiTaiSan, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_KeHoach_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_KeHoach_v2::Error occured.", ex);
            }
        }

        public DataTable BaoDuong_KeHoach_v3(Int32 idLoaiTS, String MaChiNhanh, DateTime tuNgay, DateTime denNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_KeHoach_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_KeHoach_v3::Error occured.", ex);
            }
        }
    

        public DataTable BaoDuong_KeHoach_2608(String maChiNhanh, Int32 idLoaiTaiSan, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_KeHoach_2608", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_KeHoach_2608::Error occured.", ex);
            }
        }

        public DataTable TenDayDu_ChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_TenDayDu_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_TenDayDu_ChiNhanh::Error occured.", ex);
            }
        }

        
    
    
	}
}
