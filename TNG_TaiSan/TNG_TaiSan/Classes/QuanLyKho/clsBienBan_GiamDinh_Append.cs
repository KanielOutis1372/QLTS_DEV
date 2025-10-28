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
        public DataTable Select_WID_ListNhap_MaChiNhanh(int iID_ListNhap, string sMaChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Select_WID_ListNhap_MaChiNhanh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ListNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ListNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Select_WID_ListNhap_MaChiNhanh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Select_WID_ListNhap_MaChiNhanh::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Select_WID_ListNhap(int iID_ListNhap)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Select_WID_ListNhap]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ListNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ListNhap));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Select_WID_ListNhap' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Select_WID_ListNhap::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Select_WID_ListNhap_ToTrinh(int iID_ListNhap)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Select_WID_ListNhap_ToTrinh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ListNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ListNhap));
               // scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Select_WID_ListNhap_ToTrinh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Select_WID_ListNhap_ToTrinh::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable DM_TinhTrangTaiSan_Select()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_TinhTrangTaiSan_Select", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_TinhTrangTaiSan_Select::Error occured.", ex);
            }
        }
    
    
        public DataTable Select_WID_BienBanGD()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Select_WID_BienBanGD]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("BienBan_GiamDinh");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_BienBanGD));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ListNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Select_WID_BienBanGD' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Select_WID_BienBanGD::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Update_WID_BienBanGD()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_BienBan_GiamDinh_Update_WID_BienBanGD]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("BienBan_GiamDinh");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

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
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiPheDuyet1", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiPheDuyet1));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayPheDuyet1", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayPheDuyet1));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiPheDuyet2", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiPheDuyet2));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayPheDuyet2", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayPheDuyet2));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiPheDuyet3", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiPheDuyet3));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayPheDuyet3", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayPheDuyet3));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiPheDuyet4", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiPheDuyet4));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayPheDuyer4", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayPheDuyer4));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ListNhap));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_BienBan_GiamDinh_Update_WID_BienBanGD' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::Update_WID_BienBanGD::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable ToTrinh_WMaChiNhanh_Den(int iID_ToTrinh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_WMaChiNhanh_Den]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ListNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_WMaChiNhanh_Den' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::ToTrinh_WMaChiNhanh_Den::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable DonDatHang_ChiTiet_WMaChiNhanh(int iID_DonDatHang)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DonDatHang_ChiTiet_WMaChiNhanh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ListNhap");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonDatHang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_DonDatHang));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_DonDatHang_ChiTiet_WMaChiNhanh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsBienBan_GiamDinh::DonDatHang_ChiTiet_WMaChiNhanh::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Select_WdaTuNgay_daDenNgay(DateTime daTuNgay, DateTime daDenNgay, String sMachinhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daTuNgay",
                    Value = daTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daDenNgay",
                    Value = daDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMachinhanh",
                    Value = sMachinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_Select_WdaTuNgay_daDenNgay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_Select_WdaTuNgay_daDenNgay::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_WID_BienBanGD(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_WID_BienBanGD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_WID_BienBanGD::Error occured.", ex);
            }
        }
    

        public DataTable ChiTietBienBanGiamDinh(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_CT_ChiTietBienBanGiamDinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_CT_ChiTietBienBanGiamDinh::Error occured.", ex);
            }
        }
    

        public DataTable BienBan_GiamDinh_Select_WDanhMuc(Int32 iID_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_Select_WDanhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_Select_WDanhMuc::Error occured.", ex);
            }
        }

        public DataTable pr_BienBanGiamDinh_TheoChiNhanh(string maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBanGiamDinh_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBanGiamDinh_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable BienBanGiamDinh_CanTaoPhieuNhap(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBanGiamDinh_CanTaoPhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBanGiamDinh_CanTaoPhieuNhap::Error occured.", ex);
            }
        }

        public DataTable BienBanGiamDinh_CanTaoPhieuNhap_TheoLoai(String maChiNhanh,Int32 idLoaiDonHang,Int32 idloaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>();  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idloaiTS",
                    Value = idloaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBanGiamDinh_CanTaoPhieuNhap_TheoLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBanGiamDinh_CanTaoPhieuNhap_TheoLoai::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable ThongTinBienBanGD(Int32 idbienban)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idbienban",
                    Value = idbienban
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_ThongTinBienBanGD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_ThongTinBienBanGD::Error occured.", ex);
            }
        }

        public DataTable ChiTiet(Int32 idlist)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idlist",
                    Value = idlist
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Check_ConLai(Int32 idlist)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idlist",
                    Value = idlist
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Check_ConLai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Check_ConLai::Error occured.", ex);
            }
        }

        public DataTable TaoPhieuNhapPhuTungTuDong(Int32 idBienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBienBanGD",
                    Value = idBienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoPhieuNhapPhuTungTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoPhieuNhapPhuTungTuDong::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_SelectOne(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_SelectOne::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_CT_Insert(Int32 iID_BienBanGD, Int32 iID_ChungLoaiTS, Int32 iID_TinhTrang, String sGhiChu, Int32 iSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TinhTrang",
                    Value = iID_TinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iSoLuong",
                    Value = iSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_CT_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_CT_Insert::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_CT_Update(Int32 iID, Int32 iID_BienBanGD, Int32 iID_ChungLoaiTS, Int32 iID_TinhTrang, String sGhiChu, Int32 iSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TinhTrang",
                    Value = iID_TinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iSoLuong",
                    Value = iSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_CT_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_CT_Update::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_CT_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_CT_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_CT_Delete::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_Insert(String sSoBienBan, String sTieuDe, String sGhiChu, String sNguoiTao, DateTime daNgayTao, Byte byTrangThai, Boolean bTonTai, String sMaChiNhanh, Int32 iID_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoBienBan",
                    Value = sSoBienBan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTieuDe",
                    Value = sTieuDe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiTao",
                    Value = sNguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayTao",
                    Value = daNgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@byTrangThai",
                    Value = byTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_Insert::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_Update(Int32 iID_BienBanGD, String sTieuDe, String sGhiChu, DateTime daNgayTao, String sNguoiSua, DateTime daNgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTieuDe",
                    Value = sTieuDe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayTao",
                    Value = daNgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiSua",
                    Value = sNguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgaySua",
                    Value = daNgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_Update::Error occured.", ex);
            }
        }

        public DataTable BienBan_GiamDinh_Delete(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BienBan_GiamDinh_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BienBan_GiamDinh_Delete::Error occured.", ex);
            }
        }

        
    
    }
}
