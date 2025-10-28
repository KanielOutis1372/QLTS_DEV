using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_BaoCaoThucHienBaoDuong : clsDBInteractionTaiSan
	{ 
        public DataTable DanhSach(DateTime daTuNgay, DateTime daDenNgay, String machinhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_BaoCaoThucHienBaoDuong_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_BaoCaoThucHienBaoDuong_DanhSach::Error occured.", ex);
            }
        }
    

        public DataTable ChiTiet(Int32 idBaoCao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBaoCao",
                    Value = idBaoCao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_BaoCaoThucHienBaoDuongCT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_BaoCaoThucHienBaoDuongCT::Error occured.", ex);
            }
        }

        public DataTable GetOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_BaoCaoThucHienBaoDuong_GetOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_BaoCaoThucHienBaoDuong_GetOne::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuong(Int32 iThang, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCao_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCao_SoLuong::Error occured.", ex);
            }
        }


        public DataTable BaoCao_SoLuong_TheoNam(Int32 iThang, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCao_SoLuong_TheoNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCao_SoLuong_TheoNam::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuong_TheoNam_2608(Int32 iThang, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCao_SoLuong_TheoNam_2608", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCao_SoLuong_TheoNam_2608::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuong_TheoNam_ChiTiet(Int32 iThang, Int32 iNam, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCao_SoLuong_TheoNam_ChiTiet", listParam);
                //}); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCao_SoLuong_TheoNam_ChiTiet_0809", listParam);
                
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCao_SoLuong_TheoNam_ChiTiet::Error occured.", ex);
                //throw new Exception("pr_BaoDuong_BaoCao_SoLuong_TheoNam_ChiTiet::Error occured.", ex);
                
            }
        }

        public DataTable DanhSach_ChiTiet(String maChiNhanh, Int32 iID_NhomTS, Int32 iThang, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTS",
                    Value = iID_NhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_BaoCao_DanhSach_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_BaoCao_DanhSach_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable BaoDuong_BaoCaoThucHienBaoDuong_v2(String sMaChiNhanh, DateTime dTuNgay, DateTime dDenNgay, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCaoThucHienBaoDuong_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCaoThucHienBaoDuong_v2::Error occured.", ex);
            }
        }


        public DataTable BaoCaoChiTietTheoToMay_v2(String sMaChiNhanh, DateTime dTuNgay, DateTime dDenNgay, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BaoCaoChiTietTheoToMay_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BaoCaoChiTietTheoToMay_v2::Error occured.", ex);
            }
        }
    

        public DataTable BaoCaoThucHienBaoDuong_ChiTiet_v2(String sMaChiNhanh,Int32 idChungLoai,DateTime dTuNgay,DateTime dDenNgay,String PhanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>();  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_pr_BaoDuong_BaoCaoThucHienBaoDuong_ChiTiet_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_pr_BaoDuong_BaoCaoThucHienBaoDuong_ChiTiet_v2::Error occured.", ex);
            }
        }
    

        public DataTable TongHopKetQua_BD(String machinhanh, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_TongHopKetQua_BD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_TongHopKetQua_BD::Error occured.", ex);
            }
        }

        public DataTable KeHoachBD(Int32 Nam, String Machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_KeHoachBD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_KeHoachBD::Error occured.", ex);
            }
        }

        public DataTable SoLuongBaoDuong_TungThang(Int32 nam, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongBaoDuong_TungThang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongBaoDuong_TungThang::Error occured.", ex);
            }
        }
    

        public DataTable SoLuongBaoDuong_TheoNhomTS(Int32 nam, Int32 thang, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongBaoDuong_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongBaoDuong_TheoNhomTS::Error occured.", ex);
            }
        }


        public DataTable BaoCao_SoLuongBaoDuong_TheoNhomTS(Int32 nam, Int32 thang, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongBaoDuong_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongBaoDuong_TheoNhomTS::Error occured.", ex);
            }
        }


        public DataTable BaoDuong_BCChiTietMMTB(string sMaChiNhanh, int iThang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_BCChiTietMMTB", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_BCChiTietMMTB::Error occured.", ex);
            }
        }
    
	}
}
