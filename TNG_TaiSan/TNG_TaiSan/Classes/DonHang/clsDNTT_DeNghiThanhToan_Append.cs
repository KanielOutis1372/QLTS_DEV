using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDNTT_DeNghiThanhToan : clsDBInteractionTaiSan
	{
        public DataTable DanhSachDeNghi(String machinhanh, String nhanVienXem, Int32 idNCC, DateTime tungay, DateTime dennngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNCC",
                    Value = idNCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dennngay",
                    Value = dennngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToan_DanhSachDeNghi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToan_DanhSachDeNghi::Error occured.", ex);
            }
        }
    

        public DataTable ChiTietDeNghi(Int32 iddenghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddenghi",
                    Value = iddenghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToanCT_ChiTietDeNghi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToanCT_ChiTietDeNghi::Error occured.", ex);
            }
        }

        public DataTable Update_TonTai(Int32 iID, Boolean bTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToan_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToan_Update_TonTai::Error occured.", ex);
            }
        }

        public DataTable DanhSachDNTT_TheoNCC(String maChiNhanh, Int32 idNCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNCC",
                    Value = idNCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_DanhSachDNTT_TheoNCC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_DanhSachDNTT_TheoNCC::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToan_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToan_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable InPhieu(Int32 idDenghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDenghi",
                    Value = idDenghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DNTT_DeNghiThanhToan_InPhieu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DNTT_DeNghiThanhToan_InPhieu::Error occured.", ex);
            }
        }
    
    
	}
}
