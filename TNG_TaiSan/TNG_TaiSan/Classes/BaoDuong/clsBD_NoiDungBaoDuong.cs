using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsBD_NoiDungBaoDuong : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlInt32 m_iID;
        private SqlString m_sMoTa, m_sTenCongViec;
        #endregion

        public clsBD_NoiDungBaoDuong()
        {
            // Nothing for now.
        }

        public DataTable Insert(String sTenCongViec, String sMoTa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenCongViec",
                    Value = sTenCongViec
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NoiDungBaoDuong_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NoiDungBaoDuong_Insert::Error occured.", ex);
            }
        }

        public DataTable Update(Int32 iID, String sTenCongViec, String sMoTa)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenCongViec",
                    Value = sTenCongViec
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMoTa",
                    Value = sMoTa
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NoiDungBaoDuong_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NoiDungBaoDuong_Update::Error occured.", ex);
            }
        }

        public DataTable Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NoiDungBaoDuong_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NoiDungBaoDuong_Delete::Error occured.", ex);
            }
        }

        public DataTable SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NoiDungBaoDuong_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NoiDungBaoDuong_SelectOne::Error occured.", ex);
            }
        }
    
        public DataTable SelectAll()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_NoiDungBaoDuong_SelectAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_NoiDungBaoDuong_SelectAll::Error occured.", ex);
            }
        }
    

        #region Class Property Declarations
        public SqlInt32 iID
        {
            get
            {
                return m_iID;
            }
            set
            {
                SqlInt32 iIDTmp = (SqlInt32)value;
                if (iIDTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID", "iID can't be NULL");
                }
                m_iID = value;
            }
        }


        public SqlString sTenCongViec
        {
            get
            {
                return m_sTenCongViec;
            }
            set
            {
                m_sTenCongViec = value;
            }
        }


        public SqlString sMoTa
        {
            get
            {
                return m_sMoTa;
            }
            set
            {
                m_sMoTa = value;
            }
        }
        #endregion
	}
}
