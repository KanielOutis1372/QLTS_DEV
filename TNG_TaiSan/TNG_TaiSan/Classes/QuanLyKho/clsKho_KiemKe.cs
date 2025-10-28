using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsKho_KiemKe : clsDBInteractionTaiSan
	{
        //#region Class Member Declarations
        //private SqlBoolean m_bTonTai;
        //private SqlDateTime m_daThoiGianChotSo, m_daNgayTao, m_daThoiGianKetThuc, m_daThoiGianBatDau;
        //private SqlInt32 m_iIddmTrangThai, m_iIdLoaiTS, m_iID_Kho, m_iID;
        //private SqlString m_sSoBienBan, m_sNoiDung, m_sNguoiTao, m_sTenBienBan;
        //#endregion
        #region Class Member Declarations
        private SqlBoolean m_bTonTai;
        private SqlDateTime m_daThoiGianBatDau, m_daThoiGianChotSo, m_daThoiGianKetThuc, m_daNgaySua, m_daNgayTao;
        private SqlInt32 m_iIdLoaiKiemKe, m_iID_Kho, m_iIddmTrangThai, m_iID, m_iIdLoaiTS;
        private SqlString m_sNoiDung, m_sChiNhanhLap, m_sNguoiSua, m_sTenBienBan, m_sSoBienBan, m_sNguoiTao, m_sNguoiKiemKe;
        #endregion

        public clsKho_KiemKe()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_KiemKe_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_Kho", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_Kho));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoBienBan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBienBan", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianChotSo", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianChotSo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianBatDau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianBatDau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianKetThuc", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianKetThuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiTS));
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
                    throw new Exception("Stored Procedure 'pr_Kho_KiemKe_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_KiemKe::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_KiemKe_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_Kho", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_Kho));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoBienBan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenBienBan", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianChotSo", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianChotSo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianBatDau", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianBatDau));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daThoiGianKetThuc", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daThoiGianKetThuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiTS));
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
                    throw new Exception("Stored Procedure 'pr_Kho_KiemKe_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_KiemKe::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_KiemKe_Delete]";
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
                    throw new Exception("Stored Procedure 'pr_Kho_KiemKe_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_KiemKe::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_KiemKe_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_KiemKe");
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
                    throw new Exception("Stored Procedure 'pr_Kho_KiemKe_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID = (Int32)dtToReturn.Rows[0]["ID"];
                    m_iID_Kho = dtToReturn.Rows[0]["ID_Kho"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_Kho"];
                    m_sSoBienBan = dtToReturn.Rows[0]["SoBienBan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoBienBan"];
                    m_sTenBienBan = dtToReturn.Rows[0]["TenBienBan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenBienBan"];
                    m_sNoiDung = dtToReturn.Rows[0]["NoiDung"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NoiDung"];
                    m_daThoiGianChotSo = dtToReturn.Rows[0]["ThoiGianChotSo"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianChotSo"];
                    m_daThoiGianBatDau = (DateTime)dtToReturn.Rows[0]["ThoiGianBatDau"];
                    m_daThoiGianKetThuc = dtToReturn.Rows[0]["ThoiGianKetThuc"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["ThoiGianKetThuc"];
                    m_sNguoiTao = (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                    m_bTonTai = (bool)dtToReturn.Rows[0]["TonTai"];
                    m_iIdLoaiTS = dtToReturn.Rows[0]["idLoaiTS"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiTS"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_KiemKe::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_KiemKe_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_KiemKe");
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
                    throw new Exception("Stored Procedure 'pr_Kho_KiemKe_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_KiemKe::SelectAll::Error occured.", ex);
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


        public SqlInt32 iID_Kho
        {
            get
            {
                return m_iID_Kho;
            }
            set
            {
                m_iID_Kho = value;
            }
        }
        public SqlInt32 iIdLoaiKiemKe
        {
            get
            {
                return m_iIdLoaiKiemKe;
            }
            set
            {
                m_iIdLoaiKiemKe = value;
            }
        }

        public SqlString sChiNhanhLap
        {
            get
            {
                return m_sChiNhanhLap;
            }
            set
            {
                m_sChiNhanhLap = value;
            }
        }
        public SqlString sSoBienBan
        {
            get
            {
                return m_sSoBienBan;
            }
            set
            {
                m_sSoBienBan = value;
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


        public SqlString sNoiDung
        {
            get
            {
                return m_sNoiDung;
            }
            set
            {
                m_sNoiDung = value;
            }
        }


        public SqlDateTime daThoiGianChotSo
        {
            get
            {
                return m_daThoiGianChotSo;
            }
            set
            {
                m_daThoiGianChotSo = value;
            }
        }


        public SqlDateTime daThoiGianBatDau
        {
            get
            {
                return m_daThoiGianBatDau;
            }
            set
            {
                SqlDateTime daThoiGianBatDauTmp = (SqlDateTime)value;
                if (daThoiGianBatDauTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("daThoiGianBatDau", "daThoiGianBatDau can't be NULL");
                }
                m_daThoiGianBatDau = value;
            }
        }


        public SqlDateTime daThoiGianKetThuc
        {
            get
            {
                return m_daThoiGianKetThuc;
            }
            set
            {
                m_daThoiGianKetThuc = value;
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
                m_iIddmTrangThai = value;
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


        public SqlInt32 iIdLoaiTS
        {
            get
            {
                return m_iIdLoaiTS;
            }
            set
            {
                m_iIdLoaiTS = value;
            }
        }
        #endregion
        
	}
}
