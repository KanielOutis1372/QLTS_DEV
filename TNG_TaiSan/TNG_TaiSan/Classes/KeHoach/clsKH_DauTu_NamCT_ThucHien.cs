using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
	public partial class clsKH_DauTu_NamCT_ThucHien :   clsDBInteractionTaiSan
	{
		#region Class Member Declarations
			private SqlDouble		m_fSL_Thang8, m_fSL_Thang7, m_fSL_Thang6, m_fSL_Thang11, m_fSL_Thang10, m_fSL_Thang9, m_fSL_Thang12, m_fSL_Thang1, m_fSL_Thang5, m_fSL_Thang2, m_fSL_Thang4, m_fSL_Thang3;
			private SqlInt32		m_iID, m_iIdChiTiet, m_iIdChiTietOld;
		#endregion


		public clsKH_DauTu_NamCT_ThucHien()
		{
			// Nothing for now.
		}


		public override bool Insert()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_Insert]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTiet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTiet));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang1", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang1));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang2", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang2));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang3", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang3));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang4", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang4));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang5", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang5));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang6", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang6));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang7", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang7));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang8", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang8));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang9", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang9));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang10", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang10));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang11", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang11));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang12", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang12));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				scmCmdToExecute.ExecuteNonQuery();
				m_iID = (SqlInt32)scmCmdToExecute.Parameters["@iID"].Value;
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_Insert' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::Insert::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
			}
		}


		public override bool Update()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_Update]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTiet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTiet));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang1", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang1));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang2", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang2));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang3", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang3));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang4", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang4));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang5", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang5));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang6", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang6));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang7", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang7));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang8", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang8));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang9", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang9));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang10", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang10));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang11", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang11));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@fSL_Thang12", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSL_Thang12));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				scmCmdToExecute.ExecuteNonQuery();
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_Update' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::Update::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
			}
		}


		public bool UpdateAllWidChiTietLogic()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_UpdateAllWidChiTietLogic]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTiet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTiet));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTietOld", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTietOld));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				scmCmdToExecute.ExecuteNonQuery();
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_UpdateAllWidChiTietLogic' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::UpdateAllWidChiTietLogic::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
			}
		}


		public override bool Delete()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_Delete]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				scmCmdToExecute.ExecuteNonQuery();
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_Delete' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::Delete::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
			}
		}


		public override DataTable SelectOne()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_SelectOne]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("KH_DauTu_NamCT_ThucHien");
			SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				sdaAdapter.Fill(dtToReturn);
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_SelectOne' reported the ErrorCode: " + m_iErrorCode);
				}

				if(dtToReturn.Rows.Count > 0)
				{
					m_iID = (Int32)dtToReturn.Rows[0]["ID"];
					m_iIdChiTiet = (Int32)dtToReturn.Rows[0]["idChiTiet"];
					m_fSL_Thang1 = dtToReturn.Rows[0]["SL_Thang1"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang1"];
					m_fSL_Thang2 = dtToReturn.Rows[0]["SL_Thang2"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang2"];
					m_fSL_Thang3 = dtToReturn.Rows[0]["SL_Thang3"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang3"];
					m_fSL_Thang4 = dtToReturn.Rows[0]["SL_Thang4"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang4"];
					m_fSL_Thang5 = dtToReturn.Rows[0]["SL_Thang5"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang5"];
					m_fSL_Thang6 = dtToReturn.Rows[0]["SL_Thang6"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang6"];
					m_fSL_Thang7 = dtToReturn.Rows[0]["SL_Thang7"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang7"];
					m_fSL_Thang8 = dtToReturn.Rows[0]["SL_Thang8"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang8"];
					m_fSL_Thang9 = dtToReturn.Rows[0]["SL_Thang9"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang9"];
					m_fSL_Thang10 = dtToReturn.Rows[0]["SL_Thang10"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang10"];
					m_fSL_Thang11 = dtToReturn.Rows[0]["SL_Thang11"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang11"];
					m_fSL_Thang12 = dtToReturn.Rows[0]["SL_Thang12"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SL_Thang12"];
				}
				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::SelectOne::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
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
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_SelectAll]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("KH_DauTu_NamCT_ThucHien");
			SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				sdaAdapter.Fill(dtToReturn);
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_SelectAll' reported the ErrorCode: " + m_iErrorCode);
				}

				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::SelectAll::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
				sdaAdapter.Dispose();
			}
		}


		public DataTable SelectAllWidChiTietLogic()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_NamCT_ThucHien_SelectAllWidChiTietLogic]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("KH_DauTu_NamCT_ThucHien");
			SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTiet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTiet));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				sdaAdapter.Fill(dtToReturn);
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_KH_DauTu_NamCT_ThucHien_SelectAllWidChiTietLogic' reported the ErrorCode: " + m_iErrorCode);
				}

				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsKH_DauTu_NamCT_ThucHien::SelectAllWidChiTietLogic::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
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
				if(iIDTmp.IsNull)
				{
					throw new ArgumentOutOfRangeException("iID", "iID can't be NULL");
				}
				m_iID = value;
			}
		}


		public SqlInt32 iIdChiTiet
		{
			get
			{
				return m_iIdChiTiet;
			}
			set
			{
				SqlInt32 iIdChiTietTmp = (SqlInt32)value;
				if(iIdChiTietTmp.IsNull)
				{
					throw new ArgumentOutOfRangeException("iIdChiTiet", "iIdChiTiet can't be NULL");
				}
				m_iIdChiTiet = value;
			}
		}
		public SqlInt32 iIdChiTietOld
		{
			get
			{
				return m_iIdChiTietOld;
			}
			set
			{
				SqlInt32 iIdChiTietOldTmp = (SqlInt32)value;
				if(iIdChiTietOldTmp.IsNull)
				{
					throw new ArgumentOutOfRangeException("iIdChiTietOld", "iIdChiTietOld can't be NULL");
				}
				m_iIdChiTietOld = value;
			}
		}


		public SqlDouble fSL_Thang1
		{
			get
			{
				return m_fSL_Thang1;
			}
			set
			{
				m_fSL_Thang1 = value;
			}
		}


		public SqlDouble fSL_Thang2
		{
			get
			{
				return m_fSL_Thang2;
			}
			set
			{
				m_fSL_Thang2 = value;
			}
		}


		public SqlDouble fSL_Thang3
		{
			get
			{
				return m_fSL_Thang3;
			}
			set
			{
				m_fSL_Thang3 = value;
			}
		}


		public SqlDouble fSL_Thang4
		{
			get
			{
				return m_fSL_Thang4;
			}
			set
			{
				m_fSL_Thang4 = value;
			}
		}


		public SqlDouble fSL_Thang5
		{
			get
			{
				return m_fSL_Thang5;
			}
			set
			{
				m_fSL_Thang5 = value;
			}
		}


		public SqlDouble fSL_Thang6
		{
			get
			{
				return m_fSL_Thang6;
			}
			set
			{
				m_fSL_Thang6 = value;
			}
		}


		public SqlDouble fSL_Thang7
		{
			get
			{
				return m_fSL_Thang7;
			}
			set
			{
				m_fSL_Thang7 = value;
			}
		}


		public SqlDouble fSL_Thang8
		{
			get
			{
				return m_fSL_Thang8;
			}
			set
			{
				m_fSL_Thang8 = value;
			}
		}


		public SqlDouble fSL_Thang9
		{
			get
			{
				return m_fSL_Thang9;
			}
			set
			{
				m_fSL_Thang9 = value;
			}
		}


		public SqlDouble fSL_Thang10
		{
			get
			{
				return m_fSL_Thang10;
			}
			set
			{
				m_fSL_Thang10 = value;
			}
		}


		public SqlDouble fSL_Thang11
		{
			get
			{
				return m_fSL_Thang11;
			}
			set
			{
				m_fSL_Thang11 = value;
			}
		}


		public SqlDouble fSL_Thang12
		{
			get
			{
				return m_fSL_Thang12;
			}
			set
			{
				m_fSL_Thang12 = value;
			}
		}
		#endregion
	}
}
