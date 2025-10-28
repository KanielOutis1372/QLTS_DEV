using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsTL_BienBanTiepNhan : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bIsXacNhan;
        private SqlDateTime m_daThoiGianTiepNhan;
        private SqlInt32 m_iID, m_iTrangThai;
        private SqlString m_sNguoiGiaoXacNhan, m_sNguoiXacNhan, m_sGhiChu, m_sTenBienBan, m_sMaChiNhanh, m_sNguoiBanGiao, m_sNguoiTiepNhan;
        #endregion


        public clsTL_BienBanTiepNhan()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TL_BienBanTiepNhan_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBienBan", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianTiepNhan", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianTiepNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTiepNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTiepNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiBanGiao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiBanGiao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisXacNhan", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiXacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiGiaoXacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiGiaoXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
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
                m_iID = (SqlInt32)scmCmdToExecute.Parameters["@iID"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_TL_BienBanTiepNhan_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTL_BienBanTiepNhan::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TL_BienBanTiepNhan_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBienBan", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianTiepNhan", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianTiepNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTiepNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTiepNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiBanGiao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiBanGiao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisXacNhan", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiXacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiGiaoXacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiGiaoXacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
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
                    throw new Exception("Stored Procedure 'pr_TL_BienBanTiepNhan_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTL_BienBanTiepNhan::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TL_BienBanTiepNhan_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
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
                    throw new Exception("Stored Procedure 'pr_TL_BienBanTiepNhan_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTL_BienBanTiepNhan::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TL_BienBanTiepNhan_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("TL_BienBanTiepNhan");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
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
                    throw new Exception("Stored Procedure 'pr_TL_BienBanTiepNhan_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_sMaChiNhanh = dtToReturn.Rows[0]["MaChiNhanh"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh"];
                    m_sTenBienBan = dtToReturn.Rows[0]["TenBienBan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenBienBan"];
                    m_daThoiGianTiepNhan = dtToReturn.Rows[0]["ThoiGianTiepNhan"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianTiepNhan"];
                    m_sNguoiTiepNhan = dtToReturn.Rows[0]["NguoiTiepNhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiTiepNhan"];
                    m_sNguoiBanGiao = dtToReturn.Rows[0]["NguoiBanGiao"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiBanGiao"];
                    m_bIsXacNhan = dtToReturn.Rows[0]["isXacNhan"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["isXacNhan"];
                    m_sNguoiXacNhan = dtToReturn.Rows[0]["NguoiXacNhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiXacNhan"];
                    m_sNguoiGiaoXacNhan = dtToReturn.Rows[0]["NguoiGiaoXacNhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiGiaoXacNhan"];
                    m_iTrangThai = dtToReturn.Rows[0]["TrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["TrangThai"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTL_BienBanTiepNhan::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TL_BienBanTiepNhan_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("TL_BienBanTiepNhan");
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
                    throw new Exception("Stored Procedure 'pr_TL_BienBanTiepNhan_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTL_BienBanTiepNhan::SelectAll::Error occured.", ex);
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


        public SqlString sTenBienBan
        {
            get
            {
                return m_sTenBienBan;
            }
            set
            {
                m_sTenBienBan = value;
            }
        }


        public SqlDateTime daThoiGianTiepNhan
        {
            get
            {
                return m_daThoiGianTiepNhan;
            }
            set
            {
                m_daThoiGianTiepNhan = value;
            }
        }


        public SqlString sNguoiTiepNhan
        {
            get
            {
                return m_sNguoiTiepNhan;
            }
            set
            {
                m_sNguoiTiepNhan = value;
            }
        }


        public SqlString sNguoiBanGiao
        {
            get
            {
                return m_sNguoiBanGiao;
            }
            set
            {
                m_sNguoiBanGiao = value;
            }
        }


        public SqlBoolean bIsXacNhan
        {
            get
            {
                return m_bIsXacNhan;
            }
            set
            {
                m_bIsXacNhan = value;
            }
        }


        public SqlString sNguoiXacNhan
        {
            get
            {
                return m_sNguoiXacNhan;
            }
            set
            {
                m_sNguoiXacNhan = value;
            }
        }


        public SqlString sNguoiGiaoXacNhan
        {
            get
            {
                return m_sNguoiGiaoXacNhan;
            }
            set
            {
                m_sNguoiGiaoXacNhan = value;
            }
        }


        public SqlInt32 iTrangThai
        {
            get
            {
                return m_iTrangThai;
            }
            set
            {
                m_iTrangThai = value;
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
                m_sGhiChu = value;
            }
        }
        #endregion
	}
}
