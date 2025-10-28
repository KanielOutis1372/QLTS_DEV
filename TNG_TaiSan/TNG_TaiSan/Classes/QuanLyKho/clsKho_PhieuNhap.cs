using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;


namespace TNG_TaiSan.Classes
{
    public partial class clsKho_PhieuNhap : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlBoolean m_bTonTai, m_bIsChuyenDonVi_QL;
        private SqlDateTime m_daNgayNhap, m_daNgayTao, m_daNgaySua;
        private SqlInt32 m_iIddmLoaiPhieuNhap, m_iIddmTrangThai, m_iID_PhieuNhap, m_iID_BienBanGD, m_iID_DMKhoTS, m_iIdLoaiTaiSan, m_iID_PhieuXuat;
        private SqlString m_sSoPhieuNhap, m_sNguoiTao, m_sNguoiSua, m_sGhiChu, m_sNoiDung;
        #endregion


        public clsKho_PhieuNhap()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DMKhoTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DMKhoTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoPhieuNhap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayNhap", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bIsChuyenDonVi_QL", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsChuyenDonVi_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuNhap", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuNhap));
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
                m_iID_PhieuNhap = (SqlInt32)scmCmdToExecute.Parameters["@iID_PhieuNhap"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DMKhoTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DMKhoTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoPhieuNhap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayNhap", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidLoaiTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdLoaiTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmLoaiPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmLoaiPhieuNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuNhap));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_PhieuNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_PhieuNhap));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_PhieuNhap = (Int32)dtToReturn.Rows[0]["ID_PhieuNhap"];
                    m_iID_DMKhoTS = dtToReturn.Rows[0]["ID_DMKhoTS"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_DMKhoTS"];
                    m_sSoPhieuNhap = dtToReturn.Rows[0]["SoPhieuNhap"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoPhieuNhap"];
                    m_sNoiDung = dtToReturn.Rows[0]["NoiDung"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NoiDung"];
                    m_daNgayNhap = dtToReturn.Rows[0]["NgayNhap"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayNhap"];
                    m_iID_BienBanGD = dtToReturn.Rows[0]["ID_BienBanGD"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_BienBanGD"];
                    m_iID_PhieuXuat = dtToReturn.Rows[0]["ID_PhieuXuat"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_PhieuXuat"];
                    m_iIdLoaiTaiSan = dtToReturn.Rows[0]["idLoaiTaiSan"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["idLoaiTaiSan"];
                    m_iIddmLoaiPhieuNhap = dtToReturn.Rows[0]["iddmLoaiPhieuNhap"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmLoaiPhieuNhap"];
                    m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                    m_bTonTai = dtToReturn.Rows[0]["TonTai"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["TonTai"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_sNguoiTao = dtToReturn.Rows[0]["NguoiTao"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = dtToReturn.Rows[0]["NgayTao"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    m_bIsChuyenDonVi_QL = dtToReturn.Rows[0]["IsChuyenDonVi_QL"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["IsChuyenDonVi_QL"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Kho_PhieuNhap");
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_PhieuNhap
        {
            get
            {
                return m_iID_PhieuNhap;
            }
            set
            {
                SqlInt32 iID_PhieuNhapTmp = (SqlInt32)value;
                if (iID_PhieuNhapTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_PhieuNhap", "iID_PhieuNhap can't be NULL");
                }
                m_iID_PhieuNhap = value;
            }
        }


        public SqlInt32 iID_DMKhoTS
        {
            get
            {
                return m_iID_DMKhoTS;
            }
            set
            {
                m_iID_DMKhoTS = value;
            }
        }


        public SqlString sSoPhieuNhap
        {
            get
            {
                return m_sSoPhieuNhap;
            }
            set
            {
                m_sSoPhieuNhap = value;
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


        public SqlDateTime daNgayNhap
        {
            get
            {
                return m_daNgayNhap;
            }
            set
            {
                m_daNgayNhap = value;
            }
        }


        public SqlInt32 iID_BienBanGD
        {
            get
            {
                return m_iID_BienBanGD;
            }
            set
            {
                m_iID_BienBanGD = value;
            }
        }


        public SqlInt32 iID_PhieuXuat
        {
            get
            {
                return m_iID_PhieuXuat;
            }
            set
            {
                m_iID_PhieuXuat = value;
            }
        }


        public SqlInt32 iIdLoaiTaiSan
        {
            get
            {
                return m_iIdLoaiTaiSan;
            }
            set
            {
                m_iIdLoaiTaiSan = value;
            }
        }


        public SqlInt32 iIddmLoaiPhieuNhap
        {
            get
            {
                return m_iIddmLoaiPhieuNhap;
            }
            set
            {
                m_iIddmLoaiPhieuNhap = value;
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
                m_bTonTai = value;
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
