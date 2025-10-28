using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;

namespace TNG_TaiSan.Classes
{
    public partial class clsLanCanDoi_Append : clsDBInteractionTaiSan
    {
        

        // lần cân đối

        public DataTable DinhMucCanDoiChiNhanh(String machinhanh, Int32 lan)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucCanDoiChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucCanDoiChiNhanh::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_DanhSach::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_SelectOne::Error occured.", ex);
            }
        }
    

        public DataTable CapNhatTrangThai(Int32 id, Int32 iddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_ChiNhanh_SelectOne(String machinhanh, Int32 lanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lanCanDoi",
                    Value = lanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_SelectOne::Error occured.", ex);
            }
        }
         
        public DataTable LanCanDoi_ChiNhanh_CapNhatTrangThai(Int32 ID, Int32 iddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiChiNhanh(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiChiNhanh_ChiTiet(Int32 idCanDoiChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoiChiNhanh",
                    Value = idCanDoiChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanh_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanh_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiChiNhanh_ChiTiet_TheoLanTruoc(Int32 idCanDoiChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoiChiNhanh",
                    Value = idCanDoiChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanh_ChiTiet_TheoLanTruoc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanh_ChiTiet_TheoLanTruoc::Error occured.", ex);
            }
        }
    
        public DataTable DanhSachNhomTaiSan_DinhMuc()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spDanhSachNhomTaiSan_DinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDanhSachNhomTaiSan_DinhMuc::Error occured.", ex);
            }
        }

        public DataTable Tong_Hop_LanCanDoiCN_CT(Int32 idLanCanDoi, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTong_Hop_LanCanDoiCN_CT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTong_Hop_LanCanDoiCN_CT::Error occured.", ex);
            }
        }

        public DataTable Update_Tang(Int32 idNhomTaiSan, Int32 idLanCanDoiCN, Int32 SoLuongTang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuongTang",
                    Value = SoLuongTang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoiCN_ChiTiet_Update_Tang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoiCN_ChiTiet_Update_Tang::Error occured.", ex);
            }
        }

        public DataTable Update_Giam(Int32 idNhomTaiSan, Int32 idLanCanDoiCN, Int32 SoLuongGiam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuongGiam",
                    Value = SoLuongGiam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoiCN_ChiTiet_Update_Giam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoiCN_ChiTiet_Update_Giam::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_ThemMoi(Int32 idDinhMucChuyenMay, String TenKeHoach, String NguoiLap, DateTime NgayLap, Int32 iddmTrangThai, Int32 idLanCanDoiTruoc, DateTime TuNgay, DateTime DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMucChuyenMay",
                    Value = idDinhMucChuyenMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenKeHoach",
                    Value = TenKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiLap",
                    Value = NguoiLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLap",
                    Value = NgayLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiTruoc",
                    Value = idLanCanDoiTruoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable UpdateGhiChu(Int32 idNhomTaiSan, Int32 idLanCanDoiCN, String ghichu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ghichu",
                    Value = ghichu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_UpdateGhiChu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_UpdateGhiChu::Error occured.", ex);
            }
        }

        public DataTable UpdateHienCo(Int32 idNhomTaiSan, Int32 idLanCanDoiCN, Int32 SLHienCo)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SLHienCo",
                    Value = SLHienCo
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_UpdateHienCo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_UpdateHienCo::Error occured.", ex);
            }
        }
    

        public DataTable UpdateSoLuongThanhLy(Int32 idLanCanDoiCN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_UpdateSoLuongThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_UpdateSoLuongThanhLy::Error occured.", ex);
            }
        }

        public DataTable UpdateSoLuongDieuChuyen(Int32 idLanCanDoiCN, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_UpdateSoLuongDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_UpdateSoLuongDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable ThucHienCanDoiDieuChuyen(String machinhanh, Int32 idNhomTS, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_ThucHienCanDoiDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_ThucHienCanDoiDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable DanhSachMMTBNamSD(String machinhanh, Int32 idNhomTS, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ChiNhanh_CT_DanhSachMMTBNamSD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ChiNhanh_CT_DanhSachMMTBNamSD::Error occured.", ex);
            }
        }

        // cân đối chi nhánh phụ trợ
        public DataTable TongHopCanDoiChiNhanhPhuTro(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanhPhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanhPhuTro::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiChiNhanhPhuTro_ChiTiet(Int32 idCanDoiChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoiChiNhanh",
                    Value = idCanDoiChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanhPhuTro_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanhPhuTro_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhomTaiSan_DinhMucPhuTro()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spDanhSachNhomTaiSan_DinhMucPhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDanhSachNhomTaiSan_DinhMucPhuTro::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhomTaiSan_DinhMucKhac()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spDanhSachNhomTaiSan_DinhMucKhac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDanhSachNhomTaiSan_DinhMucKhac::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiChiNhanh_ChiTietKhac(Int32 idCanDoiChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoiChiNhanh",
                    Value = idCanDoiChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiChiNhanh_ChiTietKhac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiChiNhanh_ChiTietKhac::Error occured.", ex);
            }
        }
    
       // nội dung cân đối
        public DataTable NoiDungCanDoi_DanhSach(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSach::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_CapNhat(Int32 id, Int32 Nam, String Machinhanh, String NoiDung, String DonViTinh, Int32 idPhanLoai, String CanCu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonViTinh",
                    Value = DonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhanLoai",
                    Value = idPhanLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CanCu",
                    Value = CanCu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_CapNhat::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_UpdateTonTai(Int32 idNoiDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNoiDung",
                    Value = idNoiDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_UpdateTonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_UpdateTonTai::Error occured.", ex);
            }
        }
    
    
        // can doi CTSC
        public DataTable NoiDungCanDoi_DanhSachNoiDung(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSachNoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSachNoiDung::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_DanhSachNoiDungCTS(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSachNoiDungCTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSachNoiDungCTS::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_DanhSachNoiDungBHLD(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSachNoiDungBHLD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSachNoiDungBHLD::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_DanhSachNoiDungDTM(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSachNoiDungDTM", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSachNoiDungDTM::Error occured.", ex);
            }
        }

        public DataTable NoiDungCanDoi_DanhSachNoiDungCNTT(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NoiDungCanDoi_DanhSachNoiDungCNTT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NoiDungCanDoi_DanhSachNoiDungCNTT::Error occured.", ex);
            }
        }
    

    
    

        public DataTable Tong_Hop_LanCanDoiCN_NoiDung(Int32 idLanCanDoi, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTong_Hop_LanCanDoiCN_NoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTong_Hop_LanCanDoiCN_NoiDung::Error occured.", ex);
            }
        }

        public DataTable NoiDung_Update_SoLuong(Int32 idNoiDung, Int32 idLanCanDoiCN, Double SoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNoiDung",
                    Value = idNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiCN",
                    Value = idLanCanDoiCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoiCN_NoiDung_Update_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoiCN_NoiDung_Update_SoLuong::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiCTSC(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiCTSC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiCTSC::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiCTSC_ChiTiet(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiCTSC_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiCTSC_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiBHLD(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiBHLD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiBHLD::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiBHLD_ChiTiet(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiBHLD_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiBHLD_ChiTiet::Error occured.", ex);
            }
        }


        public DataTable TongHopCanDoiDTM(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiDTM", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiDTM::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiDTM_ChiTiet(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiDTM_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiDTM_ChiTiet::Error occured.", ex);
            }
        }
    
    
    
    }
}
