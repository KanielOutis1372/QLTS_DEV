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
    public partial class clsToTrinh : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(String maChiNhanh, Int32 idLoaiDonHang, DateTime daTuNgay, DateTime daDenNgay, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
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
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DanhSach::Error occured.", ex);
            }
        }

        public DataTable Update_NhaCC_By_ID_ToTrinh(int iID_ToTrinh, int iID_NhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Update_NhaCC_By_ID_ToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Update_NhaCC_By_ID_ToTrinh::Error occured.", ex);
            }
        }

        public DataTable DanhSach_byLoaiTaiSan(String maChiNhanh, Int32 idLoaiDonHang, DateTime daTuNgay, DateTime daDenNgay, Int32 idLoaiTaiSan, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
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
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DanhSach_byLoaiTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DanhSach_byLoaiTaiSan::Error occured.", ex);
            }
        }

        public DataTable DanhSach_ByTrangThai(String maChiNhanh, Int32 idLoaiDonHang, DateTime daTuNgay, DateTime daDenNgay, Int32 idDMTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonHang",
                    Value = idLoaiDonHang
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
                    ParameterName = "@idDMTrangThai",
                    Value = idDMTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DanhSach_ByTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DanhSach_ByTrangThai::Error occured.", ex);
            }
        }
    
        public DataTable DanhSachTheoLoai(Int32 idLoaiToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiToTrinh",
                    Value = idLoaiToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DanhSachTheoLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DanhSachTheoLoai::Error occured.", ex);
            }
        }

        public DataTable GetChiTiet(int idToTrinh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_Get_wToTrinh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetChiTiet");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idToTrinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_Get_wToTrinh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::GetChiTiet::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable DS_ToTrinh_MuaPhuTung(DateTime daTuNgay, DateTime daDenNgay)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DS_ToTrinh_MuaPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DS_ToTrinh_MuaPhuTung::Error occured.", ex);
            }
        }

        public DataTable Select_WID_ToTrinh(int iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_Select_WID_ToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_Select_WID_ToTrinh::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_MMTBMuaMoi(Int32 iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_MMTBMuaMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_MMTBMuaMoi::Error occured.", ex);
            }
        }
    

        public DataTable ToTrinhChiTiet_In(Int32 iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhChiTiet_In", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhChiTiet_In::Error occured.", ex);
            }
        }

        public DataTable Select_ChiTiet_WID_ToTrinh(int iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_Select_ChiTiet_WID_ToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_Select_ChiTiet_WID_ToTrinh::Error occured.", ex);
            }
        }

        public bool Delere_WID_ChungLoai_ID_ToTrinh(int iID_ChungLoai, int iID_ToTrinh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_ChiTiet_Delere_WID_ChungLoai_ID_ToTrinh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ToTrinh));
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
                scmCmdToExecute.ExecuteNonQuery();
                //m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                //if (m_iErrorCode != (int)LLBLError.AllOk)
                //{
                //    // Throw error.
                //    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_DeleteWID_ChungLoaiLogic' reported the ErrorCode: " + m_iErrorCode);
                //}

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::Delere_WID_ChungLoai_ID_ToTrinh::Error occured.", ex);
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

        public DataTable DanhSachDonHangDaDat(Int32 iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_DanhSachDonHangDaDat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_DanhSachDonHangDaDat::Error occured.", ex);
            }
        }

        public bool Update_WID_ToTrinh()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_ToTrinh_Update_WID_ToTrinh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                ////scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ChungLoai));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ToTrinh", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_ToTrinh));
                ////scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@bTonTai", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bTonTai));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@sNguoiSua", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sNguoiSua));
                //scmCmdToExecute.Parameters.Add(new SqlParameter("@daNgaySua", SqlDbType.DateTime, 8, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_daNgaySua));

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
                //m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                //if (m_iErrorCode != (int)LLBLError.AllOk)
                //{
                //    // Throw error.
                //    throw new Exception("Stored Procedure 'pr_ToTrinh_ChiTiet_DeleteWID_ChungLoaiLogic' reported the ErrorCode: " + m_iErrorCode);
                //}

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsToTrinh::Update_WID_ToTrinh::Error occured.", ex);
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

        public void Xoa(Int32 idToTrinh, String maNV_Sua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNV_Sua",
                    Value = maNV_Sua
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_ToTrinh_Xoa", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Xoa::Error occured.", ex);
            }
        }

        public void CapNhatTrangThai(Int32 idToTrinh, Int32 idTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_ToTrinh_CapNhatTrangThai", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public double SoLuongTheoKeHoachMua(Int32 idChungLoai, string maChiNhanh, int nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                });
                var giaTriToiDa = new clsDB_Helper().ExecuteScalar("funcSoLuongMuaTheoKeHoach", listParam);
              return (double)giaTriToiDa;
            }
            catch (Exception ex)
            {
                throw new Exception("funcSoLuongMuaTheoKeHoach::Error occured.", ex);
            }
        }

        public DataTable CapNhatDonGiaTheoDauThau(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_CapNhatDonGiaTheoDauThau", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_CapNhatDonGiaTheoDauThau::Error occured.", ex);
            }
        }

        public DataTable CapNhatDonGia_DonGiaApDung(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_CapNhatDonGia_DonGiaApDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_CapNhatDonGia_DonGiaApDung::Error occured.", ex);
            }
        }

        public DataTable ThongTinToTrinh(Int32 idtotrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idtotrinh",
                    Value = idtotrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ThongTinToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ThongTinToTrinh::Error occured.", ex);
            }
        }

        public DataTable ChucVuDuyet(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_ChucVuDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_ChucVuDuyet::Error occured.", ex);
            }
        }

        public DataTable BaoCaoSuDungThietBi_NhomTS(String Machinhanh, DateTime TuNgay, DateTime DenNgay, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = DenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoSuDungThietBi_NhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoSuDungThietBi_NhomTS::Error occured.", ex);
            }
        }
    
        public string PD1, PD2, PD3, PD4;
        #region bắt tờ trình mua theo hạn mức đầu tư
        public DataTable ToTrinhMua_TheoKeHoach_v2(Int32 idKehoachNam, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKehoachNam",
                    Value = idKehoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhMua_TheoKeHoach_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhMua_TheoKeHoach_v2::Error occured.", ex);
            }
        }
        public DataTable ToTrinhMua_TheoHanMuc(Int32 idHanMuc, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhMua_TheoHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhMua_TheoHanMuc::Error occured.", ex);
            }
        }
        public DataTable ToTrinhMua_TheoHanMuc_ChiTietChungLoai(Int32 idHanMuc, String machinhanh, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinhMua_TheoHanMuc_ChiTietChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinhMua_TheoHanMuc_ChiTietChungLoai::Error occured.", ex);
            }
        }
    
        #endregion
        public DataTable TyGia(Int32 idLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TyGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TyGia::Error occured.", ex);
            }
        }

        public DataTable Update_CanCu(Int32 idToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_Update_CanCu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Update_CanCu::Error occured.", ex);
            }
        }

        public DataTable UpdateisHopDong(Int32 ID_ToTrinh, Boolean isHopDong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isHopDong",
                    Value = isHopDong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpdateisHopDong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpdateisHopDong::Error occured.", ex);
            }
        }

        // chi tieets to trinh
        public DataTable ToTrinh_ChiTiet_ThemMoi(Int32 ID_ToTrinh, Int32 ID_ChungLoai, Int32 ID_HangMuc, Double SoLuong, Double DonGia, String GhiChu, Int32 ID_NhaCC, Int32 ThoiGianThue, DateTime NgayThueDuKien, DateTime NgayTraDuKien, DateTime CungCapDuKien_TuNgay, DateTime CungCapDuKien_DenNgay, Int32 ID_DMLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_HangMuc",
                    Value = ID_HangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianThue",
                    Value = ThoiGianThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayThueDuKien",
                    Value = NgayThueDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTraDuKien",
                    Value = NgayTraDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CungCapDuKien_TuNgay",
                    Value = CungCapDuKien_TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CungCapDuKien_DenNgay",
                    Value = CungCapDuKien_DenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DMLoaiDonGia",
                    Value = ID_DMLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_ThemMoi_TTMuaPhuTung(Int32 ID_ToTrinh, Int32 ID_ChungLoai, float SoLuong, float DonGia, String GhiChu, Int32 ID_NhaCC, Int32 ID_DMLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DMLoaiDonGia",
                    Value = ID_DMLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_ThemMoi_TTMuaPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_ThemMoi_TTMuaPhuTung::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_ThemMoi_TTThue(Int32 ID_ToTrinh, Int32 ID_ChungLoai, Double SoLuong, Double DonGia, String GhiChu, Int32 ID_NhaCC, decimal ThoiGianThue, DateTime NgayThueDuKien, DateTime NgayTraDuKien, Int32 ID_DMLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianThue",
                    Value = ThoiGianThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayThueDuKien",
                    Value = NgayThueDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTraDuKien",
                    Value = NgayTraDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DMLoaiDonGia",
                    Value = ID_DMLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_ThemMoi_TTThue", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_ThemMoi_TTThue::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_ThemMoi_TTMuaMMTB(Int32 ID_ToTrinh, Int32 ID_ChungLoai, Double SoLuong, String GhiChu, double DonGia, Int32 nhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = nhaCC
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_ThemMoi_TTMuaMMTB", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_ThemMoi_TTMuaMMTB::Error occured.", ex);
            }
        }
        
        public DataTable ChiTiet_CapNhat_TTMuaPhuTung(Int32 id, Int32 ID_ChungLoai, float SoLuong, float DonGia, String GhiChu, Int32 ID_NhaCC, Int32 ID_DMLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DMLoaiDonGia",
                    Value = ID_DMLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_CapNhat_TTMuaPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_CapNhat_TTMuaPhuTung::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_CapNhat_TTThue(Int32 ID, Int32 ID_ChungLoai, float SoLuong, float DonGia
                                            , String GhiChu, Int32 ID_NhaCC, double ThoiGianThue
                                            , DateTime NgayThueDuKien, DateTime NgayTraDuKien, Int32 idLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianThue",
                    Value = ThoiGianThue
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayThueDuKien",
                    Value = NgayThueDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTraDuKien",
                    Value = NgayTraDuKien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_CapNhat_TTThue", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_CapNhat_TTThue::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_CapNhat_TTMuaMMTB(Int32 ID, Int32 ID_ChungLoai, float SoLuong,
             String GhiChu, DateTime? CungCapDuKien_TuNgay, DateTime? CungCapDuKien_DenNgay, int idNhaCC, float DonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoLuong",
                    Value = SoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); 
                //listParam.Add(new SqlParameter()
                //{
                //    ParameterName = "@CungCapDuKien_TuNgay",
                //    Value = CungCapDuKien_TuNgay
                //}); listParam.Add(new SqlParameter()
                //{
                //    ParameterName = "@CungCapDuKien_DenNgay",
                //    Value = CungCapDuKien_DenNgay
                //}); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhaCC",
                    Value = idNhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_CapNhat_TTMuaMMTB", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_CapNhat_TTMuaMMTB::Error occured.", ex);
            }
        }
        //API VAN PHONG SO
        public DataTable VanBanNoiBo_ThongTin_LayKyHieu_TheoidVanBan(Int32 idVanBan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idVanBan",
                    Value = idVanBan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_VanBanNoiBo_ThongTin_LayKyHieu_TheoidVanBan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_VanBanNoiBo_ThongTin_LayKyHieu_TheoidVanBan::Error occured.", ex);
            }
        }

        public DataTable UpDate_idVanBan_VPS(Int32 idToTrinh, Int32 idVanBan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idVanBan",
                    Value = idVanBan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpDate_idVanBan_VPS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpDate_idVanBan_VPS::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_ID_Duyet(String idToTrinh, String TenBangThongTin, Int32 thutuduyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idToTrinh",
                    Value = idToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBangThongTin",
                    Value = TenBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thutuduyet",
                    Value = thutuduyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ID_Duyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ID_Duyet::Error occured.", ex);
            }
        }
    
        public DataTable UpdateThongTinDuyet(Int32 ID_ToTrinh, Int32 iddmTrangThai, Int32 id, String NhanVienDuyet, DateTime ThoiGianDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NhanVienDuyet",
                    Value = NhanVienDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGianDuyet",
                    Value = ThoiGianDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpdateThongTinDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpdateThongTinDuyet::Error occured.", ex);
            }
        }

        public DataTable UpdateThongTinHuyDuyet(Int32 ID_ToTrinh, Int32 iddmTrangThai, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpdateThongTinHuyDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpdateThongTinHuyDuyet::Error occured.", ex);
            }
        }

        public DataTable UpdateThongTinDangLap(Int32 ID_ToTrinh, Int32 iddmTrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpdateThongTinDangLap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpdateThongTinDangLap::Error occured.", ex);
            }
        }

        public DataTable VanPhongSo_VanBanNoiBo_SelectOne(Int32 isVanBan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isVanBan",
                    Value = isVanBan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_VanPhongSo_VanBanNoiBo_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_VanPhongSo_VanBanNoiBo_SelectOne::Error occured.", ex);
            }
        }

        public DataTable UpdateSoToTrinh(Int32 ID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_UpdateSoToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_UpdateSoToTrinh::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachDuyet(String BangThongTin, Int32 ID_LoaiToTrinh, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@BangThongTin",
                    Value = BangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiToTrinh",
                    Value = ID_LoaiToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachDuyet::Error occured.", ex);
            }
        }

        public DataTable XoaDanhSachDuyet(String ID_ThongTin, String TenBangThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ThongTin",
                    Value = ID_ThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBangThongTin",
                    Value = TenBangThongTin
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_XoaDanhSachDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_XoaDanhSachDuyet::Error occured.", ex);
            }
        }

        public DataTable TongTienPhuTung(Int32 ID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_TongTienPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_TongTienPhuTung::Error occured.", ex);
            }
        }

        public DataTable CheckSLMMTBTrongKho(Int32 idnhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomTS",
                    Value = idnhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_CheckSLMMTBTrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_CheckSLMMTBTrongKho::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_SelectOne(Int32 iID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_SelectOne::Error occured.", ex);
            }
        }
    
        ///
        public DataTable ToTrinh_Insert(Int32 iiddmLoaiDonHang, Int32 iID_LoaiTaiSan, String sSoToTrinh
                                    , String sTenToTrinh, DateTime daNgayLap, String sMaChiNhanh_Gui
                                    , String sNguoiTao, DateTime daNgayTao, Int32 iiddmTrangThai
                                    , String sNoiDung, Boolean bTonTai, String sCanCu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmLoaiDonHang",
                    Value = iiddmLoaiDonHang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoToTrinh",
                    Value = sSoToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenToTrinh",
                    Value = sTenToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayLap",
                    Value = daNgayLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_Gui",
                    Value = sMaChiNhanh_Gui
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
                    ParameterName = "@sNoiDung",
                    Value = sNoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sCanCu",
                    Value = sCanCu
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Insert::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_Update(Int32 iID_ToTrinh, String sTenToTrinh, DateTime daNgayLap, String sNoiDung, String sNguoiSua, DateTime daNgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenToTrinh",
                    Value = sTenToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayLap",
                    Value = daNgayLap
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
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_Update::Error occured.", ex);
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

        public DataTable CapNhat_NhaCC(Int32 iID_ToTrinh, int idNhaCC)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhaCC",
                    Value = idNhaCC
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_CapNhat_NhaCC", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_CapNhat_NhaCC::Error occured.", ex);
            }
        }

        public DataTable ToTrinh_ChiTiet_Update_V2(int iID_ToTrinh, DataTable data)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = iID_ToTrinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Data",
                    SqlDbType = SqlDbType.Structured,
                    Value = data
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ToTrinh_ChiTiet_Update_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ToTrinh_ChiTiet_Update_V2::Error occured.", ex);
            }
        }
    
    }
}
