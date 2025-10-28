using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsViTri : clsDBInteractionTaiSan
	{

        public DataTable DanhMucViTri(String maNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_DanhMucViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_DanhMucViTri::Error occured.", ex);
            }
        }

        public DataTable TenViTri_TheoMaChiNhanh_v2(String machinhanh, Int32 idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_TenViTri_TheoMaChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TenViTri_TheoMaChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable TenViTri_TheoMaChiNhanh_v3(String machinhanh, Int32 idLoaiTaiSan, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_TenViTri_TheoMaChiNhanh_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TenViTri_TheoMaChiNhanh_v3::Error occured.", ex);
            }
        }
    


        public DataTable DanhSachTaiSan_TheoViTri_v2(String maChiNhanh, Int32 idvitri, String nhanvienxem, Int32 idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idvitri",
                    Value = idvitri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanvienxem",
                    Value = nhanvienxem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoViTri_v3(String maChiNhanh, Int32 idvitri, Int32 idLoaiTaiSan, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idvitri",
                    Value = idvitri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoViTri_v2_new(String maChiNhanh, Int32 idvitri, Int32 idLoaiTaiSan, Int32 idNhomTS, String maCNQL)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idvitri",
                    Value = idvitri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maCNQL",
                    Value = maCNQL
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_v2::Error occured.", ex);
            }
        }
    
        public DataTable DanhSachTaiSan_TheoViTri_SD(String maChiNhanh, Int32 idvitri, String nhanvienxem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idvitri",
                    Value = idvitri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanvienxem",
                    Value = nhanvienxem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("[pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri_SD]", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_TaiSan_DanhSachTaiSan_TheoViTri::Error occured.", ex);
            }
        }


        public DataTable DanhMucViTri_PhanQuyenTheoChiNhanh_v2(String maNhanVien, Int32 idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_DanhMucViTri_PhanQuyenTheoChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_DanhMucViTri_PhanQuyenTheoChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable DanhSachViTri_TheoChinhanh(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_DanhSachViTri_TheoChinhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_DanhSachViTri_TheoChinhanh::Error occured.", ex);
            }
        }

        public DataTable DanhSachViTri_TheoChinhanh_v2(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_DanhSachViTri_TheoChinhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_DanhSachViTri_TheoChinhanh_v2::Error occured.", ex);
            }
        }

        public DataTable ViTri_CapNhat(Int32 iID, String sMaChiNhanh, String sTenViTri, Int32 iiddmNhomViTri, String sMaBoPhan, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenViTri",
                    Value = sTenViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNhomViTri",
                    Value = iiddmNhomViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaBoPhan",
                    Value = sMaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_CapNhat::Error occured.", ex);
            }
        }

        public DataTable ViTri_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_SelectOne::Error occured.", ex);
            }
        }

        public DataTable ViTri_Xoa(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_Xoa::Error occured.", ex);
            }
        }
    
    
    
    //vi tri su dung tai san
        public DataTable SuDungTaiSan(String sMaChiNhanh, DateTime tungay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_SuDungTaiSan_SuDungTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_SuDungTaiSan_SuDungTaiSan::Error occured.", ex);
            }
        }

        public DataTable TongSoMay(String machinhanh, DateTime ngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ngay",
                    Value = ngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SuDungTaiSan_TongSoMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SuDungTaiSan_TongSoMay::Error occured.", ex);
            }
        }

        public DataTable TyLe(String machinhanh, DateTime ngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ngay",
                    Value = ngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SuDungTaiSan_TyLe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SuDungTaiSan_TyLe::Error occured.", ex);
            }
        }

        

        public DataTable danhSachPhanLoaiViTri()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhMucChung_danhSachPhanLoaiViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhMucChung_danhSachPhanLoaiViTri::Error occured.", ex);
            }
        }

        
        public DataTable BaoCaoViTri(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>();  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoViTri::Error occured.", ex);
            }
        }
        public DataTable BaoCaoViTri_DanhSachMMTBChuaQuet(String machinhanh, Int32 idloaits)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idloaits",
                    Value = idloaits
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoViTri_DanhSachMMTBChuaQuet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoViTri_DanhSachMMTBChuaQuet::Error occured.", ex);
            }
        }


        public DataTable ViTri_ThemMoi(String sMaChiNhanh, String sTenViTri, Int32 iiddmNhomViTri, String sMaBoPhan, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenViTri",
                    Value = sTenViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNhomViTri",
                    Value = iiddmNhomViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaBoPhan",
                    Value = sMaBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ViTri_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ViTri_ThemMoi::Error occured.", ex);
            }
        }
    
    


        // so may trong kho
        public DataTable SoLuongNhomTaiSanTrongKho(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SoLuongNhomTaiSanTrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SoLuongNhomTaiSanTrongKho::Error occured.", ex);
            }
        }
        public DataTable DanhSachSoLuongMay_TrongKho()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachSoLuongMay_TrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachSoLuongMay_TrongKho::Error occured.", ex);
            }
        }
        public DataTable DanhSachChungLoai_ThuocNhomTaiSan(Int32 idnhomTS, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomTS",
                    Value = idnhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachChungLoai_ThuocNhomTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachChungLoai_ThuocNhomTaiSan::Error occured.", ex);
            }
        }
    
    
	}
}
