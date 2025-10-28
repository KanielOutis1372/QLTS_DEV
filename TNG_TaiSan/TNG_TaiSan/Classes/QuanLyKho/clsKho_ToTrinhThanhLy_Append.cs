using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_ToTrinhThanhLy : clsDBInteractionTaiSan
	{
        public DataTable DanhSachToTrinh(DateTime daTuNgay, DateTime daDenNgay, String Machinhanh)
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
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_DanhSachToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_DanhSachToTrinh::Error occured.", ex);
            }
        }

        public DataTable ChiTietToTrinh(Int32 iidToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidToTrinh",
                    Value = iidToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_ChiTietToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_ChiTietToTrinh::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_UpdateSoToTrinhThanhLy(Int32 iidToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iidToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_UpdateSoToTrinhThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_UpdateSoToTrinhThanhLy::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable TheTaiSan(Int64 iID_ChungLoaiTS, Int64 idkho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkho",
                    Value = idkho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_TheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_TheTaiSan::Error occured.", ex);
            }
        }

        public DataTable CapNhatSauDuyet(Int32 idToTrinh, Int32 iddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spToTrinhThanhLy_CapNhatSauDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spToTrinhThanhLy_CapNhatSauDuyet::Error occured.", ex);
            }
        }

        public DataTable ThongTinToTrinhThanhLy(Int32 idtotrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idtotrinh",
                    Value = idtotrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ThongTinToTrinhThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ThongTinToTrinhThanhLy::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheTaiSan(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_DanhSachTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_DanhSachTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable TongHopChiTietTuDeNghi(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spThemChiTiet_TTTL_TheoDeNghi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spThemChiTiet_TTTL_TheoDeNghi::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoChiNhanh(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_ChiNhanhDNTL_DanhSachTheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_ChiNhanhDNTL_DanhSachTheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(Int32 idDeNghiThanhLy, String MachiNhanh, String TenToTrinh, String SoToTrinh, String NoiDung, DateTime NgayTrinh, Int32 iddmTrangThai, String NguoiTao, DateTime ThoiGianTao, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghiThanhLy",
                    Value = idDeNghiThanhLy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MachiNhanh",
                    Value = MachiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenToTrinh",
                    Value = TenToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoToTrinh",
                    Value = SoToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTrinh",
                    Value = NgayTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianTao",
                    Value = ThoiGianTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable ThemChiTiet(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_ThemChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_ThemChiTiet::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 ID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_Xoa::Error occured.", ex);
            }
        }

        public DataTable Select_One(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_Select_One::Error occured.", ex);
            }
        }

        public DataTable CapNhat(Int32 id, DateTime NgayTrinh, String TenToTrinh, String NoiDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTrinh",
                    Value = NgayTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenToTrinh",
                    Value = TenToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = NoiDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_CapNhat::Error occured.", ex);
            }
        }

        public DataTable TongHopThanhLyToanCty(Int32 idToTrinh, Int32 idLanDenNghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDenNghi",
                    Value = idLanDenNghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_TongHopThanhLyToanCty", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_TongHopThanhLyToanCty::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_ChiTiet_Insert(Int32 iidToTrinh, Int32 iidChungLoai, Double fSoLuong, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidToTrinh",
                    Value = iidToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChungLoai",
                    Value = iidChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_TaiSan_Insert(Int32 iidChiTietToTrinh, Int32 iidTheTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChiTietToTrinh",
                    Value = iidChiTietToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidTheTaiSan",
                    Value = iidTheTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_TaiSan_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_TaiSan_Insert::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_SelectOne::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_ChiTiet_CheckID_ChungLoai(Int32 idToTrinh, Int32 idChungLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_CheckID_ChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_CheckID_ChungLoai::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_ChiTiet_UpdateSoLuong(Int32 idChiTiet, Double SoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChiTiet",
                    Value = idChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_ChiTiet_UpdateSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_ChiTiet_UpdateSoLuong::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_TaiSan_Delete(Int32 iidChiTietToTrinh, Int32 iidTheTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChiTietToTrinh",
                    Value = iidChiTietToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidTheTaiSan",
                    Value = iidTheTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_TaiSan_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_TaiSan_Delete::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_TaiSan_DanhSachLuuKho(String MaChiNhanh_TT, int iID_LoaiTaiSan, int iID_NhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = iID_NhomTS
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_TaiSan_DanhSachLuuKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_TaiSan_DanhSachLuuKho::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_Insert(string sMaChiNhanh, DateTime dtpNgayTrinh, string sTenToTrinh, string sNoiDung, string sNguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTrinh",
                    Value = dtpNgayTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenToTrinh",
                    Value = sTenToTrinh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = sNoiDung
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_Insert::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_ChiTiet_Insert(DataTable dtChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    Value = dtChiTiet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_Update(int iID_ToTrinh, DateTime dtpNgayTrinh, string sTenToTrinh, string sNoiDung, string sNguoiSua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTrinh",
                    Value = dtpNgayTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenToTrinh",
                    Value = sTenToTrinh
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
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_Update::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_ChiTiet_Update(DataTable dtChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    Value = dtChiTiet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_ChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_ChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable ToTrinhThanhLy_DanhSach_ByMaChiNhanh(string sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhThanhLy_DanhSach_ByMaChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhThanhLy_DanhSach_ByMaChiNhanh::Error occured.", ex);
            }
        }

	}
}
