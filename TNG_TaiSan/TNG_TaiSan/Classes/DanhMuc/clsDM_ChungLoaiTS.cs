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
    public partial class clsDM_ChungLoaiTS : clsDBInteractionTaiSan
	{
        #region Class Member Declarations
        private SqlBoolean m_bSuDung, m_bTonTai;
        private SqlDateTime m_daNgayTao;
        private SqlInt32 m_iNamSanXuat, m_iIdCu, m_iID_NhomTaiSan, m_iID_HangSanXuat, m_iID_ChungLoaiTS;
        private SqlString m_sQuiCach, m_sKyHieu, m_sTenTaiSan, m_sDonViTinh, m_sNguoiTao, m_sGhiChu;
        #endregion


        public clsDM_ChungLoaiTS()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_ChungLoaiTS_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhomTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhomTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangSanXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_HangSanXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sKyHieu", SqlDbType.NVarChar, 150, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sKyHieu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenTaiSan", SqlDbType.NVarChar, 150, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sDonViTinh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sDonViTinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sQuiCach", SqlDbType.NVarChar, 150, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sQuiCach));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bSuDung", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bSuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidCu", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdCu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNamSanXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNamSanXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoaiTS", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoaiTS));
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
                m_iID_ChungLoaiTS = (SqlInt32)scmCmdToExecute.Parameters["@iID_ChungLoaiTS"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DM_ChungLoaiTS_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_ChungLoaiTS::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_DM_ChungLoaiTS_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoaiTS));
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
                    throw new Exception("Stored Procedure 'pr_DM_ChungLoaiTS_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_ChungLoaiTS::Delete::Error occured.", ex);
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


        


        public override DataTable SelectAll()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_ChungLoaiTS_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DM_ChungLoaiTS");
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
                    throw new Exception("Stored Procedure 'pr_DM_ChungLoaiTS_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_ChungLoaiTS::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_ChungLoaiTS
        {
            get
            {
                return m_iID_ChungLoaiTS;
            }
            set
            {
                SqlInt32 iID_ChungLoaiTSTmp = (SqlInt32)value;
                if (iID_ChungLoaiTSTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ChungLoaiTS", "iID_ChungLoaiTS can't be NULL");
                }
                m_iID_ChungLoaiTS = value;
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
                m_iID_NhomTaiSan = value;
            }
        }


        public SqlInt32 iID_HangSanXuat
        {
            get
            {
                return m_iID_HangSanXuat;
            }
            set
            {
                m_iID_HangSanXuat = value;
            }
        }


        public SqlString sKyHieu
        {
            get
            {
                return m_sKyHieu;
            }
            set
            {
                m_sKyHieu = value;
            }
        }


        public SqlString sTenTaiSan
        {
            get
            {
                return m_sTenTaiSan;
            }
            set
            {
                SqlString sTenTaiSanTmp = (SqlString)value;
                if (sTenTaiSanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sTenTaiSan", "sTenTaiSan can't be NULL");
                }
                m_sTenTaiSan = value;
            }
        }


        public SqlString sDonViTinh
        {
            get
            {
                return m_sDonViTinh;
            }
            set
            {
                SqlString sDonViTinhTmp = (SqlString)value;
                if (sDonViTinhTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("sDonViTinh", "sDonViTinh can't be NULL");
                }
                m_sDonViTinh = value;
            }
        }


        public SqlString sQuiCach
        {
            get
            {
                return m_sQuiCach;
            }
            set
            {
                m_sQuiCach = value;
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


        public SqlBoolean bSuDung
        {
            get
            {
                return m_bSuDung;
            }
            set
            {
                m_bSuDung = value;
            }
        }


        public SqlInt32 iIdCu
        {
            get
            {
                return m_iIdCu;
            }
            set
            {
                m_iIdCu = value;
            }
        }


        public SqlInt32 iNamSanXuat
        {
            get
            {
                return m_iNamSanXuat;
            }
            set
            {
                m_iNamSanXuat = value;
            }
        }
        #endregion
    }
}
