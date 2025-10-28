using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes
{
    public partial class clsDanhMucChung : clsDBInteractionTaiSan
    { 
        public DataTable DanhSachNhom()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_SelectMa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_SelectMa::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoNhom(string maDanhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaDanhMuc",
                    Value = maDanhMuc
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_SelectDanhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_SelectDanhMuc::Error occured.", ex);
            }
        }

        public DataTable LoaiDonHang()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_LoaiDonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_LoaiDonHang::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhanVien_TheoMaChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhanVien_TheoMaChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhanVien_TheoMaChiNhanh::Error occured.", ex);
            }
        }

        public DataTable DanhSachDonViTinh()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachDonViTinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachDonViTinh::Error occured.", ex);
            }
        }

        public DataTable DanhSach_LoaiPhieuxuat()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_DanhSach_LoaiPhieuxuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_DanhSach_LoaiPhieuxuat::Error occured.", ex);
            }
        }
        public DataTable Select_ID_TenDanhMuc_By_MaDanhMuc(String sMaDanhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaDanhMuc",
                    Value = sMaDanhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_Select_ID_TenDanhMuc_By_MaDanhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_Select_ID_TenDanhMuc_By_MaDanhMuc::Error occured.", ex);
            }
        }

        public DataTable Get_ID_From_DanhMucChung(String sMaDanhMuc, String sTenDanhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaDanhMuc",
                    Value = sMaDanhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDanhMuc",
                    Value = sTenDanhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_ID_From_DanhMucChung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_ID_From_DanhMucChung::Error occured.", ex);
            }
        }

        public DataTable LoaiPhieu_DieuChuyen()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_LoaiPhieu_DieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_LoaiPhieu_DieuChuyen::Error occured.", ex);
            }
        }

        public DataTable DanhMucChung_Nam()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung::Error occured.", ex);
            }
        }

        public DataTable LoaiHangMuc()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_LoaiHangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_LoaiHangMuc::Error occured.", ex);
            }
        }

        public DataTable Nam()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Nam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Nam::Error occured.", ex);
            }
        }


        public DataTable DanhMucChung_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_SelectOne::Error occured.", ex);
            }
        }

        public DataTable DanhMucChung_Update(Int32 iID, Int32 iidCapCha, String sMaDanhMuc, String sTenDanhMuc, String sMoTa, String sGiaTriMacDinh, Int32 iThuTuHienThi, String sMauNen, String sMauChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidCapCha",
                    Value = iidCapCha
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaDanhMuc",
                    Value = sMaDanhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDanhMuc",
                    Value = sTenDanhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGiaTriMacDinh",
                    Value = sGiaTriMacDinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuHienThi",
                    Value = iThuTuHienThi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMauNen",
                    Value = sMauNen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMauChu",
                    Value = sMauChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_Update::Error occured.", ex);
            }
        }


        public DataTable DanhMucChung_Insert(Int32 iidCapCha, String sMaDanhMuc, String sTenDanhMuc, String sMoTa, String sGiaTriMacDinh, Int32 iThuTuHienThi, String sMauNen, String sMauChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidCapCha",
                    Value = iidCapCha
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaDanhMuc",
                    Value = sMaDanhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDanhMuc",
                    Value = sTenDanhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGiaTriMacDinh",
                    Value = sGiaTriMacDinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuHienThi",
                    Value = iThuTuHienThi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMauNen",
                    Value = sMauNen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMauChu",
                    Value = sMauChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_Insert::Error occured.", ex);
            }
        }

        public DataTable DanhMucChung_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_Delete::Error occured.", ex);
            }
        }
    
    }
}
