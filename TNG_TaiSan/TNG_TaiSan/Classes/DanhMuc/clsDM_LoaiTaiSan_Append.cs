using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsDM_LoaiTaiSan : clsDBInteractionTaiSan
    {
        public DataTable PhuTung_VatTuKhac()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiTaiSan_PhuTung_VatTuKhac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiTaiSan_PhuTung_VatTuKhac::Error occured.", ex);
            }
        }

        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiTaiSan_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiTaiSan_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DMKeToanTaiSan_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DMKeToanTaiSan_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DMKeToanTaiSan_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ThemSua(Int32 ID_LoaiTaiSan, String TenLoai, String MaLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = ID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenLoai",
                    Value = TenLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaLoai",
                    Value = MaLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiTaiSan_ThemSua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiTaiSan_ThemSua::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 ID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = ID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_LoaiTaiSan_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_LoaiTaiSan_Xoa::Error occured.", ex);
            }
        }
    }
}
