using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsTL_BienBanTiepNhan : clsDBInteractionTaiSan
	{
        // tiep nhan thanh ly
        public DataTable DanhSachTaiSanCanTiepNhan(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_TaiSanDeNghi_DanhSachTaiSanCanTiepNhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_TaiSanDeNghi_DanhSachTaiSanCanTiepNhan::Error occured.", ex);
            }
        }
        public DataTable BienBanTiepNhanMayThanhLy(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDS_BienBanTiepNhanMayThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDS_BienBanTiepNhanMayThanhLy::Error occured.", ex);
            }
        }

        public DataTable TiepNhanMayThanhLy_ChiTiet(Int32 idBienBan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBienBan",
                    Value = idBienBan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBB_TiepNhanMayThanhLy_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBB_TiepNhanMayThanhLy_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Update_NguoiXacNhan(Int32 id, String NguoiXacNhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiXacNhan",
                    Value = NguoiXacNhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_BienBanTiepNhan_Update_NguoiXacNhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_BienBanTiepNhan_Update_NguoiXacNhan::Error occured.", ex);
            }
        }

        public DataTable Update_HuyNguoiXacNhan(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_BienBanTiepNhan_Update_HuyNguoiXacNhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_BienBanTiepNhan_Update_HuyNguoiXacNhan::Error occured.", ex);
            }
        }
        public DataTable Update_HuyNguoiGiao(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_BienBanTiepNhan_Update_HuyNguoiGiao", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_BienBanTiepNhan_Update_HuyNguoiGiao::Error occured.", ex);
            }
        }

        public DataTable Update_NguoiGiaoXN(Int32 id, String nguoiGiaoXN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiGiaoXN",
                    Value = nguoiGiaoXN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_BienBanTiepNhan_Update_NguoiGiaoXN", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_BienBanTiepNhan_Update_NguoiGiaoXN::Error occured.", ex);
            }
        }

        public DataTable DanhSachMayThanhLy(String Machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachMayThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachMayThanhLy::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 idDieuChuyen, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_BienBanTiepNhan_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_BienBanTiepNhan_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable UpdateTiepnhan(Int32 idBienBan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBienBan",
                    Value = idBienBan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBB_TiepNhanMayThanhLy_ChiTiet_UpdateTiepnhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBB_TiepNhanMayThanhLy_ChiTiet_UpdateTiepnhan::Error occured.", ex);
            }
        }
    
    // de nghi thanh ly
        public DataTable ThemMoi(Int32 idLanDenNghi, String MaChiNhanh, String NhanVienChot, Int32 iddmTrangThai, DateTime ThoiGianTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDenNghi",
                    Value = idLanDenNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVienChot",
                    Value = NhanVienChot
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianTao",
                    Value = ThoiGianTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_ChiNhanhDNTL_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_ChiNhanhDNTL_ThemMoi::Error occured.", ex);
            }
        }
        public DataTable DanhSachDeNghiThanhLy(String machinhanh, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_ChiNhanhDNTL_DanhSachDeNghiThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_ChiNhanhDNTL_DanhSachDeNghiThanhLy::Error occured.", ex);
            }
        }
        public DataTable SoLuong_Tbi(String machinhanh, Int32 idLoaiTS, Int32 TuNam, Int32 DenNam)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNam",
                    Value = TuNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNam",
                    Value = DenNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_SoLuong_Tbi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_SoLuong_Tbi::Error occured.", ex);
            }
        }
        public DataTable DeNghiThanhLy_ChiTiet(Int32 idDeNghiCN, Int32 idLoaiDeNghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghiCN",
                    Value = idDeNghiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDeNghi",
                    Value = idLoaiDeNghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_TaiSanDeNghi_DeNghiThanhLy_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_TaiSanDeNghi_DeNghiThanhLy_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable CapNhatTrangThai_DeNghi(Int32 id, Int32 idTrangThai)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_ChiNhanhDNTL_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_ChiNhanhDNTL_CapNhatTrangThai::Error occured.", ex);
            }
        }
        public DataTable DanhSachMMTB_DeNghiThanhLy(String maChiNhanh, Int32 idLoaiTS, String Phanloai, Int32 TuNam, Int32 DenNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNam",
                    Value = TuNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNam",
                    Value = DenNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_TaiSanDeNghi_DanhSachMMTB_DeNghiThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_TaiSanDeNghi_DanhSachMMTB_DeNghiThanhLy::Error occured.", ex);
            }
        }
        public DataTable ChiNhanhDNTL_ChiTiet(String maChiNhanh, Int32 idLoaiTS, String Phanloai, Int32 TuNam, Int32 DenNam, Int32 idDeNghiCN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNam",
                    Value = TuNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNam",
                    Value = DenNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghiCN",
                    Value = idDeNghiCN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_ChiNhanhDNTL_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_ChiNhanhDNTL_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable DanhSachCapNhat(Int32 TuNam, Int32 DenNam, Int32 idLoaiTS, Int32 idDeNghiCN, String Phanloai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNam",
                    Value = TuNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNam",
                    Value = DenNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghiCN",
                    Value = idDeNghiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TL_TaiSanDeNghi_DanhSachCapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TL_TaiSanDeNghi_DanhSachCapNhat::Error occured.", ex);
            }
        }
    
	}
}
