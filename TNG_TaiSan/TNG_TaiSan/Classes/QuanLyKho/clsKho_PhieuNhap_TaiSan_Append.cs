using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsKho_PhieuNhap_TaiSan : clsDBInteractionTaiSan
	{

        public bool ThemMoi()
		{
			SqlCommand	scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_TaiSan_ThemMoi]";
			scmCmdToExecute.CommandType = CommandType.StoredProcedure;

			// Use base class' connection object
			scmCmdToExecute.Connection = m_scoMainConnection;

			try
			{
				scmCmdToExecute.Parameters.Add(new SqlParameter("@iidChiTietPhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIdChiTietPhieuNhap));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_TaiSan_ThemMoi' reported the ErrorCode: " + m_iErrorCode);
				}

				return true;
			}
			catch(Exception ex)
			{
				// some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap_TaiSan::ThemMoi::Error occured.", ex);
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

        public DataTable TaiSan_DanhSachTheTaiSan(Int32 idPhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap",
                    Value = idPhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_DanhSachTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_DanhSachTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_TaiSan_WID(int iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_WID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_WID::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuNhap_TaiSan_Update_WID(int iID_TaiSan, string sSoThe, string sTenMay, string sSoMay, Int64 iNguyenGia, string sSoKhung
                                                        , DateTime daNgaySuDung, decimal dCongSuat, decimal dKhoiLuong, string sKichThuoc)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoThe",
                    Value = sSoThe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenMay",
                    Value = sTenMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguyenGia",
                    Value = iNguyenGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoKhung",
                    Value = sSoKhung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgaySuDung",
                    Value = daNgaySuDung
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CongSuat",
                    Value = dCongSuat
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@KhoiLuong",
                    Value = dKhoiLuong
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@KichThuoc",
                    Value = sKichThuoc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_Update_WID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_Update_WID::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheTaiSan(Int64 idChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChiTiet",
                    Value = idChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_DanhSachTheTaiSan_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_DanhSachTheTaiSan_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_HoanTra_ChiTiet_TaiSan(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_HoanTra_ChiTiet_TaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_HoanTra_ChiTiet_TaiSan::Error occured.", ex);
            }
        }

        public DataTable GetDanhSachThe_by_PhieuXuatDieuChuyen(Int64 idPhieuNhap_chitiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap_chitiet",
                    Value = idPhieuNhap_chitiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_GetDanhSachThe_by_PhieuXuatDieuChuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_GetDanhSachThe_by_PhieuXuatDieuChuyen::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iidChiTietPhieuNhap, Int32 iidTheTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChiTietPhieuNhap",
                    Value = iidChiTietPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidTheTaiSan",
                    Value = iidTheTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_Xoa::Error occured.", ex);
            }
        }
    
	}
}
