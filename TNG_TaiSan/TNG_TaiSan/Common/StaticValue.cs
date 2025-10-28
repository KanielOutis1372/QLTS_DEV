using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace TNG_TaiSan 
{
    public   class StaticValue
    {
        public   string m_scoMainConnection = "";
        public   SqlConnection GetConnection()
        {
            var con = new SqlConnection(m_scoMainConnection);
            return con;
        }
    }
}
