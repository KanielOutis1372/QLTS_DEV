using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_LichBaoDuong : clsDBInteractionTaiSan
	{  
        public DataTable BaoDuong_TaoLich(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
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
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_TaoLich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_TaoLich::Error occured.", ex);
            }
        }
        public DataTable LichBaoDuongTaiSan(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay, String sMaNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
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
                    ParameterName = "@sMaNhanVien",
                    Value = sMaNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_LichBaoDuongTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_LichBaoDuongTaiSan::Error occured.", ex);
            }
        }

        public DataTable BaoDuong_GetList_TaoLich(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_GetList_TaoLich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_GetList_TaoLich::Error occured.", ex);
            }
        }

        public DataTable BaoDuong_KeHoach_2608(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoDuong_KeHoach_2608", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoDuong_KeHoach_2608::Error occured.", ex);
            }
        }

        public DataTable DanhSachLichBaoDuong_v2(String sMaChiNhanh, String nhanVienXem, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_v2::Error occured.", ex);
            }
        }

        public DataTable DanhSachLichBaoDuong_v3(String sMaChiNhanh, String nhanVienXem, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_v3::Error occured.", ex);
            }
        }
    
    
        public DataTable LichBaoDuongChiTiet(Int32 idLichBaoDuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLichBaoDuong",
                    Value = idLichBaoDuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuongChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuongChiTiet::Error occured.", ex);
            }
        }
    
        public DataTable ThongTinTaiSan(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_ThongTinTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_ThongTinTaiSan::Error occured.", ex);
            }
        }

        public DataTable LichBaoDuong_GetOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_GetOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_GetOne::Error occured.", ex);
            }
        }

        public DataTable LichBaoDuongChiTiet_XemIn(Int32 idLichBaoDuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLichBaoDuong",
                    Value = idLichBaoDuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuongChiTiet_XemIn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuongChiTiet_XemIn::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 id, Int32 idTrangThai)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable CapNhatPheDuyet(Int32 id, String sPheDuyet, String nguoiPheDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sPheDuyet",
                    Value = sPheDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiPheDuyet",
                    Value = nguoiPheDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_CapNhatPheDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_CapNhatPheDuyet::Error occured.", ex);
            }
        }

        public DataTable UpdateDanhGia_v2(Int32 id, Boolean DanhGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DanhGia",
                    Value = DanhGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_UpdateDanhGia_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_UpdateDanhGia_v2::Error occured.", ex);
            }
        }
    

        public DataTable TaoLichBaoDuong_v2(String maChiNhanh, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoLichBaoDuong_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoLichBaoDuong_v2::Error occured.", ex);
            }
        }

        public DataTable LichSuBD(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_LichSuBD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_LichSuBD::Error occured.", ex);
            }
        }

        public DataTable DanhSachMayChuaCapNhat_BD(String machinhanh, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachMayChuaCapNhat_BD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachMayChuaCapNhat_BD::Error occured.", ex);
            }
        }

        public DataTable UpdateNgayBatDau(Int32 id, DateTime TuNgay, DateTime DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_UpdateNgayBatDau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_UpdateNgayBatDau::Error occured.", ex);
            }
        }

        public DataTable TaoLichBaoDuong_v3(Int32 idLoaiTS, String MaChiNhanh, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoLichBaoDuong_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoLichBaoDuong_v3::Error occured.", ex);
            }
        }

        public DataTable BD_LichBaoDuong_Insert(String sMaChiNhanh, String sNguoiTao, DateTime daNgayTao, Int32 iTrangThai, DateTime NgayBatDau, DateTime NgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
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
                    ParameterName = "@iTrangThai",
                    Value = iTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = NgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = NgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_Insert::Error occured.", ex);
            }
        }

        public DataTable BD_LichBaoDuong_ChiTiet_Insert(Int32 iID_LichBaoDuong, Int32 iID_TaiSan, DateTime daNgayKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LichBaoDuong",
                    Value = iID_LichBaoDuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayKeHoach",
                    Value = daNgayKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_LichBaoDuong_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_LichBaoDuong_ChiTiet_Insert::Error occured.", ex);
            }
        }
    
    
	}
}
