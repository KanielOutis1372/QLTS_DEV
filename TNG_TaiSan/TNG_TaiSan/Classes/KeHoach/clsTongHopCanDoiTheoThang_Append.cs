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
    public class clsTongHopCanDoiTheoThang_Append : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(Int32 Nam, Int32 thang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_DanhSach::Error occured.", ex);
            }
        }

        public DataTable chiTiet(Int32 idTongHop)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTongHop",
                    Value = idTongHop
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThangCT_chiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThangCT_chiTiet::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThang_ThemMoi(Int32 Thang, Int32 Nam, Int32 idDinhMucChuyenMay, DateTime NgayLap, String NhanVienLap, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Thang",
                    Value = Thang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMucChuyenMay",
                    Value = idDinhMucChuyenMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLap",
                    Value = NgayLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVienLap",
                    Value = NhanVienLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThangCT_ThemMoi(Int32 idTongHop)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTongHop",
                    Value = idTongHop
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopCanDoiThangCT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopCanDoiThangCT::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThang_Xoa(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_Xoa::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThangCT_CapNhat(Int32 idTongHop)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTongHop",
                    Value = idTongHop
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThangCT_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThangCT_CapNhat::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThang_SelectOne(Int32 idTongHop)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTongHop",
                    Value = idTongHop
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_SelectOne::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable TongHopCanDoiThang_Update(Int32 id, DateTime ThoiGianTongHop)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianTongHop",
                    Value = ThoiGianTongHop
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongHopCanDoiThang_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongHopCanDoiThang_Update::Error occured.", ex);
            }
        }
    
    
    }
}
