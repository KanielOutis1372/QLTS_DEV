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
    public partial class clsDonDatHang : clsDBInteractionTaiSan
    {
        public string TenNhacc { get; set; }
        public DataTable Select_WID_DonDatHang(DateTime daTuNgay, DateTime daDenNgay, Int32 iiddmLoaiDonHang, string sMaChiNhanh)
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
                    ParameterName = "@iiddmLoaiDonHang",
                    Value = iiddmLoaiDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_Select_WID_DonDatHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_Select_WID_DonDatHang::Error occured.", ex);
            }
        }
    
        public DataTable DonDatHang_ChiTiet(int idDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonHang",
                    Value = idDonHang
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DonDatHangThue_ChiTiet(Int32 idDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonHang",
                    Value = idDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHangThue_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHangThue_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DanhSachToTrinh(Int32 iNam, Int32 iThang, Int32 iddmLoaiDonHang, string sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThang",
                    Value = iThang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmLoaiDonHang",
                    Value = iddmLoaiDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = sMaChiNhanh
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_DanhSachToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_DanhSachToTrinh::Error occured.", ex);
            }
        }

        public DataTable DanhSachToTrinh_TheoChiNhanh(Int32 iNam, Int32 iID_LoaiTaiSan, String MaChiNhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_DanhSachToTrinh_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_DanhSachToTrinh_TheoChiNhanh::Error occured.", ex);
            }
        }
    
        public DataTable DM_ChungLoaiTS_Get_ToTrinh_ChiTiet()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_ChungLoaiTS_Get_ToTrinh_ChiTiet]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("ToTrinh_ChiTiet");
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
                    throw new Exception("Stored Procedure 'pr_DM_ChungLoaiTS_Get_ToTrinh_ChiTiet' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDonDatHang::DM_ChungLoaiTS_Get_ToTrinh_ChiTiet::Error occured.", ex);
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

        public DataTable BaoGiaChiTietToTrinh(int idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DH_BaoGiaChiTietToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DH_BaoGiaChiTietToTrinh::Error occured.", ex);
            }
        }

        public DataTable DH_GetDonGia(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DH_GetDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DH_GetDonGia::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_CapNhat(Int32 iID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CapNhat::Error occured.", ex);
            }
        }

        //public DataTable ToTrinh_Select_WLoai_TrangThai()
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Select_WLoai_TrangThai]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("DonDatHang");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        // Open connection.
        //        m_scoMainConnection.Open();

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_ToTrinh_Select_WLoai_TrangThai' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDonDatHang::ToTrinh_Select_WLoai_TrangThai::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        // Close connection.
        //        m_scoMainConnection.Close();
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}

        //public DataTable Select_WID_ToTrinh(int iID_ToTrinh)
        //{
        //    SqlCommand scmCmdToExecute = new SqlCommand();
        //    scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Select_WID_ToTrinh]";
        //    scmCmdToExecute.CommandType = CommandType.StoredProcedure;
        //    DataTable dtToReturn = new DataTable("ToTrinh");
        //    SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

        //    // Use base class' connection object
        //    scmCmdToExecute.Connection = m_scoMainConnection;

        //    try
        //    {
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ToTrinh));
        //        //scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DonDatHang", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DonDatHang));
        //        scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

        //        // Open connection.
        //        m_scoMainConnection.Open();

        //        // Execute query.
        //        sdaAdapter.Fill(dtToReturn);
        //        m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

        //        if (m_iErrorCode != (int)LLBLError.AllOk)
        //        {
        //            // Throw error.
        //            throw new Exception("Stored Procedure 'pr_ToTrinh_Select_WID_ToTrinh' reported the ErrorCode: " + m_iErrorCode);
        //        }

        //        return dtToReturn;
        //    }
        //    catch (Exception ex)
        //    {
        //        // some error occured. Bubble it to caller and encapsulate Exception object
        //        throw new Exception("clsDonDatHang::Select_WID_ToTrinh::Error occured.", ex);
        //    }
        //    finally
        //    {
        //        // Close connection.
        //        m_scoMainConnection.Close();
        //        scmCmdToExecute.Dispose();
        //        sdaAdapter.Dispose();
        //    }
        //}

        public DataTable DonDatHang_CanTaoListNhap()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CanTaoListNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CanTaoListNhap::Error occured.", ex);
            }
        }

        public DataTable DanhSachDonDatHang()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_DanhSachDonDatHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_DanhSachDonDatHang::Error occured.", ex);
            }
        }

        public DataTable  CapNhatTrangThai(Int32 idDonHang, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonHang",
                    Value = idDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable ThongTinDonHang(Int32 iddonhang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddonhang",
                    Value = iddonhang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ThongTinDonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ThongTinDonHang::Error occured.", ex);
            }
        }

        public DataTable NhaCungCap_InToTrinh(Int32 iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Get_DS_NhaCungCap_InToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Get_DS_NhaCungCap_InToTrinh::Error occured.", ex);
            }
        }

        public DataTable DuyetDonHangTuDong(Int32 idDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonHang",
                    Value = idDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DuyetDonHangTuDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DuyetDonHangTuDong::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_SelectOne(Int32 iID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_SelectOne::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_Insert(string sMaChiNhanh_Lap, String sTenDonHang, DateTime daNgayDatHang, Int32 iID_NhaCC, String sNguoiTao, DateTime daNgayTao, Int32 iiddmTrangThai, Boolean bTonTai, Int32 iiddmLoaiDonHang, Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_Lap",
                    Value = sMaChiNhanh_Lap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDonHang",
                    Value = sTenDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayDatHang",
                    Value = daNgayDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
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
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmLoaiDonHang",
                    Value = iiddmLoaiDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_Insert::Error occured.", ex);
            }
        }

        public DataTable DonHangChiTiet_Insert(DataTable dtDonHangCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtDonHangCT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonHangChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonHangChiTiet_Insert::Error occured.", ex);
            }
        }


        public DataTable UpdateSoDonHang(Int32 iID_DonDatHang, String sSo_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSo_DonDatHang",
                    Value = sSo_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_UpdateSoDonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_UpdateSoDonHang::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_ChiTiet_Insert(Int32 iID_DonDatHang, Int32 iID_ToTrinhCT, Int32 iID_ChungLoaiTS, String sTenTaiSan, String sDonViTinh, Double fSoLuong, Double fDonGia, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinhCT",
                    Value = iID_ToTrinhCT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenTaiSan",
                    Value = sTenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGia",
                    Value = fDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet_Insert::Error occured.", ex);
            }
        }
    
        public DataTable DonDatHang_ChiTiet_InsertThue(Int32 iID_DonDatHang, Int32 iID_ToTrinhCT, Int32 iID_ChungLoaiTS
                                                    , String sTenTaiSan, String sDonViTinh, Double fSoLuong
                                                    , Double fDonGia, String sGhiChu, decimal ThoiGianThue, DateTime NgayTraDuKien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinhCT",
                    Value = iID_ToTrinhCT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenTaiSan",
                    Value = sTenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGia",
                    Value = fDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianThue",
                    Value = ThoiGianThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTraDuKien",
                    Value = NgayTraDuKien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet_InsertThue", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet_InsertThue::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_Update(Int32 iID_DonDatHang, String sTenDonHang, DateTime daNgayDatHang, Int32 iID_NhaCC, String sNguoiSua, DateTime daNgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDonHang",
                    Value = sTenDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayDatHang",
                    Value = daNgayDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiSua",
                    Value = sNguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgaySua",
                    Value = daNgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_Update::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_ChiTiet_Delete(Int64 lID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet_Delete::Error occured.", ex);
            }
        }

        public DataTable DonHangChiTiet_Update(DataTable dtDonHangChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ChiTiet",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtDonHangChiTiet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonHangChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonHangChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_ChiTiet_Update(Int64 lID, Double fSoLuong, Double fDonGia, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lID",
                    Value = lID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGia",
                    Value = fDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_ChiTiet_SelectOne(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_SelectOne::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_Xoa(Int32 ID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonDatHang",
                    Value = ID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_Xoa::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_CanTaoPhieuNhap(String MaChiNhanh, Int32 idLoaiDonHang, Int32 idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CanTaoPhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CanTaoPhieuNhap::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_ChiTiet_DanhSach_WID(int iID_DonDatHang, string sMaChiNhanhLap)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonDatHang",
                    Value = iID_DonDatHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhLap",
                    Value = sMaChiNhanhLap
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTiet_DanhSach_WID", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTiet_DanhSach_WID::Error occured.", ex);
            }
        }
    
    }

    public class ChiTietToTrinhMua
    {
        public int ID_ToTrinh { set; get; }
        public string SoToTrinh { set; get; }
        public int ID_ToTrinhCT { set; get; }
        public int ID_ChungLoaiTS { set; get; }
        public int? IdNhaCungCap { set; get; }
        public string KyHieu { set; get; }
        public string TenNCC { set; get; }
        public string TenTaiSan { set; get; }
        public string DonViTinh { set; get; }
        public Nullable<long> idChaoGia { set; get; }
        public Nullable<double> DonGia { set; get; }
        public Nullable<double> SoLuong { set; get; }
        public string GhiChu { set; get; }
        public string TenChiNhanh { set; get; }

    }

    public class BaoGiaChiTietToTrinh
    {
        public int ID_ToTrinh { set; get; }
        public int ID_ToTrinhCT { set; get; }
        public int ID_ChungLoaiTS { set; get; }
        public int? ID_NhaCC { set; get; }
        public string TenNhaCungCap { set; get; }
        public string TenTaiSan { set; get; }
        public string DonViTinh { set; get; }
        public Nullable<long> idChaoGia { set; get; }
        public Nullable<double> DonGia { set; get; }
        public Nullable<double> SoLuong { set; get; }
        public string GhiChu { set; get; }
    }

    public class ChiTietToTrinhThue
    {
        public int ID_ToTrinh { set; get; }
        public int ID_ToTrinhCT { set; get; }
        public int ID_ChungLoaiTS { set; get; }
        public int? ID_NhaCC { set; get; }
        public string TenNhaCungCap { set; get; }
        public string KyHieu { set; get; }
        public string TenChiNhanh { set; get; }
        public string SoToTrinh { set; get; }
        public string TenTaiSan { set; get; }
        public string DonViTinh { set; get; }
        public double ThoiGianThue { set; get; }
        public DateTime NgayThueDuKien { set; get; }
        public DateTime NgayTraDuKien { set; get; }
        public Nullable<double> DonGia { set; get; }
        public Nullable<double> SoLuong { set; get; }
        public string GhiChu { set; get; }
    }
}
