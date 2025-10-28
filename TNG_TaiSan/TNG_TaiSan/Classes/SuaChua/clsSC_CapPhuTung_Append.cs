using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsSC_CapPhuTung : clsDBInteractionTaiSan
    {
        public DataTable ThayThe_CLTS(Int64 lID, Int32 iID_ChungLoaiTS, String sDonViTinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_ThayThe_CLTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_ThayThe_CLTS::Error occured.", ex);
            }
        }

        public DataTable ThongKePhuTung(String sMaChiNhanh,DateTime daTuNgay,DateTime daDenNgay,String nhanVienXem,Int32 idLoaiTS,Int32 idViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>();  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_ThongKePhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_ThongKePhuTung::Error occured.", ex);
            }
        }
        
    

        public DataTable Update_ChotSo(Boolean isChotSo, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isChotSo",
                    Value = isChotSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_Update_ChotSo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_Update_ChotSo::Error occured.", ex);
            }
        }
    

        // cap phat kim

        public DataTable DanhSachPhatKim(String machinhanh, String nhanVienXem, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_SoLuongPhatKim_DanhSachPhatKim", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_SoLuongPhatKim_DanhSachPhatKim::Error occured.", ex);
            }
        }

        public DataTable ChotSoBoSung(String sMaChiNhanh, DateTime daTuNgay, DateTime daDenNgay, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_ChotSoBoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_ChotSoBoSung::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoIDYeuCau(Int64 lID_YeuCau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID_YeuCau",
                    Value = lID_YeuCau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_DanhSachTheoIDYeuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_DanhSachTheoIDYeuCau::Error occured.", ex);
            }
        }

        public DataTable SC_CapPhuTung_Insert(Int64 lID_YeuCau, Int32 iID_ChungLoaiTS, String sGhiChu, double fSoLuongYC, Double fSoLuongDaCap, DateTime daNgayCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID_YeuCau",
                    Value = lID_YeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuongYC",
                    Value = fSoLuongYC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuongDaCap",
                    Value = fSoLuongDaCap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayCap",
                    Value = daNgayCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_Insert::Error occured.", ex);
            }
        }


        public DataTable SC_CapPhuTung_Delete(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_Delete::Error occured.", ex);
            }
        }

        public DataTable SC_CapPhuTung_Update(int lID, double fKhoiLuong, double fKhoiLuongDaCap, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fKhoiLuong",
                    Value = fKhoiLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fKhoiLuongDaCap",
                    Value = fKhoiLuongDaCap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_Update::Error occured.", ex);
            }
        }
    }
}
