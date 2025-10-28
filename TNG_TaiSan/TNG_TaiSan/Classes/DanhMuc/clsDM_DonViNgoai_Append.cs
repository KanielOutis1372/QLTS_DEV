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
    public partial class clsDM_DonViNgoai : clsDBInteractionTaiSan
    {
        public DataTable DonViNgoai_GetAll()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_DonViNgoai_GetAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_DonViNgoai_GetAll::Error occured.", ex);
            }
        }
    }
}
