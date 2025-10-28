using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;
namespace TNG_TaiSan
{
    public class clsDT_GoiThau_Append : clsDBInteractionTaiSan
	{
        public DataTable DanhSachTheoNam(Int32 nam, Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_GoiThau_DanhSachTheoNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_GoiThau_DanhSachTheoNam::Error occured.", ex);
            }
        }

        public DataTable DanhSachTienLuongKeHoach(Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("sp_DT_GoiThau_TienLuongKeHoach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("sp_DT_GoiThau_TienLuongKeHoach::Error occured.", ex);
            }
        }
        public DataTable TienLuongTheoNhom(int idGoiThau, int idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idGoiThau",
                    Value = idGoiThau
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_GoiThau_TienLuongTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_GoiThau_TienLuongTheoNhom::Error occured.", ex);
            }
        }

        public DataTable DS_ChungLoai(int iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DS_ChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DS_ChungLoai::Error occured.", ex);
            }
        }

        public DataTable Select_WID_ChungLoaiTS(int iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_Select_WID_ChungLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Select_WID_ChungLoaiTS::Error occured.", ex);
            }
        }

        public DataTable Delete_WidChungLoaiTaiSan(int idChungLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoaiTaiSan",
                    Value = idChungLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_TienLuong_Delete_WidChungLoaiTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_TienLuong_Delete_WidChungLoaiTaiSan::Error occured.", ex);
            }
        }

        public DataTable KetQuaLuaChonChaoGia(int idGoiThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idGoiThau",
                    Value = idGoiThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_KetQuaLuaChonChaoGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_KetQuaLuaChonChaoGia::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_GoiThau_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_GoiThau_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable LuuDonGiaDauThau_DuyetXong(Int32 idGoiThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idGoiThau",
                    Value = idGoiThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prLuuDonGiaDauThau_DuyetXong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prLuuDonGiaDauThau_DuyetXong::Error occured.", ex);
            }
        }

        public DataTable HuyDonGiaDauThau_DuyetXong(Int32 idGoiThau)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idGoiThau",
                    Value = idGoiThau
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prHuyDonGiaDauThau_DuyetXong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prHuyDonGiaDauThau_DuyetXong::Error occured.", ex);
            }
        }
	}
}
