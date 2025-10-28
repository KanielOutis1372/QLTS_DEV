using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_ThoiGianDinhMuc : clsDBInteractionTaiSan
	{
        public DataTable pr_BaoDuong_ThoiGianDinhMuc(Int32 idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>();  
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_ThoiGianDinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_ThoiGianDinhMuc::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(Int32 iID_NhomTaiSan, Int32 iThoiGian_Nam, Int32 iThoiGian_Thang, Int32 iThoiGian_Ngay, String sNoiDung_BaoDuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Nam",
                    Value = iThoiGian_Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Thang",
                    Value = iThoiGian_Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Ngay",
                    Value = iThoiGian_Ngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNoiDung_BaoDuong",
                    Value = sNoiDung_BaoDuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_ThoiGianDinhMuc_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_ThoiGianDinhMuc_Insert::Error occured.", ex);
            }
        }

        public DataTable SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_ThoiGianDinhMuc_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_ThoiGianDinhMuc_SelectOne::Error occured.", ex);
            }
        }

        public DataTable ThoiGianDinhMuc_Update(Int32 iID, Int32 iID_NhomTaiSan, Int32 iThoiGian_Nam, Int32 iThoiGian_Thang, Int32 iThoiGian_Ngay, String sNoiDung_BaoDuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Nam",
                    Value = iThoiGian_Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Thang",
                    Value = iThoiGian_Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThoiGian_Ngay",
                    Value = iThoiGian_Ngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNoiDung_BaoDuong",
                    Value = sNoiDung_BaoDuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_ThoiGianDinhMuc_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_ThoiGianDinhMuc_Update::Error occured.", ex);
            }
        }

        public DataTable ThoiGianDinhMuc_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_ThoiGianDinhMuc_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_ThoiGianDinhMuc_Delete::Error occured.", ex);
            }
        }
    
	}
}
