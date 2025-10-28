using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public class clsDien_KiemTraBA_ChiTiet : clsDBInteractionQLTS
    {
        #region Class Member Declarations
        private SqlDecimal m_dcCongSuatTT_KVA, m_dcHeSo, m_dcTyLe, m_dcCongSuatTT_KW;
        private SqlInt32 m_iID_KiemTra, m_iID_TramBA;
        #endregion


        public clsDien_KiemTraBA_ChiTiet()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuatTT_KW", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 8, 3, "", DataRowVersion.Proposed, m_dcCongSuatTT_KW));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuatTT_KVA", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 8, 3, "", DataRowVersion.Proposed, m_dcCongSuatTT_KVA));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcHeSo", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 4, 3, "", DataRowVersion.Proposed, m_dcHeSo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcTyLe", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 5, 4, "", DataRowVersion.Proposed, m_dcTyLe));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TramBA", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TramBA));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuatTT_KW", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 8, 3, "", DataRowVersion.Proposed, m_dcCongSuatTT_KW));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuatTT_KVA", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 8, 3, "", DataRowVersion.Proposed, m_dcCongSuatTT_KVA));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcHeSo", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 4, 3, "", DataRowVersion.Proposed, m_dcHeSo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcTyLe", SqlDbType.Decimal, 5, ParameterDirection.Input, false, 5, 4, "", DataRowVersion.Proposed, m_dcTyLe));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::Delete::Error occured.", ex);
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


        public bool DeleteWID_KiemTraLogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_DeleteWID_KiemTraLogic]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_DeleteWID_KiemTraLogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::DeleteWID_KiemTraLogic::Error occured.", ex);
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


        public bool DeleteWID_TramBALogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_DeleteWID_TramBALogic]";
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_DeleteWID_TramBALogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::DeleteWID_TramBALogic::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Dien_KiemTraBA_ChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_KiemTra = (Int32)dtToReturn.Rows[0]["ID_KiemTra"];
                    m_iID_TramBA = (Int32)dtToReturn.Rows[0]["ID_TramBA"];
                    m_dcCongSuatTT_KW = (Decimal)dtToReturn.Rows[0]["CongSuatTT_KW"];
                    m_dcCongSuatTT_KVA = (Decimal)dtToReturn.Rows[0]["CongSuatTT_KVA"];
                    m_dcHeSo = (Decimal)dtToReturn.Rows[0]["HeSo"];
                    m_dcTyLe = (Decimal)dtToReturn.Rows[0]["TyLe"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_ChiTiet_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Dien_KiemTraBA_ChiTiet");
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_ChiTiet_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA_ChiTiet::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_KiemTra
        {
            get
            {
                return m_iID_KiemTra;
            }
            set
            {
                SqlInt32 iID_KiemTraTmp = (SqlInt32)value;
                if (iID_KiemTraTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_KiemTra", "iID_KiemTra can't be NULL");
                }
                m_iID_KiemTra = value;
            }
        }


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


        public SqlDecimal dcCongSuatTT_KW
        {
            get
            {
                return m_dcCongSuatTT_KW;
            }
            set
            {
                SqlDecimal dcCongSuatTT_KWTmp = (SqlDecimal)value;
                if (dcCongSuatTT_KWTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("dcCongSuatTT_KW", "dcCongSuatTT_KW can't be NULL");
                }
                m_dcCongSuatTT_KW = value;
            }
        }


        public SqlDecimal dcCongSuatTT_KVA
        {
            get
            {
                return m_dcCongSuatTT_KVA;
            }
            set
            {
                SqlDecimal dcCongSuatTT_KVATmp = (SqlDecimal)value;
                if (dcCongSuatTT_KVATmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("dcCongSuatTT_KVA", "dcCongSuatTT_KVA can't be NULL");
                }
                m_dcCongSuatTT_KVA = value;
            }
        }


        public SqlDecimal dcHeSo
        {
            get
            {
                return m_dcHeSo;
            }
            set
            {
                SqlDecimal dcHeSoTmp = (SqlDecimal)value;
                if (dcHeSoTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("dcHeSo", "dcHeSo can't be NULL");
                }
                m_dcHeSo = value;
            }
        }


        public SqlDecimal dcTyLe
        {
            get
            {
                return m_dcTyLe;
            }
            set
            {
                SqlDecimal dcTyLeTmp = (SqlDecimal)value;
                if (dcTyLeTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("dcTyLe", "dcTyLe can't be NULL");
                }
                m_dcTyLe = value;
            }
        }
        #endregion
    }
}
