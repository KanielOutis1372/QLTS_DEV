using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDinhMucChuyenMay : clsDBInteractionTaiSan
	{
        // định mức chuyền may
        public DataTable UpdateSoChuyen(Int32 id, Int32 SoChuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoChuyen",
                    Value = SoChuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_UpdateSoChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_UpdateSoChuyen::Error occured.", ex);
            }
        }

        public DataTable Update_LDCongNghe(Int32 id, Double LaoDongCongNghe)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LaoDongCongNghe",
                    Value = LaoDongCongNghe
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_LDCongNghe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_LDCongNghe::Error occured.", ex);
            }
        }

        public DataTable Update_LDChuanBi(Int32 id, Double LaoDongChuanBi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LaoDongChuanBi",
                    Value = LaoDongChuanBi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_LDChuanBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_LDChuanBi::Error occured.", ex);
            }
        }

        public DataTable Update_LDPhuTro(Int32 id, Double LaoDongPhuTro)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LaoDongPhuTro",
                    Value = LaoDongPhuTro
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_LDPhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_LDPhuTro::Error occured.", ex);
            }
        }

        public DataTable Update_LaoDong_NVQL(Int32 id, Double LaoDong_NVQL)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LaoDong_NVQL",
                    Value = LaoDong_NVQL
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_LaoDong_NVQL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_LaoDong_NVQL::Error occured.", ex);
            }
        }

        public DataTable Update_TongLaoDong(Int32 id, Double TongLaoDong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TongLaoDong",
                    Value = TongLaoDong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_TongLaoDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_TongLaoDong::Error occured.", ex);
            }
        }


        public DataTable Update_SoThietBi_1Chuyen(Int32 id, Double SoThietBi_1Chuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoThietBi_1Chuyen",
                    Value = SoThietBi_1Chuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_SoThietBi_1Chuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_SoThietBi_1Chuyen::Error occured.", ex);
            }
        }

        public DataTable Update_SoThietBiPhuTro_1Chuyen(Int32 id, Int32 SoThietBiPhuTro_1Chuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoThietBiPhuTro_1Chuyen",
                    Value = SoThietBiPhuTro_1Chuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_SoThietBiPhuTro_1Chuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_SoThietBiPhuTro_1Chuyen::Error occured.", ex);
            }
        }
    

        public DataTable Update_SoThietBiMay_1Chuyen(Int32 id, Double SoThietBiMay_1Chuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoThietBiMay_1Chuyen",
                    Value = SoThietBiMay_1Chuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_SoThietBiMay_1Chuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_SoThietBiMay_1Chuyen::Error occured.", ex);
            }
        }

        public DataTable Update_SoThietBiChuanBi_1Chuyen(Int32 id, Double SoThietBiChuanBi_1Chuyen)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoThietBiChuanBi_1Chuyen",
                    Value = SoThietBiChuanBi_1Chuyen
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_SoThietBiChuanBi_1Chuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_SoThietBiChuanBi_1Chuyen::Error occured.", ex);
            }
        }

        public DataTable Update_isView(Int32 id, Boolean isView)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isView",
                    Value = isView
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_Update_isView", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_Update_isView::Error occured.", ex);
            }
        }

        public DataTable UpdateDuLieu(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_UpdateDuLieu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_UpdateDuLieu::Error occured.", ex);
            }
        }

        public DataTable DanhSach_ChiTiet(Int32 idLanDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanDinhMuc",
                    Value = idLanDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DinhMucChuyenMay_ThemMoi(Int32 Nam, Int32 idLan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLan",
                    Value = idLan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucChuyenMay_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucChuyenMay_ThemMoi::Error occured.", ex);
            }
        }
    

        // lần định mức

        public DataTable DanhSachLanDinhMuc(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanDinhMuc_DanhSachLanDinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanDinhMuc_DanhSachLanDinhMuc::Error occured.", ex);
            }
        }

        public DataTable LanDinhMuc_Insert(Int32 Nam, String TenLanDinhMuc, String NguoiLap, DateTime NgayLap, Int32 iddTrangThai, Int32 idLanCanDoiTruoc, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenLanDinhMuc",
                    Value = TenLanDinhMuc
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
                    ParameterName = "@iddTrangThai",
                    Value = iddTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoiTruoc",
                    Value = idLanCanDoiTruoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanDinhMuc_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanDinhMuc_Insert::Error occured.", ex);
            }
        }

        public DataTable LanDinhMuc_Update_TonTai(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanDinhMuc_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanDinhMuc_Update_TonTai::Error occured.", ex);
            }
        }

        public DataTable LanDinhMuc_SelectOne(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanDinhMuc_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanDinhMuc_SelectOne::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LanDinhMuc_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LanDinhMuc_CapNhatTrangThai::Error occured.", ex);
            }
        }
    
	}
}
