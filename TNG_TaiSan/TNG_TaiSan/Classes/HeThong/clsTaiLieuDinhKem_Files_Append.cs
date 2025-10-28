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
        public bool DeleteWMa_TaiLieu_And_Ma_LoaiTaiLieu()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_DeleteWMa_TaiLieu_And_Ma_LoaiTaiLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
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
                    throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_DeleteWMa_TaiLieu_And_Ma_LoaiTaiLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiLieuDinhKem_Files::DeleteWMa_TaiLieu_And_Ma_LoaiTaiLieu::Error occured.", ex);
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

        public DataTable Select_By_MaTaiLieu_And_Ma_LoaiTaiLieu()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaiLieuDinhKem_Files_SelectWMa_TaiLieu_And_Ma_LoaiTaiLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("TaiLieuDinhKem_Files");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_LoaiTaiLieu", SqlDbType.NVarChar, 20, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_LoaiTaiLieu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMa_TaiLieu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMa_TaiLieu));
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
                    throw new Exception("Stored Procedure 'pr_TaiLieuDinhKem_Files_SelectWMa_TaiLieu_And_Ma_LoaiTaiLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_sMa_TaiLieu = (string)dtToReturn.Rows[0]["Ma_TaiLieu"];
                    m_sMa_LoaiTaiLieu = (string)dtToReturn.Rows[0]["Ma_LoaiTaiLieu"];
                    m_sTenFile = (string)dtToReturn.Rows[0]["TenFile"];
                    m_sTenThuMuc_ChuyenDoi = dtToReturn.Rows[0]["TenThuMuc_ChuyenDoi"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenThuMuc_ChuyenDoi"];
                    //m_sIdFile_GoogleDriver = dtToReturn.Rows[0]["IdFile_GoogleDriver"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["IdFile_GoogleDriver"];
                    m_sGhiChu = dtToReturn.Rows[0]["GhiChu"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["GhiChu"];
                    m_sTenDangNhap_Upload = dtToReturn.Rows[0]["TenDangNhap_Upload"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenDangNhap_Upload"];
                    m_daNgay_Upload = dtToReturn.Rows[0]["Ngay_Upload"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["Ngay_Upload"];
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

    }
}
