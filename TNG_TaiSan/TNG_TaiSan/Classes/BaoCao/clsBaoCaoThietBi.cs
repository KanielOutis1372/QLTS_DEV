using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.BaoCao
{
    class clsBaoCaoThietBi : clsDBInteractionTaiSan
    {
        #region BÁO CÁO SỐ LƯỢNG THIẾT BỊ - BẢN ĐÓNG GÓI
        public DataTable rptSoLuongTheTaiSanQuanLy()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongTheTaiSanQuanLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongTheTaiSanQuanLy::Error occured.", ex);
            }
        }
        public DataTable rptSoLuongTheTaiSanSuDung()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongTheTaiSanSuDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongTheTaiSanSuDung::Error occured.", ex);
            }
        }
        #endregion

        public DataTable BaoCao_SoLuongThietBi_v3(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_SoLuongThietBi_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_SoLuongThietBi_v3::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuongThietBi_v4(Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_SoLuongThietBi_v4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_SoLuongThietBi_v4::Error occured.", ex);
            }
        }

        public DataTable BaoCaoTongHopCongSuatMay(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoTongHopCongSuatMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoTongHopCongSuatMay::Error occured.", ex);
            }
        }

        public DataTable BaoCaoTongHopCongSuatMay_ChiTiet(String machinhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoTongHopCongSuatMay_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoTongHopCongSuatMay_ChiTiet::Error occured.", ex);
            }
        }



        public DataTable spBaoCao_SoLuongThietBi_SD()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_SoLuongThietBi_SD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_SoLuongThietBi::Error occured.", ex);
            }
        }
        public DataTable spBaoCao_SoLuongThietBiTheoNhom(String maChiNhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_SoLuongThietBiTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_SoLuongThietBiTheoNhom::Error occured.", ex);
            }
        }

        public DataTable BaoCao_LuanChuyenThietBi_v2(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_LuanChuyenThietBi_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_LuanChuyenThietBi_v2::Error occured.", ex);
            }
        }
        public DataTable BaoCao_LuanChuyenCacChiNhanh_v2(String maChiNhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_LuanChuyenCacChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_LuanChuyenCacChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable BaoCao_LuanChuyenCacChiNhanh_v3(String maChiNhanh, Int32 idLoaiTS, Int32 idNhomTS, String PhanLoai)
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
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_LuanChuyenCacChiNhanh_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_LuanChuyenCacChiNhanh_v3::Error occured.", ex);
            }
        }

        public DataTable BaoCao_LuanChuyenCacChiNhanh_v4(String maChiNhanh, Int32 idLoaiTS, Int32 idNhomTS, String PhanLoai, DateTime TuNgay, DateTime denngay)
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
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_LuanChuyenCacChiNhanh_v4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_LuanChuyenCacChiNhanh_v4::Error occured.", ex);
            }
        }


        public DataTable BaoCao_LuanChuyenCacChiNhanhNhap_v4(String maChiNhanh, Int32 idLoaiTS, Int32 idNhomTS, String phanLoai, DateTime TuNgay, DateTime denngay)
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
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@phanLoai",
                    Value = phanLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_LuanChuyenCacChiNhanhNhap_v4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_LuanChuyenCacChiNhanhNhap_v4::Error occured.", ex);
            }
        }


        public DataTable BaoCao_LuanChuyenThietBi_Xuatv3(Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_LuanChuyenThietBi_Xuatv3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_LuanChuyenThietBi_Xuatv3::Error occured.", ex);
            }
        }

        public DataTable BaoCao_LuanChuyenThietBi_Xuatv4(Int32 idLoaiTS, Int32 idNhomTS, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_LuanChuyenThietBi_Xuatv4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_LuanChuyenThietBi_Xuatv4::Error occured.", ex);
            }
        }

        public DataTable BaoCao_LuanChuyenThietBi_Nhapv4(Int32 idLoaiTS, Int32 idNhomTS, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_LuanChuyenThietBi_Nhapv4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_LuanChuyenThietBi_Nhapv4::Error occured.", ex);
            }
        }

        public DataTable spThietBiChoMuon(string maChiNhanh_ChoMuon, string maChiNhanh_Muon)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Muon",
                    Value = maChiNhanh_Muon
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spThietBiChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spThietBiChoMuon::Error occured.", ex);
            }
        }

        public DataTable ThietBiChoMuon_v2(string maChiNhanh_ChoMuon, string maChiNhanh_Muon, Int32 idLoaiTS, Int32 idNhomTS, String PhanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Muon",
                    Value = maChiNhanh_Muon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spThietBiChoMuon_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spThietBiChoMuon_v2::Error occured.", ex);
            }
        }

        public DataTable ThietBiChoMuon_v3(string maChiNhanh_ChoMuon, string maChiNhanh_Muon, Int32 idLoaiTS, Int32 idNhomTS, String PhanLoai, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Muon",
                    Value = maChiNhanh_Muon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@PhanLoai",
                    Value = PhanLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spThietBiChoMuon_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spThietBiChoMuon_v3::Error occured.", ex);
            }
        }



        public DataTable ThietBiThueNgoai_v2(String machinhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_spThietBiThueNgoai_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_spThietBiThueNgoai_v2::Error occured.", ex);
            }
        }

        public DataTable ThietBiMuonNgoai_v2(String machinhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_spThietBiMuonNgoai_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_spThietBiMuonNgoai_v2::Error occured.", ex);
            }
        }

        public DataTable ThietBiThueMuon_XuatTra_v2(String machinhanh, Int32 idLoaiTS)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_spThietBiThueMuon_XuatTra_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_spThietBiThueMuon_XuatTra_v2::Error occured.", ex);
            }
        }


        public DataTable LayGiaTriLuong(String MaCauHinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaCauHinh",
                    Value = MaCauHinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CauHinh_LayGiaTriLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CauHinh_LayGiaTriLuong::Error occured.", ex);
            }
        }



        public DataTable BaoCao_SuDungThietBi(String sMaChiNhanh, DateTime tungay, DateTime denngay)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SuDungThietBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SuDungThietBi::Error occured.", ex);
            }
        }
        public DataTable BaoCaoSuDungThietBi_TbiDaQuet(DateTime tungay, DateTime denngay)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoSuDungThietBi_TbiDaQuet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoSuDungThietBi_TbiDaQuet::Error occured.", ex);
            }
        }


        public DataTable BaoCao_ThueMuonThietBi()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_ThueMuonThietBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_ThueMuonThietBi::Error occured.", ex);
            }
        }
        public DataTable BaoCao_ThueMuonThietBi_TheoNhaCungCap()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_ThueMuonThietBi_TheoNhaCungCap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_ThueMuonThietBi_TheoNhaCungCap::Error occured.", ex);
            }
        }
        public DataTable BaoCao_MuonThietBi_ChiNhanh(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_MuonThietBi_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_MuonThietBi_ChiNhanh::Error occured.", ex);
            }
        }
        public DataTable BaoCao_ThueThietBi_ChiNhanh(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_ThueThietBi_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_ThueThietBi_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable BaoCaoSuDungThietBi_v5(String Machinhanh, DateTime TuNgay, DateTime DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoSuDungThietBi_v5", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoSuDungThietBi_v5::Error occured.", ex);
            }
        }


        public DataTable XemTheoMaHang(String machinhanh, Int32 idNhomTS, DateTime tuNgay, DateTime denNgay)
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
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoSuDung_ThietBi_XemTheoMaHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoSuDung_ThietBi_XemTheoMaHang::Error occured.", ex);
            }
        }

        public DataTable DanhSachNgay(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNgay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNgay::Error occured.", ex);
            }
        }
        public DataTable XepHangCoDien(String machinhanh, DateTime tungay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tungay",
                    Value = tungay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_XepHangCoDien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_XepHangCoDien::Error occured.", ex);
            }
        }

        public DataTable BaoCaoSuDung_TaiSabHienCo(Int32 idnhomts, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoSuDung_TaiSabHienCo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoSuDung_TaiSabHienCo::Error occured.", ex);
            }
        }

        public DataTable BaoCaoSuDung_TaiSanDangSD(Int32 idnhomts, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoSuDung_TaiSanDangSD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoSuDung_TaiSanDangSD::Error occured.", ex);
            }
        }

        public DataTable BaoCaoSuDung_NhuCauPACN(String Machinhanh, DateTime TuNgay, DateTime DenNgay, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoSuDung_NhuCauPACN", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoSuDung_NhuCauPACN::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThoiGian_SD_Tbi(Int32 idLoaiTS, Int32 TuNam, Int32 DenNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoThoiGian_SD_Tbi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoThoiGian_SD_Tbi::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThoiGian_SD_Tbi_ChiTiet(String maChiNhanh, Int32 idLoaiTS, String Phanloai, Int32 TuNam, Int32 DenNam)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_TongSL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_TongSL::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThoiGian_SD_Tbi_TheoNhomTS(Int32 idLoaiTS, Int32 TuNam, Int32 DenNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_TheoNhomTS::Error occured.", ex);
            }
        }

        public DataTable BaoCaoThoiGian_SD_Tbi_ChiTiet_TheoNhom(Int32 idLoaiTS, Int32 TuNam, Int32 DenNam, String Phanloai, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_NhoHon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_BaoCaoThoiGian_SD_Tbi_NhoHon::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v2(String maChiNhanh, Int32 idLoaiTS, String Phanloai)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(String maChiNhanh, Int32 idLoaiTS, Int32 idNhomTS, String Phanloai)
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
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3::Error occured.", ex);
            }
        }



        public DataTable BaoCao_SoLuongThietBi_ChiTiet_TheoNhomTS(Int32 idLoaiTS, String Phanloai, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Phanloai",
                    Value = Phanloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuongThietBi_ChiTiet_TheoNhomTS::Error occured.", ex);
            }
        }

        public DataTable BaoCao_SoLuongThietBi_TheoNhomTS(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBaoCao_SoLuongThietBi_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBaoCao_SoLuongThietBi_TheoNhomTS::Error occured.", ex);
            }
        }

        public DataTable TaiSanDeNghiThanhLy_v3(String maChiNhanh, Int32 loaiDeNghi, Int32 lanDeNghi, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiDeNghi",
                    Value = loaiDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lanDeNghi",
                    Value = lanDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_TaiSanDeNghiThanhLy_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_TaiSanDeNghiThanhLy_v3::Error occured.", ex);
            }
        }


        public DataTable TaiSanDeNghiThanhLy(String maChiNhanh, Int32 loaiDeNghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiDeNghi",
                    Value = loaiDeNghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_TaiSanDeNghiThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_TaiSanDeNghiThanhLy::Error occured.", ex);
            }
        }


        public DataTable BC_SoLuongTaiSan_DNTL_v2()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_SoLuongTaiSan_DNTL_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_SoLuongTaiSan_DNTL_v2::Error occured.", ex);
            }
        }

        public DataTable BC_SoLuongTaiSan_DNTL_v4(Int32 lanDeNghi, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lanDeNghi",
                    Value = lanDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_SoLuongTaiSan_DNTL_v4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_SoLuongTaiSan_DNTL_v4::Error occured.", ex);
            }
        }


        public DataTable BaoCaoCanDoiTaiSan_v2(Int32 idLanDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDinhMuc",
                    Value = idLanDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoCanDoiTaiSan_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoCanDoiTaiSan_v2::Error occured.", ex);
            }
        }

        public DataTable BaoCaoCanDoi_ChiTietTS(String Machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoCanDoi_ChiTietTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoCanDoi_ChiTietTS::Error occured.", ex);
            }
        }




        public DataTable DanhSachNgay_v2(DateTime tuNgay, DateTime denNgay, Int32 So)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@So",
                    Value = So
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNgay_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNgay_v2::Error occured.", ex);
            }
        }

        public DataTable BaoCaoCanDoiTaiSan_ChiTiet(String Machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoCanDoiTaiSan_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoCanDoiTaiSan_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable NhuCauMayCongNghe(String maChiNhanh, Int32 idNhomTS, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTinhSoLuong_NhuCauMayCongNghe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTinhSoLuong_NhuCauMayCongNghe::Error occured.", ex);
            }
        }

        public DataTable BaoCaoLuanChuyen_Muon_v2(String machinhanh, Int32 idloaits, Int32 idNhomTS)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_Muon_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_Muon_v2::Error occured.", ex);
            }
        }


        public DataTable BaoCaoLuanChuyen_MuonDVN(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_MuonDVN", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_MuonDVN::Error occured.", ex);
            }
        }

        public DataTable BaoCaoLuanChuyen_MuonDVN_v2(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_MuonDVN_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_MuonDVN_v2::Error occured.", ex);
            }
        }


        public DataTable BaoCaoLuanChuyen_ThueDVN(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ThueDVN", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ThueDVN::Error occured.", ex);
            }
        }

        public DataTable BaoCaoLuanChuyen_ThueDVN_v2(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ThueDVN_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ThueDVN_v2::Error occured.", ex);
            }
        }


        public DataTable BaoCaoLuanChuyen_ChoMuon(String machinhanh, Int32 idloaits)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ChoMuon::Error occured.", ex);
            }
        }

        public DataTable BaoCaoLuanChuyen_Muon(String machinhanh, Int32 idloaits)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_Muon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_Muon::Error occured.", ex);
            }
        }


        public DataTable BaoCaoLuanChuyen_ChoMuon_v2(String machinhanh, Int32 idloaits, Int32 idNhomTS)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ChoMuon_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ChoMuon_v2::Error occured.", ex);
            }
        }


        public DataTable BaoCaoLuanChuyen_ChoDVNMuon(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ChoDVNMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ChoDVNMuon::Error occured.", ex);
            }
        }

        public DataTable BaoCaoLuanChuyen_ChoDVNMuon_v2(String maChiNhanh_ChoMuon, Int32 idLoaiTS, Int32 idNhomTS, DateTime TuNgay, DateTime denngay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_ChoMuon",
                    Value = maChiNhanh_ChoMuon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denngay",
                    Value = denngay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoLuanChuyen_ChoDVNMuon_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoLuanChuyen_ChoDVNMuon_v2::Error occured.", ex);
            }
        }



        public DataTable ThietBiDieuChuyen_DonVi_QL(String maChiNhanh_Gui, String maChiNhanh_Nhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Gui",
                    Value = maChiNhanh_Gui
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Nhan",
                    Value = maChiNhanh_Nhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ThietBiDieuChuyen_DonVi_QL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ThietBiDieuChuyen_DonVi_QL::Error occured.", ex);
            }
        }

        public DataTable BaoCao_KQ_DieuChuyen_CanDoi(Int32 lanCanDoi, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lanCanDoi",
                    Value = lanCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_KQ_DieuChuyen_CanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_KQ_DieuChuyen_CanDoi::Error occured.", ex);
            }
        }

        public DataTable BaoCao_KQ_DieuChuyen_CanDoi_ChiTiet(DateTime tuNgay, DateTime denNgay, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_KQ_DieuChuyen_CanDoi_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_KQ_DieuChuyen_CanDoi_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable BaoCao_KQ_DieuChuyen_CanDoiKHTANG(DateTime tuNgay, DateTime denNgay, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_KQ_DieuChuyen_CanDoiKHTANG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_KQ_DieuChuyen_CanDoiKHTANG::Error occured.", ex);
            }
        }


        public DataTable LanCanDoi_TuNgayDenNgay_Duyet(Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_TuNgayDenNgay_Duyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_TuNgayDenNgay_Duyet::Error occured.", ex);
            }
        }

        public DataTable ThietBiDieuChuyen_DonVi_QL_Xuat(String maChiNhanh_Gui, String maChiNhanh_Nhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Gui",
                    Value = maChiNhanh_Gui
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh_Nhan",
                    Value = maChiNhanh_Nhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ThietBiDieuChuyen_DonVi_QL_Xuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ThietBiDieuChuyen_DonVi_QL_Xuat::Error occured.", ex);
            }
        }

        public DataTable BieuDoTinhTrangTaiSan(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BieuDoTinhTrangTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BieuDoTinhTrangTaiSan::Error occured.", ex);
            }
        }

        public DataTable BieuDoTrangThaiTaiSan(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BieuDoTrangThaiTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BieuDoTrangThaiTaiSan::Error occured.", ex);
            }
        }

        public DataTable BieuDoBaoDuongTaiSan(DateTime tuNgay, DateTime denNgay, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BieuDoBaoDuongTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BieuDoBaoDuongTaiSan::Error occured.", ex);
            }
        }

        public DataTable TongHopSLMMTB_TrongKho(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopSLMMTB_TrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopSLMMTB_TrongKho::Error occured.", ex);
            }
        }

        public DataTable pr_BaoCao_SoLuong_TongQuan()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCao_SoLuong_TongQuan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCao_SoLuong_TongQuan::Error occured.", ex);
            }
        }

    }
}
