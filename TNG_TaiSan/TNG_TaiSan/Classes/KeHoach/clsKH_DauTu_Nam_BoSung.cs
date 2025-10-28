using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsKH_DauTu_Nam_BoSung : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bIsDauTu, m_bIsTinhKhauHao;
        private SqlDouble m_fDonGiaLuu, m_fDonGia, m_fTyGiaVND, m_fSoLuong;
        private SqlInt32 m_iNam, m_iID, m_iIdChungLoai, m_iIdDuAn, m_iIdKeHoachNam, m_iID_NoiDung, m_iID_NhomTaiSan, m_iIdLoaiDonGia, m_iLan, m_iIdLoaiKeHoach, m_iID_HangMuc;
        private SqlString m_sMaChiNhanh, m_sGhiChu;
        #endregion


        /// <summary>
        /// Purpose: Class constructor.
        /// </summary>
        public clsKH_DauTu_Nam_BoSung()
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
        ///		 <LI>iIdKeHoachNam. May be SqlInt32.Null</LI>
        ///		 <LI>iNam. May be SqlInt32.Null</LI>
        ///		 <LI>iLan. May be SqlInt32.Null</LI>
        ///		 <LI>iIdLoaiKeHoach. May be SqlInt32.Null</LI>
        ///		 <LI>sMaChiNhanh. May be SqlString.Null</LI>
        ///		 <LI>iID_NhomTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NoiDung. May be SqlInt32.Null</LI>
        ///		 <LI>iID_HangMuc. May be SqlInt32.Null</LI>
        ///		 <LI>fSoLuong. May be SqlDouble.Null</LI>
        ///		 <LI>fDonGia. May be SqlDouble.Null</LI>
        ///		 <LI>iIdLoaiDonGia. May be SqlInt32.Null</LI>
        ///		 <LI>fTyGiaVND. May be SqlDouble.Null</LI>
        ///		 <LI>iIdChungLoai. May be SqlInt32.Null</LI>
        ///		 <LI>bIsDauTu. May be SqlBoolean.Null</LI>
        ///		 <LI>iIdDuAn. May be SqlInt32.Null</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>bIsTinhKhauHao. May be SqlBoolean.Null</LI>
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
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_BoSung_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoachNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoachNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iLan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iLan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhomTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhomTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NoiDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fSoLuong", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fTyGiaVND", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fTyGiaVND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bIsDauTu", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsDauTu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidDuAn", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdDuAn));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisTinhKhauHao", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsTinhKhauHao));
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_BoSung_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam_BoSung::Insert::Error occured.", ex);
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
        ///		 <LI>iIdKeHoachNam. May be SqlInt32.Null</LI>
        ///		 <LI>iNam. May be SqlInt32.Null</LI>
        ///		 <LI>iLan. May be SqlInt32.Null</LI>
        ///		 <LI>iIdLoaiKeHoach. May be SqlInt32.Null</LI>
        ///		 <LI>sMaChiNhanh. May be SqlString.Null</LI>
        ///		 <LI>iID_NhomTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>iID_NoiDung. May be SqlInt32.Null</LI>
        ///		 <LI>iID_HangMuc. May be SqlInt32.Null</LI>
        ///		 <LI>fSoLuong. May be SqlDouble.Null</LI>
        ///		 <LI>fDonGia. May be SqlDouble.Null</LI>
        ///		 <LI>iIdLoaiDonGia. May be SqlInt32.Null</LI>
        ///		 <LI>fTyGiaVND. May be SqlDouble.Null</LI>
        ///		 <LI>iIdChungLoai. May be SqlInt32.Null</LI>
        ///		 <LI>bIsDauTu. May be SqlBoolean.Null</LI>
        ///		 <LI>iIdDuAn. May be SqlInt32.Null</LI>
        ///		 <LI>sGhiChu. May be SqlString.Null</LI>
        ///		 <LI>bIsTinhKhauHao. May be SqlBoolean.Null</LI>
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
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_BoSung_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidKeHoachNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdKeHoachNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iLan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iLan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiKeHoach", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiKeHoach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhomTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhomTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NoiDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fSoLuong", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fDonGia", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiDonGia", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiDonGia));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fTyGiaVND", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fTyGiaVND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bIsDauTu", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsDauTu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidDuAn", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdDuAn));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisTinhKhauHao", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsTinhKhauHao));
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_BoSung_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam_BoSung::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_BoSung_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_BoSung_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam_BoSung::Delete::Error occured.", ex);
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
        ///		 <LI>iIdKeHoachNam</LI>
        ///		 <LI>iNam</LI>
        ///		 <LI>iLan</LI>
        ///		 <LI>iIdLoaiKeHoach</LI>
        ///		 <LI>sMaChiNhanh</LI>
        ///		 <LI>iID_NhomTaiSan</LI>
        ///		 <LI>iID_NoiDung</LI>
        ///		 <LI>iID_HangMuc</LI>
        ///		 <LI>fSoLuong</LI>
        ///		 <LI>fDonGia</LI>
        ///		 <LI>iIdLoaiDonGia</LI>
        ///		 <LI>fTyGiaVND</LI>
        ///		 <LI>iIdChungLoai</LI>
        ///		 <LI>bIsDauTu</LI>
        ///		 <LI>iIdDuAn</LI>
        ///		 <LI>sGhiChu</LI>
        ///		 <LI>bIsTinhKhauHao</LI>
        ///		 <LI>fDonGiaLuu</LI>
        /// </UL>
        /// Will fill all properties corresponding with a field in the table with the value of the row selected.
        /// </remarks>
        public override DataTable SelectOne()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_BoSung_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KH_DauTu_Nam_BoSung");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_BoSung_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_iIdKeHoachNam = dtToReturn.Rows[0]["idKeHoachNam"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idKeHoachNam"];
                    m_iNam = dtToReturn.Rows[0]["Nam"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["Nam"];
                    m_iLan = dtToReturn.Rows[0]["Lan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["Lan"];
                    m_iIdLoaiKeHoach = dtToReturn.Rows[0]["idLoaiKeHoach"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiKeHoach"];
                    m_sMaChiNhanh = dtToReturn.Rows[0]["MaChiNhanh"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh"];
                    m_iID_NhomTaiSan = dtToReturn.Rows[0]["ID_NhomTaiSan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NhomTaiSan"];
                    m_iID_NoiDung = dtToReturn.Rows[0]["ID_NoiDung"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NoiDung"];
                    m_iID_HangMuc = dtToReturn.Rows[0]["ID_HangMuc"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_HangMuc"];
                    m_fSoLuong = dtToReturn.Rows[0]["SoLuong"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["SoLuong"];
                    m_fDonGia = dtToReturn.Rows[0]["DonGia"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["DonGia"];
                    m_iIdLoaiDonGia = dtToReturn.Rows[0]["idLoaiDonGia"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiDonGia"];
                    m_fTyGiaVND = dtToReturn.Rows[0]["TyGiaVND"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["TyGiaVND"];
                    m_iIdChungLoai = dtToReturn.Rows[0]["idChungLoai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idChungLoai"];
                    m_bIsDauTu = dtToReturn.Rows[0]["IsDauTu"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["IsDauTu"];
                    m_iIdDuAn = dtToReturn.Rows[0]["idDuAn"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idDuAn"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_bIsTinhKhauHao = dtToReturn.Rows[0]["isTinhKhauHao"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["isTinhKhauHao"];
                    m_fDonGiaLuu = dtToReturn.Rows[0]["DonGiaLuu"] == System.DBNull.Value ? SqlDouble.Null : (double)dtToReturn.Rows[0]["DonGiaLuu"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam_BoSung::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_BoSung_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KH_DauTu_Nam_BoSung");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_BoSung_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam_BoSung::SelectAll::Error occured.", ex);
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


        public SqlInt32 iIdKeHoachNam
        {
            get
            {
                return m_iIdKeHoachNam;
            }
            set
            {
                SqlInt32 iIdKeHoachNamTmp = (SqlInt32)value;
                if (iIdKeHoachNamTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdKeHoachNam", "iIdKeHoachNam can't be NULL");
                }
                m_iIdKeHoachNam = value;
            }
        }


        public SqlInt32 iNam
        {
            get
            {
                return m_iNam;
            }
            set
            {
                SqlInt32 iNamTmp = (SqlInt32)value;
                if (iNamTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iNam", "iNam can't be NULL");
                }
                m_iNam = value;
            }
        }


        public SqlInt32 iLan
        {
            get
            {
                return m_iLan;
            }
            set
            {
                SqlInt32 iLanTmp = (SqlInt32)value;
                if (iLanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iLan", "iLan can't be NULL");
                }
                m_iLan = value;
            }
        }


        public SqlInt32 iIdLoaiKeHoach
        {
            get
            {
                return m_iIdLoaiKeHoach;
            }
            set
            {
                SqlInt32 iIdLoaiKeHoachTmp = (SqlInt32)value;
                if (iIdLoaiKeHoachTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdLoaiKeHoach", "iIdLoaiKeHoach can't be NULL");
                }
                m_iIdLoaiKeHoach = value;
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
                SqlString sMaChiNhanhTmp = (SqlString)value;
                if (sMaChiNhanhTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sMaChiNhanh", "sMaChiNhanh can't be NULL");
                }
                m_sMaChiNhanh = value;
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


        public SqlBoolean bIsDauTu
        {
            get
            {
                return m_bIsDauTu;
            }
            set
            {
                SqlBoolean bIsDauTuTmp = (SqlBoolean)value;
                if (bIsDauTuTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("bIsDauTu", "bIsDauTu can't be NULL");
                }
                m_bIsDauTu = value;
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
