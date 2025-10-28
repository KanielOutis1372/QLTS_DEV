using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
	public partial class clsSC_YeuCau :   clsDBInteractionTaiSan
	{

        public DataTable pr_SC_DanhSachYeuCau(String maChiNhanh, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhSachYeuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhSachYeuCau::Error occured.", ex);
            }
        }

        public DataTable DanhSachYeuCau_PhanQuyen(String maChiNhanh, Int32 idTrangThai, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhSachYeuCau_PhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhSachYeuCau_PhanQuyen::Error occured.", ex);
            }
        }

        public DataTable DanhSachYeuCau_PhanQuyen_MaNS(String maChiNhanh, Int32 idTrangThai, String nhanVienXem, DateTime daTuNgay, DateTime daDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_DanhSachYeuCau_PhanQuyen_MaNS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_DanhSachYeuCau_PhanQuyen_MaNS::Error occured.", ex);
            }
        }

        public bool pr_SC_YeuCau_CapNhat(clsSC_YeuCau model)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = model.lID.Value
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = model.sMaChiNhanh.Value
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = model.iID_ViTri.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNhanVienYeuCau",
                    Value = model.sNhanVienYeuCau.Value
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daThoiGianYeuCau",
                    Value = model.daThoiGianYeuCau.Value
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTaLoi",
                    Value = model.sMoTaLoi.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = model.iID_TaiSan.Value
                });
                var result = new clsDB_Helper().ExcuteStoreNonQuery("pr_SC_YeuCau_CapNhat", listParam);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_CapNhat::Error occured.", ex);
            }
        }

        public DataTable SC_YeuCau_Update_WID(Int64 lID, Int32 iiddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_Update_WID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_Update_WID::Error occured.", ex);
            }
        }
        
        public DataTable ThucHienSuaChua(DateTime daTuNgay, DateTime daDenNgay, String maChiNhanh, Int32 iddmTrangThai)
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
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_ThucHienSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_ThucHienSuaChua::Error occured.", ex);
            }
        }

        public DataTable ThucHienSuaChua_PhanQuyen(DateTime daTuNgay, DateTime daDenNgay, String maChiNhanh, Int32 iddmTrangThai, String nhanVienXem)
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
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_ThucHienSuaChua_PhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_ThucHienSuaChua_PhanQuyen::Error occured.", ex);
            }
        }

        public DataTable ThucHienSuaChua_PhanQuyen_MaNS(DateTime daTuNgay, DateTime daDenNgay, String maChiNhanh, Int32 iddmTrangThai, String nhanVienXem)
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
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_ThucHienSuaChua_PhanQuyen_MaNS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_ThucHienSuaChua_PhanQuyen_MaNS::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhuTungThayThe(Int32 iID_YeuCau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_YeuCau",
                    Value = iID_YeuCau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_DanhSachPhuTungThayThe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_DanhSachPhuTungThayThe::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhomPhuTung()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_DanhSachNhomPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_DanhSachNhomPhuTung::Error occured.", ex);
            }
        }

        public DataTable Get_NhanVienSua(Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_NhanVienSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_NhanVienSua::Error occured.", ex);
            }
        }

        public DataTable YeuCau_CapPhuTung_PhanQuyen(String maChiNhanh, Int32 iIDTrangThai, DateTime daTuNgay, DateTime daDenNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iIDTrangThai",
                    Value = iIDTrangThai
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_CapPhuTung_PhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_CapPhuTung_PhanQuyen::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhuTung(String machinhanh, Int32 idLoaiTS, int idNhomTS)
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
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DanhSachPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DanhSachPhuTung::Error occured.", ex);
            }
        }

        public DataTable PhuTung_VatTuKhac(string sMaChiNhanh, int iID_Kho, int iID_LoaiTS, int iThang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTS",
                    Value = iID_LoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiTaiSan_PhuTung_VatTuKhac_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiTaiSan_PhuTung_VatTuKhac_v2::Error occured.", ex);
            }
        }

        public DataTable HoiThiTayNghe()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachNhomTS_HoiThiTayNghe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachNhomTS_HoiThiTayNghe::Error occured.", ex);
            }
        }

        public DataTable XepHangTayNgheGioi(Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_XepHangTayNgheGioi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_XepHangTayNgheGioi::Error occured.", ex);
            }
        }

        public DataTable BaoCaoTayNghe(Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_BaoCaoTayNghe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_BaoCaoTayNghe::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_Xoa::Error occured.", ex);
            }
        }

        public DataTable SC_YeuCau_SelectOne(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_SelectOne::Error occured.", ex);
            }
        }

        public DataTable SC_YeuCau_Update(Int64 lID, String sMaChiNhanh, Int32 iID_ViTri, String sNhanVienYeuCau, DateTime daThoiGianYeuCau, String sMoTaLoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNhanVienYeuCau",
                    Value = sNhanVienYeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daThoiGianYeuCau",
                    Value = daThoiGianYeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTaLoi",
                    Value = sMoTaLoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_Update::Error occured.", ex);
            }
        }

        public DataTable SC_YeuCau_Insert(String sMaChiNhanh, Int32 iID_ViTri, String sNhanVienYeuCau, DateTime daThoiGianYeuCau, String sMoTaLoi, Int32 iID_TaiSan, String sTH_NhanVien, Int32 iiddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNhanVienYeuCau",
                    Value = sNhanVienYeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daThoiGianYeuCau",
                    Value = daThoiGianYeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTaLoi",
                    Value = sMoTaLoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTH_NhanVien",
                    Value = sTH_NhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_Insert::Error occured.", ex);
            }
        }

        public DataTable SC_YeuCau_UpdateNgayHoanThanh(Int32 idYeuCau, DateTime TH_ThoiGianBatDau, DateTime TH_ThoiGianHoanThanh, String TH_NhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idYeuCau",
                    Value = idYeuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TH_ThoiGianBatDau",
                    Value = TH_ThoiGianBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TH_ThoiGianHoanThanh",
                    Value = TH_ThoiGianHoanThanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TH_NhanVien",
                    Value = TH_NhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_YeuCau_UpdateNgayHoanThanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_YeuCau_UpdateNgayHoanThanh::Error occured.", ex);
            }
        }
        
        public DataTable TaoPhieuXuatSuDungTuDong(Int32 idYeuCauSuaChua, String nguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idYeuCauSuaChua",
                    Value = idYeuCauSuaChua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoiTao",
                    Value = nguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuXuatSuDungTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuXuatSuDungTuDong::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhieuXuat(Int32 idYeuCau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idYeuCau",
                    Value = idYeuCau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_SC_CapPhuTung_DanhSachPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_SC_CapPhuTung_DanhSachPhieuXuat::Error occured.", ex);
            }
        }
    }
}
