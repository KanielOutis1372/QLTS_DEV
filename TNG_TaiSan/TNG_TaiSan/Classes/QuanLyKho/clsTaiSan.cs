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
    public partial class clsTaiSan : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlBoolean m_bTonTai, m_bCCDC, m_bIsInQRCode, m_bIdDanQRCode;
        private SqlDateTime m_daHanBaoHanh, m_daNgaySua, m_daNgayTao;
        private SqlDecimal m_dcCongSuat, m_dcKhoiLuong;
        private SqlInt32 m_iIddmTinhTrang, m_iIddmTrangThai, m_iNamSuDung, m_iID_DonViNgoai_TT, m_iID_DonViNgoai_QL, m_iIddmNguonGoc, m_iID_NhaCC, m_iID_TaiSan, m_iID_Kho_QuanLy, m_iID_ChungLoaiTS, m_iNamSanXuat, m_iNienHanSuDung;
        private SqlString m_sMaSoKeToan, m_sSoThe_TaiSan, m_sNguoiTao, m_sKichThuoc, m_sSoMay, m_sMaChiNhanh_TT, m_sMaChiNhanh_QL, m_sNguoiSua, m_sSoKhung, m_sMaChiNhanh_QL_Goc;
        #endregion


        public clsTaiSan()
        {
            // Nothing for now.
        }


        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_Kho_QuanLy", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_Kho_QuanLy));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoaiTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhaCC", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhaCC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoThe_TaiSan", SqlDbType.NVarChar, 30, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoThe_TaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaSoKeToan", SqlDbType.NVarChar, 30, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaSoKeToan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoKhung", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoKhung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoMay", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoMay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNamSanXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNamSanXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuat", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcCongSuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcKhoiLuong", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 5, "", DataRowVersion.Proposed, m_dcKhoiLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sKichThuoc", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sKichThuoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daHanBaoHanh", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daHanBaoHanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNienHanSuDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNienHanSuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmNguonGoc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmNguonGoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTinhTrang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTinhTrang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai_QL", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_QL_Goc", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_QL_Goc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_QL", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_TT", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_TT));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai_TT", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai_TT));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bCCDC", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bCCDC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisInQRCode", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsInQRCode));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bidDanQRCode", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIdDanQRCode));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNamSuDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNamSuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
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
                m_iID_TaiSan = (SqlInt32)scmCmdToExecute.Parameters["@iID_TaiSan"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_TaiSan_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::Insert::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_Kho_QuanLy", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_Kho_QuanLy));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoaiTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NhaCC", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_NhaCC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoThe_TaiSan", SqlDbType.NVarChar, 30, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoThe_TaiSan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaSoKeToan", SqlDbType.NVarChar, 30, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaSoKeToan));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoKhung", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoKhung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sSoMay", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSoMay));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNamSanXuat", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNamSanXuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcCongSuat", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcCongSuat));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcKhoiLuong", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 5, "", DataRowVersion.Proposed, m_dcKhoiLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sKichThuoc", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sKichThuoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daHanBaoHanh", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daHanBaoHanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNienHanSuDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNienHanSuDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmNguonGoc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmNguonGoc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTinhTrang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTinhTrang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iiddmTrangThai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iIddmTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai_QL", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_QL_Goc", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_QL_Goc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_QL", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_QL));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh_TT", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh_TT));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonViNgoai_TT", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonViNgoai_TT));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bCCDC", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bCCDC));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisInQRCode", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsInQRCode));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bidDanQRCode", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIdDanQRCode));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNamSuDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNamSuDung));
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::Update::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::Delete::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("TaiSan");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_TaiSan));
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_TaiSan = (Int32)dtToReturn.Rows[0]["ID_TaiSan"];
                    m_iID_Kho_QuanLy = dtToReturn.Rows[0]["ID_Kho_QuanLy"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_Kho_QuanLy"];
                    m_iID_ChungLoaiTS = dtToReturn.Rows[0]["ID_ChungLoaiTS"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_ChungLoaiTS"];
                    m_iID_NhaCC = dtToReturn.Rows[0]["ID_NhaCC"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_NhaCC"];
                    m_sSoThe_TaiSan = dtToReturn.Rows[0]["SoThe_TaiSan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoThe_TaiSan"];
                    m_sMaSoKeToan = dtToReturn.Rows[0]["MaSoKeToan"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaSoKeToan"];
                    m_sSoKhung = dtToReturn.Rows[0]["SoKhung"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoKhung"];
                    m_sSoMay = dtToReturn.Rows[0]["SoMay"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["SoMay"];
                    m_iNamSanXuat = dtToReturn.Rows[0]["NamSanXuat"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["NamSanXuat"];
                    m_dcCongSuat = dtToReturn.Rows[0]["CongSuat"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["CongSuat"];
                    m_dcKhoiLuong = dtToReturn.Rows[0]["KhoiLuong"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["KhoiLuong"];
                    m_sKichThuoc = dtToReturn.Rows[0]["KichThuoc"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["KichThuoc"];
                    m_daHanBaoHanh = dtToReturn.Rows[0]["HanBaoHanh"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["HanBaoHanh"];
                    m_iNienHanSuDung = dtToReturn.Rows[0]["NienHanSuDung"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["NienHanSuDung"];
                    m_iIddmNguonGoc = dtToReturn.Rows[0]["iddmNguonGoc"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmNguonGoc"];
                    m_iIddmTinhTrang = dtToReturn.Rows[0]["iddmTinhTrang"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTinhTrang"];
                    m_iIddmTrangThai = dtToReturn.Rows[0]["iddmTrangThai"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["iddmTrangThai"];
                    m_iID_DonViNgoai_QL = dtToReturn.Rows[0]["ID_DonViNgoai_QL"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_DonViNgoai_QL"];
                    m_sMaChiNhanh_QL_Goc = dtToReturn.Rows[0]["MaChiNhanh_QL_Goc"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh_QL_Goc"];
                    m_sMaChiNhanh_QL = dtToReturn.Rows[0]["MaChiNhanh_QL"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh_QL"];
                    m_sMaChiNhanh_TT = dtToReturn.Rows[0]["MaChiNhanh_TT"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["MaChiNhanh_TT"];
                    m_iID_DonViNgoai_TT = dtToReturn.Rows[0]["ID_DonViNgoai_TT"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["ID_DonViNgoai_TT"];
                    m_sNguoiTao = dtToReturn.Rows[0]["NguoiTao"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = dtToReturn.Rows[0]["NgayTao"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    m_bTonTai = dtToReturn.Rows[0]["TonTai"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["TonTai"];
                    m_bCCDC = dtToReturn.Rows[0]["CCDC"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["CCDC"];
                    m_bIsInQRCode = dtToReturn.Rows[0]["isInQRCode"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["isInQRCode"];
                    m_bIdDanQRCode = dtToReturn.Rows[0]["idDanQRCode"] == System.DBNull.Value ? SqlBoolean.Null : (bool)dtToReturn.Rows[0]["idDanQRCode"];
                    m_iNamSuDung = dtToReturn.Rows[0]["NamSuDung"] == System.DBNull.Value ? SqlInt32.Null : (Int32)dtToReturn.Rows[0]["NamSuDung"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::SelectOne::Error occured.", ex);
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
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("TaiSan");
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::SelectAll::Error occured.", ex);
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
        public SqlInt32 iID_TaiSan
        {
            get
            {
                return m_iID_TaiSan;
            }
            set
            {
                SqlInt32 iID_TaiSanTmp = (SqlInt32)value;
                if (iID_TaiSanTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_TaiSan", "iID_TaiSan can't be NULL");
                }
                m_iID_TaiSan = value;
            }
        }


        public SqlInt32 iID_Kho_QuanLy
        {
            get
            {
                return m_iID_Kho_QuanLy;
            }
            set
            {
                m_iID_Kho_QuanLy = value;
            }
        }


        public SqlInt32 iID_ChungLoaiTS
        {
            get
            {
                return m_iID_ChungLoaiTS;
            }
            set
            {
                m_iID_ChungLoaiTS = value;
            }
        }


        public SqlInt32 iID_NhaCC
        {
            get
            {
                return m_iID_NhaCC;
            }
            set
            {
                m_iID_NhaCC = value;
            }
        }


        public SqlString sSoThe_TaiSan
        {
            get
            {
                return m_sSoThe_TaiSan;
            }
            set
            {
                m_sSoThe_TaiSan = value;
            }
        }


        public SqlString sMaSoKeToan
        {
            get
            {
                return m_sMaSoKeToan;
            }
            set
            {
                m_sMaSoKeToan = value;
            }
        }


        public SqlString sSoKhung
        {
            get
            {
                return m_sSoKhung;
            }
            set
            {
                m_sSoKhung = value;
            }
        }


        public SqlString sSoMay
        {
            get
            {
                return m_sSoMay;
            }
            set
            {
                m_sSoMay = value;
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


        public SqlDecimal dcCongSuat
        {
            get
            {
                return m_dcCongSuat;
            }
            set
            {
                m_dcCongSuat = value;
            }
        }


        public SqlDecimal dcKhoiLuong
        {
            get
            {
                return m_dcKhoiLuong;
            }
            set
            {
                m_dcKhoiLuong = value;
            }
        }


        public SqlString sKichThuoc
        {
            get
            {
                return m_sKichThuoc;
            }
            set
            {
                m_sKichThuoc = value;
            }
        }


        public SqlDateTime daHanBaoHanh
        {
            get
            {
                return m_daHanBaoHanh;
            }
            set
            {
                m_daHanBaoHanh = value;
            }
        }


        public SqlInt32 iNienHanSuDung
        {
            get
            {
                return m_iNienHanSuDung;
            }
            set
            {
                m_iNienHanSuDung = value;
            }
        }


        public SqlInt32 iIddmNguonGoc
        {
            get
            {
                return m_iIddmNguonGoc;
            }
            set
            {
                m_iIddmNguonGoc = value;
            }
        }


        public SqlInt32 iIddmTinhTrang
        {
            get
            {
                return m_iIddmTinhTrang;
            }
            set
            {
                m_iIddmTinhTrang = value;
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


        public SqlInt32 iID_DonViNgoai_QL
        {
            get
            {
                return m_iID_DonViNgoai_QL;
            }
            set
            {
                m_iID_DonViNgoai_QL = value;
            }
        }


        public SqlString sMaChiNhanh_QL_Goc
        {
            get
            {
                return m_sMaChiNhanh_QL_Goc;
            }
            set
            {
                m_sMaChiNhanh_QL_Goc = value;
            }
        }


        public SqlString sMaChiNhanh_QL
        {
            get
            {
                return m_sMaChiNhanh_QL;
            }
            set
            {
                m_sMaChiNhanh_QL = value;
            }
        }


        public SqlString sMaChiNhanh_TT
        {
            get
            {
                return m_sMaChiNhanh_TT;
            }
            set
            {
                m_sMaChiNhanh_TT = value;
            }
        }


        public SqlInt32 iID_DonViNgoai_TT
        {
            get
            {
                return m_iID_DonViNgoai_TT;
            }
            set
            {
                m_iID_DonViNgoai_TT = value;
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


        public SqlBoolean bCCDC
        {
            get
            {
                return m_bCCDC;
            }
            set
            {
                m_bCCDC = value;
            }
        }


        public SqlBoolean bIsInQRCode
        {
            get
            {
                return m_bIsInQRCode;
            }
            set
            {
                m_bIsInQRCode = value;
            }
        }


        public SqlBoolean bIdDanQRCode
        {
            get
            {
                return m_bIdDanQRCode;
            }
            set
            {
                m_bIdDanQRCode = value;
            }
        }


        public SqlInt32 iNamSuDung
        {
            get
            {
                return m_iNamSuDung;
            }
            set
            {
                m_iNamSuDung = value;
            }
        }
        #endregion
    }
}
