using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_DoiTacThucHien : clsDBInteractionTaiSan
	{
        public DataTable DanhSachDoiTac(Int32 iID_LichBaoDuong_ChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LichBaoDuong_ChiTiet",
                    Value = iID_LichBaoDuong_ChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_DoiTacThucHien_DanhSachDoiTac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_DoiTacThucHien_DanhSachDoiTac::Error occured.", ex);
            }
        }
	}
}
