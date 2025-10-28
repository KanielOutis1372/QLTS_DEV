using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.DonHang
{
    class clsDeNghiCap : clsDBInteractionTaiSan
    {
        public DataTable DeNghiCap_Insert(string sMaChiNhanh, int iID_LoaiTS, string sTenDeNghi
                                        , string sNoiDung, string sNguoiTao, DateTime dNgayTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTS",
                    Value = iID_LoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDeNghi",
                    Value = sTenDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = sNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = dNgayTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_Insert::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_ChiTiet_Insert(int iID_DeNghiCap, int iID_ChungLoaiTS, decimal dSoLuong, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = dSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_DanhSach(string sMaChiNhanh, int iID_LoaiTS, DateTime dTuNgay, DateTime dDenNgay, int iID_TrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTS",
                    Value = iID_LoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DeNghiTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DeNghiDenNgay",
                    Value = dDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = iID_TrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_ChiTiet_GetByID_DeNghiCap(int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_ChiTiet_GetByID_DeNghiCap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_ChiTiet_GetByID_DeNghiCap::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_ChiTiet_DanhSachTonKho_WID(int iID_Kho, int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_ChiTiet_DanhSachTonKho_WID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_ChiTiet_DanhSachTonKho_WID::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_Delete(int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_Delete::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_SelectOne(int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghi",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_SelectOne::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_ChiTiet_SoSanhTon(int iID_DeNghiCap, int iID_KhoTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhoTS",
                    Value = iID_KhoTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_ChiTiet_SoSanhTon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_ChiTiet_SoSanhTon::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_CapNhat_TrangThai(int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_CapNhat_TrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_CapNhat_TrangThai::Error occured.", ex);
            }
        }

        public DataTable DeNghiCap_Update(int iID_DeNghiCap, string sMaChiNhanh, string sTenDeNghi, string sNoiDung, string sNguoiSua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghi",
                    Value = iID_DeNghiCap
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenDeNghi",
                    Value = sTenDeNghi
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = sNoiDung
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = sNguoiSua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCap_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCap_Update::Error occured.", ex);
            }
        }

        public DataTable DeNghiCapCT_Update(DataTable dtDeNghiCapCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtDeNghiCapCT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghiCapCT_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghiCapCT_Update::Error occured.", ex);
            }
        }
    }
}
