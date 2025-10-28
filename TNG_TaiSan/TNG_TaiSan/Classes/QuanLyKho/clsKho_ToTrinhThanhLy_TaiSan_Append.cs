using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_ToTrinhThanhLy_TaiSan : clsDBInteractionTaiSan
	{
        public bool ThemMoi()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_ToTrinhThanhLy_TaiSan_ThemMoi]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTietToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTietToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iidTheTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdTheTaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 100, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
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
                    throw new Exception("Stored Procedure 'pr_Kho_ToTrinhThanhLy_TaiSan_ThemMoi' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_ToTrinhThanhLy_TaiSan::ThemMoi::Error occured.", ex);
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

        public DataTable DanhSachTheTaiSan(Int32 idchitiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchitiet",
                    Value = idchitiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_TaiSan_DanhSachTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_TaiSan_DanhSachTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable Kho_ToTrinhThanhLy_DanhSach_ByID(int iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_DanhSach_ByID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_DanhSach_ByID::Error occured.", ex);
            }
        }

        public DataTable Kho_ToTrinhThanhLy_DanhSachTaiSan_ByID_ChungLoai(int iID_ToTrinh, int iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_ToTrinhThanhLy_DanhSachTaiSan_ByID_ChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_ToTrinhThanhLy_DanhSachTaiSan_ByID_ChungLoai::Error occured.", ex);
            }
        }

	}
}
