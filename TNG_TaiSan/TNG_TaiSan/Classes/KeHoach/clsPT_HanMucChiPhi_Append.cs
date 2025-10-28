using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan.Classes
{
    public partial class clsPT_HanMucChiPhi : clsDBInteractionTaiSan
	{
        public DataTable DanhSachHanMuc(Int32 iNam, Int32 iThang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_DanhSachHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_DanhSachHanMuc::Error occured.", ex);
            }
        }
        public DataTable DanhSachToTrinhTheoHanMuc(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucChiPhi_ToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucChiPhi_ToTrinh::Error occured.", ex);
            }
        }

        public DataTable DanhSachDonHangTheoHanMuc(Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucChiPhi_DonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucChiPhi_DonHang::Error occured.", ex);
            }
        }

        public DataTable HanMucChiPhi_PhuTung(Int32 iNam, Int32 iThang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_PhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_PhuTung::Error occured.", ex);
            }
        }

        public DataTable HanMucChiPhi_PhuTung_New2907(Int32 iNam, Int32 iThang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_PhuTung_New2907", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_PhuTung_New2907::Error occured.", ex);
            }
        }

        public DataTable HanMucChiPhi_PhuTung_byChiNhanh(Int32 iNam, Int32 iThang, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_PhuTung_byChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_PhuTung_byChiNhanh::Error occured.", ex);
            }
        }

        public DataTable HanMucChiPhi_ChiNhanh(Int32 iNam, Int32 iThang, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_ChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_ChiNhanh::Error occured.", ex);
            }
        }

        public DataTable UpdateDoanhSo(Int32 iThang, Int32 iNam, String sMaChiNhanh, Decimal tigiaDoLa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tigiaDoLa",
                    Value = tigiaDoLa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucChiPhi_UpdateDoanhSo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucChiPhi_UpdateDoanhSo::Error occured.", ex);
            }
        }

        public DataTable UpdateHanMuc(Int32 iThang, Int32 iNam, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucChiPhi_UpdateHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucChiPhi_UpdateHanMuc::Error occured.", ex);
            }
        }

        public DataTable CheckTonTai(Int32 iThang, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PT_HanMucChiPhi_CheckTonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PT_HanMucChiPhi_CheckTonTai::Error occured.", ex);
            }
        }

        public DataTable DS_ChiNhanhMay()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_DS_ChiNhanhMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_DS_ChiNhanhMay::Error occured.", ex);
            }
        }
	}
}
