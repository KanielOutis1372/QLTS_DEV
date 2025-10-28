using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_PhieuXuat : clsDBInteractionTaiSan
	{
        public DataTable DanhSachPhieuXuat(String machinhanh, Int32 idKho, Int32 idLoaiPhieuXuat, Int32 idLoaiTaiSan, DateTime daTuNgay, DateTime daDenNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuXuat",
                    Value = idLoaiPhieuXuat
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachPhieuXuat::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoLoai(String machinhanh_Nhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh_Nhan",
                    Value = machinhanh_Nhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuXuat_TheoLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuXuat_TheoLoai::Error occured.", ex);
            }
        }
    
        public DataTable ThongTin_PhieuXuat_In(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ThongTin_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ThongTin_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan(String sMaChiNhanh, Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSan::Error occured.", ex);
            }
        } 

        public DataTable ChiTietPhieuXuat(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_ChiTietPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_ChiTietPhieuXuat::Error occured.", ex);
            }
        }

        public DataTable DanhSachChungLoai_TheoLoaiTS(Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DanhSachChungLoai_TheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DanhSachChungLoai_TheoLoaiTS::Error occured.", ex);
            }
        }

        public DataTable ListPhieuXuatTheo_ChiNhanh(String sMaChiNhanh, Int32 iLoaiPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iLoaiPhieuXuat",
                    Value = iLoaiPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ListPhieuXuatTheo_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ListPhieuXuatTheo_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 idPhieuxuat, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuxuat",
                    Value = idPhieuxuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable DanhSachToTrinh_TheoKho(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_DanhSachToTrinh_TheoKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_DanhSachToTrinh_TheoKho::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachTheTaiSan(Int32 idchitiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchitiet",
                    Value = idchitiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_DanhSachTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_DanhSachTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheTaiSan_CongCuDungCu(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTheTaiSan_CongCuDungCu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTheTaiSan_CongCuDungCu::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachTheTaiSan_ByPhieuXuat(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachTheTaiSan_ByPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachTheTaiSan_ByPhieuXuat::Error occured.", ex);
            }
        }

        public DataTable ToTrinhKemTheo(Int32 iidPhieuxuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidPhieuxuat",
                    Value = iidPhieuxuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ToTrinhKemTheo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ToTrinhKemTheo::Error occured.", ex);
            }
        }

        public DataTable CapNhatSauDuyet(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spPhieuXuat_CapNhatSauDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spPhieuXuat_CapNhatSauDuyet::Error occured.", ex);
            }
        }

        public DataTable TaoPhieuNhapTuDong(Int32 idphieuxuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idphieuxuat",
                    Value = idphieuxuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuNhapTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuNhapTuDong::Error occured.", ex);
            }
        }

        public DataTable ThongTinPhieuXuat(Int32 idphieuxuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idphieuxuat",
                    Value = idphieuxuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ThongTinPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ThongTinPhieuXuat::Error occured.", ex);
            }
        }

        public DataTable GetTaiSan_TheoLoai_NhomTS(Int32 iID_LoaiTaiSan, Int32 iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_GetTaiSan_TheoLoai_NhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_GetTaiSan_TheoLoai_NhomTS::Error occured.", ex);
            }
        }

        public DataTable Update_SauXoa(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CapPhatPhuTung_Update_SauXoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CapPhatPhuTung_Update_SauXoa::Error occured.", ex);
            }
        }

        public DataTable Update_TonTai(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_Update_TonTai::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhieuXuatChoDviMuon(String MaChiNhanh, Int32 iddmLoaiPhieuXuat, Int32 ID_DonViNgoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmLoaiPhieuXuat",
                    Value = iddmLoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonViNgoai",
                    Value = ID_DonViNgoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachPhieuXuatChoDviMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachPhieuXuatChoDviMuon::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_CapNhat(int iID_PhieuXuat, DateTime daNgayXuat
                                            , string sMaChiNhanh_Nhan, string sNhanVien_Nhan, int iID_DonViNgoai
                                            , string sLyDo, string sNguoiSua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayXuat",
                    Value = daNgayXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_Nhan",
                    Value = sMaChiNhanh_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVien_Nhan",
                    Value = sNhanVien_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonViNgoai",
                    Value = iID_DonViNgoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LyDo",
                    Value = sLyDo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = sNguoiSua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_CapNhat::Error occured.", ex);
            }
        }
    

        public DataTable UpdateNgayYCHoanTra(Int32 ID_PhieuXuat, DateTime NgayYCHoanTra)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = ID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayYCHoanTra",
                    Value = NgayYCHoanTra
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_UpdateNgayYCHoanTra", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_UpdateNgayYCHoanTra::Error occured.", ex);
            }
        }

        public DataTable TheoDoiDieuChuyenNoiBo(String MaChiNhanhSD, Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhSD",
                    Value = MaChiNhanhSD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TheoDoiDieuChuyenNoiBo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TheoDoiDieuChuyenNoiBo::Error occured.", ex);
            }
        }

        public DataTable TheoDoiDieuChuyenNoiBo_chiTiet(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TheoDoiDieuChuyenNoiBo_chiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TheoDoiDieuChuyenNoiBo_chiTiet::Error occured.", ex);
            }
        }

        public DataTable TheoDoiDieuChuyenMuonNgoai(String MaChiNhanh, Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TheoDoiDieuChuyenMuonNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TheoDoiDieuChuyenMuonNgoai::Error occured.", ex);
            }
        }

        public DataTable TheoDoiDieuChuyenMuonNgoai_ChiTiet(Int32 idPhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap",
                    Value = idPhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TheoDoiDieuChuyenMuonNgoai_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TheoDoiDieuChuyenMuonNgoai_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhieuNhapKhongDat(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_DanhSachPhieuNhapKhongDat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_DanhSachPhieuNhapKhongDat::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_Insert(int iID_KhoXuat, int iID_LoaiPhieuXuat, DateTime daNgayXuat
                                        , string sMaChiNhanh_Nhan, string sNhanVien_Nhan, int iID_DonViNgoai
                                        , string sLyDo, string sNguoiTao, int iID_ToTrinh, int iID_DeNghiCap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhoXuat",
                    Value = iID_KhoXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieuXuat",
                    Value = iID_LoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayXuat",
                    Value = daNgayXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_Nhan",
                    Value = sMaChiNhanh_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVien_Nhan",
                    Value = sNhanVien_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonViNgoai",
                    Value = iID_DonViNgoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LyDo",
                    Value = sLyDo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghiCap",
                    Value = iID_DeNghiCap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_Insert_v2(int iID_PhieuXuat, int iID_KhoXuat, int iID_LoaiPhieuXuat, DateTime dNgayXuat, string sMaChiNhanh_Nhan
                                            , string sNhanVienNhan, int iID_DonViNgoai, int iID_LoaiTaiSan, int iID_ToTrinh
                                            , string sLyDo, string sNguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhoXuat",
                    Value = iID_KhoXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieuXuat",
                    Value = iID_LoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayXuat",
                    Value = dNgayXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ChiNhanh_Nhan",
                    Value = sMaChiNhanh_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVien_Nhan",
                    Value = sNhanVienNhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonViNgoai",
                    Value = iID_DonViNgoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LyDo",
                    Value = sLyDo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_Insert_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_Insert_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_Insert(int iID_PhieuXuat, int iID_ChungLoaiTS, int iSoLuong, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_Insert(DataTable dtPhieuXuatCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured, 
                    Value = dtPhieuXuatCT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Insert_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Insert_v2::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_ChiTiet_CapNhat(Int32 iID_PhieuXuat, Int32 iID_ChungLoaiTS, String sGhiChu, decimal fSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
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
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_CapNhat::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_TaiSan_Insert(Int32 iidChiTietPhieuXuat, Int32 iidTheTaiSan, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChiTietPhieuXuat",
                    Value = iidChiTietPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidTheTaiSan",
                    Value = iidTheTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_TaiSan_Insert(DataTable dtPhieuXuatTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    Value = dtPhieuXuatTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_Insert_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_Insert_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_SelectOne(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_SelectOne::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_ChiTiet(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_Update(Int32 iID, decimal fDonGia, String sGhiChu, decimal fSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGia",
                    Value = fDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_Update(int iID_PhieuXuat, DataTable dtPhieuXuatCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured, 
                    Value = dtPhieuXuatCT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Update_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Update_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_ChiTiet_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Delete::Error occured.", ex);
            }
        }

        public DataTable PhieuXuat_TaiSan_Delete(Int32 iidChiTietPhieuXuat, Int32 iidTheTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChiTietPhieuXuat",
                    Value = iidChiTietPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidTheTaiSan",
                    Value = iidTheTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_Delete::Error occured.", ex);
            }
        }

        public DataTable UpdateSoPhieuXuat(Int32 idPhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = idPhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_UpdateSoPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_UpdateSoPhieuXuat::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_DanhSachTS(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachTS::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_Select_ByID(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_Select_ByID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_Select_ByID::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_Select_ByID_PhieuXuat(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat__ChiTiet_Select_ByID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat__ChiTiet_Select_ByID::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_TaiSan_Select_ByIDs(int iID_PhieuXuat_ChiTiet, int iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat_ChiTiet",
                    Value = iID_PhieuXuat_ChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_Select_ByIDs", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_Select_ByIDs::Error occured.", ex);
            }
        }
	}
}
