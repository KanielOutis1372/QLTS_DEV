using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan
{
    public partial class clsViTri_NhanSuSuaChua : clsDBInteractionTaiSan
    {
        public DataTable ViTri_GiaoSuaChua(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_GiaoSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_GiaoSuaChua::Error occured.", ex);
            }
        }
        public DataTable NhanSuSuaChua_TheoViTri(Int32 idvitri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idvitri",
                    Value = idvitri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NhanSuSuaChua_TheoViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NhanSuSuaChua_TheoViTri::Error occured.", ex);
            }
        }
        public DataTable DanhSachNhanSu_TheoChiNhanh(Int32 idViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhanSu_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhanSu_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable spLuaChonGiaoViTriSuaChua(Int32 idViTri, String maNS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNS",
                    Value = maNS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spLuaChonGiaoViTriSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spLuaChonGiaoViTriSuaChua::Error occured.", ex);
            }
        }

        public DataTable NhanSuSuaChua_Insert(Int32 iID_ViTri, String sMaNS, Boolean bisNhomTruong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNS",
                    Value = sMaNS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bisNhomTruong",
                    Value = bisNhomTruong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_NhanSuSuaChua_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_NhanSuSuaChua_Insert::Error occured.", ex);
            }
        }

        public DataTable NhanSuSuaChua_Update(Int32 iID_ViTri, String sMaNS, Boolean bisNhomTruong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNS",
                    Value = sMaNS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bisNhomTruong",
                    Value = bisNhomTruong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_NhanSuSuaChua_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_NhanSuSuaChua_Update::Error occured.", ex);
            }
        }

        public DataTable NhanSuSuaChua_Delete(Int32 iID_ViTri, String sMaNS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNS",
                    Value = sMaNS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_NhanSuSuaChua_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_NhanSuSuaChua_Delete::Error occured.", ex);
            }
        }
    
    }
}
