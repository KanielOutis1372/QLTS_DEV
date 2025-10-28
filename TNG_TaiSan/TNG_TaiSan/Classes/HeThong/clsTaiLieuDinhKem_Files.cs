using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;

namespace TNG_TaiSan.Classes
{
    public partial class clsTaiLieuDinhKem_Files : clsDBInteractionTaiSan
    {
            #region Class Member Declarations
            private SqlString m_sTenThuMuc_ChuyenDoi, m_sGhiChu, m_sTenDangNhap_Upload, m_sMa_TaiLieu, m_sMa_LoaiTaiLieu, m_sTenFile;
            private SqlDateTime m_daNgay_Upload;
            #endregion


            public clsTaiLieuDinhKem_Files()
            {
                // Nothing for now.
            }


            public override bool Insert()
            {
                SqlCommand scmCmdToExecute = new SqlCommand();
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Insert]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenFile", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenFile));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenThuMuc_ChuyenDoi", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenThuMuc_ChuyenDoi));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Upload", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Upload));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Upload", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Upload));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Insert' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Insert::Error occured.", ex);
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
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Update]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenFile", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenFile));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenThuMuc_ChuyenDoi", SqlDbType.NVarChar, 250, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenThuMuc_ChuyenDoi));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Upload", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Upload));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Upload", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Upload));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Update' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Update::Error occured.", ex);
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
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Delete]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenFile", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenFile));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Delete' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Delete::Error occured.", ex);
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
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_SelectOne]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;
                DataTable dtToReturn = new DataTable("TaiLieuDinhKem_Files");
                SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenFile", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenFile));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                    }

                    if (dtToReturn.Rows.Count > 0)
                    {
                        m_sMa_TaiLieu = (string)dtToReturn.Rows[0]["Ma_TaiLieu"];
                        m_sMa_LoaiTaiLieu = (string)dtToReturn.Rows[0]["Ma_LoaiTaiLieu"];
                        m_sTenFile = (string)dtToReturn.Rows[0]["TenFile"];
                        m_sTenThuMuc_ChuyenDoi = dtToReturn.Rows[0]["TenThuMuc_ChuyenDoi"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenThuMuc_ChuyenDoi"];
                        m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                        m_sTenDangNhap_Upload = dtToReturn.Rows[0]["TenDangNhap_Upload"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenDangNhap_Upload"];
                        m_daNgay_Upload = dtToReturn.Rows[0]["Ngay_Upload"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["Ngay_Upload"];
                    }
                    return dtToReturn;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::SelectOne::Error occured.", ex);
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
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_SelectAll]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;
                DataTable dtToReturn = new DataTable("TaiLieuDinhKem_Files");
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return dtToReturn;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::SelectAll::Error occured.", ex);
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

            public DataTable Select_By_MaTaiLieu(string Ma_LoaiTaiLieu, string MaTaiLieu)
            {
                SqlCommand scmCmdToExecute = new SqlCommand();
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Select_By_MaTaiLieu]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;
                DataTable dtToReturn = new DataTable("TaiLieuDinhKem_Files");
                SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, Ma_LoaiTaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, MaTaiLieu));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Select_By_MaTaiLieu' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return dtToReturn;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Select_By_MaTaiLieu::Error occured.", ex);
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

            public DataTable Select_wMaTaiLieu()
            {
                SqlCommand scmCmdToExecute = new SqlCommand();
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Select_wMaTaiLieu]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;
                DataTable dtToReturn = new DataTable("TaiLieuDinhKem_Files");
                SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaTaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaLoaiTaiLieu", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Select_wMaTaiLieu' reported the ErrorCode: " + m_iErrorCode);
                    }
                    return dtToReturn;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Select_wMaTaiLieu::Error occured.", ex);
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

            public bool Delete_wMaTaiLieu()
            {
                SqlCommand scmCmdToExecute = new SqlCommand();
                scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_Delete_wMaTaiLieu]";
                scmCmdToExecute.CommandType = CommandType.StoredProcedure;

                // Use base class' connection object
                scmCmdToExecute.Connection = m_scoMainConnection;

                try
                {
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaTaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenFile", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenFile));
                    scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaLoaiTaiLieu", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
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
                        throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_Delete_wMaTaiLieu' reported the ErrorCode: " + m_iErrorCode);
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    // some error occured. Bubble it to caller and encapsulate Exception object
                    throw new Exception("clsTaiLieuDinhKem_Files::Delete_wMaTaiLieu::Error occured.", ex);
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

            #region Class Property Declarations
            public SqlString sMa_TaiLieu
            {
                get
                {
                    return m_sMa_TaiLieu;
                }
                set
                {
                    SqlString sMa_TaiLieuTmp = (SqlString)value;
                    if (sMa_TaiLieuTmp.IsNull)
                    {
                        throw new ArgumentOutOfRangeException("sMa_TaiLieu", "sMa_TaiLieu can't be NULL");
                    }
                    m_sMa_TaiLieu = value;
                }
            }


            public SqlString sMa_LoaiTaiLieu
            {
                get
                {
                    return m_sMa_LoaiTaiLieu;
                }
                set
                {
                    SqlString sMa_LoaiTaiLieuTmp = (SqlString)value;
                    if (sMa_LoaiTaiLieuTmp.IsNull)
                    {
                        throw new ArgumentOutOfRangeException("sMa_LoaiTaiLieu", "sMa_LoaiTaiLieu can't be NULL");
                    }
                    m_sMa_LoaiTaiLieu = value;
                }
            }


            public SqlString sTenFile
            {
                get
                {
                    return m_sTenFile;
                }
                set
                {
                    SqlString sTenFileTmp = (SqlString)value;
                    if (sTenFileTmp.IsNull)
                    {
                        throw new ArgumentOutOfRangeException("sTenFile", "sTenFile can't be NULL");
                    }
                    m_sTenFile = value;
                }
            }


            public SqlString sTenThuMuc_ChuyenDoi
            {
                get
                {
                    return m_sTenThuMuc_ChuyenDoi;
                }
                set
                {
                    m_sTenThuMuc_ChuyenDoi = value;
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


            public SqlString sTenDangNhap_Upload
            {
                get
                {
                    return m_sTenDangNhap_Upload;
                }
                set
                {
                    m_sTenDangNhap_Upload = value;
                }
            }


            public SqlDateTime daNgay_Upload
            {
                get
                {
                    return m_daNgay_Upload;
                }
                set
                {
                    m_daNgay_Upload = value;
                }
            }
            #endregion
        }
    }

