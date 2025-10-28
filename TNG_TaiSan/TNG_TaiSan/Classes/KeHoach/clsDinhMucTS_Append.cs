using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;
using TNG_SYSDB;

namespace TNG_TaiSan
{
    public partial class clsDinhMucTS : clsDBInteractionTaiSan
    {
        #region //Bang dinh mmuc
        public DataTable LoadDS(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_GetDanhSach]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@dNgayAD", SqlDbType.VarChar, 10, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, ngayad));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_GetDanhSach' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::LoadDS::Error occured.", ex);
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
        public DataTable LoadDS2(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_LoadDanhSach]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_LoadDanhSach' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::LoadDS2::Error occured.", ex);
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
        public DataTable LoadDS_SoLieu(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_GetDanhSach_SoLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_GetDanhSach_SoLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::LoadDS_SoLieu::Error occured.", ex);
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
        public DataTable LoadDS_SoLieu2()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_LoadDanhSach_SoLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_LoadDanhSach_SoLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::LoadDS_SoLieu2::Error occured.", ex);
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
        public DataTable Select_WMaChiNhanh_And_NgayApDung()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_Select_WMaChiNhanh_And_NgayApDung]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayApDung", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayApDung));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_Select_WMaChiNhanh_And' reported the ErrorCode: " + m_iErrorCode);
                }

                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_DinhMuc = (Int32)dtToReturn.Rows[0]["ID_DinhMuc"];
                    //m_sMaChiNhanh = (string)dtToReturn.Rows[0]["MaChiNhanh"];
                    //m_sMaBoPhan = (string)dtToReturn.Rows[0]["MaBoPhan"];
                    m_daNgayApDung = (DateTime)dtToReturn.Rows[0]["NgayApDung"];
                    m_sNguoiTao = (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    //m_sNguoiPheDuyet1 = dtToReturn.Rows[0]["NguoiPheDuyet1"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiPheDuyet1"];
                    //m_daNgayPheDuyet1 = dtToReturn.Rows[0]["NgayPheDuyet1"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayPheDuyet1"];
                    //m_sNguoiPheDuyet2 = dtToReturn.Rows[0]["NguoiPheDuyet2"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiPheDuyet2"];
                    //m_daNgayPheDuyet2 = dtToReturn.Rows[0]["NgayPheDuyet2"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgayPheDuyet2"];
                    m_byTrangThai = (byte)dtToReturn.Rows[0]["TrangThai"];
                   // m_bTonTai = (bool)dtToReturn.Rows[0]["TonTai"];
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::pr_DinhMucTS_Select_WMaChiNhanh_And::Error occured.", ex);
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
        public DataTable Get_NgayApDung(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_Get_NgayApDung]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_Get_NgayApDung' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Get_NgayApDung::Error occured.", ex);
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

        public DataTable Select_WNamApDung(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_Select_WNamApDung]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_Select_WNamApDung' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Select_WNamApDung::Error occured.", ex);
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

        public DataTable Select_WID_DinhMuc()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_Select_WID_DinhMuc]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DinhMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_DinhMuc));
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
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_Select_WID_DinhMuc' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Select_WID_DinhMuc::Error occured.", ex);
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


        public DataTable Select_WNgayApDung()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_Select_WNgayApDung]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DinhMucTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayApDung", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayApDung));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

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
                //m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_Select_WNgayApDung' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Select_WNgayApDung::Error occured.", ex);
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

        public DataTable Select_WNgayApDung_v2(DateTime daNgayApDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayApDung",
                    Value = daNgayApDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_Select_WNgayApDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_Select_WNgayApDung::Error occured.", ex);
            }
        }
        public DataTable Select_WNgayApDung_v3(DateTime daNgayApDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayApDung",
                    Value = daNgayApDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_Select_WNgayApDung_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_Select_WNgayApDung_v2::Error occured.", ex);
            }
        }
    
        public DataTable Select_WNgayApDung_PhuTro(DateTime daNgayApDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayApDung",
                    Value = daNgayApDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_Select_WNgayApDung_PhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_Select_WNgayApDung_PhuTro::Error occured.", ex);
            }
        }
    
    

        public DataTable DanhSachDinhMuc(Int32 Nam, Int32 trangthai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@trangthai",
                    Value = trangthai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_DanhSachDinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_DanhSachDinhMuc::Error occured.", ex);
            }
        }

        public DataTable TrangThaiPheDuyet_dinhMuc()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TrangThaiPheDuyet_dinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TrangThaiPheDuyet_dinhMuc::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 id, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable GetDanhSach_SoLieu(DateTime daNgayApDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayApDung",
                    Value = daNgayApDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_GetDanhSach_SoLieu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_GetDanhSach_SoLieu::Error occured.", ex);
            }
        }

        public DataTable GetDanhSach_SoLieuPhuTro(DateTime daNgayApDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayApDung",
                    Value = daNgayApDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_GetDanhSach_SoLieuPhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_GetDanhSach_SoLieuPhuTro::Error occured.", ex);
            }
        }
    

        public DataTable ThemDMTB_DongHang_TuDong(Int32 idDinhMuc, Int32 phanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@phanLoai",
                    Value = phanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spThemDMTB_DongHang_TuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spThemDMTB_DongHang_TuDong::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachDongHang()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CoCauDongHang_DanhSachDongHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CoCauDongHang_DanhSachDongHang::Error occured.", ex);
            }
        }

        public DataTable DanhSachDongHang_v2(Int32 phanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@phanLoai",
                    Value = phanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CoCauDongHang_DanhSachDongHang_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CoCauDongHang_DanhSachDongHang_v2::Error occured.", ex);
            }
        }
    

        public DataTable Update_SoLuong(Int32 id, Decimal SL_DinhMuc, Int32 ID_LoaiChuyen, Int32 ID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SL_DinhMuc",
                    Value = SL_DinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiChuyen",
                    Value = ID_LoaiChuyen
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = ID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_ChiTiet_Update_SoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_ChiTiet_Update_SoLuong::Error occured.", ex);
            }
        }
    
    
    

        #endregion

        #region // bảng cân đối
        public DataTable Get_BangCanDoi_NhomTS(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_BangCanDoi_GetNhomTaiSan]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_BangCanDoi_NhomTS");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_BangCanDoi_GetNhomTaiSan' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Get_BangCanDoi_NhomTS::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }
        public DataTable Get_BangCanDoi_ChiTietSL(int nam, string maCN, string maBp="")
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DinhMucTS_BangCanDoi_Get_SoLuong]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_BangCanDoi_ChiTietSL");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maCN));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaBoPhan", SqlDbType.VarChar, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maBp));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DinhMucTS_BangCanDoi_Get_SoLuong' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDinhMucTS::Get_BangCanDoi_ChiTietSL::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable CapNhatTrangThai_CanDoi(Int32 id, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_CapNhatTrangThai_CanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_CapNhatTrangThai_CanDoi::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhomTS(Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_ChiTiet_DanhSachNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_ChiTiet_DanhSachNhomTS::Error occured.", ex);
            }
        }
    
    
    

        #endregion

        //Dinh muc dien tich
        public DataTable KhuVucXayDung_SoSanhDienTich(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_KhuVucXayDung_SoSanhDienTich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_KhuVucXayDung_SoSanhDienTich::Error occured.", ex);
            }
        }
        public DataTable ChiTietDienTich(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_DienTichThucTe_ChiTietDienTich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_DienTichThucTe_ChiTietDienTich::Error occured.", ex);
            }
        }

        public DataTable BinhQuanDienTich()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_DienTichXayDungCT_BinhQuanDienTich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_DienTichXayDungCT_BinhQuanDienTich::Error occured.", ex);
            }
        }

        public DataTable TyLe_BinhQuanDienTich()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_DienTichXayDungCT_TyLe_BinhQuanDienTich", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_DienTichXayDungCT_TyLe_BinhQuanDienTich::Error occured.", ex);
            }
        }
        public DataTable TyLe_BinhQuanDienTich2()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_DienTichXayDungCT_TyLe_BinhQuanDienTich2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_DienTichXayDungCT_TyLe_BinhQuanDienTich2::Error occured.", ex);
            }
        }

    }
}
