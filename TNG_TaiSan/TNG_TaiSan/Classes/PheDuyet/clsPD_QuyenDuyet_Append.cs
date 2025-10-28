using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.PheDuyet
{
    public class clsPD_QuyenDuyet_Append : clsDBInteractionTaiSan
    {
        public DataTable PD_QuyenDuyet_Update_HanMucDuyet(int iID, int iHanMucDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@HanMucDuyet",
                    Value = iHanMucDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_QuyenDuyet_Update_HanMucDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_QuyenDuyet_Update_HanMucDuyet::Error occured.", ex);
            }
        }

        public DataTable PD_QuyenDuyet_HanMucDuyet_ByUser(string sBangThongTin, string sMaChiNhanh, int iID_LoaiToTrinh, string sMaNhanVien, int iThuTuDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@BangThongTin",
                    Value = sBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiToTrinh",
                    Value = iID_LoaiToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaNhanVien",
                    Value = sMaNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThuTuDuyet",
                    Value = iThuTuDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_QuyenDuyet_HanMucDuyet_ByUser", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_QuyenDuyet_HanMucDuyet_ByUser::Error occured.", ex);
            }
        }
    }
}
