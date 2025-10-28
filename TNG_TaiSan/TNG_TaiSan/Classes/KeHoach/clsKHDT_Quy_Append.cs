using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;
namespace TNG_TaiSan
{
   public partial class clsKHDT_Quy_Append : clsDBInteractionTaiSan
    {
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
               new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_CapNhatTrangThai", listParam); 
           }
           catch (Exception ex)
           {
               throw new Exception("pr_KHDT_Quy_CapNhatTrangThai::Error occured.", ex);
           }
       }
       public DataTable GetAll(Int32 iNam)
       {
           try
           {
               var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@iNam",
                   Value = iNam
               }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_Quy_GetAll", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("pr_KHDT_Quy_GetAll::Error occured.", ex);
           }
       }
       public DataTable GetChiTiet(Int32 iNam, Byte byQuy)
       {
           try
           {
               var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@iNam",
                   Value = iNam
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@byQuy",
                   Value = byQuy
               }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_Quy_TongHop_GetChiTiet", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("spKHDT_Quy_TongHop_GetChiTiet::Error occured.", ex);
           }
       }

       public DataTable ChiTietQuy_TheoChiNhanh(String machinhanh, Int32 nam, Int32 quy)
       {
           try
           {
               var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@machinhanh",
                   Value = machinhanh
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@nam",
                   Value = nam
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@quy",
                   Value = quy
               }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh::Error occured.", ex);
           }
       }

       public DataTable ChiTietQuy_TheoChiNhanh_Nam(String machinhanh, Int32 nam)
       {
           try
           {
               var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@machinhanh",
                   Value = machinhanh
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@nam",
                   Value = nam
               }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh_Nam", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh_Nam::Error occured.", ex);
           }
       }

       public DataTable DanhSachQuy()
       {
           try
           {
               var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachQuy", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("pr_DanhSachQuy::Error occured.", ex);
           }
       }

       public DataTable HanMuc(String machinhanh, Int32 nam, Int32 quy)
       {
           try
           {
               var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@machinhanh",
                   Value = machinhanh
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@nam",
                   Value = nam
               }); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@quy",
                   Value = quy
               }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh_HanMuc", listParam);
               return dt;
           }
           catch (Exception ex)
           {
               throw new Exception("pr_KH_DauTu_NamCT_ThucHien_ChiTietQuy_TheoChiNhanh_HanMuc::Error occured.", ex);
           }
       }
    
    }
}
