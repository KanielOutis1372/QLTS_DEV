using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.CanDoi
{
    public class clsMaHang
    {
        public DataTable DongBoDanChuyen(int iIDMaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iIDMaHang",
                    Value = iIDMaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DongBoDanChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DongBoDanChuyen::Error occured.", ex);
            }
        }

        #region MaHang

        public DataTable MaHang_Them(string sMaChiNhanh, string sMaHang, string sThongTinSP,
                                        DateTime dNgayKH_BatDau, DateTime dNgayKH_KetThuc, int iID_DongHang,
                                        int iID_KhachHang, int iID_TrangThai, string sNguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaHang",
                    Value = sMaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThongTinSP",
                    Value = sThongTinSP
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKH_BatDau",
                    Value = dNgayKH_BatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKH_KetThuc",
                    Value = dNgayKH_KetThuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DongHang",
                    Value = iID_DongHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhachHang",
                    Value = iID_KhachHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = iID_TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_Them::Error occured.", ex);
            }
        }
       
        public DataTable MaHang_DanhSach(string sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ERP_MaHang_DanhSach(string sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_MaHang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_MaHang_DanhSach::Error occured.", ex);
            }
        }


        public DataTable MaHang_Xoa(int iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_Xoa::Error occured.", ex);
            }
        }
        
        public DataTable MaHang_UpdateTonTaiMaHangByID_MaHang(Int32 ID_MaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID_MaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_UpdateTonTaiMaHangByID_MaHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_UpdateTonTaiMaHangByID_MaHang::Error occured.", ex);
            }
        }

        public DataTable CanDoi_MaHang_UpdateByIDMaHang(Int32 ID_Mahang, String MaChiNhanh, Int32 ID_ViTri, Int32 ID_KhachHang, String TenMaHang, DateTime NgayVao, DateTime NgayRa, Int32 ID_TrangThai, Int32 ID_DongHang, Boolean TonTai, String NguoiSua, DateTime NgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Mahang",
                    Value = ID_Mahang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = ID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhachHang",
                    Value = ID_KhachHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenMaHang",
                    Value = TenMaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayVao",
                    Value = NgayVao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayRa",
                    Value = NgayRa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = ID_TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DongHang",
                    Value = ID_DongHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = NguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgaySua",
                    Value = NgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_MaHang_UpdateByIDMaHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_MaHang_UpdateByIDMaHang::Error occured.", ex);
            }
        }

        public DataTable MaHang_CapNhat(int iID, string sMaChiNhanh, string sMaHang, 
                                    string sThongTinSP, DateTime dNgayKH_BatDau, DateTime dNgayKH_KetThuc, 
                                    int iID_DongHang, int iID_KhachHang, int iID_TrangThai, string sNguoiSua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaHang",
                    Value = sMaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThongTinSP",
                    Value = sThongTinSP
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKH_BatDau",
                    Value = dNgayKH_BatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKH_KetThuc",
                    Value = dNgayKH_KetThuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DongHang",
                    Value = iID_DongHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhachHang",
                    Value = iID_KhachHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = iID_TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = sNguoiSua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_CapNhat::Error occured.", ex);
            }
        }

        #endregion

        #region MaHang_NhomTS

        public DataTable MaHang_NhomTS_DanhSach(int iID_MaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Mahang",
                    Value = iID_MaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTS_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTS_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ERP_MaHang_NhuCauThietBi(string sMaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Mahang",
                    Value = sMaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_MaHang_NhuCauThietBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_MaHang_NhuCauThietBi::Error occured.", ex);
            }
        }

        public DataTable MaHang_NhomTaiSan_Them(int iID_NhomTaiSan, int iID_MaHang, int iSL_NhuCau, string sMucDich)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = iID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SL_NhuCau",
                    Value = iSL_NhuCau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MucDich",
                    Value = sMucDich
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTaiSan_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTaiSan_Them::Error occured.", ex);
            }
        }

        public DataTable MaHang_NhomTaiSan_DanhSachTaiSanHienCo(int iID_ViTri, int iID_MaHang, DateTime dNgayBatDau, DateTime dNgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = iID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = dNgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = dNgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTaiSan_DanhSachTaiSanHienCo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTaiSan_DanhSachTaiSanHienCo::Error occured.", ex);
            }
        }

        public DataTable MaHang_NhomTS_SelectMaHangByID(Int32 ID_MaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = ID_MaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTS_SelectMaHangByID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTS_SelectMaHangByID::Error occured.", ex);
            }
        }

        public DataTable pr_MaHang_NhomTS_UpdateByIDMaHang(Int32 ID_MaHang, Int32 ID_NhomTS, Int32 ID_ChungLoaiTS, Double SoLuong, String MucDich)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = ID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTS",
                    Value = ID_NhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MucDich",
                    Value = MucDich
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTS_UpdateByIDMaHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTS_UpdateByIDMaHang::Error occured.", ex);
            }
        }

        public DataTable MaHang_NhomTS_DeleteMaHangByID(Int32 ID_MaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = ID_MaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTS_DeleteMaHangByID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTS_DeleteMaHangByID::Error occured.", ex);
            }
        }

        #endregion

        #region DanChuyen

        public DataTable DanChuyen_DanhSachToMay(string sMaCN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaCN
                });
                //listParam.Add(new SqlParameter()
                //{
                //    ParameterName = "@NgayBatDau",
                //    Value = dNgayBatDau
                //}); listParam.Add(new SqlParameter()
                //{
                //    ParameterName = "@NgayKetThuc",
                //    Value = dNgayKetThuc
                //}); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_DanhSachToMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_DanhSachToMay::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_Select_One(int iIDViTri, DateTime dCurrentDate)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iIDViTri",
                    Value = iIDViTri
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dCurrentDate",
                    Value = dCurrentDate
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_Select_One::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_DanhSach(string sMaCN, DateTime dTuNgayPhamVi, DateTime dDenNgayPhamVi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaCN
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgayPhamVi",
                    Value = dTuNgayPhamVi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgayPhamVi",
                    Value = dDenNgayPhamVi
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ERP_DanChuyen_DanhSach(string sMaCN, DateTime dTuNgayPhamVi, DateTime dDenNgayPhamVi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaCN
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgayPhamVi",
                    Value = dTuNgayPhamVi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgayPhamVi",
                    Value = dDenNgayPhamVi
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_DanChuyen_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_DanChuyen_DanhSach::Error occured.", ex);
            }
        }
        
        public DataTable DanChuyen_ThemMH_ViTri(int iID_MaHang, int iID_ViTri, DateTime dNgayBatDau, DateTime dNgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = iID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = dNgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = dNgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThemMH_ViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThemMH_ViTri::Error occured.", ex);
            }
        }

        public DataTable ERP_DanChuyen_NhuCauThietBi(int iID_DanChuyen, int iID_ViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_DanChuyen_NhuCauThietBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_DanChuyen_NhuCauThietBi::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_ChiTiet_NhomTaiSan(int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ChiTiet_NhomTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ChiTiet_NhomTaiSan::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_XoaMH_ViTri(int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_XoaMH_ViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_XoaMH_ViTri::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_Update(int iID_DanChuyen, int iID_MaHang, DateTime dNgayBatDau, DateTime dNgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = iID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = dNgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = dNgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_Update::Error occured.", ex);
            }
        }

        public DataTable DieuChuyen_ViTri_ThietBiDuThua(int iID_ViTri, int iID_MaHang, DateTime dNgayBatDau, DateTime dNgayKetThuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = iID_MaHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBatDau",
                    Value = dNgayBatDau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayKetThuc",
                    Value = dNgayKetThuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DieuChuyen_ViTri_ThietBiDuThua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DieuChuyen_ViTri_ThietBiDuThua::Error occured.", ex);
            }
        }

        #endregion DanChuyen_ViTri

        #region DanChuyen_ThietBi

        public DataTable DanChuyen_ThietBi_DanhSach(int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThietBi_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThietBi_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_ThietBi_DanhSachTBiThua(int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThietBi_DanhSachTBiThua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThietBi_DanhSachTBiThua::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_ThietBi_Insert(int iID_DanChuyen, int iID_NhomTaiSan, int iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThietBi_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThietBi_Insert::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_LuaChonTrenChuyen(int iID_DanChuyen, int iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_LuaChonTrenChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_LuaChonTrenChuyen::Error occured.", ex);
            }
        }

        public DataTable ERP_DanChuyen_LuaChonTrenChuyen(int iID_DanChuyen, int iID_ViTri, int iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_DanChuyen_LuaChonTrenChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_DanChuyen_LuaChonTrenChuyen::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_ThietBi_Xoa(int iID_DanChuyen, int iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThietBi_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThietBi_Xoa::Error occured.", ex);
            }
        }

        public DataTable DanChuyen_ThietBi_InsertTaiSan(int iID_DanChuyen, int iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanChuyen_ThietBi_InsertTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanChuyen_ThietBi_InsertTaiSan::Error occured.", ex);
            }
        }
        
        #endregion DanChuyen_ThietBi

        #region DanChuyen_ThietBi_Kho

        public DataTable DanhSachTongTaiSan_KhongNhuCau(Int32 idLoaiTaiSan, Int32 idNhomTS, Int32 idNguonGoc, String MaChiNhanh, int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTongTaiSan_KhongNhuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTongTaiSan_KhongNhuCau::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_ViTri_ChiNhanh_KhongNhuCau(String machinhanh, Int32 idLoaiTaiSan, Int32 idNhomTS, int iID_DanChuyen)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_ViTri_ChiNhanh_KhongNhuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_ViTri_ChiNhanh_KhongNhuCau::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoChiNhanh_KhongNhuCau(String MaChiNhanh_TT, Int32 idLoaiTaiSan, Int32 idnhomts, Int32 idNguonGoc, int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_TT",
                    Value = MaChiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_TheoChiNhanh_KhongNhuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_TheoChiNhanh_KhongNhuCau::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_ViTri_TheoChiNhanh_KhongNhuCau(String maChiNhanh, Int32 idvitri, Int32 idLoaiTaiSan, Int32 idNhomTS, int iID_DanChuyen)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachTaiSan_ViTri_TheoChiNhanh_KhongNhuCau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachTaiSan_ViTri_TheoChiNhanh_KhongNhuCau::Error occured.", ex);
            }
        }

        #endregion DanChuyen_ThietBi_Kho

        #region Ke Hoach Dieu Dong

        public DataTable DieuChuyen_ThietBi_KeHoachDieuDong_NoiBo(string sMaChiNhanh, int iID_ViTri, DateTime dToday)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@today",
                    Value = dToday
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_KeHoachDieuDong_NoiBo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_KeHoachDieuDong_NoiBo::Error occured.", ex);
            }
        }

        public DataTable DieuChuyen_ThietBi_KeHoachDieuDong_Ngoai(string sMaChiNhanh, int iID_ViTri, DateTime dToday)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = iID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@today",
                    Value = dToday
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ERP_KeHoachDieuDong_Ngoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ERP_KeHoachDieuDong_Ngoai::Error occured.", ex);
            }
        }

        #endregion Ke Hoach Dieu Dong

        #region Lenh
        public DataTable Lenh_Insert(int iID_DanChuyen, string sMaChiNhanh, int iID_NhaCC, 
                                    int iID_LoaiPhieu, int iID_ChungLoaiTS, int iSoLuong, 
                                    DateTime dNgayCC_TuNgay, DateTime dNgayCC_DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieu",
                    Value = iID_LoaiPhieu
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
                    ParameterName = "@NgayCC_TuNgay",
                    Value = dNgayCC_TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayCC_DenNgay",
                    Value = dNgayCC_DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Lenh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Lenh_Insert::Error occured.", ex);
            }
        }

        public DataTable Lenh_DanhSach(int iID_DanChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DanChuyen",
                    Value = iID_DanChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Lenh_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Lenh_DanhSach::Error occured.", ex);
            }
        }

        public DataTable Lenh_Xoa(int iID_Lenh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID_Lenh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Lenh_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Lenh_Xoa::Error occured.", ex);
            }
        }

        public DataTable Lenh_Update(int iID_Lenh, string sMaChiNhanh, int iID_NhaCC, 
                                    int iID_ChungLoaiTS, int iID_LoaiPhieu, int iSoLuong, 
                                    DateTime dNgayNCC_TuNgay, DateTime dNgayCC_DenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Lenh",
                    Value = iID_Lenh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieu",
                    Value = iID_LoaiPhieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayCC_TuNgay",
                    Value = dNgayNCC_TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayCC_DenNgay",
                    Value = dNgayCC_DenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Lenh_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Lenh_Update::Error occured.", ex);
            }
        }
        
        #endregion Lenh
    
    }
}
