using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public class clsToTrinh_ChiTiet : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlDateTime m_daNgayTraDuKien, m_daNgayThueDuKien;
        private SqlDouble m_fSoLuong, m_fDonGia;
        private SqlInt32 m_iID_NhaCC, m_iThoiGianThue, m_iID_DMLoaiDonGia, m_iID_ToTrinh, m_iID_ToTrinhOld, m_iID_ChungLoai, m_iID_HangMuc, m_iID;
        private SqlString m_sGhiChu;
        #endregion


        /// <summary>
        /// Purpose: Class constructor.
        /// </summary>
        public clsToTrinh_ChiTiet()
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
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iID_ChungLoai</LI>
        ///		 <LI>iID_HangMuc</LI>
        ///		 <LI>fSoLuong</LI>
        ///		 <LI>fDonGia</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>iID_NhaCC. May be SqlInt32.Null</LI>
        ///		 <LI>iThoiGianThue. May be SqlInt32.Null</LI>
        ///		 <LI>daNgayThueDuKien. May be SqlDateTime.Null</LI>
        ///		 <LI>daNgayTraDuKien. May be SqlDateTime.Null</LI>
        ///		 <LI>iID_DMLoaiDonGia. May be SqlInt32.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iID</LI>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fSoLuong", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhaCC", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhaCC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iThoiGianThue", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iThoiGianThue));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayThueDuKien", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayThueDuKien));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTraDuKien", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTraDuKien));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DMLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DMLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iID = (SqlInt32)scmCmdToExecute.Parameters["@iID"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::Insert::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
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
        ///		 <LI>iID</LI>
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iID_ChungLoai</LI>
        ///		 <LI>iID_HangMuc</LI>
        ///		 <LI>fSoLuong</LI>
        ///		 <LI>fDonGia</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>iID_NhaCC. May be SqlInt32.Null</LI>
        ///		 <LI>iThoiGianThue. May be SqlInt32.Null</LI>
        ///		 <LI>daNgayThueDuKien. May be SqlDateTime.Null</LI>
        ///		 <LI>daNgayTraDuKien. May be SqlDateTime.Null</LI>
        ///		 <LI>iID_DMLoaiDonGia. May be SqlInt32.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Update()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fSoLuong", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhaCC", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhaCC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iThoiGianThue", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iThoiGianThue));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayThueDuKien", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayThueDuKien));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTraDuKien", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTraDuKien));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DMLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DMLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::Update::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
            }
        }


        /// <summary>
        /// Purpose: Update method for updating one or more rows using the Foreign Key 'ID_ToTrinh.
        /// This method will Update one or more existing rows in the database. It will reset the field 'ID_ToTrinh' in
        /// all rows which have as value for this field the value as set in property 'iID_ToTrinhOld' to 
        /// the value as set in property 'iID_ToTrinh'.
        /// </summary>
        /// <returns>True if succeeded, otherwise an Exception is thrown. </returns>
        /// <remarks>
        /// Properties needed for this method: 
        /// <UL>
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iID_ToTrinhOld</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public bool UpdateAllWID_ToTrinhLogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_UpdateAllWID_ToTrinhLogic]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinhOld", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinhOld));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_UpdateAllWID_ToTrinhLogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::UpdateAllWID_ToTrinhLogic::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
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
        ///		 <LI>iID</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Delete()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::Delete::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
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
        ///		 <LI>iID</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        ///		 <LI>iID</LI>
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iID_ChungLoai</LI>
        ///		 <LI>iID_HangMuc</LI>
        ///		 <LI>fSoLuong</LI>
        ///		 <LI>fDonGia</LI>
        ///		 <LI>sGhiChu</LI>
        ///		 <LI>iID_NhaCC</LI>
        ///		 <LI>iThoiGianThue</LI>
        ///		 <LI>daNgayThueDuKien</LI>
        ///		 <LI>daNgayTraDuKien</LI>
        ///		 <LI>iID_DMLoaiDonGia</LI>
        /// </UL>
        /// Will fill all properties corresponding with a field in the table with the value of the row selected.
        /// </remarks>
        public override DataTable SelectOne()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ToTrinh_ChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_iID_ToTrinh = (Int32)dtToReturn.Rows[0]["ID_ToTrinh"];
                    m_iID_ChungLoai = (Int32)dtToReturn.Rows[0]["ID_ChungLoai"];
                    m_iID_HangMuc = (Int32)dtToReturn.Rows[0]["ID_HangMuc"];
                    m_fSoLuong = (double)dtToReturn.Rows[0]["SoLuong"];
                    m_fDonGia = (double)dtToReturn.Rows[0]["DonGia"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_iID_NhaCC = dtToReturn.Rows[0]["ID_NhaCC"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NhaCC"];
                    m_iThoiGianThue = dtToReturn.Rows[0]["ThoiGianThue"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ThoiGianThue"];
                    m_daNgayThueDuKien = dtToReturn.Rows[0]["NgayThueDuKien"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayThueDuKien"];
                    m_daNgayTraDuKien = dtToReturn.Rows[0]["NgayTraDuKien"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayTraDuKien"];
                    m_iID_DMLoaiDonGia = dtToReturn.Rows[0]["ID_DMLoaiDonGia"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_DMLoaiDonGia"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::SelectOne::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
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
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ToTrinh_ChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::SelectAll::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }


        /// <summary>
        /// Purpose: Select method for a foreign key. This method will Select one or more rows from the database, based on the Foreign Key 'ID_ToTrinh'
        /// </summary>
        /// <returns>DataTable object if succeeded, otherwise an Exception is thrown. </returns>
        /// <remarks>
        /// Properties needed for this method: 
        /// <UL>
        ///		 <LI>iID_ToTrinh</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public DataTable SelectAllWID_ToTrinhLogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_SelectAllWID_ToTrinhLogic]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ToTrinh_ChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_SelectAllWID_ToTrinhLogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh_ChiTiet::SelectAllWID_ToTrinhLogic::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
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


        public SqlInt32 iID_ToTrinh
        {
            get
            {
                return m_iID_ToTrinh;
            }
            set
            {
                SqlInt32 iID_ToTrinhTmp = (SqlInt32)value;
                if (iID_ToTrinhTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ToTrinh", "iID_ToTrinh can't be NULL");
                }
                m_iID_ToTrinh = value;
            }
        }
        public SqlInt32 iID_ToTrinhOld
        {
            get
            {
                return m_iID_ToTrinhOld;
            }
            set
            {
                SqlInt32 iID_ToTrinhOldTmp = (SqlInt32)value;
                if (iID_ToTrinhOldTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ToTrinhOld", "iID_ToTrinhOld can't be NULL");
                }
                m_iID_ToTrinhOld = value;
            }
        }


        public SqlInt32 iID_ChungLoai
        {
            get
            {
                return m_iID_ChungLoai;
            }
            set
            {
                SqlInt32 iID_ChungLoaiTmp = (SqlInt32)value;
                if (iID_ChungLoaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ChungLoai", "iID_ChungLoai can't be NULL");
                }
                m_iID_ChungLoai = value;
            }
        }


        public SqlInt32 iID_HangMuc
        {
            get
            {
                return m_iID_HangMuc;
            }
            set
            {
                SqlInt32 iID_HangMucTmp = (SqlInt32)value;
                if (iID_HangMucTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_HangMuc", "iID_HangMuc can't be NULL");
                }
                m_iID_HangMuc = value;
            }
        }


        public SqlDouble fSoLuong
        {
            get
            {
                return m_fSoLuong;
            }
            set
            {
                SqlDouble fSoLuongTmp = (SqlDouble)value;
                if (fSoLuongTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("fSoLuong", "fSoLuong can't be NULL");
                }
                m_fSoLuong = value;
            }
        }


        public SqlDouble fDonGia
        {
            get
            {
                return m_fDonGia;
            }
            set
            {
                m_fDonGia = value;
            }
        }


        public SqlString sGhiChu
        {
            get
            {
                return m_sGhiChu;
            }
            set
            {
                SqlString sGhiChuTmp = (SqlString)value;
                if (sGhiChuTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sGhiChu", "sGhiChu can't be NULL");
                }
                m_sGhiChu = value;
            }
        }


        public SqlInt32 iID_NhaCC
        {
            get
            {
                return m_iID_NhaCC;
            }
            set
            {
                SqlInt32 iID_NhaCCTmp = (SqlInt32)value;
                if (iID_NhaCCTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_NhaCC", "iID_NhaCC can't be NULL");
                }
                m_iID_NhaCC = value;
            }
        }


        public SqlInt32 iThoiGianThue
        {
            get
            {
                return m_iThoiGianThue;
            }
            set
            {
                SqlInt32 iThoiGianThueTmp = (SqlInt32)value;
                if (iThoiGianThueTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iThoiGianThue", "iThoiGianThue can't be NULL");
                }
                m_iThoiGianThue = value;
            }
        }


        public SqlDateTime daNgayThueDuKien
        {
            get
            {
                return m_daNgayThueDuKien;
            }
            set
            {
                SqlDateTime daNgayThueDuKienTmp = (SqlDateTime)value;
                if (daNgayThueDuKienTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgayThueDuKien", "daNgayThueDuKien can't be NULL");
                }
                m_daNgayThueDuKien = value;
            }
        }


        public SqlDateTime daNgayTraDuKien
        {
            get
            {
                return m_daNgayTraDuKien;
            }
            set
            {
                SqlDateTime daNgayTraDuKienTmp = (SqlDateTime)value;
                if (daNgayTraDuKienTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgayTraDuKien", "daNgayTraDuKien can't be NULL");
                }
                m_daNgayTraDuKien = value;
            }
        }


        public SqlInt32 iID_DMLoaiDonGia
        {
            get
            {
                return m_iID_DMLoaiDonGia;
            }
            set
            {
                SqlInt32 iID_DMLoaiDonGiaTmp = (SqlInt32)value;
                if (iID_DMLoaiDonGiaTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_DMLoaiDonGia", "iID_DMLoaiDonGia can't be NULL");
                }
                m_iID_DMLoaiDonGia = value;
            }
        }
        #endregion
    }
}
