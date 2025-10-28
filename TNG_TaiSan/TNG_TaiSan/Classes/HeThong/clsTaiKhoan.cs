using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public class clsTaiKhoan 
    {
        public DataTable ChiTiet(String tenDangNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenDangNhap",
                    Value = tenDangNhap
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("spTaiKhoan_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTaiKhoan_ChiTiet::Error occured.", ex);
            }
        }

        public void DoiMatKhau(String tenDangNhap, String matKhauMoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenDangNhap",
                    Value = tenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@matKhauMoi",
                    Value = matKhauMoi
                }); 
                new clsDB_Helper().ExcuteStoreNonQuery("spTaiKhoan_DoiMatKhau", listParam); 
            }
            catch (Exception ex)
            {
                throw new Exception("spTaiKhoan_DoiMatKhau::Error occured.", ex);
            }
        }

        public DataTable DanhSach(String MaChiNhanh, String MaBoPhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = MaBoPhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TAIKHOANDANGNHAP_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TAIKHOANDANGNHAP_DanhSach::Error occured.", ex);
            }
        }

        public DataTable Them(String TenDangNhap, String MatKhau, String MaNhanVien, String TenDayDu, String MaChiNhanh, String TenChiNhanh, String MaBoPhan, String TenBoPhan, String MaChucVu, String TenChucVu, String DienThoai, String Email, String NguoiTao, DateTime NgayTao, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDangNhap",
                    Value = TenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MatKhau",
                    Value = MatKhau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaNhanVien",
                    Value = MaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChiNhanh",
                    Value = TenChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = MaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBoPhan",
                    Value = TenBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChucVu",
                    Value = MaChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChucVu",
                    Value = TenChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DienThoai",
                    Value = DienThoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Email",
                    Value = Email
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TAIKHOANDANGNHAP_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TAIKHOANDANGNHAP_Them::Error occured.", ex);
            }
        }

        public DataTable CapNhat(String TenDangNhap, String MaNhanVien, String TenDayDu, String MaChiNhanh, String TenChiNhanh, String MaBoPhan, String TenBoPhan, String MaChucVu, String TenChucVu, String DienThoai, String Email, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDangNhap",
                    Value = TenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaNhanVien",
                    Value = MaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChiNhanh",
                    Value = TenChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = MaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBoPhan",
                    Value = TenBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChucVu",
                    Value = MaChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenChucVu",
                    Value = TenChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DienThoai",
                    Value = DienThoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Email",
                    Value = Email
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TAIKHOANDANGNHAP_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TAIKHOANDANGNHAP_CapNhat::Error occured.", ex);
            }
        }

        public DataTable Xoa(String TenDangNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDangNhap",
                    Value = TenDangNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TAIKHOANDANGNHAP_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TAIKHOANDANGNHAP_Xoa::Error occured.", ex);
            }
        }
    
    }
}
