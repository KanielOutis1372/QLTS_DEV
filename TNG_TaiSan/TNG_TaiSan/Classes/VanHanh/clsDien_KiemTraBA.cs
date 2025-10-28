using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;
using TNG_SYSDB;

namespace TNG_TaiSan.Classes
{
    public partial class clsDien_KiemTraBA : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlInt32 m_iID_KiemTra;
        private SqlString m_sTenDangNhap_Lap, m_sTenDangNhap_SuaCuoi, m_sTenDangNhap_XacNhan;
        private SqlDateTime m_daNgay_XacNhan, m_daNgay_KiemTra, m_daNgay_Lap, m_daNgay_SuaCuoi;
        private SqlByte m_byTrangThai;
        #endregion
        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_KiemTra", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_KiemTra));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Lap", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Lap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_SuaCuoi", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_SuaCuoi", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_XacNhan", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_XacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_XacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_XacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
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
                m_iID_KiemTra = (SqlInt32)scmCmdToExecute.Parameters["@iID_KiemTra"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KiemTra", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KiemTra));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_KiemTra", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_KiemTra));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Lap", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Lap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_SuaCuoi", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_SuaCuoi", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_XacNhan", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_XacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_XacNhan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_XacNhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Dien_KiemTraBA_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Dien_KiemTraBA");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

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
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Dien_KiemTraBA_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_KiemTra = (Int32)dtToReturn.Rows[0]["ID_KiemTra"];
                    m_daNgay_KiemTra = (DateTime)dtToReturn.Rows[0]["Ngay_KiemTra"];
                    m_daNgay_Lap = (DateTime)dtToReturn.Rows[0]["Ngay_Lap"];
                    m_sTenDangNhap_Lap = (string)dtToReturn.Rows[0]["TenDangNhap_Lap"];
                    m_daNgay_SuaCuoi = (DateTime)dtToReturn.Rows[0]["Ngay_SuaCuoi"];
                    m_sTenDangNhap_SuaCuoi = (string)dtToReturn.Rows[0]["TenDangNhap_SuaCuoi"];
                    m_daNgay_XacNhan = dtToReturn.Rows[0]["Ngay_XacNhan"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["Ngay_XacNhan"];
                    m_sTenDangNhap_XacNhan = dtToReturn.Rows[0]["TenDangNhap_XacNhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenDangNhap_XacNhan"];
                    m_byTrangThai = (byte)dtToReturn.Rows[0]["TrangThai"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDien_KiemTraBA::SelectOne::Error occured.", ex);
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


        public SqlDateTime daNgay_KiemTra
        {
            get
            {
                return m_daNgay_KiemTra;
            }
            set
            {
                SqlDateTime daNgay_KiemTraTmp = (SqlDateTime)value;
                if (daNgay_KiemTraTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgay_KiemTra", "daNgay_KiemTra can't be NULL");
                }
                m_daNgay_KiemTra = value;
            }
        }


        public SqlDateTime daNgay_Lap
        {
            get
            {
                return m_daNgay_Lap;
            }
            set
            {
                SqlDateTime daNgay_LapTmp = (SqlDateTime)value;
                if (daNgay_LapTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgay_Lap", "daNgay_Lap can't be NULL");
                }
                m_daNgay_Lap = value;
            }
        }


        public SqlString sTenDangNhap_Lap
        {
            get
            {
                return m_sTenDangNhap_Lap;
            }
            set
            {
                SqlString sTenDangNhap_LapTmp = (SqlString)value;
                if (sTenDangNhap_LapTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTenDangNhap_Lap", "sTenDangNhap_Lap can't be NULL");
                }
                m_sTenDangNhap_Lap = value;
            }
        }


        public SqlDateTime daNgay_SuaCuoi
        {
            get
            {
                return m_daNgay_SuaCuoi;
            }
            set
            {
                SqlDateTime daNgay_SuaCuoiTmp = (SqlDateTime)value;
                if (daNgay_SuaCuoiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daNgay_SuaCuoi", "daNgay_SuaCuoi can't be NULL");
                }
                m_daNgay_SuaCuoi = value;
            }
        }


        public SqlString sTenDangNhap_SuaCuoi
        {
            get
            {
                return m_sTenDangNhap_SuaCuoi;
            }
            set
            {
                SqlString sTenDangNhap_SuaCuoiTmp = (SqlString)value;
                if (sTenDangNhap_SuaCuoiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTenDangNhap_SuaCuoi", "sTenDangNhap_SuaCuoi can't be NULL");
                }
                m_sTenDangNhap_SuaCuoi = value;
            }
        }


        public SqlDateTime daNgay_XacNhan
        {
            get
            {
                return m_daNgay_XacNhan;
            }
            set
            {
                m_daNgay_XacNhan = value;
            }
        }


        public SqlString sTenDangNhap_XacNhan
        {
            get
            {
                return m_sTenDangNhap_XacNhan;
            }
            set
            {
                m_sTenDangNhap_XacNhan = value;
            }
        }


        public SqlByte byTrangThai
        {
            get
            {
                return m_byTrangThai;
            }
            set
            {
                SqlByte byTrangThaiTmp = (SqlByte)value;
                if (byTrangThaiTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("byTrangThai", "byTrangThai can't be NULL");
                }
                m_byTrangThai = value;
            }
        }
    }
}
