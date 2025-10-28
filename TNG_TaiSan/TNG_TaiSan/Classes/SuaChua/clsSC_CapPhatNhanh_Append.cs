using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsSC_CapPhatNhanh : clsDBInteractionTaiSan
	{
        public DataTable DanhSachCapPhat(String machinhanh, int iID_Kho, DateTime tungay, DateTime denngay, Int32 idViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhatNhanh_DanhSachCapPhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhatNhanh_DanhSachCapPhat::Error occured.", ex);
            }
        }

        public DataTable SC_CapPhatNhanh_Insert(String MaChiNhanh, DateTime daNgayCapPhat, string sGhiChu, double fSoLuong,
                                                int iID_ChungLoaiTS, int iidViTri, string sNguoiTao, DateTime daNgayTao,
                                                bool bIsChotSo, int iID_PhieuXuat, int iID_Kho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayCapPhat",
                    Value = daNgayCapPhat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidViTri",
                    Value = iidViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiTao",
                    Value = sNguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayTao",
                    Value = daNgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bIsChotSo",
                    Value = bIsChotSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhatNhanh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhatNhanh_Insert::Error occured.", ex);
            }
        }
    

        public DataTable Update_ChotSo(Int32 id, Boolean isChotso)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isChotso",
                    Value = isChotso
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhatNhanh_Update_ChotSo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhatNhanh_Update_ChotSo::Error occured.", ex);
            }
        }

        public DataTable PhieuXuatSuDung_TuDong(String MaChiNhanh, String nguoiTao, DateTime tungay, 
                                                DateTime DenNgay, int iID_LoaiPhieu, 
                                                int iID_Kho, int iID_ViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiTao",
                    Value = nguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                });listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiPhieuXuat",
                    Value = iID_LoaiPhieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_PhieuXuatSuDung_TuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_PhieuXuatSuDung_TuDong::Error occured.", ex);
            }
        }

        public DataTable PhieuXuatSuDung_TuDong_BoSung(String MaChiNhanh, String nguoiTao, DateTime tungay, DateTime DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiTao",
                    Value = nguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_PhieuXuatSuDung_TuDong_BoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_PhieuXuatSuDung_TuDong_BoSung::Error occured.", ex);
            }
        }

        public DataTable ChotSoBoSung(DateTime tungay, DateTime denngay, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhatNhanh_ChotSoBoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhatNhanh_ChotSoBoSung::Error occured.", ex);
            }
        }
    
	}
}
