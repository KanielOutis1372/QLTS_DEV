using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsHanMucDauTuThietBi : clsDBInteractionTaiSan
	{
        public DataTable LuuDinhMucDauTu_TuCanDoi(Int32 idDinhMuc, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prLuuDinhMucDauTu_TuCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prLuuDinhMucDauTu_TuCanDoi::Error occured.", ex);
            }
        }
        public DataTable LuuDinhMucDauTu_TuCanDoi2(Int32 idHanMuc, Int32 lanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lanCanDoi",
                    Value = lanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prLuuDinhMucDauTu_TuCanDoi2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prLuuDinhMucDauTu_TuCanDoi2::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBi_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBi_CapNhatTrangThai::Error occured.", ex);
            }
        }
        public DataTable UpdateSoLuong(String MaChiNhanh, Int32 idDinhMuc, Int32 idNhomTaiSan, Int32 soluong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soluong",
                    Value = soluong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_UpdateSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_UpdateSoLuong::Error occured.", ex);
            }
        }

        public DataTable XemIn(Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_XemIn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_XemIn::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoNam(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBi_DanhSachTheoNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBi_DanhSachTheoNam::Error occured.", ex);
            }
        }
    

        // giá trị hạn mức
        public DataTable DanhSachGiaTri(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("HanMucDauTu_GiaTriDuKien_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("HanMucDauTu_GiaTriDuKien_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ThemNhomTS()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_GiaTriDuKien_ThemNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_GiaTriDuKien_ThemNhomTS::Error occured.", ex);
            }
        }

        public DataTable ThemDonGia(Int32 id, Double DonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_GiaTriDuKien_ThemDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_GiaTriDuKien_ThemDonGia::Error occured.", ex);
            }
        }

        public DataTable ThemCanCu(Int32 id, String CanCu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CanCu",
                    Value = CanCu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_GiaTriDuKien_ThemCanCu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_GiaTriDuKien_ThemCanCu::Error occured.", ex);
            }
        }

        public DataTable NoiDung_DanhSach(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_NoiDung_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_NoiDung_DanhSach::Error occured.", ex);
            }
        }

        public DataTable NoiDung_DanhSachBHLD(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_NoiDung_DanhSachBHLD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_NoiDung_DanhSachBHLD::Error occured.", ex);
            }
        }

        public DataTable NoiDung_DanhSachDTM(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_NoiDung_DanhSachDTM", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_NoiDung_DanhSachDTM::Error occured.", ex);
            }
        }

        public DataTable NoiDung_DanhSachCNTT(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_NoiDung_DanhSachCNTT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_NoiDung_DanhSachCNTT::Error occured.", ex);
            }
        }
    

        public DataTable NoiDung_Xoa(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTu_NoiDung_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTu_NoiDung_Xoa::Error occured.", ex);
            }
        }
    
    
	}
}
