using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public class clsKHDT_ChiNhanhCT : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bIsTinhKhauHao;
        private SqlDouble m_fDonGia, m_fTyGiaVND, m_fDonGiaLuu;
        private SqlInt32 m_iIdCT_LanTruoc, m_iID, m_iIdDuAn, m_iIdChungLoai, m_iIdKeHoach, m_iIdKeHoachOld, m_iID_NoiDung, m_iID_NhomTaiSan, m_iIdLoaiDonGia, m_iSoLuong, m_iID_HangMuc;
        private SqlString m_sGhiChu;
        #endregion


        /// <summary>
        /// Purpose: Class constructor.
        /// </summary>
        public clsKHDT_ChiNhanhCT()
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
        ///		 <LI>iIdKeHoach. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NhomTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NoiDung. May be SqlInt32.Null</LI>
        ///		 <LI>iID_HangMuc. May be SqlInt32.Null</LI>
        ///		 <LI>iSoLuong. May be SqlInt32.Null</LI>
        ///		 <LI>fDonGia. May be SqlDouble.Null</LI>
        ///		 <LI>iIdLoaiDonGia. May be SqlInt32.Null</LI>
        ///		 <LI>fTyGiaVND. May be SqlDouble.Null</LI>
        ///		 <LI>iIdChungLoai. May be SqlInt32.Null</LI>
        ///		 <LI>iIdDuAn. May be SqlInt32.Null</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>bIsTinhKhauHao. May be SqlBoolean.Null</LI>
        ///		 <LI>iIdCT_LanTruoc. May be SqlInt32.Null</LI>
        ///		 <LI>fDonGiaLuu. May be SqlDouble.Null</LI>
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
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhomTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhomTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NoiDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iSoLuong", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fTyGiaVND", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fTyGiaVND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidDuAn", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdDuAn));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisTinhKhauHao", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsTinhKhauHao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidCT_LanTruoc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdCT_LanTruoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGiaLuu", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGiaLuu));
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
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::Insert::Error occured.", ex);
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
        ///		 <LI>iIdKeHoach. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NhomTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NoiDung. May be SqlInt32.Null</LI>
        ///		 <LI>iID_HangMuc. May be SqlInt32.Null</LI>
        ///		 <LI>iSoLuong. May be SqlInt32.Null</LI>
        ///		 <LI>fDonGia. May be SqlDouble.Null</LI>
        ///		 <LI>iIdLoaiDonGia. May be SqlInt32.Null</LI>
        ///		 <LI>fTyGiaVND. May be SqlDouble.Null</LI>
        ///		 <LI>iIdChungLoai. May be SqlInt32.Null</LI>
        ///		 <LI>iIdDuAn. May be SqlInt32.Null</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>bIsTinhKhauHao. May be SqlBoolean.Null</LI>
        ///		 <LI>iIdCT_LanTruoc. May be SqlInt32.Null</LI>
        ///		 <LI>fDonGiaLuu. May be SqlDouble.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Update()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhomTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhomTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NoiDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iSoLuong", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fTyGiaVND", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fTyGiaVND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidDuAn", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdDuAn));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisTinhKhauHao", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsTinhKhauHao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidCT_LanTruoc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdCT_LanTruoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGiaLuu", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGiaLuu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::Update::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
            }
        }


        /// <summary>
        /// Purpose: Update method for updating one or more rows using the Foreign Key 'idKeHoach.
        /// This method will Update one or more existing rows in the database. It will reset the field 'idKeHoach' in
        /// all rows which have as value for this field the value as set in property 'iIdKeHoachOld' to 
        /// the value as set in property 'iIdKeHoach'.
        /// </summary>
        /// <returns>True if succeeded, otherwise an Exception is thrown. </returns>
        /// <remarks>
        /// Properties needed for this method: 
        /// <UL>
        ///		 <LI>iIdKeHoach. May be SqlInt32.Null</LI>
        ///		 <LI>iIdKeHoachOld. May be SqlInt32.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public bool UpdateAllWidKeHoachLogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_UpdateAllWidKeHoachLogic]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoachOld", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoachOld));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_UpdateAllWidKeHoachLogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::UpdateAllWidKeHoachLogic::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::Delete::Error occured.", ex);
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
        ///		 <LI>iIdKeHoach</LI>
        ///		 <LI>iID_NhomTaiSan</LI>
        ///		 <LI>iID_NoiDung</LI>
        ///		 <LI>iID_HangMuc</LI>
        ///		 <LI>iSoLuong</LI>
        ///		 <LI>fDonGia</LI>
        ///		 <LI>iIdLoaiDonGia</LI>
        ///		 <LI>fTyGiaVND</LI>
        ///		 <LI>iIdChungLoai</LI>
        ///		 <LI>iIdDuAn</LI>
        ///		 <LI>sGhiChu</LI>
        ///		 <LI>bIsTinhKhauHao</LI>
        ///		 <LI>iIdCT_LanTruoc</LI>
        ///		 <LI>fDonGiaLuu</LI>
        /// </UL>
        /// Will fill all properties corresponding with a field in the table with the value of the row selected.
        /// </remarks>
        public override DataTable SelectOne()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KHDT_ChiNhanhCT");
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
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_iIdKeHoach = dtToReturn.Rows[0]["idKeHoach"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idKeHoach"];
                    m_iID_NhomTaiSan = dtToReturn.Rows[0]["ID_NhomTaiSan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NhomTaiSan"];
                    m_iID_NoiDung = dtToReturn.Rows[0]["ID_NoiDung"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NoiDung"];
                    m_iID_HangMuc = dtToReturn.Rows[0]["ID_HangMuc"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_HangMuc"];
                    m_iSoLuong = dtToReturn.Rows[0]["SoLuong"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["SoLuong"];
                    m_fDonGia = dtToReturn.Rows[0]["DonGia"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["DonGia"];
                    m_iIdLoaiDonGia = dtToReturn.Rows[0]["idLoaiDonGia"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiDonGia"];
                    m_fTyGiaVND = dtToReturn.Rows[0]["TyGiaVND"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["TyGiaVND"];
                    m_iIdChungLoai = dtToReturn.Rows[0]["idChungLoai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idChungLoai"];
                    m_iIdDuAn = dtToReturn.Rows[0]["idDuAn"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idDuAn"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_bIsTinhKhauHao = dtToReturn.Rows[0]["isTinhKhauHao"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["isTinhKhauHao"];
                    m_iIdCT_LanTruoc = dtToReturn.Rows[0]["idCT_LanTruoc"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idCT_LanTruoc"];
                    m_fDonGiaLuu = dtToReturn.Rows[0]["DonGiaLuu"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["DonGiaLuu"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KHDT_ChiNhanhCT");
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
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::SelectAll::Error occured.", ex);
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
        /// Purpose: Select method for a foreign key. This method will Select one or more rows from the database, based on the Foreign Key 'idKeHoach'
        /// </summary>
        /// <returns>DataTable object if succeeded, otherwise an Exception is thrown. </returns>
        /// <remarks>
        /// Properties needed for this method: 
        /// <UL>
        ///		 <LI>iIdKeHoach. May be SqlInt32.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public DataTable SelectAllWidKeHoachLogic()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KHDT_ChiNhanhCT_SelectAllWidKeHoachLogic]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KHDT_ChiNhanhCT");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_KHDT_ChiNhanhCT_SelectAllWidKeHoachLogic' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKHDT_ChiNhanhCT::SelectAllWidKeHoachLogic::Error occured.", ex);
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


        public SqlInt32 iIdKeHoach
        {
            get
            {
                return m_iIdKeHoach;
            }
            set
            {
                SqlInt32 iIdKeHoachTmp = (SqlInt32)value;
                if (iIdKeHoachTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdKeHoach", "iIdKeHoach can't be NULL");
                }
                m_iIdKeHoach = value;
            }
        }
        public SqlInt32 iIdKeHoachOld
        {
            get
            {
                return m_iIdKeHoachOld;
            }
            set
            {
                SqlInt32 iIdKeHoachOldTmp = (SqlInt32)value;
                if (iIdKeHoachOldTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdKeHoachOld", "iIdKeHoachOld can't be NULL");
                }
                m_iIdKeHoachOld = value;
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
                if (iID_NhomTaiSanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_NhomTaiSan", "iID_NhomTaiSan can't be NULL");
                }
                m_iID_NhomTaiSan = value;
            }
        }


        public SqlInt32 iID_NoiDung
        {
            get
            {
                return m_iID_NoiDung;
            }
            set
            {
                SqlInt32 iID_NoiDungTmp = (SqlInt32)value;
                if (iID_NoiDungTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_NoiDung", "iID_NoiDung can't be NULL");
                }
                m_iID_NoiDung = value;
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


        public SqlInt32 iSoLuong
        {
            get
            {
                return m_iSoLuong;
            }
            set
            {
                SqlInt32 iSoLuongTmp = (SqlInt32)value;
                if (iSoLuongTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iSoLuong", "iSoLuong can't be NULL");
                }
                m_iSoLuong = value;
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
                SqlDouble fDonGiaTmp = (SqlDouble)value;
                if (fDonGiaTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("fDonGia", "fDonGia can't be NULL");
                }
                m_fDonGia = value;
            }
        }


        public SqlInt32 iIdLoaiDonGia
        {
            get
            {
                return m_iIdLoaiDonGia;
            }
            set
            {
                SqlInt32 iIdLoaiDonGiaTmp = (SqlInt32)value;
                if (iIdLoaiDonGiaTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdLoaiDonGia", "iIdLoaiDonGia can't be NULL");
                }
                m_iIdLoaiDonGia = value;
            }
        }


        public SqlDouble fTyGiaVND
        {
            get
            {
                return m_fTyGiaVND;
            }
            set
            {
                SqlDouble fTyGiaVNDTmp = (SqlDouble)value;
                if (fTyGiaVNDTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("fTyGiaVND", "fTyGiaVND can't be NULL");
                }
                m_fTyGiaVND = value;
            }
        }


        public SqlInt32 iIdChungLoai
        {
            get
            {
                return m_iIdChungLoai;
            }
            set
            {
                SqlInt32 iIdChungLoaiTmp = (SqlInt32)value;
                if (iIdChungLoaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdChungLoai", "iIdChungLoai can't be NULL");
                }
                m_iIdChungLoai = value;
            }
        }


        public SqlInt32 iIdDuAn
        {
            get
            {
                return m_iIdDuAn;
            }
            set
            {
                SqlInt32 iIdDuAnTmp = (SqlInt32)value;
                if (iIdDuAnTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdDuAn", "iIdDuAn can't be NULL");
                }
                m_iIdDuAn = value;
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


        public SqlBoolean bIsTinhKhauHao
        {
            get
            {
                return m_bIsTinhKhauHao;
            }
            set
            {
                SqlBoolean bIsTinhKhauHaoTmp = (SqlBoolean)value;
                if (bIsTinhKhauHaoTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("bIsTinhKhauHao", "bIsTinhKhauHao can't be NULL");
                }
                m_bIsTinhKhauHao = value;
            }
        }


        public SqlInt32 iIdCT_LanTruoc
        {
            get
            {
                return m_iIdCT_LanTruoc;
            }
            set
            {
                SqlInt32 iIdCT_LanTruocTmp = (SqlInt32)value;
                if (iIdCT_LanTruocTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdCT_LanTruoc", "iIdCT_LanTruoc can't be NULL");
                }
                m_iIdCT_LanTruoc = value;
            }
        }


        public SqlDouble fDonGiaLuu
        {
            get
            {
                return m_fDonGiaLuu;
            }
            set
            {
                SqlDouble fDonGiaLuuTmp = (SqlDouble)value;
                if (fDonGiaLuuTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("fDonGiaLuu", "fDonGiaLuu can't be NULL");
                }
                m_fDonGiaLuu = value;
            }
        }
        #endregion
	}
}
