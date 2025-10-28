using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.KeHoach
{
    class clsKeHoachDieuChuyen : clsDBInteractionTaiSan
    {
        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spKeHoachDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKeHoachDieuChuyen::Error occured.", ex);
            }
        }
    }
}
