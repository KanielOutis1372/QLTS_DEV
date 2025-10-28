using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes
{
    public partial class clsBaoDuong_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSachTaiSan(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_DanhSachTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_DanhSachTaiSan::Error occured.", ex);
            }
        }

        public DataTable Get_DanhSachTaiSan(String maChiNhanh, Int32 idLoaiTaiSan, Int32 idNguonGoc, String sothe_TaiSan)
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
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sothe_TaiSan",
                    Value = sothe_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_Get_DanhSachTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_Get_DanhSachTaiSan::Error occured.", ex);
            }
        }

        public DataTable Get_DanhSachTaiSan_PhanQuyen(String maChiNhanh, Int32 idLoaiTaiSan, Int32 idNguonGoc, String sothe_TaiSan, String nhanVienXem)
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
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sothe_TaiSan",
                    Value = sothe_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_Get_DanhSachTaiSan_PhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_Get_DanhSachTaiSan_PhanQuyen::Error occured.", ex);
            }
        }

        public DataTable CongViecBaoDuong_DanhSach_ByID_NhomTS(int iID_NhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTS",
                    Value = iID_NhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CongViecBaoDuong_DanhSach_ByID_NhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CongViecBaoDuong_DanhSach_ByID_NhomTS::Error occured.", ex);
            }
        }

        public DataTable CongViecBaoDuong_InsertOrDel(int iID_NhomTS, int iID_CV, bool bIsInsert)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTS",
                    Value = iID_NhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_CV",
                    Value = iID_CV
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@IsInsert",
                    Value = bIsInsert
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CongViecBaoDuong_InsertOrDel", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CongViecBaoDuong_InsertOrDel::Error occured.", ex);
            }
        }
    }
}
