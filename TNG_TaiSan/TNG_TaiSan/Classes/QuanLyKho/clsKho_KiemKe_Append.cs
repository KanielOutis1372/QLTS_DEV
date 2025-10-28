using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlClient;
using System.Data;
using System.Data.SqlTypes; 

namespace TNG_TaiSan
{
    public partial class clsKho_KiemKe : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(String sMaChiNhanh, Int32 idKho, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ChiTiet(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_PhuTung(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_ChiTiet_PhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_ChiTiet_PhuTung::Error occured.", ex);
            }
        }

        public DataTable DanhSachHoiDongTheoBienBan(Int32 iID_KiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_KiemKe",
                    Value = iID_KiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_HoiDong_DanhSachHoiDongTheoBienBan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_HoiDong_DanhSachHoiDongTheoBienBan::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable ChotSo(Int32 iID_KiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_KiemKe",
                    Value = iID_KiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_ChotSo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_ChotSo::Error occured.", ex);
            }
        }

        public DataTable Update_ThoiGianChotSo(Int32 iID, DateTime dThoiGianChotSo)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dThoiGianChotSo",
                    Value = dThoiGianChotSo
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_UpdateThoiGianChotSo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_UpdateThoiGianChotSo::Error occured.", ex);
            }
        }

        public DataTable ThongTinBienBanKiemKe(Int32 idkiemke)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkiemke",
                    Value = idkiemke
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ThongTinBienBanKiemKe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ThongTinBienBanKiemKe::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoChiNhanh(String machinhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_DanhSachTaiSan_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_DanhSachTaiSan_TheoChiNhanh::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachMayDiMuon(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_DanhSachMayDiMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_DanhSachMayDiMuon::Error occured.", ex);
            }
        }

        public DataTable DanhSachMayChoMuon(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_DanhSachMayChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_DanhSachMayChoMuon::Error occured.", ex);
            }
        }

        public DataTable DanhSachMayChiNhanh(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_DanhSachMayChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_DanhSachMayChiNhanh::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhuTungChiNhanh(Int32 idKho, Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_DanhSachPhuTungChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_DanhSachPhuTungChiNhanh::Error occured.", ex);
            }
        }

        public DataTable CheckDL(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_CheckDL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_CheckDL::Error occured.", ex);
            }
        }

        public DataTable CheckDL2(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_ChiTiet_CheckDL2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_ChiTiet_CheckDL2::Error occured.", ex);
            }
        }

        public DataTable XoaBienBan(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_XoaBienBan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_XoaBienBan::Error occured.", ex);
            }
        }

        #region BIÊN BẢN
        //public DataTable DanhSach(String sMaChiNhanh, Int32 idKho, String nhanVienXem)
        //{
        //    try
        //    {
        //        var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
        //        {
        //            ParameterName = "@sMaChiNhanh",
        //            Value = sMaChiNhanh
        //        }); listParam.Add(new SqlParameter()
        //        {
        //            ParameterName = "@idKho",
        //            Value = idKho
        //        }); listParam.Add(new SqlParameter()
        //        {
        //            ParameterName = "@nhanVienXem",
        //            Value = nhanVienXem
        //        }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_DanhSach", listParam);
        //        return dt;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("pr_KiemKe_DanhSach::Error occured.", ex);
        //    }
        //}
        public clsKho_KiemKe ThongTin(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                });
                DataTable dtToReturn = new clsDB_Helper().ExcuteStore("pr_KiemKe_ThongTin", listParam);
                this.m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                this.m_sChiNhanhLap = dtToReturn.Rows[0]["ChiNhanhLap"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["ChiNhanhLap"];
                this.m_iID_Kho = dtToReturn.Rows[0]["ID_Kho"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_Kho"];
                this.m_iIdLoaiKiemKe = dtToReturn.Rows[0]["idLoaiKiemKe"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiKiemKe"];
                this.m_sSoBienBan = dtToReturn.Rows[0]["SoBienBan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoBienBan"];
                this.m_sTenBienBan = dtToReturn.Rows[0]["TenBienBan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenBienBan"];
                this.m_sNoiDung = dtToReturn.Rows[0]["NoiDung"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NoiDung"];
                this.m_daThoiGianChotSo = dtToReturn.Rows[0]["ThoiGianChotSo"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianChotSo"];
                this.m_daThoiGianBatDau = dtToReturn.Rows[0]["ThoiGianBatDau"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianBatDau"];
                this.m_daThoiGianKetThuc = dtToReturn.Rows[0]["ThoiGianKetThuc"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianKetThuc"];
                this.m_sNguoiTao = dtToReturn.Rows[0]["NguoiTao"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiTao"];
                this.m_daNgayTao = dtToReturn.Rows[0]["NgayTao"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayTao"];
                this.m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                this.m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                this.m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                this.m_bTonTai = dtToReturn.Rows[0]["TonTai"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["TonTai"];

                return this;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_ThongTin::Error occured.", ex);
            }
        }
        public DataTable KiemKe_ThongTin_v2(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_ThongTin_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_ThongTin_v2::Error occured.", ex);
            }
        }
        public DataTable ThemMoi(String chiNhanhLap, Int32 idKho, Int32 idLoaiKiemKe, String soBienBan, String tenBienBan, String noiDung, DateTime thoiGianBatDau, DateTime thoiGianKetThuc, String nguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@chiNhanhLap",
                    Value = chiNhanhLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiKiemKe",
                    Value = idLoaiKiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soBienBan",
                    Value = soBienBan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBienBan",
                    Value = tenBienBan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@noiDung",
                    Value = noiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thoiGianBatDau",
                    Value = thoiGianBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thoiGianKetThuc",
                    Value = thoiGianKetThuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiTao",
                    Value = nguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("sp_Kho_KiemKe_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("sp_Kho_KiemKe_ThemMoi::Error occured.", ex);
            }
        }
        public DataTable CapNhat(Int32 idKiemKe, String chiNhanhLap, Int32 idKho, String soBienBan, String tenBienBan, String noiDung, DateTime thoiGianBatDau, DateTime thoiGianKetThuc, String nguoiSua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@chiNhanhLap",
                    Value = chiNhanhLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soBienBan",
                    Value = soBienBan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBienBan",
                    Value = tenBienBan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@noiDung",
                    Value = noiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thoiGianBatDau",
                    Value = thoiGianBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thoiGianKetThuc",
                    Value = thoiGianKetThuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiSua",
                    Value = nguoiSua
                });

                DataTable dt = new clsDB_Helper().ExcuteStore("sp_Kho_KiemKe_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("sp_Kho_KiemKe_CapNhat_v2::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_KiemKe_XoaBienBan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_KiemKe_XoaBienBan::Error occured.", ex);
            }
        }
        #endregion

        #region CHI TIẾT KIỂM KÊ TÀI SẢN
        public DataTable ChiTiet_TaiSanKiemKe(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_TaiSan_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_TaiSan_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable ThemMoi_ChiTiet_TaiSan(Int32 ID_KiemKe, DataTable Data)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KiemKe",
                    Value = ID_KiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = Data
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_TaiSan_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_TaiSan_ThemMoi::Error occured.", ex);
            }
        }
        public DataTable CapNhat_ChiTiet_TaiSan(Int32 ID_KiemKe, DataTable Data)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KiemKe",
                    Value = ID_KiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = Data
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_TaiSan_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_TaiSan_CapNhat::Error occured.", ex);
            }
        }
        #endregion
        #region CHI TIẾT KIỂM KÊ Kho
        public DataTable ChiTiet_KiemKeKho(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_KiemKeKho_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_KiemKeKho_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable ThemMoi_ChiTiet_KiemKeKho(Int32 ID_KiemKe, DataTable Data)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KiemKe",
                    Value = ID_KiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = Data
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_Kho_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_TaiSan_ThemMoi::Error occured.", ex);
            }
        }
        public DataTable CapNhat_ChiTiet_KiemKeKho(Int32 ID_KiemKe, DataTable Data)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KiemKe",
                    Value = ID_KiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = Data
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_Kho_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_Kho_CapNhat::Error occured.", ex);
            }
        }
        #endregion
        #region HỘI ĐỒNG KIỂM KÊ
        public DataTable HoiDong_DanhSach(Int32 idKiemKe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKiemKe",
                    Value = idKiemKe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_HoiDong_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_HoiDong_DanhSach::Error occured.", ex);
            }
        }
        public DataTable HoiDong_ThemMoi(Int32 ID_KiemKe, String MaNhanVien, String TenNhanVien, String ChucVu, String BoPhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KiemKe",
                    Value = ID_KiemKe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaNhanVien",
                    Value = MaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenNhanVien",
                    Value = TenNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ChucVu",
                    Value = ChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@BoPhan",
                    Value = BoPhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_HoiDong_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_HoiDong_ThemMoi::Error occured.", ex);
            }
        }
        public DataTable HoiDong_Xoa(Int32 ID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_HoiDong_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_HoiDong_Xoa::Error occured.", ex);
            }
        }
        #endregion
        #region Lựa chọn thẻ
        public DataTable ChonTaiSan(String MaChiNhanhSD, String MaChiNhanhQL, Int32 idLoaiTaiSan, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhSD",
                    Value = MaChiNhanhSD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhQL",
                    Value = MaChiNhanhQL
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KiemKe_ChonTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KiemKe_ChonTaiSan::Error occured.", ex);
            }
        }

        #endregion


    }
}
