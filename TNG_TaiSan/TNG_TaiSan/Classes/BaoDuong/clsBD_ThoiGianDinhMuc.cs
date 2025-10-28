using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsBD_ThoiGianDinhMuc : clsDBInteractionTaiSan
	{
		#region Class Member Declarations
			private SqlInt32		m_iThoiGian_Thang, m_iThoiGian_Ngay, m_iThoiGian_Nam, m_iID, m_iID_NhomTaiSan;
			private SqlString		m_sNoiDung_BaoDuong;
		#endregion


		public clsBD_ThoiGianDinhMuc()
		{
			// Nothing for now.
		}

		public override bool Delete()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_BD_ThoiGianDinhMuc_Delete]";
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
					throw new Exception("Stored Procedure 'pr_BD_ThoiGianDinhMuc_Delete' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsBD_ThoiGianDinhMuc::Delete::Error occured.", ex);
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


		


		public override DataTable SelectAll()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_BD_ThoiGianDinhMuc_SelectAll]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("BD_ThoiGianDinhMuc");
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
					throw new Exception("Stored Procedure 'pr_BD_ThoiGianDinhMuc_SelectAll' reported the ErrorCode: " + m_iErrorCode);
				}

				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsBD_ThoiGianDinhMuc::SelectAll::Error occured.", ex);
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


		public SqlInt32 iID_NhomTaiSan
		{
			get
			{
				return m_iID_NhomTaiSan;
			}
			set
			{
				SqlInt32 iID_NhomTaiSanTmp = (SqlInt32)value;
				if(iID_NhomTaiSanTmp.IsNull)
				{
					throw new ArgumentOutOfRangeException("iID_NhomTaiSan", "iID_NhomTaiSan can't be NULL");
				}
				m_iID_NhomTaiSan = value;
			}
		}


		public SqlInt32 iThoiGian_Nam
		{
			get
			{
				return m_iThoiGian_Nam;
			}
			set
			{
				m_iThoiGian_Nam = value;
			}
		}


		public SqlInt32 iThoiGian_Thang
		{
			get
			{
				return m_iThoiGian_Thang;
			}
			set
			{
				m_iThoiGian_Thang = value;
			}
		}


		public SqlInt32 iThoiGian_Ngay
		{
			get
			{
				return m_iThoiGian_Ngay;
			}
			set
			{
				m_iThoiGian_Ngay = value;
			}
		}


		public SqlString sNoiDung_BaoDuong
		{
			get
			{
				return m_sNoiDung_BaoDuong;
			}
			set
			{
				m_sNoiDung_BaoDuong = value;
			}
		}
		#endregion
	}
}
