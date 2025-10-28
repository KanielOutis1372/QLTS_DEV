using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsPhanQuyen_ChiNhanh : clsDBInteractionTaiSan
    {
        public DataTable ChiNhanhDuocPhanQuyen(String maNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spChiNhanhDuocPhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spChiNhanhDuocPhanQuyen::Error occured.", ex);
            }
        }
        public DataTable DanhSachNhanVien(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyen_ChiNhanh_DanhSachNhanVien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyen_ChiNhanh_DanhSachNhanVien::Error occured.", ex);
            }
        }
    
        public DataTable DanhSachChiNhanhTheoNhanVien(String tendangnhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tendangnhap",
                    Value = tendangnhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyen_ChiNhanh_DanhSachChiNhanhTheoNhanVien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyen_ChiNhanh_DanhSachChiNhanhTheoNhanVien::Error occured.", ex);
            }
        }

        public DataTable PhanQuyen_ChiNhanh_Insert(String sTenDangNhap, String sMaChiNhanh, Byte byLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDangNhap",
                    Value = sTenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@byLoai",
                    Value = byLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyen_ChiNhanh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyen_ChiNhanh_Insert::Error occured.", ex);
            }
        }

        public DataTable PhanQuyen_ChiNhanh_Delete(String sTenDangNhap, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDangNhap",
                    Value = sTenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyen_ChiNhanh_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyen_ChiNhanh_Delete::Error occured.", ex);
            }
        }
    
    }
}
