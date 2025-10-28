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
        #region MaHang

        public DataTable CanDoi_MaHang_Them(String MaChiNhanh, Int32 ID_ViTri, Int32 ID_KhachHang, String TenMaHang, DateTime NgayVao, DateTime NgayRa, Int32 ID_TrangThai, Int32 ID_DongHang, Boolean TonTai, String NguoiTao, DateTime NgayTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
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
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_MaHang_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_MaHang_Them::Error occured.", ex);
            }
        }

        public DataTable MaHang_DanhSach(String MaChiNhanh, Int32 ID_ViTri, Int32 ID_TrangThai, String MaHang, DateTime NgayVao, DateTime NgayRa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = string.IsNullOrEmpty(MaChiNhanh) ? (object)DBNull.Value : MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = ID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = ID_TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaHang",
                    Value = (object)MaHang ?? DBNull.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayVao",
                    Value = NgayVao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayRa",
                    Value = NgayRa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_DanhSach::Error occured.", ex);
            }
        }
    
        public DataTable MaHang_UpdateTonTaiMaHangByID_MaHang(Int32 ID_MaHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_MaHang",
                    Value = ID_MaHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_UpdateTonTaiMaHangByID_MaHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_UpdateTonTaiMaHangByID_MaHang::Error occured.", ex);
            }
        }

        public DataTable pr_CanDoi_MaHang_UpdateByIDMaHang(Int32 ID_Mahang, String MaChiNhanh, Int32 ID_ViTri, Int32 ID_KhachHang, String TenMaHang, DateTime NgayVao, DateTime NgayRa, Int32 ID_TrangThai, Int32 ID_DongHang, Boolean TonTai, String NguoiSua, DateTime NgaySua)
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
    
    
        #endregion

        #region MaHang_NhomTS

        public DataTable CanDoi_MaHang_NhomTS_Insert(Int32 ID_MaHang, Int32 ID_NhomTS, Int32 ID_ChungLoaiTS, Double SoLuong, String MucDich)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_MaHang_NhomTS_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_MaHang_NhomTS_Insert::Error occured.", ex);
            }
        }

        public DataTable MaHang_NhomTS_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_MaHang_NhomTS_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_MaHang_NhomTS_DanhSach::Error occured.", ex);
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
    }
}
