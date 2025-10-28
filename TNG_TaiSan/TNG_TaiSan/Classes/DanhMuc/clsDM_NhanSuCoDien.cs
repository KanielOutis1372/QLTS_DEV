using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsDM_NhanSuCoDien : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bIsHoatDong;
        private SqlInt32 m_iID;
        private SqlString m_sSDT, m_sHoTen, m_sMaNS, m_sMaChiNhanh;
        #endregion


        public clsDM_NhanSuCoDien()
        {
            // Nothing for now.
        }

        public override DataTable SelectAll()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_NhanSuCoDien_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DM_NhanSuCoDien");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                if (m_bMainConnectionIsCreatedLocal)
                {
                    // Open connection.
                    m_scoMainConnection.Open();
                }
                else
                {
                    if (m_cpMainConnectionProvider.bIsTransactionPending)
                    {
                        scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
                    }
                }

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DM_NhanSuCoDien_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_NhanSuCoDien::SelectAll::Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    // Close connection.
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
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


        public SqlString sMaNS
        {
            get
            {
                return m_sMaNS;
            }
            set
            {
                m_sMaNS = value;
            }
        }


        public SqlString sHoTen
        {
            get
            {
                return m_sHoTen;
            }
            set
            {
                m_sHoTen = value;
            }
        }


        public SqlString sMaChiNhanh
        {
            get
            {
                return m_sMaChiNhanh;
            }
            set
            {
                m_sMaChiNhanh = value;
            }
        }


        public SqlString sSDT
        {
            get
            {
                return m_sSDT;
            }
            set
            {
                m_sSDT = value;
            }
        }


        public SqlBoolean bIsHoatDong
        {
            get
            {
                return m_bIsHoatDong;
            }
            set
            {
                m_bIsHoatDong = value;
            }
        }
        #endregion
	}
}
