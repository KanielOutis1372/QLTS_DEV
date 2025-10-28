using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDNTT_DotThanhToan : clsDBInteractionTaiSan
	{
        public DataTable DanhSachDotThanhToan(DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DotThanhToan_DanhSachDotThanhToan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DotThanhToan_DanhSachDotThanhToan::Error occured.", ex);
            }
        }

        public DataTable ChiTiet(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DotThanhToanCT_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DotThanhToanCT_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DNTT_TuNgayDenNgay(DateTime tungay, DateTime denngay, Int32 idNhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhaCC",
                    Value = idNhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToan_DNTT_TuNgayDenNgay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToan_DNTT_TuNgayDenNgay::Error occured.", ex);
            }
        }
    

        public DataTable UpdateTonTai(Int32 id, Boolean tonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tonTai",
                    Value = tonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DotThanhToan_UpdateTonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DotThanhToan_UpdateTonTai::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 id, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DotThanhToan_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DotThanhToan_CapNhatTrangThai::Error occured.", ex);
            }
        }
    
	}
}
