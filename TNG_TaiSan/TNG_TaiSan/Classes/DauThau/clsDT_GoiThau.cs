using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;

namespace TNG_TaiSan
{
    public class clsDT_GoiThau : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlDateTime m_daThoiGianMoThau, m_daApDung_DenNgay, m_daApDung_TuNgay, m_daNgayTao, m_daThoiGianPhatHanh, m_daThoiGianDongThau;
        private SqlInt32 m_iNam, m_iID, m_iID_LoaiTaiSan, m_iIddmTrangThai;
        private SqlString m_sTenGoiThau, m_sNguoiTao;
        #endregion


        public clsDT_GoiThau()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DT_GoiThau_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenGoiThau", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenGoiThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianPhatHanh", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianPhatHanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianDongThau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianDongThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianMoThau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianMoThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daApDung_TuNgay", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daApDung_TuNgay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daApDung_DenNgay", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daApDung_DenNgay));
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
                    throw new Exception("Stored Procedure 'pr_DT_GoiThau_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_GoiThau::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_DT_GoiThau_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenGoiThau", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenGoiThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianPhatHanh", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianPhatHanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianDongThau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianDongThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianMoThau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianMoThau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daApDung_TuNgay", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daApDung_TuNgay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daApDung_DenNgay", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daApDung_DenNgay));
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
                    throw new Exception("Stored Procedure 'pr_DT_GoiThau_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_GoiThau::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_DT_GoiThau_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_DT_GoiThau_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_GoiThau::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_DT_GoiThau_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DT_GoiThau");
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
                    throw new Exception("Stored Procedure 'pr_DT_GoiThau_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_iNam = (Int32)dtToReturn.Rows[0]["Nam"];
                    m_iID_LoaiTaiSan = dtToReturn.Rows[0]["ID_LoaiTaiSan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_LoaiTaiSan"];
                    m_sTenGoiThau = dtToReturn.Rows[0]["TenGoiThau"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenGoiThau"];
                    m_daThoiGianPhatHanh = dtToReturn.Rows[0]["ThoiGianPhatHanh"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianPhatHanh"];
                    m_daThoiGianDongThau = dtToReturn.Rows[0]["ThoiGianDongThau"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianDongThau"];
                    m_daThoiGianMoThau = dtToReturn.Rows[0]["ThoiGianMoThau"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianMoThau"];
                    m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                    m_sNguoiTao = dtToReturn.Rows[0]["NguoiTao"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = dtToReturn.Rows[0]["NgayTao"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_daApDung_TuNgay = dtToReturn.Rows[0]["ApDung_TuNgay"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ApDung_TuNgay"];
                    m_daApDung_DenNgay = dtToReturn.Rows[0]["ApDung_DenNgay"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ApDung_DenNgay"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_GoiThau::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_DT_GoiThau_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DT_GoiThau");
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
                    throw new Exception("Stored Procedure 'pr_DT_GoiThau_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_GoiThau::SelectAll::Error occured.", ex);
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


        public SqlInt32 iID_LoaiTaiSan
        {
            get
            {
                return m_iID_LoaiTaiSan;
            }
            set
            {
                m_iID_LoaiTaiSan = value;
            }
        }


        public SqlString sTenGoiThau
        {
            get
            {
                return m_sTenGoiThau;
            }
            set
            {
                m_sTenGoiThau = value;
            }
        }


        public SqlDateTime daThoiGianPhatHanh
        {
            get
            {
                return m_daThoiGianPhatHanh;
            }
            set
            {
                m_daThoiGianPhatHanh = value;
            }
        }


        public SqlDateTime daThoiGianDongThau
        {
            get
            {
                return m_daThoiGianDongThau;
            }
            set
            {
                m_daThoiGianDongThau = value;
            }
        }


        public SqlDateTime daThoiGianMoThau
        {
            get
            {
                return m_daThoiGianMoThau;
            }
            set
            {
                m_daThoiGianMoThau = value;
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


        public SqlString sNguoiTao
        {
            get
            {
                return m_sNguoiTao;
            }
            set
            {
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
                m_daNgayTao = value;
            }
        }


        public SqlDateTime daApDung_TuNgay
        {
            get
            {
                return m_daApDung_TuNgay;
            }
            set
            {
                m_daApDung_TuNgay = value;
            }
        }


        public SqlDateTime daApDung_DenNgay
        {
            get
            {
                return m_daApDung_DenNgay;
            }
            set
            {
                m_daApDung_DenNgay = value;
            }
        }
        #endregion
	}
}
