using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.BaoCao
{
    public class clsBaoCaoNhapXuat
    {
        public DataTable BCNhapXuat(DateTime NgayBatDau, DateTime NgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = NgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = NgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCNhapXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCNhapXuat::Error occured.", ex);
            }
        }

        public DataTable BCNhapXuat_PhieuCT(String MaChiNhanh, DateTime NgayBatDau, DateTime NgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = (object) MaChiNhanh ?? DBNull.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = NgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = NgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCNhapXuat_PhieuCT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCNhapXuat_PhieuCT::Error occured.", ex);
            }
        }

        public DataTable BCNhapXuat_TheTS_Nhap(String MaChiNhanh, DateTime NgayBatDau, DateTime NgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = (object)MaChiNhanh ?? DBNull.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = NgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = NgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCNhapXuat_TheTS_Nhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCNhapXuat_TheTS_Nhap::Error occured.", ex);
            }
        }

        public DataTable BCNhapXuat_TheTS_Xuat(String MaChiNhanh, DateTime NgayBatDau, DateTime NgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = (object)MaChiNhanh ?? DBNull.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = NgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = NgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCNhapXuat_TheTS_Xuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCNhapXuat_TheTS_Xuat::Error occured.", ex);
            }
        }
    
    }
}
