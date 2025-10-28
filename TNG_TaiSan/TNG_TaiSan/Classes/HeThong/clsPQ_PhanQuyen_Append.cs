using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace TNG_TaiSan
{
    public partial class clsPQ_PhanQuyen : clsDBInteractionTaiSan
    {  
        public DataTable  SelectAllWidChucNangLogic(Int32 iidChucNang, Int32 iErrorCode)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iErrorCode",
                    Value = iErrorCode
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyenChucNang_SelectAllWidChucNangLogic", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyenChucNang_SelectAllWidChucNangLogic::Error occured.", ex);
            }
        }

        public DataTable SelectAllWithThongTinNhanVien(Int32 iidChucNang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyenChucNang_SelectAllWithThongTinNhanVien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyenChucNang_SelectAllWithThongTinNhanVien::Error occured.", ex);
            }
        }
    

        public DataTable GetDaPhanQuyen_ChucNang_ByUser(String smaNhanVien, Int32 iErrorCode)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = smaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iErrorCode",
                    Value = iErrorCode
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_GetDaPhanQuyen_ChucNang_ByUser", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_GetDaPhanQuyen_ChucNang_ByUser::Error occured.", ex);
            }
        }

        public DataTable GetDaPhanQuyen_ChucNang_ByMaChucVu(String smaChucVu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaChucVu",
                    Value = smaChucVu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_GetDaPhanQuyen_ChucNang_ByMaChucVu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_GetDaPhanQuyen_ChucNang_ByMaChucVu::Error occured.", ex);
            }
        }
    

        public DataTable TimKiemNhanVien(String sMaChiNhanh, String sMaBoPhan, String smaNhanVien, String sTenDangNhap, String sHoTen, Int32 iIdChucNang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaBoPhan",
                    Value = sMaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = smaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDangNhap",
                    Value = sTenDangNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sHoTen",
                    Value = sHoTen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iIdChucNang",
                    Value = iIdChucNang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhanQuyenChucNang_TimKiemNhanVien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhanQuyenChucNang_TimKiemNhanVien::Error occured.", ex);
            }
        }
    

        public bool KiemTraPhanQuyen(String maNhanVien, Int32 idChucNang)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                }); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChucNang",
                    Value = idChucNang
                });
                var result = new clsDB_Helper().ExecuteScalar("funcKiemTraPhanQuyen", listParam);
                return (bool)result;
            }
            catch (Exception ex)
            {
                throw new Exception("funcKiemTraPhanQuyen::Error occured.", ex);
            }
        }

        public DataTable ThemNguoiDung(clsPQ_PhanQuyen phanQuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = phanQuyen.iIdChucNang.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = phanQuyen.sMaNhanVien.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = phanQuyen.sGhiChu.Value
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_ThemNguoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_ThemNguoiDung::Error occured.", ex);
            }
        }

        public DataTable Them(Int32 iidChucNang, String smaNhanVien, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = smaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_Them::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iidChucNang, String smaNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaNhanVien",
                    Value = smaNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_Delete::Error occured.", ex);
            }
        }


        public DataTable DeleteWidChucNangLogic(Int32 iidChucNang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_DeleteWidChucNangLogic", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_DeleteWidChucNangLogic::Error occured.", ex);
            }
        }
    
    }
}
