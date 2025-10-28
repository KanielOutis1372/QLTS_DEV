using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;

namespace TNG_TaiSan.Classes
{
    public partial class clsDM_NhaCungCap : clsDBInteractionTaiSan
    {
        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCungCap_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCungCap_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DM_NhaCC_Import(String TenDayDu, String TenVietTat, String TenTiengAnh, String MaSo, String MaSoThue
                        , String SoDangKyKinhDoanh, String SoDienThoai, String Email, String DiaChi, String Website
                        , String NguoiDaiDien, String SoTaiKhoan, String NganHang, String NguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenVietTat",
                    Value = TenVietTat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTiengAnh",
                    Value = TenTiengAnh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSo",
                    Value = MaSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSoThue",
                    Value = MaSoThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDangKyKinhDoanh",
                    Value = SoDangKyKinhDoanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDienThoai",
                    Value = SoDienThoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Email",
                    Value = Email
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DiaChi",
                    Value = DiaChi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Website",
                    Value = Website
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiDaiDien",
                    Value = NguoiDaiDien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoTaiKhoan",
                    Value = SoTaiKhoan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NganHang",
                    Value = NganHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCC_Import", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCC_Import::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(String MaSo, String TenDayDu, String TenVietTat, String TenTiengAnh, String MaSoThue, String SoDangKyKinhDoanh, String SoDienThoai, String Email, String DiaChi, String Website, String NguoiDaiDien, String SoTaiKhoan, String NganHang, String NguoiTao, DateTime NgayTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSo",
                    Value = MaSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenVietTat",
                    Value = TenVietTat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTiengAnh",
                    Value = TenTiengAnh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSoThue",
                    Value = MaSoThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDangKyKinhDoanh",
                    Value = SoDangKyKinhDoanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDienThoai",
                    Value = SoDienThoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Email",
                    Value = Email
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DiaChi",
                    Value = DiaChi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Website",
                    Value = Website
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiDaiDien",
                    Value = NguoiDaiDien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoTaiKhoan",
                    Value = SoTaiKhoan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NganHang",
                    Value = NganHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCungCap_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCungCap_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable CapNhat(Int32 ID_NhaCC, String MaSo, String TenDayDu, String TenVietTat, String TenTiengAnh, String MaSoThue, String SoDangKyKinhDoanh, String SoDienThoai, String Email, String DiaChi, String Website, String NguoiDaiDien, String SoTaiKhoan, String NganHang, String NguoiSua, DateTime NgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSo",
                    Value = MaSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDayDu",
                    Value = TenDayDu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenVietTat",
                    Value = TenVietTat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTiengAnh",
                    Value = TenTiengAnh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSoThue",
                    Value = MaSoThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDangKyKinhDoanh",
                    Value = SoDangKyKinhDoanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDienThoai",
                    Value = SoDienThoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Email",
                    Value = Email
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DiaChi",
                    Value = DiaChi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Website",
                    Value = Website
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiDaiDien",
                    Value = NguoiDaiDien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoTaiKhoan",
                    Value = SoTaiKhoan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NganHang",
                    Value = NganHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = NguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgaySua",
                    Value = NgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCungCap_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCungCap_CapNhat::Error occured.", ex);
            }
        }

        public DataTable NhaCungCap_SelectOne(Int32 iID_NhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCungCap_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCungCap_SelectOne::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iID_NhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhaCungCap_Delete_Append", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhaCungCap_Delete_Append::Error occured.", ex);
            }
        }
    
    }
}
