using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsKHDT_Quy_ChiNhanh : clsDBInteractionTaiSan
    {
        public DataTable GetALL(Int32 iNam, Int32 iQuy)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iQuy",
                    Value = iQuy
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prKHDT_Quy_ChiNanh_GetALL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prKHDT_Quy_ChiNanh_GetALL::Error occured.", ex);
            }
        }
        public int KiemTraTonTai(Int32 nam, Int32 quy, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@quy",
                    Value = quy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });
                int dt = (int)new clsDB_Helper().ExecuteScalar("funcKiemTraTonTai_KHDT_Quy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("funcKiemTraTonTai_KHDT_Quy::Error occured.", ex);
            }
        }
        public void CapNhatTrangThai(Int32 id, Int32 idTrangThai)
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
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_KHDT_Quy_ChiNhanh_CapNhatTrangThai", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanh_CapNhatTrangThai::Error occured.", ex);
            }
        }
        public DataTable  ChiTiet(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_Quy_ChiNhanh_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_Quy_ChiNhanh_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable GetChiTiet(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_Quy_ChiNhanh_GetChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_Quy_ChiNhanh_GetChiTiet::Error occured.", ex);
            }
        }

        public DataTable KHDT_Quy_ChiNanh_ThongTin(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNanh_ThongTin", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNanh_ThongTin::Error occured.", ex);
            }
        }

        public DataTable Update_TonTai(Int32 id, Boolean tontai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tontai",
                    Value = tontai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TongHopKHQuy(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanh_TongHopKHQuy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanh_TongHopKHQuy::Error occured.", ex);
            }
        }

        public DataTable TongHopKHQuy_Cty(Int32 nam, Int32 quy)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@quy",
                    Value = quy
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanhCT_TongHopKHQuy_Cty", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanhCT_TongHopKHQuy_Cty::Error occured.", ex);
            }
        }

        public DataTable TongHop_theoHangMuc(Int32 nam, Int32 quy)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@quy",
                    Value = quy
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanhCT_TongHop_theoHangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanhCT_TongHop_theoHangMuc::Error occured.", ex);
            }
        }

        public DataTable CapNhatLaiSoLuong(Int32 Quy, Int32 Nam, Int32 idChungLoai, Int32 idNoiDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Quy",
                    Value = Quy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNoiDung",
                    Value = idNoiDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanhCT_CapNhatLaiSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanhCT_CapNhatLaiSoLuong::Error occured.", ex);
            }
        }

        public DataTable Update_SoLuong(Int32 soLuong, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuong",
                    Value = soLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_ChiNhanhCT_Update_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_Quy_ChiNhanhCT_Update_SoLuong::Error occured.", ex);
            }
        }
    
    
    }
}
