using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsKho_PhieuXuat : clsDBInteractionTaiSan
	{

        #region Class Member Declarations
        private SqlBoolean m_bTonTai, m_bIsChuyenDonVi_QL;
        private SqlDateTime m_daNgayXuat, m_daNgayTao, m_daNgaySua;
        private SqlInt32 m_iIddmLoaiPhieuXuat, m_iIddmTrangThai, m_iID_PhieuXuat, m_iID_ToTrinh, m_iIdPhieuNhap, m_iID_KhoXuat, m_iID_DonViNgoai, m_iIdQuyetDinhDieuChuyen;
        private SqlString m_sChiNhanh_Nhan, m_sNguoiSua, m_sSoPhieuXuat, m_sLyDo, m_sGhiChu, m_sNguoiTao, m_sNhanVien_Nhan;
        #endregion


        public clsKho_PhieuXuat()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KhoXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KhoXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sChiNhanh_Nhan", SqlDbType.VarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sChiNhanh_Nhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoPhieuXuat", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sLyDo", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sLyDo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayXuat", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVien_Nhan", SqlDbType.VarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVien_Nhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidQuyetDinhDieuChuyen", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdQuyetDinhDieuChuyen));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiPhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bIsChuyenDonVi_QL", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsChuyenDonVi_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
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
                m_iID_PhieuXuat = (SqlInt32)scmCmdToExecute.Parameters["@iID_PhieuXuat"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_KhoXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_KhoXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sChiNhanh_Nhan", SqlDbType.VarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sChiNhanh_Nhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoPhieuXuat", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sLyDo", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sLyDo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayXuat", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNhanVien_Nhan", SqlDbType.VarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNhanVien_Nhan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidQuyetDinhDieuChuyen", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdQuyetDinhDieuChuyen));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiPhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiPhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bIsChuyenDonVi_QL", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsChuyenDonVi_QL));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_PhieuXuat");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_PhieuXuat = (Int32)dtToReturn.Rows[0]["ID_PhieuXuat"];
                    m_iID_KhoXuat = dtToReturn.Rows[0]["ID_KhoXuat"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_KhoXuat"];
                    m_iID_DonViNgoai = dtToReturn.Rows[0]["ID_DonViNgoai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_DonViNgoai"];
                    m_sChiNhanh_Nhan = dtToReturn.Rows[0]["ChiNhanh_Nhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["ChiNhanh_Nhan"];
                    m_sSoPhieuXuat = dtToReturn.Rows[0]["SoPhieuXuat"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoPhieuXuat"];
                    m_sLyDo = dtToReturn.Rows[0]["LyDo"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["LyDo"];
                    m_daNgayXuat = dtToReturn.Rows[0]["NgayXuat"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayXuat"];
                    m_sNhanVien_Nhan = dtToReturn.Rows[0]["NhanVien_Nhan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NhanVien_Nhan"];
                    m_iIdQuyetDinhDieuChuyen = dtToReturn.Rows[0]["idQuyetDinhDieuChuyen"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idQuyetDinhDieuChuyen"];
                    m_iIdPhieuNhap = dtToReturn.Rows[0]["idPhieuNhap"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idPhieuNhap"];
                    m_iIddmLoaiPhieuXuat = dtToReturn.Rows[0]["iddmLoaiPhieuXuat"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmLoaiPhieuXuat"];
                    m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_bTonTai = dtToReturn.Rows[0]["TonTai"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["TonTai"];
                    m_iID_ToTrinh = dtToReturn.Rows[0]["ID_ToTrinh"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_ToTrinh"];
                    m_sNguoiTao = (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    m_bIsChuyenDonVi_QL = dtToReturn.Rows[0]["IsChuyenDonVi_QL"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["IsChuyenDonVi_QL"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_PhieuXuat");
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_PhieuXuat
        {
            get
            {
                return m_iID_PhieuXuat;
            }
            set
            {
                SqlInt32 iID_PhieuXuatTmp = (SqlInt32)value;
                if (iID_PhieuXuatTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_PhieuXuat", "iID_PhieuXuat can't be NULL");
                }
                m_iID_PhieuXuat = value;
            }
        }


        public SqlInt32 iID_KhoXuat
        {
            get
            {
                return m_iID_KhoXuat;
            }
            set
            {
                m_iID_KhoXuat = value;
            }
        }


        public SqlInt32 iID_DonViNgoai
        {
            get
            {
                return m_iID_DonViNgoai;
            }
            set
            {
                m_iID_DonViNgoai = value;
            }
        }


        public SqlString sChiNhanh_Nhan
        {
            get
            {
                return m_sChiNhanh_Nhan;
            }
            set
            {
                m_sChiNhanh_Nhan = value;
            }
        }


        public SqlString sSoPhieuXuat
        {
            get
            {
                return m_sSoPhieuXuat;
            }
            set
            {
                m_sSoPhieuXuat = value;
            }
        }


        public SqlString sLyDo
        {
            get
            {
                return m_sLyDo;
            }
            set
            {
                m_sLyDo = value;
            }
        }


        public SqlDateTime daNgayXuat
        {
            get
            {
                return m_daNgayXuat;
            }
            set
            {
                m_daNgayXuat = value;
            }
        }


        public SqlString sNhanVien_Nhan
        {
            get
            {
                return m_sNhanVien_Nhan;
            }
            set
            {
                m_sNhanVien_Nhan = value;
            }
        }


        public SqlInt32 iIdQuyetDinhDieuChuyen
        {
            get
            {
                return m_iIdQuyetDinhDieuChuyen;
            }
            set
            {
                m_iIdQuyetDinhDieuChuyen = value;
            }
        }


        public SqlInt32 iIdPhieuNhap
        {
            get
            {
                return m_iIdPhieuNhap;
            }
            set
            {
                m_iIdPhieuNhap = value;
            }
        }


        public SqlInt32 iIddmLoaiPhieuXuat
        {
            get
            {
                return m_iIddmLoaiPhieuXuat;
            }
            set
            {
                m_iIddmLoaiPhieuXuat = value;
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


        public SqlBoolean bTonTai
        {
            get
            {
                return m_bTonTai;
            }
            set
            {
                m_bTonTai = value;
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
                m_iID_ToTrinh = value;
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


        public SqlString sNguoiSua
        {
            get
            {
                return m_sNguoiSua;
            }
            set
            {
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
                m_daNgaySua = value;
            }
        }


        public SqlBoolean bIsChuyenDonVi_QL
        {
            get
            {
                return m_bIsChuyenDonVi_QL;
            }
            set
            {
                m_bIsChuyenDonVi_QL = value;
            }
        }
        #endregion
	}
}
