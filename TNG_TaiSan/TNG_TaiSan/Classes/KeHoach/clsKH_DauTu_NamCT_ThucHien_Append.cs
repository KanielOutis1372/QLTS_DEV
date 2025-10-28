using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsKH_DauTu_NamCT_ThucHien : clsDBInteractionTaiSan
    {
        public DataTable KHDT_ThucHien(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien::Error occured.", ex);
            }
        }

        public DataTable DanhSach_KHChiNhanh(Int32 idKeHoachNam, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_ThucHien_DanhSach_KHChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_NamCT_ThucHien_DanhSach_KHChiNhanh::Error occured.", ex);
            }
        }
    
        public DataTable UpdateSoLuongThucHien(Int32 idChiTiet, Int32 thang, Double soLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChiTiet",
                    Value = idChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuong",
                    Value = soLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_UpdateSoLuongThucHien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_UpdateSoLuongThucHien::Error occured.", ex);
            }
        }

        public DataTable BaoCao_ThucHien_GiaTri(string maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri::Error occured.", ex);
            }
        }
        public DataTable ThucHien_GiaTri_v2(string maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri_v2::Error occured.", ex);
            }
        }
        public DataTable ThucHien_GiaTri_v3(string maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri_v3::Error occured.", ex);
            }
        }
    
    
        public DataTable BaoCao_ThucHien_SoLuong(string maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong::Error occured.", ex);
            }
        }
        public DataTable ThucHien_SoLuong_v2(string maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong_v2::Error occured.", ex);
            }
        }

        public DataTable ThucHien_SoLuong_v3(string maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong_v3::Error occured.", ex);
            }
        }
    
    
        public DataTable BaoCao_ThucHien_SoLuong_ChiNhanh(string maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThucHien_SoLuong_ChiNhanh_V2(string maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong_ChiNhanh_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong_ChiNhanh_V2::Error occured.", ex);
            }
        }

        public DataTable ThucHien_SoLuong_ChiNhanh_V3(String maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_SoLuong_ChiNhanh_V3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_SoLuong_ChiNhanh_V3::Error occured.", ex);
            }
        }
    
    
    

        public DataTable BaoCao_ThucHien_GiaTri_ChiNhanh(string maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThucHien_GiaTri_ChiNhanh_V2(string maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri_ChiNhanh_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri_ChiNhanh_V2::Error occured.", ex);
            }
        }

        public DataTable ThucHien_GiaTri_ChiNhanh_V3(String maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_GiaTri_ChiNhanh_V3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_GiaTri_ChiNhanh_V3::Error occured.", ex);
            }
        }
    
    
    

        public DataTable NguonDauTu()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_NguonDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_NamCT_NguonDauTu::Error occured.", ex);
            }
        }

        public DataTable ThucHien_BoSung(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_BoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_BoSung::Error occured.", ex);
            }
        }

        public DataTable ThucHien_DanhSach_KHCongTy(Int32 idKeHoachNam, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_ThucHien_DanhSach_KHCongTy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_NamCT_ThucHien_DanhSach_KHCongTy::Error occured.", ex);
            }
        }
    

        public DataTable UpdateSoLuongThucHien_BoSung(Int32 idkeHoach, Int32 idBoSung, Int32 thang, Double soLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkeHoach",
                    Value = idkeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBoSung",
                    Value = idBoSung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuong",
                    Value = soLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_UpdateSoLuongThucHien_BoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_UpdateSoLuongThucHien_BoSung::Error occured.", ex);
            }
        }
        public DataTable ThucHien_KhauHao(String maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao::Error occured.", ex);
            }
        }

        public DataTable spKHDT_ThucHien_KhauHao_v2(String maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao_v2::Error occured.", ex);
            }
        }

        public DataTable spKHDT_ThucHien_KhauHao_v3(String maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao_v3::Error occured.", ex);
            }
        }
    
    

        public DataTable ThucHien_KhauHao_ChiNhanh(String maChiNhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThucHien_KhauHao_ChiNhanh_V2(String maChiNhanh, Int32 nam, Int32 loaiHM, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao_ChiNhanh_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao_ChiNhanh_V2::Error occured.", ex);
            }
        }

        public DataTable ThucHien_KhauHao_ChiNhanh_V3(String maChiNhanh, Int32 idKeHoachNam, Int32 loaiHM)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiHM",
                    Value = loaiHM
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ThucHien_KhauHao_ChiNhanh_V3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ThucHien_KhauHao_ChiNhanh_V3::Error occured.", ex);
            }
        }
    
        
    
    
    
    }
}
