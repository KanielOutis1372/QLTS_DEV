using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_PhieuXuat_TaiSan : clsDBInteractionTaiSan
	{
        public DataTable DanhSachTaiSan_CoTheXuat(String sMaChiNhanh, Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSan_CoTheXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSan_CoTheXuat::Error occured.", ex);
            }
        }

        public DataTable TheTaiSan_CoTheXuat_v2(Int32 iID_ChungLoaiTS, Int32 idkho, Int32 iddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkho",
                    Value = idkho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_TheTaiSan_CoTheXuat_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_TheTaiSan_CoTheXuat_v2::Error occured.", ex);
            }
        }
    

        public bool ThemMoi()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuXuat_TaiSan_ThemMoi]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTietPhieuXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTietPhieuXuat));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidTheTaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdTheTaiSan));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@sGhiChu", SqlDbType.NVarChar, 200, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sGhiChu));
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

				if(m_bMainConnectionIsCreatedLocal)
				{
					// Open connection.
					m_scoMainConnection.Open();
				}
				else
				{
					if(m_cpMainConnectionProvider.bIsTransactionPending)
					{
						scmCmdToExecute.Transaction = m_cpMainConnectionProvider.stCurrentTransaction;
					}
				}

				// Execute query.
				scmCmdToExecute.ExecuteNonQuery();
				m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

				if(m_iErrorCode != (int)LLBLError.AllOk)
				{
					// Throw error.
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuXuat_TaiSan_ThemMoi' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuXuat_TaiSan::ThemMoi::Error occured.", ex);
			}
			finally
			{
				if(m_bMainConnectionIsCreatedLocal)
				{
					// Close connection.
					m_scoMainConnection.Close();
				}
				scmCmdToExecute.Dispose();
			}
		}

        public DataTable Kho_PhieuXuat_TaiSan_Xoa(Int32 idPXTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = idPXTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_TaiSan_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_TaiSan_Xoa::Error occured.", ex);
            }
        }


        public DataTable Kho_PhieuXuat_ChiTiet_Xoa(Int32 iID_ChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID_ChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_ChiTiet_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_ChiTiet_Xoa::Error occured.", ex);
            }
        }
    

	}
}
