using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
	public partial class clsSC_YeuCau :   clsDBInteractionTaiSan
	{
		#region Class Member Declarations
			private SqlInt64		m_lID;
			private SqlDateTime		m_daThoiGianYeuCau, m_daTH_ThoiGianBatDau, m_daTH_ThoiGianHoanThanh;
			private SqlInt32		m_iID_TaiSan, m_iIddmTrangThai, m_iID_ViTri;
			private SqlString		m_sTH_GhiChu, m_sMoTaLoi, m_sMaChiNhanh, m_sTH_NhanVien, m_sNhanVienYeuCau;
		#endregion


		/// <summary>
		/// Purpose: Class constructor.
		/// </summary>
		public clsSC_YeuCau()
		{
			// Nothing for now.
		}


		/// <summary>
		/// Purpose: Insert method. This method will insert one new row into the database.
		/// </summary>
		/// <returns>True if succeeded, otherwise an Exception is thrown. </returns>
		/// <remarks>
		/// Properties needed for this method: 
		/// <UL>
		///		 <LI>sMaChiNhanh. May be SqlString.Null</LI>
		///		 <LI>iID_ViTri. May be SqlInt32.Null</LI>
		///		 <LI>sNhanVienYeuCau. May be SqlString.Null</LI>
		///		 <LI>daThoiGianYeuCau. May be SqlDateTime.Null</LI>
		///		 <LI>sMoTaLoi. May be SqlString.Null</LI>
		///		 <LI>iID_TaiSan. May be SqlInt32.Null</LI>
		///		 <LI>sTH_NhanVien. May be SqlString.Null</LI>
		///		 <LI>daTH_ThoiGianBatDau. May be SqlDateTime.Null</LI>
		///		 <LI>daTH_ThoiGianHoanThanh. May be SqlDateTime.Null</LI>
		///		 <LI>sTH_GhiChu. May be SqlString.Null</LI>
		///		 <LI>iIddmTrangThai. May be SqlInt32.Null</LI>
		/// </UL>
		/// Properties set after a succesful call of this method: 
		/// <UL>
		///		 <LI>lID</LI>
		///		 <LI>iErrorCode</LI>
		/// </UL>
		/// </remarks>
		public override bool Insert()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_SC_YeuCau_Insert]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ViTri", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ViTri));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienYeuCau", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienYeuCau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianYeuCau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianYeuCau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sMoTaLoi", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMoTaLoi));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sTH_NhanVien", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTH_NhanVien));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daTH_ThoiGianBatDau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daTH_ThoiGianBatDau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daTH_ThoiGianHoanThanh", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daTH_ThoiGianHoanThanh));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sTH_GhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTH_GhiChu));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Output, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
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
				m_lID = (SqlInt64)scmCmdToExecute.Parameters["@lID"].Value;
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
					throw new Exception("Stored Procedure 'pr_SC_YeuCau_Insert' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsSC_YeuCau::Insert::Error occured.", ex);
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


		/// <summary>
		/// Purpose: Update method. This method will Update one existing row in the database.
		/// </summary>
		/// <returns>True if succeeded, otherwise an Exception is thrown. </returns>
		/// <remarks>
		/// Properties needed for this method: 
		/// <UL>
		///		 <LI>lID</LI>
		///		 <LI>sMaChiNhanh. May be SqlString.Null</LI>
		///		 <LI>iID_ViTri. May be SqlInt32.Null</LI>
		///		 <LI>sNhanVienYeuCau. May be SqlString.Null</LI>
		///		 <LI>daThoiGianYeuCau. May be SqlDateTime.Null</LI>
		///		 <LI>sMoTaLoi. May be SqlString.Null</LI>
		///		 <LI>iID_TaiSan. May be SqlInt32.Null</LI>
		///		 <LI>sTH_NhanVien. May be SqlString.Null</LI>
		///		 <LI>daTH_ThoiGianBatDau. May be SqlDateTime.Null</LI>
		///		 <LI>daTH_ThoiGianHoanThanh. May be SqlDateTime.Null</LI>
		///		 <LI>sTH_GhiChu. May be SqlString.Null</LI>
		///		 <LI>iIddmTrangThai. May be SqlInt32.Null</LI>
		/// </UL>
		/// Properties set after a succesful call of this method: 
		/// <UL>
		///		 <LI>iErrorCode</LI>
		/// </UL>
		/// </remarks>
		public override bool Update()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_SC_YeuCau_Update]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Input, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ViTri", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ViTri));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienYeuCau", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienYeuCau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianYeuCau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianYeuCau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sMoTaLoi", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMoTaLoi));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sTH_NhanVien", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTH_NhanVien));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daTH_ThoiGianBatDau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daTH_ThoiGianBatDau));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@daTH_ThoiGianHoanThanh", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daTH_ThoiGianHoanThanh));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sTH_GhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTH_GhiChu));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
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
					throw new Exception("Stored Procedure 'pr_SC_YeuCau_Update' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsSC_YeuCau::Update::Error occured.", ex);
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


		/// <summary>
		/// Purpose: Delete method. This method will Delete one existing row in the database, based on the Primary Key.
		/// </summary>
		/// <returns>True if succeeded, otherwise an Exception is thrown. </returns>
		/// <remarks>
		/// Properties needed for this method: 
		/// <UL>
		///		 <LI>lID</LI>
		/// </UL>
		/// Properties set after a succesful call of this method: 
		/// <UL>
		///		 <LI>iErrorCode</LI>
		/// </UL>
		/// </remarks>
		public override bool Delete()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_SC_YeuCau_Delete]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Input, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, 1));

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
					throw new Exception("Stored Procedure 'pr_SC_YeuCau_Delete' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsSC_YeuCau::Delete::Error occured.", ex);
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


		/// <summary>
		/// Purpose: Select method. This method will Select one existing row from the database, based on the Primary Key.
		/// </summary>
		/// <returns>DataTable object if succeeded, otherwise an Exception is thrown. </returns>
		/// <remarks>
		/// Properties needed for this method: 
		/// <UL>
		///		 <LI>lID</LI>
		/// </UL>
		/// Properties set after a succesful call of this method: 
		/// <UL>
		///		 <LI>iErrorCode</LI>
		///		 <LI>lID</LI>
		///		 <LI>sMaChiNhanh</LI>
		///		 <LI>iID_ViTri</LI>
		///		 <LI>sNhanVienYeuCau</LI>
		///		 <LI>daThoiGianYeuCau</LI>
		///		 <LI>sMoTaLoi</LI>
		///		 <LI>iID_TaiSan</LI>
		///		 <LI>sTH_NhanVien</LI>
		///		 <LI>daTH_ThoiGianBatDau</LI>
		///		 <LI>daTH_ThoiGianHoanThanh</LI>
		///		 <LI>sTH_GhiChu</LI>
		///		 <LI>iIddmTrangThai</LI>
		/// </UL>
		/// Will fill all properties corresponding with a field in the table with the value of the row selected.
		/// </remarks>
		public override DataTable SelectOne()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_SC_YeuCau_SelectOne]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("SC_YeuCau");
			SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Input, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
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
					throw new Exception("Stored Procedure 'pr_SC_YeuCau_SelectOne' reported the ErrorCode: " + m_iErrorCode);
				}

				if(dtToReturn.Rows.Count > 0)
				{
					m_lID = (Int64)dtToReturn.Rows[0]["ID"];
					m_sMaChiNhanh = dtToReturn.Rows[0]["MaChiNhanh"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh"];
					m_iID_ViTri = dtToReturn.Rows[0]["ID_ViTri"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_ViTri"];
					m_sNhanVienYeuCau = dtToReturn.Rows[0]["NhanVienYeuCau"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NhanVienYeuCau"];
					m_daThoiGianYeuCau = dtToReturn.Rows[0]["ThoiGianYeuCau"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianYeuCau"];
					m_sMoTaLoi = dtToReturn.Rows[0]["MoTaLoi"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MoTaLoi"];
					m_iID_TaiSan = dtToReturn.Rows[0]["ID_TaiSan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_TaiSan"];
					m_sTH_NhanVien = dtToReturn.Rows[0]["TH_NhanVien"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TH_NhanVien"];
					m_daTH_ThoiGianBatDau = dtToReturn.Rows[0]["TH_ThoiGianBatDau"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["TH_ThoiGianBatDau"];
					m_daTH_ThoiGianHoanThanh = dtToReturn.Rows[0]["TH_ThoiGianHoanThanh"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["TH_ThoiGianHoanThanh"];
					m_sTH_GhiChu = dtToReturn.Rows[0]["TH_GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TH_GhiChu"];
					m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
				}
				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsSC_YeuCau::SelectOne::Error occured.", ex);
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


		/// <summary>
		/// Purpose: SelectAll method. This method will Select all rows from the table.
		/// </summary>
		/// <returns>DataTable object if succeeded, otherwise an Exception is thrown. </returns>
		/// <remarks>
		/// Properties set after a succesful call of this method: 
		/// <UL>
		///		 <LI>iErrorCode</LI>
		/// </UL>
		/// </remarks>
		public override DataTable SelectAll()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
			scmCmdToExecute.CommandText = "dbo.[pr_SC_YeuCau_SelectAll]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;
			DataTable dtToReturn = new DataTable("SC_YeuCau");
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
					throw new Exception("Stored Procedure 'pr_SC_YeuCau_SelectAll' reported the ErrorCode: " + m_iErrorCode);
				}

				return dtToReturn;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
				throw new Exception("clsSC_YeuCau::SelectAll::Error occured.", ex);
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
		public SqlInt64 lID
		{
			get
			{
				return m_lID;
			}
			set
			{
				SqlInt64 lIDTmp = (SqlInt64)value;
				if(lIDTmp.IsNull)
				{
					throw new ArgumentOutOfRangeException("lID", "lID can't be NULL");
				}
				m_lID = value;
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


		public SqlInt32 iID_ViTri
		{
			get
			{
				return m_iID_ViTri;
			}
			set
			{
				m_iID_ViTri = value;
			}
		}


		public SqlString sNhanVienYeuCau
		{
			get
			{
				return m_sNhanVienYeuCau;
			}
			set
			{
				m_sNhanVienYeuCau = value;
			}
		}


		public SqlDateTime daThoiGianYeuCau
		{
			get
			{
				return m_daThoiGianYeuCau;
			}
			set
			{
				m_daThoiGianYeuCau = value;
			}
		}


		public SqlString sMoTaLoi
		{
			get
			{
				return m_sMoTaLoi;
			}
			set
			{
				m_sMoTaLoi = value;
			}
		}


		public SqlInt32 iID_TaiSan
		{
			get
			{
				return m_iID_TaiSan;
			}
			set
			{
				m_iID_TaiSan = value;
			}
		}


		public SqlString sTH_NhanVien
		{
			get
			{
				return m_sTH_NhanVien;
			}
			set
			{
				m_sTH_NhanVien = value;
			}
		}


		public SqlDateTime daTH_ThoiGianBatDau
		{
			get
			{
				return m_daTH_ThoiGianBatDau;
			}
			set
			{
				m_daTH_ThoiGianBatDau = value;
			}
		}


		public SqlDateTime daTH_ThoiGianHoanThanh
		{
			get
			{
				return m_daTH_ThoiGianHoanThanh;
			}
			set
			{
				m_daTH_ThoiGianHoanThanh = value;
			}
		}


		public SqlString sTH_GhiChu
		{
			get
			{
				return m_sTH_GhiChu;
			}
			set
			{
				m_sTH_GhiChu = value;
			}
		}


		public SqlInt32 iIddmTrangThai
		{
			get
			{
				return m_iIddmTrangThai;
			}
			set
			{
				m_iIddmTrangThai = value;
			}
		}
		#endregion
	}
}
