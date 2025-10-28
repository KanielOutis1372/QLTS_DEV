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
    public partial class clsBienBan_GiamDinh : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlBoolean m_bTonTai;
        private SqlDateTime m_daNgaySua, m_daNgayTao;
        private SqlInt32 m_iID_BienBanGD, m_iID_ListNhap;
        private SqlString m_sSoBienBan, m_sTieuDe, m_sMaChiNhanh, m_sNguoiTao, m_sNguoiSua, m_sGhiChu;
        private SqlByte m_byTrangThai;
        #endregion


        public clsBienBan_GiamDinh()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoBienBan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTieuDe", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTieuDe));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ListNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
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
                m_iID_BienBanGD = (SqlInt32)scmCmdToExecute.Parameters["@iID_BienBanGD"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoBienBan", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoBienBan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTieuDe", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTieuDe));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ListNhap));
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
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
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
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("BienBan_GiamDinh");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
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
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_BienBanGD = (Int32)dtToReturn.Rows[0]["ID_BienBanGD"];
                    m_sSoBienBan = (string)dtToReturn.Rows[0]["SoBienBan"];
                    m_sTieuDe = (string)dtToReturn.Rows[0]["TieuDe"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_sNguoiTao = (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    m_byTrangThai = (byte)dtToReturn.Rows[0]["TrangThai"];
                    m_bTonTai = (bool)dtToReturn.Rows[0]["TonTai"];
                    m_sMaChiNhanh = dtToReturn.Rows[0]["MaChiNhanh"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh"];
                    m_iID_ListNhap = (Int32)dtToReturn.Rows[0]["ID_ListNhap"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("BienBan_GiamDinh");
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
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_BienBanGD
        {
            get
            {
                return m_iID_BienBanGD;
            }
            set
            {
                SqlInt32 iID_BienBanGDTmp = (SqlInt32)value;
                if (iID_BienBanGDTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_BienBanGD", "iID_BienBanGD can't be NULL");
                }
                m_iID_BienBanGD = value;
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
                SqlString sSoBienBanTmp = (SqlString)value;
                if (sSoBienBanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sSoBienBan", "sSoBienBan can't be NULL");
                }
                m_sSoBienBan = value;
            }
        }


        public SqlString sTieuDe
        {
            get
            {
                return m_sTieuDe;
            }
            set
            {
                SqlString sTieuDeTmp = (SqlString)value;
                if (sTieuDeTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTieuDe", "sTieuDe can't be NULL");
                }
                m_sTieuDe = value;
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


        public SqlInt32 iID_ListNhap
        {
            get
            {
                return m_iID_ListNhap;
            }
            set
            {
                SqlInt32 iID_ListNhapTmp = (SqlInt32)value;
                if (iID_ListNhapTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ListNhap", "iID_ListNhap can't be NULL");
                }
                m_iID_ListNhap = value;
            }
        }
        #endregion
    }
}
