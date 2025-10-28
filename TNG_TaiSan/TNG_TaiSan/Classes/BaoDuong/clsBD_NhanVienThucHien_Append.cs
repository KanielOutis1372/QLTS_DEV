using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_NhanVienThucHien : clsDBInteractionTaiSan
	{

        public DataTable DanhSachNhanVienBD(Int32 iID_LichBaoDuong_ChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LichBaoDuong_ChiTiet",
                    Value = iID_LichBaoDuong_ChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NhanVienThucHien_DanhSachNhanVienBD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NhanVienThucHien_DanhSachNhanVienBD::Error occured.", ex);
            }
        }


        public DataTable Select_WTenDangNhap(String sTenDangNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDangNhap",
                    Value = sTenDangNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhanVien_Select_WTenDangNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhanVien_Select_WTenDangNhap::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhanVien_TheoChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhanVien_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhanVien_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable NhanVien_TheoChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_NhanVien_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_NhanVien_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable NhanVienSua_TheoChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_NhanVienSua_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_NhanVienSua_TheoChiNhanh::Error occured.", ex);
            }
        }
	}
}
