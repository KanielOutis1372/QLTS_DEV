using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_QuyetDinhDieuChuyen : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(String chiNhanh, Int32 idLoaiPhieu, String nhanVienXem, Int32 trangthai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@chiNhanh",
                    Value = chiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieu",
                    Value = idLoaiPhieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@trangthai",
                    Value = trangthai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen::Error occured.", ex);
            }
        }
    

        public DataTable ChiTiet(int idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_ChiTiet::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_CapNhatTrangThai::Error occured.", ex);
            }
        }
        public DataTable DanhSachTheTaiSanDieuChuyen(Int32 idDieuChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prTheTaiSanDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prTheTaiSanDieuChuyen::Error occured.", ex);
            }
        }
    
        public DataTable CapNhatTrangThaiTaiSanDieuChuyen(Int32 idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKho_CapNhatTrangThaiTaiSanDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKho_CapNhatTrangThaiTaiSanDieuChuyen::Error occured.", ex);
            }
        }
        public DataTable TaoPhieuXuatDieuChuyenTuDong(Int32 idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTaoPhieuXuatDieuChuyenTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTaoPhieuXuatDieuChuyenTuDong::Error occured.", ex);
            }
        }
        public DataTable DuyetTuDongPhieuXuatDieuChuyen(Int32 idDieuChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDuyetTuDongPhieuXuatDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDuyetTuDongPhieuXuatDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable DuyetTuDongPhieuXuatDieuChuyen_TraDonViNgoai(Int32 idDieuChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDuyetTuDongPhieuXuatDieuChuyen_TraDonViNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDuyetTuDongPhieuXuatDieuChuyen_TraDonViNgoai::Error occured.", ex);
            }
        }
    
    
        public DataTable DanhSachQuyetDinhDieuChuyen(String sMachinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMachinhanh",
                    Value = sMachinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_DanhSachQuyetDinhDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_DanhSachQuyetDinhDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable DanhSachQuyetDinhDieuChuyen_TheoTrangThai(String sMachinhanh, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMachinhanh",
                    Value = sMachinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_DanhSachQuyetDinhDieuChuyen_TheoTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_DanhSachQuyetDinhDieuChuyen_TheoTrangThai::Error occured.", ex);
            }
        }

        public DataTable Select_WID_QuyetDinh(Int32 iID_QuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_QuyetDinh",
                    Value = iID_QuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_ChiTiet_Select_WID_QuyetDinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_ChiTiet_Select_WID_QuyetDinh::Error occured.", ex);
            }
        }

        public DataTable ThongTinQuyetDinh(Int32 idquyetdinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idquyetdinh",
                    Value = idquyetdinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_quyetdinhdieuchuyen_ThongTinQuyetDinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_quyetdinhdieuchuyen_ThongTinQuyetDinh::Error occured.", ex);
            }
        }

        public DataTable XoaToanBoChiTietDieuChuyen(Int32 idDieuChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spXoaToanBoChiTietDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spXoaToanBoChiTietDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable TrangThai_QuyetDinhDieuChuyen()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TrangThai_QuyetDinhDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TrangThai_QuyetDinhDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoDonViNgoai(String machinhanh, Int32 idDonvingoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonvingoai",
                    Value = idDonvingoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_TheoDonViNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_TheoDonViNgoai::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_ThueNgoai(String machinhanh, Int32 idDonvingoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonvingoai",
                    Value = idDonvingoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_ThueNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_ThueNgoai::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_MuonNgoai(String machinhanh, Int32 idDonvingoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonvingoai",
                    Value = idDonvingoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_MuonNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_MuonNgoai::Error occured.", ex);
            }
        }
    
    

        public DataTable UpdateTonTai(Int32 iID, Boolean bTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_UpdateTonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_UpdateTonTai::Error occured.", ex);
            }
        }

        public DataTable TaoPhieuXuatDieuChuyen_TraDonVingoai(Int32 idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuXuatDieuChuyen_TraDonVingoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuXuatDieuChuyen_TraDonVingoai::Error occured.", ex);
            }
        }

        public DataTable TaoPhieuXuatDieuChuyen_HoanTraThanhLy(Int32 idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuXuatDieuChuyen_HoanTraThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuXuatDieuChuyen_HoanTraThanhLy::Error occured.", ex);
            }
        }

        public DataTable DuyetTuDongPhieuXuatDieuChuyen_HoanTraThanhLy(Int32 idDieuChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDieuChuyen",
                    Value = idDieuChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDuyetTuDongPhieuXuatDieuChuyen_HoanTraThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDuyetTuDongPhieuXuatDieuChuyen_HoanTraThanhLy::Error occured.", ex);
            }
        }

        public DataTable TaoPhieuXuatDieuChuyen_v3(Int32 idQuyetDinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idQuyetDinh",
                    Value = idQuyetDinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuXuatDieuChuyen_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuXuatDieuChuyen_v3::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(String SoQuyetDinh, String TieuDe, DateTime NgayLap, Int32 ID_Kho_Gui, String MaCN_Gui, Int32 ID_DonViNgoai, String MaCN_Nhan, String NguoiTao, DateTime NgayTao, Int32 iddmTrangThai, Int32 iddmLoaiDieuChuyen, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoQuyetDinh",
                    Value = SoQuyetDinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TieuDe",
                    Value = TieuDe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLap",
                    Value = NgayLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Kho_Gui",
                    Value = ID_Kho_Gui
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaCN_Gui",
                    Value = MaCN_Gui
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonViNgoai",
                    Value = ID_DonViNgoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaCN_Nhan",
                    Value = MaCN_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmLoaiDieuChuyen",
                    Value = iddmLoaiDieuChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable UpDateNgayYeuCauTra(Int32 id, DateTime NgayYeuCauTra)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayYeuCauTra",
                    Value = NgayYeuCauTra
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_QuyetDinhDieuChuyen_UpDateNgayYeuCauTra", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_QuyetDinhDieuChuyen_UpDateNgayYeuCauTra::Error occured.", ex);
            }
        }
    
    
    
    
    }
}
