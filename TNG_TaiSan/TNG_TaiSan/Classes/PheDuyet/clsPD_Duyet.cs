using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsPD_Duyet : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlDateTime m_daThoiGianDuyet, m_daThoiGianGui;
        private SqlInt32 m_iID, m_iThuTuDuyet, m_iID_LoaiToTrinh, m_iID_LoaiPhieuNhap, m_iID_LoaiPhieuXuat;
        private SqlString m_sTenBangThongTin, m_sID_ThongTin, m_sGhiChuDuyet, m_sNhanVienGui, m_sNhanVienDuyet, m_sChucVu;
        #endregion


        public clsPD_Duyet()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_PD_Duyet_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBangThongTin", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBangThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sID_ThongTin", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sID_ThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiPhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienGui", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienGui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianGui", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianGui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienDuyet", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sChucVu", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sChucVu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iThuTuDuyet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iThuTuDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianDuyet", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChuDuyet", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChuDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiToTrinh));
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
                    throw new Exception("Stored Procedure 'pr_PD_Duyet_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsPD_Duyet::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_PD_Duyet_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBangThongTin", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBangThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sID_ThongTin", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sID_ThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiPhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienGui", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienGui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianGui", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianGui));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVienDuyet", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVienDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sChucVu", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sChucVu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iThuTuDuyet", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iThuTuDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianDuyet", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChuDuyet", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChuDuyet));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_LoaiToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_LoaiToTrinh));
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
                    throw new Exception("Stored Procedure 'pr_PD_Duyet_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsPD_Duyet::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_PD_Duyet_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_PD_Duyet_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsPD_Duyet::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_PD_Duyet_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("PD_Duyet");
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
                    throw new Exception("Stored Procedure 'pr_PD_Duyet_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_sTenBangThongTin = dtToReturn.Rows[0]["TenBangThongTin"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenBangThongTin"];
                    m_sID_ThongTin = dtToReturn.Rows[0]["ID_ThongTin"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["ID_ThongTin"];
                    m_iID_LoaiPhieuXuat = dtToReturn.Rows[0]["ID_LoaiPhieuXuat"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_LoaiPhieuXuat"];
                    m_iID_LoaiPhieuNhap = dtToReturn.Rows[0]["ID_LoaiPhieuNhap"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_LoaiPhieuNhap"];
                    m_sNhanVienGui = dtToReturn.Rows[0]["NhanVienGui"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NhanVienGui"];
                    m_daThoiGianGui = dtToReturn.Rows[0]["ThoiGianGui"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianGui"];
                    m_sNhanVienDuyet = dtToReturn.Rows[0]["NhanVienDuyet"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NhanVienDuyet"];
                    m_sChucVu = dtToReturn.Rows[0]["ChucVu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["ChucVu"];
                    m_iThuTuDuyet = dtToReturn.Rows[0]["ThuTuDuyet"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ThuTuDuyet"];
                    m_daThoiGianDuyet = dtToReturn.Rows[0]["ThoiGianDuyet"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianDuyet"];
                    m_sGhiChuDuyet = dtToReturn.Rows[0]["GhiChuDuyet"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChuDuyet"];
                    m_iID_LoaiToTrinh = dtToReturn.Rows[0]["ID_LoaiToTrinh"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_LoaiToTrinh"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsPD_Duyet::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_PD_Duyet_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("PD_Duyet");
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
                    throw new Exception("Stored Procedure 'pr_PD_Duyet_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsPD_Duyet::SelectAll::Error occured.", ex);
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


        public SqlString sTenBangThongTin
        {
            get
            {
                return m_sTenBangThongTin;
            }
            set
            {
                m_sTenBangThongTin = value;
            }
        }


        public SqlString sID_ThongTin
        {
            get
            {
                return m_sID_ThongTin;
            }
            set
            {
                m_sID_ThongTin = value;
            }
        }


        public SqlInt32 iID_LoaiPhieuXuat
        {
            get
            {
                return m_iID_LoaiPhieuXuat;
            }
            set
            {
                m_iID_LoaiPhieuXuat = value;
            }
        }


        public SqlInt32 iID_LoaiPhieuNhap
        {
            get
            {
                return m_iID_LoaiPhieuNhap;
            }
            set
            {
                m_iID_LoaiPhieuNhap = value;
            }
        }


        public SqlString sNhanVienGui
        {
            get
            {
                return m_sNhanVienGui;
            }
            set
            {
                m_sNhanVienGui = value;
            }
        }


        public SqlDateTime daThoiGianGui
        {
            get
            {
                return m_daThoiGianGui;
            }
            set
            {
                m_daThoiGianGui = value;
            }
        }


        public SqlString sNhanVienDuyet
        {
            get
            {
                return m_sNhanVienDuyet;
            }
            set
            {
                m_sNhanVienDuyet = value;
            }
        }


        public SqlString sChucVu
        {
            get
            {
                return m_sChucVu;
            }
            set
            {
                m_sChucVu = value;
            }
        }


        public SqlInt32 iThuTuDuyet
        {
            get
            {
                return m_iThuTuDuyet;
            }
            set
            {
                m_iThuTuDuyet = value;
            }
        }


        public SqlDateTime daThoiGianDuyet
        {
            get
            {
                return m_daThoiGianDuyet;
            }
            set
            {
                m_daThoiGianDuyet = value;
            }
        }


        public SqlString sGhiChuDuyet
        {
            get
            {
                return m_sGhiChuDuyet;
            }
            set
            {
                m_sGhiChuDuyet = value;
            }
        }


        public SqlInt32 iID_LoaiToTrinh
        {
            get
            {
                return m_iID_LoaiToTrinh;
            }
            set
            {
                m_iID_LoaiToTrinh = value;
            }
        }
        #endregion
	}
}
