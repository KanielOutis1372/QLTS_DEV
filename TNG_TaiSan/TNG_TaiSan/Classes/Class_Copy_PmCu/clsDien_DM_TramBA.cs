using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsDien_DM_TramBA : clsDBInteractionQLTS
    {
        #region Class Member Declarations
        private SqlBoolean m_bTinhTrangTonTai;
        private SqlDecimal m_dcCongSuat;
        private SqlInt32 m_iID_TramBA;
        private SqlString m_sDienAp, m_sSoMay, m_sViTri;
        private SqlDateTime m_daNgaySuDung;
        #endregion


        public clsDien_DM_TramBA()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_DM_TramBA_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoMay", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoMay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sViTri", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sViTri));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sDienAp", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sDienAp));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuat", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 6, 2, "", DataRowVersion.Proposed, m_dcCongSuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySuDung", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTinhTrangTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTinhTrangTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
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
                scmCmdToExecute.ExecuteNonQuery();
                m_iID_TramBA = (SqlInt32)scmCmdToExecute.Parameters["@iID_TramBA"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Dien_DM_TramBA_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_DM_TramBA::Insert::Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    // Close connection.
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
            }
        }


        public override bool Update()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_DM_TramBA_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoMay", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoMay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sViTri", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sViTri));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sDienAp", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sDienAp));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuat", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 6, 2, "", DataRowVersion.Proposed, m_dcCongSuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySuDung", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTinhTrangTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTinhTrangTonTai));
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
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Dien_DM_TramBA_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_DM_TramBA::Update::Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    // Close connection.
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
            }
        }


        public override bool Delete()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_DM_TramBA_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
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
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Dien_DM_TramBA_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_DM_TramBA::Delete::Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    // Close connection.
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
            }
        }


        public override DataTable SelectOne()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_DM_TramBA_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Dien_DM_TramBA");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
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
                    throw new Exception("Stored Procedure 'pr_Dien_DM_TramBA_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_TramBA = (Int32)dtToReturn.Rows[0]["ID_TramBA"];
                    m_sSoMay = (string)dtToReturn.Rows[0]["SoMay"];
                    m_sViTri = (string)dtToReturn.Rows[0]["ViTri"];
                    m_sDienAp = (string)dtToReturn.Rows[0]["DienAp"];
                    m_dcCongSuat = (Decimal)dtToReturn.Rows[0]["CongSuat"];
                    m_daNgaySuDung = (DateTime)dtToReturn.Rows[0]["NgaySuDung"];
                    m_bTinhTrangTonTai = (bool)dtToReturn.Rows[0]["TinhTrangTonTai"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_DM_TramBA::SelectOne::Error occured.", ex);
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


        public override DataTable SelectAll()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_DM_TramBA_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Dien_DM_TramBA");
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
                    throw new Exception("Stored Procedure 'pr_Dien_DM_TramBA_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_DM_TramBA::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_TramBA
        {
            get
            {
                return m_iID_TramBA;
            }
            set
            {
                SqlInt32 iID_TramBATmp = (SqlInt32)value;
                if (iID_TramBATmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_TramBA", "iID_TramBA can't be NULL");
                }
                m_iID_TramBA = value;
            }
        }


        public SqlString sSoMay
        {
            get
            {
                return m_sSoMay;
            }
            set
            {
                SqlString sSoMayTmp = (SqlString)value;
                if (sSoMayTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sSoMay", "sSoMay can't be NULL");
                }
                m_sSoMay = value;
            }
        }


        public SqlString sViTri
        {
            get
            {
                return m_sViTri;
            }
            set
            {
                SqlString sViTriTmp = (SqlString)value;
                if (sViTriTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sViTri", "sViTri can't be NULL");
                }
                m_sViTri = value;
            }
        }


        public SqlString sDienAp
        {
            get
            {
                return m_sDienAp;
            }
            set
            {
                SqlString sDienApTmp = (SqlString)value;
                if (sDienApTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sDienAp", "sDienAp can't be NULL");
                }
                m_sDienAp = value;
            }
        }


        public SqlDecimal dcCongSuat
        {
            get
            {
                return m_dcCongSuat;
            }
            set
            {
                SqlDecimal dcCongSuatTmp = (SqlDecimal)value;
                if (dcCongSuatTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("dcCongSuat", "dcCongSuat can't be NULL");
                }
                m_dcCongSuat = value;
            }
        }


        public SqlDateTime daNgaySuDung
        {
            get
            {
                return m_daNgaySuDung;
            }
            set
            {
                SqlDateTime daNgaySuDungTmp = (SqlDateTime)value;
                if (daNgaySuDungTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgaySuDung", "daNgaySuDung can't be NULL");
                }
                m_daNgaySuDung = value;
            }
        }


        public SqlBoolean bTinhTrangTonTai
        {
            get
            {
                return m_bTinhTrangTonTai;
            }
            set
            {
                SqlBoolean bTinhTrangTonTaiTmp = (SqlBoolean)value;
                if (bTinhTrangTonTaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("bTinhTrangTonTai", "bTinhTrangTonTai can't be NULL");
                }
                m_bTinhTrangTonTai = value;
            }
        }
        #endregion
    }
}
