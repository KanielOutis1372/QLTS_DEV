using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsToTrinh : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bTonTai;
        private SqlDateTime m_daNgayLap, m_daNgaySua, m_daNgayTao;
        private SqlInt32 m_iID_ToTrinh, m_iIddmLoaiDonHang, m_iIddmTrangThai, m_iIdVanBan_VPS, m_iID_LoaiTaiSan;
        private SqlString m_sNguoiSua, m_sCanCu, m_sTenToTrinh, m_sSoToTrinh, m_sMaChiNhanh_Gui, m_sNoiDung, m_sNguoiTao;
        #endregion


        /// <summary>
        /// Purpose: Class constructor.
        /// </summary>
        public clsToTrinh()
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
        ///		 <LI>iIddmLoaiDonHang</LI>
        ///		 <LI>iID_LoaiTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>sSoToTrinh. May be SqlString.Null</LI>
        ///		 <LI>sTenToTrinh. May be SqlString.Null</LI>
        ///		 <LI>daNgayLap. May be SqlDateTime.Null</LI>
        ///		 <LI>sMaChiNhanh_Gui. May be SqlString.Null</LI>
        ///		 <LI>sNguoiTao. May be SqlString.Null</LI>
        ///		 <LI>daNgayTao. May be SqlDateTime.Null</LI>
        ///		 <LI>iIddmTrangThai. May be SqlInt32.Null</LI>
        ///		 <LI>sNoiDung. May be SqlString.Null</LI>
        ///		 <LI>bTonTai. May be SqlBoolean.Null</LI>
        ///		 <LI>sNguoiSua. May be SqlString.Null</LI>
        ///		 <LI>daNgaySua. May be SqlDateTime.Null</LI>
        ///		 <LI>iIdVanBan_VPS. May be SqlInt32.Null</LI>
        ///		 <LI>sCanCu. May be SqlString.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiDonHang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiDonHang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoToTrinh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenToTrinh", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayLap", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayLap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_Gui", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_Gui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidVanBan_VPS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdVanBan_VPS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sCanCu", SqlDbType.NVarChar, -1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sCanCu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iID_ToTrinh = (SqlInt32)scmCmdToExecute.Parameters["@iID_ToTrinh"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::Insert::Error occured.", ex);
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
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iIddmLoaiDonHang</LI>
        ///		 <LI>iID_LoaiTaiSan. May be SqlInt32.Null</LI>
        ///		 <LI>sSoToTrinh. May be SqlString.Null</LI>
        ///		 <LI>sTenToTrinh. May be SqlString.Null</LI>
        ///		 <LI>daNgayLap. May be SqlDateTime.Null</LI>
        ///		 <LI>sMaChiNhanh_Gui. May be SqlString.Null</LI>
        ///		 <LI>sNguoiTao. May be SqlString.Null</LI>
        ///		 <LI>daNgayTao. May be SqlDateTime.Null</LI>
        ///		 <LI>iIddmTrangThai. May be SqlInt32.Null</LI>
        ///		 <LI>sNoiDung. May be SqlString.Null</LI>
        ///		 <LI>bTonTai. May be SqlBoolean.Null</LI>
        ///		 <LI>sNguoiSua. May be SqlString.Null</LI>
        ///		 <LI>daNgaySua. May be SqlDateTime.Null</LI>
        ///		 <LI>iIdVanBan_VPS. May be SqlInt32.Null</LI>
        ///		 <LI>sCanCu. May be SqlString.Null</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Update()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiDonHang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiDonHang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoToTrinh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenToTrinh", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayLap", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayLap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_Gui", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_Gui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidVanBan_VPS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdVanBan_VPS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sCanCu", SqlDbType.NVarChar, -1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sCanCu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::Update::Error occured.", ex);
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
        ///		 <LI>iID_ToTrinh</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        /// </UL>
        /// </remarks>
        public override bool Delete()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::Delete::Error occured.", ex);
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
        ///		 <LI>iID_ToTrinh</LI>
        /// </UL>
        /// Properties set after a succesful call of this method: 
        /// <UL>
        ///		 <LI>iErrorCode</LI>
        ///		 <LI>iID_ToTrinh</LI>
        ///		 <LI>iIddmLoaiDonHang</LI>
        ///		 <LI>iID_LoaiTaiSan</LI>
        ///		 <LI>sSoToTrinh</LI>
        ///		 <LI>sTenToTrinh</LI>
        ///		 <LI>daNgayLap</LI>
        ///		 <LI>sMaChiNhanh_Gui</LI>
        ///		 <LI>sNguoiTao</LI>
        ///		 <LI>daNgayTao</LI>
        ///		 <LI>iIddmTrangThai</LI>
        ///		 <LI>sNoiDung</LI>
        ///		 <LI>bTonTai</LI>
        ///		 <LI>sNguoiSua</LI>
        ///		 <LI>daNgaySua</LI>
        ///		 <LI>iIdVanBan_VPS</LI>
        ///		 <LI>sCanCu</LI>
        /// </UL>
        /// Will fill all properties corresponding with a field in the table with the value of the row selected.
        /// </remarks>
       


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
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ToTrinh");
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
                    throw new Exception("Stored Procedure 'pr_ToTrinh_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::SelectAll::Error occured.", ex);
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


        public SqlInt32 iIddmLoaiDonHang
        {
            get
            {
                return m_iIddmLoaiDonHang;
            }
            set
            {
                SqlInt32 iIddmLoaiDonHangTmp = (SqlInt32)value;
                if (iIddmLoaiDonHangTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIddmLoaiDonHang", "iIddmLoaiDonHang can't be NULL");
                }
                m_iIddmLoaiDonHang = value;
            }
        }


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


        public SqlString sSoToTrinh
        {
            get
            {
                return m_sSoToTrinh;
            }
            set
            {
                SqlString sSoToTrinhTmp = (SqlString)value;
                if (sSoToTrinhTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sSoToTrinh", "sSoToTrinh can't be NULL");
                }
                m_sSoToTrinh = value;
            }
        }


        public SqlString sTenToTrinh
        {
            get
            {
                return m_sTenToTrinh;
            }
            set
            {
                SqlString sTenToTrinhTmp = (SqlString)value;
                if (sTenToTrinhTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTenToTrinh", "sTenToTrinh can't be NULL");
                }
                m_sTenToTrinh = value;
            }
        }


        public SqlDateTime daNgayLap
        {
            get
            {
                return m_daNgayLap;
            }
            set
            {
                SqlDateTime daNgayLapTmp = (SqlDateTime)value;
                if (daNgayLapTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgayLap", "daNgayLap can't be NULL");
                }
                m_daNgayLap = value;
            }
        }


        public SqlString sMaChiNhanh_Gui
        {
            get
            {
                return m_sMaChiNhanh_Gui;
            }
            set
            {
                SqlString sMaChiNhanh_GuiTmp = (SqlString)value;
                if (sMaChiNhanh_GuiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sMaChiNhanh_Gui", "sMaChiNhanh_Gui can't be NULL");
                }
                m_sMaChiNhanh_Gui = value;
            }
        }


        public SqlString sNguoiTao
        {
            get
            {
                return m_sNguoiTao;
            }
            set
            {
                SqlString sNguoiTaoTmp = (SqlString)value;
                if (sNguoiTaoTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sNguoiTao", "sNguoiTao can't be NULL");
                }
                m_sNguoiTao = value;
            }
        }


        public SqlDateTime daNgayTao
        {
            get
            {
                return m_daNgayTao;
            }
            set
            {
                SqlDateTime daNgayTaoTmp = (SqlDateTime)value;
                if (daNgayTaoTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgayTao", "daNgayTao can't be NULL");
                }
                m_daNgayTao = value;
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
                SqlInt32 iIddmTrangThaiTmp = (SqlInt32)value;
                if (iIddmTrangThaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIddmTrangThai", "iIddmTrangThai can't be NULL");
                }
                m_iIddmTrangThai = value;
            }
        }


        public SqlString sNoiDung
        {
            get
            {
                return m_sNoiDung;
            }
            set
            {
                SqlString sNoiDungTmp = (SqlString)value;
                if (sNoiDungTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sNoiDung", "sNoiDung can't be NULL");
                }
                m_sNoiDung = value;
            }
        }


        public SqlBoolean bTonTai
        {
            get
            {
                return m_bTonTai;
            }
            set
            {
                SqlBoolean bTonTaiTmp = (SqlBoolean)value;
                if (bTonTaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("bTonTai", "bTonTai can't be NULL");
                }
                m_bTonTai = value;
            }
        }


        public SqlString sNguoiSua
        {
            get
            {
                return m_sNguoiSua;
            }
            set
            {
                SqlString sNguoiSuaTmp = (SqlString)value;
                if (sNguoiSuaTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sNguoiSua", "sNguoiSua can't be NULL");
                }
                m_sNguoiSua = value;
            }
        }


        public SqlDateTime daNgaySua
        {
            get
            {
                return m_daNgaySua;
            }
            set
            {
                SqlDateTime daNgaySuaTmp = (SqlDateTime)value;
                if (daNgaySuaTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgaySua", "daNgaySua can't be NULL");
                }
                m_daNgaySua = value;
            }
        }


        public SqlInt32 iIdVanBan_VPS
        {
            get
            {
                return m_iIdVanBan_VPS;
            }
            set
            {
                SqlInt32 iIdVanBan_VPSTmp = (SqlInt32)value;
                if (iIdVanBan_VPSTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iIdVanBan_VPS", "iIdVanBan_VPS can't be NULL");
                }
                m_iIdVanBan_VPS = value;
            }
        }


        public SqlString sCanCu
        {
            get
            {
                return m_sCanCu;
            }
            set
            {
                SqlString sCanCuTmp = (SqlString)value;
                if (sCanCuTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sCanCu", "sCanCu can't be NULL");
                }
                m_sCanCu = value;
            }
        }
        #endregion
	}
}
