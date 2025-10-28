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
    public partial class clsDM_LoaiTaiSan : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlInt32 m_iID_LoaiTaiSan;
        private SqlString m_sMaLoai, m_sTenLoai;
        #endregion


        public clsDM_LoaiTaiSan()
        {
            // Nothing for now.
        }


        //public override bool Insert()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_DM_LoaiTaiSan_Insert]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenLoai", SqlDbType.NVarChar, 150, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenLoai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaLoai", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaLoai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Open connection.
        //            m_scoMainConnection.Open();
        //        }
        //        else
        //        {
        //            if (m_cpMainConnectionProvider.bIsTransactionPending)
        //            {
        //                scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
        //            }
        //        }

        //        // Execute query.
        //        scmCmdToExecute.ExecuteNonQuery();
        //        m_iID_LoaiTaiSan = (SqlInt32)scmCmdToExecute.Parameters["@iID_LoaiTaiSan"].Value;
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_DM_LoaiTaiSan_Insert' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDM_LoaiTaiSan::Insert::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Close connection.
        //            m_scoMainConnection.Close();
        //        }
        //        scmCmdToExecute.Dispose();
        //    }
        //}


        //public override bool Update()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_DM_LoaiTaiSan_Update]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenLoai", SqlDbType.NVarChar, 150, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenLoai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaLoai", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaLoai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Open connection.
        //            m_scoMainConnection.Open();
        //        }
        //        else
        //        {
        //            if (m_cpMainConnectionProvider.bIsTransactionPending)
        //            {
        //                scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
        //            }
        //        }

        //        // Execute query.
        //        scmCmdToExecute.ExecuteNonQuery();
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_DM_LoaiTaiSan_Update' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDM_LoaiTaiSan::Update::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Close connection.
        //            m_scoMainConnection.Close();
        //        }
        //        scmCmdToExecute.Dispose();
        //    }
        //}


        //public override bool Delete()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_DM_LoaiTaiSan_Delete]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Open connection.
        //            m_scoMainConnection.Open();
        //        }
        //        else
        //        {
        //            if (m_cpMainConnectionProvider.bIsTransactionPending)
        //            {
        //                scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
        //            }
        //        }

        //        // Execute query.
        //        scmCmdToExecute.ExecuteNonQuery();
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_DM_LoaiTaiSan_Delete' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDM_LoaiTaiSan::Delete::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Close connection.
        //            m_scoMainConnection.Close();
        //        }
        //        scmCmdToExecute.Dispose();
        //    }
        //}


        //public override DataTable SelectOne()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_DM_LoaiTaiSan_SelectOne]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("DM_LoaiTaiSan");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Open connection.
        //            m_scoMainConnection.Open();
        //        }
        //        else
        //        {
        //            if (m_cpMainConnectionProvider.bIsTransactionPending)
        //            {
        //                scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
        //            }
        //        }

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_DM_LoaiTaiSan_SelectOne' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        if (dtToReturn.Rows.Count > 0)
        //        {
        //            m_iID_LoaiTaiSan = (Int32)dtToReturn.Rows[0]["ID_LoaiTaiSan"];
        //            m_sTenLoai = (string)dtToReturn.Rows[0]["TenLoai"];
        //            m_sMaLoai = (string)dtToReturn.Rows[0]["MaLoai"];
        //        }
        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDM_LoaiTaiSan::SelectOne::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Close connection.
        //            m_scoMainConnection.Close();
        //        }
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}


        //public override DataTable SelectAll()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_DM_LoaiTaiSan_SelectAll]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("DM_LoaiTaiSan");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Open connection.
        //            m_scoMainConnection.Open();
        //        }
        //        else
        //        {
        //            if (m_cpMainConnectionProvider.bIsTransactionPending)
        //            {
        //                scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
        //            }
        //        }

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_DM_LoaiTaiSan_SelectAll' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDM_LoaiTaiSan::SelectAll::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        if (m_bMainConnectionIsCreatedLocal)
        //        {
        //            // Close connection.
        //            m_scoMainConnection.Close();
        //        }
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}


        #region Class Property Declarations
        public SqlInt32 iID_LoaiTaiSan
        {
            get
            {
                return m_iID_LoaiTaiSan;
            }
            set
            {
                SqlInt32 iID_LoaiTaiSanTmp = (SqlInt32)value;
                if (iID_LoaiTaiSanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_LoaiTaiSan", "iID_LoaiTaiSan can't be NULL");
                }
                m_iID_LoaiTaiSan = value;
            }
        }


        public SqlString sTenLoai
        {
            get
            {
                return m_sTenLoai;
            }
            set
            {
                SqlString sTenLoaiTmp = (SqlString)value;
                if (sTenLoaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTenLoai", "sTenLoai can't be NULL");
                }
                m_sTenLoai = value;
            }
        }


        public SqlString sMaLoai
        {
            get
            {
                return m_sMaLoai;
            }
            set
            {
                SqlString sMaLoaiTmp = (SqlString)value;
                if (sMaLoaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sMaLoai", "sMaLoai can't be NULL");
                }
                m_sMaLoai = value;
            }
        }
        #endregion
    }
}
