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
    public partial class clsQuanLyDienNang : clsDBInteractionTaiSan
    {
        #region Class Member Declarations
        private SqlBoolean m_bTinhTrangTonTai;
        private SqlDecimal m_dcT8_KWh, m_dcT8_VND, m_dcT9_KWh, m_dcT6_VND, m_dcT7_KWh, m_dcT7_VND, m_dcT9_VND, m_dcT11_VND, m_dcT12_KWh, m_dcT12_VND, m_dcT10_KWh, m_dcT10_VND, m_dcT11_KWh, m_dcT2_VND, m_dcT3_KWh, m_dcT2_KWh, m_dcT1_KWh, m_dcT1_VND, m_dcT3_VND, m_dcT5_VND, m_dcT6_KWh, m_dcT5_KWh, m_dcT4_KWh, m_dcT4_VND;
        private SqlInt32 m_iID_DienNang, m_iNam, m_iID_ViTriDiemDo;
        private SqlString m_sTenDangNhap_SuaCuoi, m_sTenDangNhap_Lap;
        private SqlDateTime m_daNgay_Lap, m_daNgay_SuaCuoi;
        #endregion

        public clsQuanLyDienNang()
        {
            // Nothing for now.
        }
        public override bool Insert()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_QuanLyDienNang_Insert]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ViTriDiemDo", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ViTriDiemDo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT1_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT1_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT1_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT1_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT2_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT2_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT2_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT2_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT3_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT3_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT3_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT3_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT4_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT4_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT4_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT4_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT5_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT5_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT5_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT5_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT6_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT6_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT6_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT6_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT7_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT7_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT7_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT7_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT8_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT8_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT8_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT8_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT9_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT9_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT9_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT9_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT10_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT10_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT10_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT10_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT11_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT11_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT11_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT11_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT12_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT12_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT12_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT12_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Lap", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Lap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_SuaCuoi", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_SuaCuoi", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTinhTrangTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTinhTrangTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DienNang", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DienNang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iID_DienNang = (SqlInt32)scmCmdToExecute.Parameters["@iID_DienNang"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_QuanLyDienNang_Insert' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsQuanLyDienNang::Insert::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
            }
        }


        public override bool Update()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_QuanLyDienNang_Update]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DienNang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DienNang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iNam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ViTriDiemDo", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ViTriDiemDo));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT1_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT1_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT1_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT1_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT2_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT2_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT2_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT2_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT3_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT3_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT3_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT3_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT4_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT4_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT4_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT4_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT5_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT5_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT5_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT5_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT6_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT6_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT6_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT6_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT7_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT7_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT7_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT7_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT8_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT8_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT8_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT8_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT9_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT9_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT9_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT9_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT10_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT10_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT10_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT10_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT11_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT11_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT11_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT11_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT12_KWh", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT12_KWh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@dcT12_VND", SqlDbType.Decimal, 9, ParameterDirection.Input, false, 18, 2, "", DataRowVersion.Proposed, m_dcT12_VND));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_Lap", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_Lap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_Lap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay_SuaCuoi", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgay_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenDangNhap_SuaCuoi", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenDangNhap_SuaCuoi));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTinhTrangTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTinhTrangTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_QuanLyDienNang_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsQuanLyDienNang::Update::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
            }
        }


        public override bool Delete()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_QuanLyDienNang_Delete]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DienNang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DienNang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_QuanLyDienNang_Delete' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsQuanLyDienNang::Delete::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
            }
        }


        public override DataTable SelectOne()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_QuanLyDienNang_SelectOne]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("QuanLyDienNang");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DienNang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DienNang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_QuanLyDienNang_SelectOne' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_DienNang = (Int32)dtToReturn.Rows[0]["ID_DienNang"];
                    m_iNam = (Int32)dtToReturn.Rows[0]["Nam"];
                    m_iID_ViTriDiemDo = (Int32)dtToReturn.Rows[0]["ID_ViTriDiemDo"];
                    m_dcT1_KWh = dtToReturn.Rows[0]["T1_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T1_KWh"];
                    m_dcT1_VND = dtToReturn.Rows[0]["T1_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T1_VND"];
                    m_dcT2_KWh = dtToReturn.Rows[0]["T2_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T2_KWh"];
                    m_dcT2_VND = dtToReturn.Rows[0]["T2_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T2_VND"];
                    m_dcT3_KWh = dtToReturn.Rows[0]["T3_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T3_KWh"];
                    m_dcT3_VND = dtToReturn.Rows[0]["T3_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T3_VND"];
                    m_dcT4_KWh = dtToReturn.Rows[0]["T4_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T4_KWh"];
                    m_dcT4_VND = dtToReturn.Rows[0]["T4_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T4_VND"];
                    m_dcT5_KWh = dtToReturn.Rows[0]["T5_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T5_KWh"];
                    m_dcT5_VND = dtToReturn.Rows[0]["T5_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T5_VND"];
                    m_dcT6_KWh = dtToReturn.Rows[0]["T6_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T6_KWh"];
                    m_dcT6_VND = dtToReturn.Rows[0]["T6_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T6_VND"];
                    m_dcT7_KWh = dtToReturn.Rows[0]["T7_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T7_KWh"];
                    m_dcT7_VND = dtToReturn.Rows[0]["T7_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T7_VND"];
                    m_dcT8_KWh = dtToReturn.Rows[0]["T8_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T8_KWh"];
                    m_dcT8_VND = dtToReturn.Rows[0]["T8_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T8_VND"];
                    m_dcT9_KWh = dtToReturn.Rows[0]["T9_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T9_KWh"];
                    m_dcT9_VND = dtToReturn.Rows[0]["T9_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T9_VND"];
                    m_dcT10_KWh = dtToReturn.Rows[0]["T10_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T10_KWh"];
                    m_dcT10_VND = dtToReturn.Rows[0]["T10_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T10_VND"];
                    m_dcT11_KWh = dtToReturn.Rows[0]["T11_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T11_KWh"];
                    m_dcT11_VND = dtToReturn.Rows[0]["T11_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T11_VND"];
                    m_dcT12_KWh = dtToReturn.Rows[0]["T12_KWh"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T12_KWh"];
                    m_dcT12_VND = dtToReturn.Rows[0]["T12_VND"] == System.DBNull.Value ? SqlDecimal.Null : (Decimal)dtToReturn.Rows[0]["T12_VND"];
                    m_daNgay_Lap = dtToReturn.Rows[0]["Ngay_Lap"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["Ngay_Lap"];
                    m_sTenDangNhap_Lap = dtToReturn.Rows[0]["TenDangNhap_Lap"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenDangNhap_Lap"];
                    m_daNgay_SuaCuoi = dtToReturn.Rows[0]["Ngay_SuaCuoi"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["Ngay_SuaCuoi"];
                    m_sTenDangNhap_SuaCuoi = dtToReturn.Rows[0]["TenDangNhap_SuaCuoi"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["TenDangNhap_SuaCuoi"];
                    m_bTinhTrangTonTai = (bool)dtToReturn.Rows[0]["TinhTrangTonTai"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsQuanLyDienNang::SelectOne::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }


        public override DataTable SelectAll()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_QuanLyDienNang_SelectAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("QuanLyDienNang");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_QuanLyDienNang_SelectAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsQuanLyDienNang::SelectAll::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }
        #region Class Property Declarations
        public SqlInt32 iID_DienNang
        {
            get
            {
                return m_iID_DienNang;
            }
            set
            {
                SqlInt32 iID_DienNangTmp = (SqlInt32)value;
                if (iID_DienNangTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_DienNang", "iID_DienNang can't be NULL");
                }
                m_iID_DienNang = value;
            }
        }


        public SqlInt32 iNam
        {
            get
            {
                return m_iNam;
            }
            set
            {
                SqlInt32 iNamTmp = (SqlInt32)value;
                if (iNamTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iNam", "iNam can't be NULL");
                }
                m_iNam = value;
            }
        }


        public SqlInt32 iID_ViTriDiemDo
        {
            get
            {
                return m_iID_ViTriDiemDo;
            }
            set
            {
                SqlInt32 iID_ViTriDiemDoTmp = (SqlInt32)value;
                if (iID_ViTriDiemDoTmp.IsNull)
                {
                    throw new ArgumentOutOfRangeException("iID_ViTriDiemDo", "iID_ViTriDiemDo can't be NULL");
                }
                m_iID_ViTriDiemDo = value;
            }
        }


        public SqlDecimal dcT1_KWh
        {
            get
            {
                return m_dcT1_KWh;
            }
            set
            {
                m_dcT1_KWh = value;
            }
        }


        public SqlDecimal dcT1_VND
        {
            get
            {
                return m_dcT1_VND;
            }
            set
            {
                m_dcT1_VND = value;
            }
        }


        public SqlDecimal dcT2_KWh
        {
            get
            {
                return m_dcT2_KWh;
            }
            set
            {
                m_dcT2_KWh = value;
            }
        }


        public SqlDecimal dcT2_VND
        {
            get
            {
                return m_dcT2_VND;
            }
            set
            {
                m_dcT2_VND = value;
            }
        }


        public SqlDecimal dcT3_KWh
        {
            get
            {
                return m_dcT3_KWh;
            }
            set
            {
                m_dcT3_KWh = value;
            }
        }


        public SqlDecimal dcT3_VND
        {
            get
            {
                return m_dcT3_VND;
            }
            set
            {
                m_dcT3_VND = value;
            }
        }


        public SqlDecimal dcT4_KWh
        {
            get
            {
                return m_dcT4_KWh;
            }
            set
            {
                m_dcT4_KWh = value;
            }
        }


        public SqlDecimal dcT4_VND
        {
            get
            {
                return m_dcT4_VND;
            }
            set
            {
                m_dcT4_VND = value;
            }
        }


        public SqlDecimal dcT5_KWh
        {
            get
            {
                return m_dcT5_KWh;
            }
            set
            {
                m_dcT5_KWh = value;
            }
        }


        public SqlDecimal dcT5_VND
        {
            get
            {
                return m_dcT5_VND;
            }
            set
            {
                m_dcT5_VND = value;
            }
        }


        public SqlDecimal dcT6_KWh
        {
            get
            {
                return m_dcT6_KWh;
            }
            set
            {
                m_dcT6_KWh = value;
            }
        }


        public SqlDecimal dcT6_VND
        {
            get
            {
                return m_dcT6_VND;
            }
            set
            {
                m_dcT6_VND = value;
            }
        }


        public SqlDecimal dcT7_KWh
        {
            get
            {
                return m_dcT7_KWh;
            }
            set
            {
                m_dcT7_KWh = value;
            }
        }


        public SqlDecimal dcT7_VND
        {
            get
            {
                return m_dcT7_VND;
            }
            set
            {
                m_dcT7_VND = value;
            }
        }


        public SqlDecimal dcT8_KWh
        {
            get
            {
                return m_dcT8_KWh;
            }
            set
            {
                m_dcT8_KWh = value;
            }
        }


        public SqlDecimal dcT8_VND
        {
            get
            {
                return m_dcT8_VND;
            }
            set
            {
                m_dcT8_VND = value;
            }
        }


        public SqlDecimal dcT9_KWh
        {
            get
            {
                return m_dcT9_KWh;
            }
            set
            {
                m_dcT9_KWh = value;
            }
        }


        public SqlDecimal dcT9_VND
        {
            get
            {
                return m_dcT9_VND;
            }
            set
            {
                m_dcT9_VND = value;
            }
        }


        public SqlDecimal dcT10_KWh
        {
            get
            {
                return m_dcT10_KWh;
            }
            set
            {
                m_dcT10_KWh = value;
            }
        }


        public SqlDecimal dcT10_VND
        {
            get
            {
                return m_dcT10_VND;
            }
            set
            {
                m_dcT10_VND = value;
            }
        }


        public SqlDecimal dcT11_KWh
        {
            get
            {
                return m_dcT11_KWh;
            }
            set
            {
                m_dcT11_KWh = value;
            }
        }


        public SqlDecimal dcT11_VND
        {
            get
            {
                return m_dcT11_VND;
            }
            set
            {
                m_dcT11_VND = value;
            }
        }


        public SqlDecimal dcT12_KWh
        {
            get
            {
                return m_dcT12_KWh;
            }
            set
            {
                m_dcT12_KWh = value;
            }
        }


        public SqlDecimal dcT12_VND
        {
            get
            {
                return m_dcT12_VND;
            }
            set
            {
                m_dcT12_VND = value;
            }
        }


        public SqlDateTime daNgay_Lap
        {
            get
            {
                return m_daNgay_Lap;
            }
            set
            {
                m_daNgay_Lap = value;
            }
        }


        public SqlString sTenDangNhap_Lap
        {
            get
            {
                return m_sTenDangNhap_Lap;
            }
            set
            {
                m_sTenDangNhap_Lap = value;
            }
        }


        public SqlDateTime daNgay_SuaCuoi
        {
            get
            {
                return m_daNgay_SuaCuoi;
            }
            set
            {
                m_daNgay_SuaCuoi = value;
            }
        }


        public SqlString sTenDangNhap_SuaCuoi
        {
            get
            {
                return m_sTenDangNhap_SuaCuoi;
            }
            set
            {
                m_sTenDangNhap_SuaCuoi = value;
            }
        }


        public SqlBoolean bTinhTrangTonTai
        {
            get
            {
                return m_bTinhTrangTonTai;
            }
            set
            {
                m_bTinhTrangTonTai = value;
            }
        }
        #endregion

        // public DataTable  GetAll_ByNam()
        //{
        //    throw new NotImplementedException();
        //}
    }
}
