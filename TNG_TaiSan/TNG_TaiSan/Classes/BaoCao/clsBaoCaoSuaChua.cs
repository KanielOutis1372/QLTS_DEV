using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.BaoCao
{
    public class clsBaoCaoSuaChua : clsDBInteractionTaiSan
    {
        public DataTable DSYeuCau_TheoThoiGian(DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_DSYeuCau_TheoThoiGian", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_DSYeuCau_TheoThoiGian::Error occured.", ex);
            }
        }

        public DataTable SC_BaoCaoCapPhatPT(string sMaChiNhanh, DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_BaoCaoCapPhatPT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_BaoCaoCapPhatPT::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_BaoCaoCS_TheoThoiGian(DateTime daTuNgay, DateTime daDenNgay, String maChiNhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_ChiTiet_BaoCaoCS_TheoThoiGian", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_ChiTiet_BaoCaoCS_TheoThoiGian::Error occured.", ex);
            }
        }

        public DataTable SoNgay_LamViec(DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Select_SoNgay_LamViec", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Select_SoNgay_LamViec::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThucHienSuaChua(String sMaChiNhanh, DateTime dTuNgay, DateTime dDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SuaChua_BaoCaoThucHienSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SuaChua_BaoCaoThucHienSuaChua::Error occured.", ex);
            }
        }

        public DataTable BaoCaoChiTietTheoToMay(String sMaChiNhanh, DateTime dTuNgay, DateTime dDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SuaChua_BaoCaoChiTietTheoToMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SuaChua_BaoCaoChiTietTheoToMay::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThucHienSuaChua_ChiTiet(String sMaChiNhanh, Int32 idChungLoai, DateTime dTuNgay, DateTime dDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoThucHienSuaChua_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoThucHienSuaChua_ChiTiet::Error occured.", ex);
            }
        }
    
    }
}
