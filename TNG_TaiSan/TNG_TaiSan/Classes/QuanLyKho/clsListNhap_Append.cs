using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using TNG_SYSDB;
namespace TNG_TaiSan
{
    public partial class clsListNhap : clsDBInteractionTaiSan
	{

        public DataTable Select_WdaTuNgay_daDenNgay(DateTime daTuNgay, DateTime daDenNgay, String sMaChiNhanh, String nhanVienXem)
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
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_Select_WdaTuNgay_daDenNgay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_Select_WdaTuNgay_daDenNgay::Error occured.", ex);
            }
        }

        public DataTable Select_WID_ListNhap(Int32 iID_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_Select_WID_ListNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_Select_WID_ListNhap::Error occured.", ex);
            }
        }
    

        public DataTable GetListNhap_WID_DonDatHang(Int32 iID_DonDatHang, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_GetListNhap_WID_DonDatHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_GetListNhap_WID_DonDatHang::Error occured.", ex);
            }
        }
    

        public DataTable Select_WSL_DonDatHang(Int32 iID_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Select_WSL_DonDatHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Select_WSL_DonDatHang::Error occured.", ex);
            }
        }

        public DataTable Select_WSL_ToTrinh(Int32 iID_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Select_WSL_ToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Select_WSL_ToTrinh::Error occured.", ex);
            }
        }
    

        //public DataTable GetListNhap_WID_ToTrinh()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_GetListNhap_WID_ToTrinh]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("ToTrinh");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        // Open connection.
        //        m_scoMainConnection.Open();

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_GetListNhap_WID_ToTrinh' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsListNhap::GetListNhap_WID_ToTrinh::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        // Close connection.
        //        m_scoMainConnection.Close();
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}

        //public DataTable Select_WSo_ListNhap()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_ListNhap_Select_WSo_ListNhap]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("DonDatHang");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@byLoai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, loai));
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@dNgayNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, ngaynhap));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@dNgayNhap", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayNhap));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        // Open connection.
        //        m_scoMainConnection.Open();

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_ListNhap_Select_WSo_ListNhap' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsListNhap::Select_WSo_ListNhap::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        // Close connection.
        //        m_scoMainConnection.Close();
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}

        public DataTable ToTrinh_Select_WLoai()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_Select_WLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Select_WLoai::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_Select_WLoai_ByChiNhanh(String sMaChiNhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_Select_WLoai_ByChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Select_WLoai_ByChiNhanh::Error occured.", ex);
            }
        }

        //public DataTable Update_WID_ListNhap()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_ListNhap_Update_WID_ListNhap]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("ListNhap");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {

        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ListNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ListNhap));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sSo_ListNhap", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sSo_ListNhap));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.NVarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sMaChiNhanh));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayNhap", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayNhap));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sNoiDung", SqlDbType.NVarChar, -1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNoiDung));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiTao", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiTao));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayTao", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayTao));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiPheDuyet", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiPheDuyet));
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgayPheDuyet", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgayPheDuyet));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@byTrangThai", SqlDbType.TinyInt, 1, ParameterDirection.Input, false, 3, 0, "", DataRowVersion.Proposed, m_byTrangThai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonDatHang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonDatHang));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ToTrinh));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        // Open connection.
        //        m_scoMainConnection.Open();

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_ListNhap_Update_WID_ListNhap' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsListNhap::Update_WID_ListNhap::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        // Close connection.
        //        m_scoMainConnection.Close();
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}

        public DataTable Update_TonTai(Int32 iID_ListNhap, Boolean bTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_Update_TonTai::Error occured.", ex);
            }
        }

        public DataTable CheckTo_Delete(Int32 iID_ListNhap, Boolean bTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_CheckTo_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_CheckTo_Delete::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable ListNhap_HuyDuyet(Int32 id_ListNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id_ListNhap",
                    Value = id_ListNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_HuyDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_HuyDuyet::Error occured.", ex);
            }
        }

        public DataTable ThongTinListNhap(Int32 idlistnhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idlistnhap",
                    Value = idlistnhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ThongTinListNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ThongTinListNhap::Error occured.", ex);
            }
        }

        public DataTable ListNhapTheoChiNhanh(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ListNhapTheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ListNhapTheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TaoBienBanGiamDinhTuDong(Int32 idList)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idList",
                    Value = idList
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoBienBanGiamDinhTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoBienBanGiamDinhTuDong::Error occured.", ex);
            }
        }

        public DataTable ListNhap_Insert(String sSo_ListNhap, String sMaChiNhanh, DateTime daNgayNhap, String sNoiDung, String sNguoiTao, DateTime daNgayTao, Byte byTrangThai, Boolean bTonTai, Int32 iID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSo_ListNhap",
                    Value = sSo_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayNhap",
                    Value = daNgayNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNoiDung",
                    Value = sNoiDung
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
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_Insert::Error occured.", ex);
            }
        }

        public DataTable ListNhap_Update(Int32 iID_ListNhap, String sSo_ListNhap, String sMaChiNhanh, DateTime daNgayNhap, String sNoiDung, String sNguoiSua, DateTime daNgaySua, Int32 iID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSo_ListNhap",
                    Value = sSo_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayNhap",
                    Value = daNgayNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNoiDung",
                    Value = sNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiSua",
                    Value = sNguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgaySua",
                    Value = daNgaySua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_Update::Error occured.", ex);
            }
        }


        public DataTable ListNhap_ChiTiet_Insert(Int32 iID_ListNhap, Int32 iID_ChungLoaiTS, String sMaChiNhanh, Int32 iSoLuong, String sGhiChu, Int32 iID_NhaCC, DateTime daNgayGiaoHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iSoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayGiaoHang",
                    Value = daNgayGiaoHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable ListNhap_ChiTiet_Update(Int32 iID, Int32 iID_ListNhap, Int32 iID_ChungLoaiTS, String sMaChiNhanh, Int32 iSoLuong, String sGhiChu, Int32 iID_NhaCC, DateTime daNgayGiaoHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ListNhap",
                    Value = iID_ListNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iSoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayGiaoHang",
                    Value = daNgayGiaoHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable ListNhap_ChiTiet_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ListNhap_ChiTiet_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ListNhap_ChiTiet_Delete::Error occured.", ex);
            }
        }
    
	}
}
