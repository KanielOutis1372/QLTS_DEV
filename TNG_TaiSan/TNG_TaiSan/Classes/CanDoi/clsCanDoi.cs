using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.CanDoi
{
    public class clsCanDoi
    {
        public DataTable LanCanDoi_LanNhap(Int32 Nam, Int32 Thang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_LanNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_LanNhap::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_ThemMoi(Int32 Nam, Int32 Thang, Int32 Lan, DateTime TuNgay, DateTime DenNgay, Int32 ID_TrangThai, Boolean TonTai, String NguoiTao, DateTime NgayTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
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
                    ParameterName = "@ID_TrangThai",
                    Value = ID_TrangThai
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ChiTiet_ThemMoi(Int32 idCanDoi, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoi",
                    Value = idCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable DanhSachLanCanDoi(Int32 Nam, Int32 Thang, Int32 Lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_DanhSachLanCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_DanhSachLanCanDoi::Error occured.", ex);
            }
        }

        public DataTable DanhSachChiNhanhCanDoi(Int32 Nam, Int32 Thang, Int32 Lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_DanhSachChiNhanhCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_DanhSachChiNhanhCanDoi::Error occured.", ex);
            }
        }

        public DataTable ChiTietCanDoi(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_ChiTietCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_ChiTietCanDoi::Error occured.", ex);
            }
        }

        public DataTable ChiTietCanDoiTheoViTri(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_ChiTietCanDoiTheoViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_ChiTietCanDoiTheoViTri::Error occured.", ex);
            }
        }
    

        public DataTable LanCanDoi_Xoa(Int32 Nam, Int32 Thang, Int32 Lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_Xoa::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_DanhSachCN_Thua(Int32 ID_ChungLoaiTS, Int32 idCanDoiChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoiChiTiet",
                    Value = idCanDoiChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DanhSachCN_Thua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DanhSachCN_Thua::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ChiTiet_CapNhat(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_CapNhat::Error occured.", ex);
            }
        }
    

        public DataTable TongHopLenhDieuChuyen(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_TongHopLenhDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_TongHopLenhDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable TongHopToTrinh(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh, Int32 idLoaiDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_TongHopToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_TongHopToTrinh::Error occured.", ex);
            }
        }


        public DataTable BangCanDoi_DieuChuyen_Insert(Int32 ID_ChiTietCanDoi, Int32 ID_ChungLoaiTS, Double SoLuong, String MaChiNhanh_Nhan, String MaChiNhanh_Xuat, Int32 ID_ViTri, Int32 ID_ViTri_Nhan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTietCanDoi",
                    Value = ID_ChiTietCanDoi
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
                    ParameterName = "@MaChiNhanh_Nhan",
                    Value = MaChiNhanh_Nhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_Xuat",
                    Value = MaChiNhanh_Xuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = ID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri_Nhan",
                    Value = ID_ViTri_Nhan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DieuChuyen_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DieuChuyen_Insert::Error occured.", ex);
            }
        }
    

        public DataTable BangCanDoi_DieuChuyen_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DieuChuyen_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DieuChuyen_DanhSach::Error occured.", ex);
            }
        }

        public DataTable LanCanDoi_CapNhat(Int32 Nam, Int32 Thang, Int32 Lan, DateTime TuNgay, DateTime DenNgay, String NguoiSua, DateTime NgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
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
                    ParameterName = "@NguoiSua",
                    Value = NguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgaySua",
                    Value = NgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanCanDoi_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanCanDoi_CapNhat::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_DieuChuyen_UpdateSoLuong(Int32 ID_ChiTietCanDoi, Int32 ID_ChungLoaiTS, Int32 ID_ViTri, Double SoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTietCanDoi",
                    Value = ID_ChiTietCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = ID_ViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DieuChuyen_UpdateSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DieuChuyen_UpdateSoLuong::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_DieuChuyen_DeleteDC(Int32 ID_ChiTietCanDoi, Int32 ID_ChungLoaiTS, Int32 ID_ViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTietCanDoi",
                    Value = ID_ChiTietCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ViTri",
                    Value = ID_ViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DieuChuyen_DeleteDC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DieuChuyen_DeleteDC::Error occured.", ex);
            }
        }

        public DataTable ChiTietCanDoiTheoChungLoai(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ChiTiet_ChiTietCanDoiTheoChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ChiTiet_ChiTietCanDoiTheoChungLoai::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ToTrinh_Insert(Int32 ID_ChiTietCanDoi, Int32 ID_ChungLoaiTS, Double SoLuong, String MaChiNhanh, Int32 ID_LoaiDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTietCanDoi",
                    Value = ID_ChiTietCanDoi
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
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiDonHang",
                    Value = ID_LoaiDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ToTrinh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ToTrinh_Insert::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ToTrinh_TongHopToTrinh(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh, Int32 ID_LoaiDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiDonHang",
                    Value = ID_LoaiDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ToTrinh_TongHopToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ToTrinh_TongHopToTrinh::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ToTrinh_Delete(Int32 ID_CanDoi_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_CanDoi_ToTrinh",
                    Value = ID_CanDoi_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ToTrinh_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ToTrinh_Delete::Error occured.", ex);
            }
        }

        public DataTable BangCanDoi_ToTrinh_UpdateSL(Int32 ID_CanDoi_ToTrinh, Double SoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_CanDoi_ToTrinh",
                    Value = ID_CanDoi_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_ToTrinh_UpdateSL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_ToTrinh_UpdateSL::Error occured.", ex);
            }
        }

        public DataTable pr_BangCanDoi_DieuChuyen_DanhSach2(Int32 Nam, Int32 Thang, Int32 Lan, String MaChiNhanh, Int32 ID_ChiTietCanDoi, Int32 ID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTietCanDoi",
                    Value = ID_ChiTietCanDoi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BangCanDoi_DieuChuyen_DanhSach2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BangCanDoi_DieuChuyen_DanhSach2::Error occured.", ex);
            }
        }
    
    }
}
