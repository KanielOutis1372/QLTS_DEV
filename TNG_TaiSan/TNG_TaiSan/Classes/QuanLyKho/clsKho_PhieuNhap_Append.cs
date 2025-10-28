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
    public partial class clsKho_PhieuNhap : clsDBInteractionTaiSan
    {
        public DataTable GetAll(Int32 idKho, Int32 idLoaiPhieuNhap
                                , DateTime daTuNgay, DateTime daDenNgay, String sMaChiNhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuNhap",
                    Value = idLoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_GetAll", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_GetAll::Error occured.", ex);
            }
        }
    

        public DataTable GetChiTiet(int idPhieu, string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_Get_ChiTietNhap]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_PhieuNhap", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idPhieu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maChiNhanh));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_Get_ChiTietNhap' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::GetChiTiet::Error occured.", ex);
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

        public DataTable GetSoPhieu(DateTime ngay)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_PhieuNhap_Get_SoPhieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetSoPhieu");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgay", SqlDbType.SmallDateTime, 3, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, ngay));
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
                    throw new Exception("Stored Procedure 'pr_Kho_PhieuNhap_Get_SoPhieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::GetChiTiet::Error occured.", ex);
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

        public bool Update_DanhSach_ChoNhap(int idBB, int idTS, bool daNhap)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_TaiSan_ChoNhap_Update_Append]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_BienBanGD", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idBB));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bDaNhap", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, daNhap));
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
                    throw new Exception("Stored Procedure 'pr_Kho_TaiSan_ChoNhap_Update' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_PhieuNhap::Update_DanhSach_ChoNhap::Error occured.", ex);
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

        public DataTable Select_WID_BienBanGD(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Select_WID_BienBanGD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Select_WID_BienBanGD::Error occured.", ex);
            }
        }

        public DataTable DonDatHang_ChiTietDonDatHang(Int32 idDonHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonHang",
                    Value = idDonHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_ChiTietDonDatHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_ChiTietDonDatHang::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_Thue_ChiTiet_WID_BienBanGD(Int32 iID_BienBanGD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BienBanGD",
                    Value = iID_BienBanGD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Thue_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Thue_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Select_WID_PhieuNhap(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Select_WID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Select_WID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_TaiSan_WID_PhieuNhap(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhap_TaiSan_WID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhap_TaiSan_WID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapThue_ChiTiet(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhapThue_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhapThue_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Select_WID_PhieuXuat(Int32 iID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuXuat",
                    Value = iID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Select_WID_PhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Select_WID_PhieuXuat::Error occured.", ex);
            }
        }

        public DataTable CapNhatTrangThai(Int32 idPhieuNhap, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap",
                    Value = idPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhieuNhap_ThueMuon()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_DanhSachPhieuNhap_ThueMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_DanhSachPhieuNhap_ThueMuon::Error occured.", ex);
            }
        }

        public void CapNhatSauDuyet(Int32 idPhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap",
                    Value = idPhieuNhap
                }); 
                new clsDB_Helper().ExcuteStoreNonQuery("spPhieuNhap_CapNhatSauDuyet", listParam);
                 
            }
            catch (Exception ex)
            {
                throw new Exception("spPhieuNhap_CapNhatSauDuyet::Error occured.", ex);
            }
        }

        public DataTable ThongTinPhieuNhap(Int32 idphieunhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idphieunhap",
                    Value = idphieunhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ThongTinPhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ThongTinPhieuNhap::Error occured.", ex);
            }
        }

        public void  Xoa(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); 
                new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Xoa", listParam); 
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Xoa::Error occured.", ex);
            }
        }

        public DataTable Update_MaChiNhanh_QLGoc(Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Update_MaChiNhanh_QLGoc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Update_MaChiNhanh_QLGoc::Error occured.", ex);
            }
        }

        public DataTable Update_MaChiNhanh_QL(Int32 idPhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhieuNhap",
                    Value = idPhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Update_MaChiNhanh_QL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Update_MaChiNhanh_QL::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_ChoMuon(Int32 ID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = ID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSachTaiSan_ChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSachTaiSan_ChoMuon::Error occured.", ex);
            }
        }

        public DataTable CheckSoLuongMMTB_VPCT()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CheckSoLuongMMTB_VPCT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CheckSoLuongMMTB_VPCT::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_Select_One(Int64 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Select_One", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Select_One::Error occured.", ex);
            }
        }

        public DataTable ThemMoiChiTiet(Int32 iidChiTietPhieuNhap, Int32 iidTheTaiSan, String sGhiChu, DateTime NgayHoanTra)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayHoanTra",
                    Value = NgayHoanTra
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_ThemMoiChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_ThemMoiChiTiet::Error occured.", ex);
            }
        }

        public DataTable ThemMoiChiTiet2(Int64 iidChiTietPhieuNhap, Int64 iidTheTaiSan, String sGhiChu)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_ThemMoiChiTiet2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_ThemMoiChiTiet2::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_Insert(int iID_KhoNhap, string sSoPhieuNhap, int iID_LoaiPhieuNhap, DateTime daNgayNhapKho
                                        , int iID_NhaCC, int iID_DonHang, string sSoHoaDon, string sNoiDung, string sNguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhoNhap",
                    Value = iID_KhoNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoPhieuNhap",
                    Value = sSoPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieuNhap",
                    Value = iID_LoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayNhapKho",
                    Value = daNgayNhapKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonHang",
                    Value = iID_DonHang
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoHoaDon",
                    Value = sSoHoaDon
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = sNoiDung
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = sNguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_Update(int iID_PN, int iID_KhoNhap, string sNoiDung, DateTime daNgayNhapKho, string sNguoiSua, string sSoHoaDon, int iID_NhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_KhoNhap",
                    Value = iID_KhoNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = sNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayNhapKho",
                    Value = daNgayNhapKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiSua",
                    Value = sNguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoHoaDon",
                    Value = sSoHoaDon
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_Update::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_Insert(DataTable dtPhieuNhapCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtPhieuNhapCT
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_Insert(int iID_PhieuNhap, int iID_ChungLoaiTS, int iSoLuong, int iDonGia, int iID_TinhTrang, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = iDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TinhTrang",
                    Value = iID_TinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = sGhiChu
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhap_ChiTiet_Insert_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhap_ChiTiet_Insert_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_Update(Int32 iID, Double fSoLuong, String sGhiChu, Int32 idTinhTrang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTinhTrang",
                    Value = idTinhTrang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Update::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_Update(int iID_PhieuNhap, DataTable dtPhieuNhapCT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtPhieuNhapCT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Update_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Update_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_Delete(Int32 iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_Delete::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_UpdateNgayYCHoanTra(Int32 id, DateTime NgayYCHoanTra)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayYCHoanTra",
                    Value = NgayYCHoanTra
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_UpdateNgayYCHoanTra", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_UpdateNgayYCHoanTra::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_TaiSan_Insert(Int32 iidChiTietPhieuNhap, Int32 iidTheTaiSan, String sGhiChu)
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
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_Insert::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_TaiSan_Insert(DataTable dtPhieuNhapTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = dtPhieuNhapTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_Insert_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_Insert_v2::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_UpdateNhaCC(Int32 ID_PhieuNhap, Int32 ID_NhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = ID_PhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_UpdateNhaCC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_UpdateNhaCC::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_ChiTiet_KhongDat(Int32 ID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = ID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_ChiTiet_ChiTiet_KhongDat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_ChiTiet_ChiTiet_KhongDat::Error occured.", ex);
            }
        }

        public DataTable PhieuNhap_TaiSan_KhongDat(Int32 ID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = ID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_TaiSan_KhongDat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_TaiSan_KhongDat::Error occured.", ex);
            }
        }

        public DataTable UpdateSoPhieuNhap(Int32 ID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = ID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_UpdateSoPhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_UpdateSoPhieuNhap::Error occured.", ex);
            }
        }

        public DataTable DanhSachPhieuNhap()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_DanhSach::Error occured.", ex);
            }
        }
        
    }
}
