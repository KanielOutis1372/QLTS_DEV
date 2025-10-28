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
    public partial class clsDeNghi_BoSung : clsDBInteractionTaiSan
    {
        public bool Delete_CT()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DeNghi_BoSung_CT_Delete_wDeNghi]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_DeNghi", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_DeNghi));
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
                    throw new Exception("Stored Procedure '[pr_DeNghi_BoSung_CT_Delete_wDeNghi]' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDeNghi_BoSung::Delete_CT::Error occured.", ex);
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

        public DataTable Get_STT()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DeNghi_BoSung_Get_SoTT]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_STT");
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
                    throw new Exception("Stored Procedure 'pr_DeNghi_BoSung_Get_SoTT' reported the ErrorCode: " + m_iErrorCode);
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDeNghi_BoSung::Get_STT::Error occured.", ex);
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

        public DataTable GetALL(int nam, string cn)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DeNghi_BoSung_GetALL]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetALL");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, cn));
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
                    throw new Exception("Stored Procedure 'pr_DeNghi_BoSung_GetALL' reported the ErrorCode: " + m_iErrorCode);
                }
                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDeNghi_BoSung::GetALL::Error occured.", ex);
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

        public DataTable Get_wDeNghi(Int32 iID_DeNghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DeNghi",
                    Value = iID_DeNghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CT_Get_wDeNghi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CT_Get_wDeNghi::Error occured.", ex);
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable DanhSachDeNghi(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_DanhSachDeNghi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_DanhSachDeNghi::Error occured.", ex);
            }
        }
    

        public DataTable DonGiaChungLoai(Int32 idChungLoai, Int32 iNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_DonGiaChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_DonGiaChungLoai::Error occured.", ex);
            }
        }

        public DataTable Update_TonTai(Int32 idDeNghi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDeNghi",
                    Value = idDeNghi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_Update_TonTai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_Update_TonTai::Error occured.", ex);
            }
        }

        public DataTable DeNghi_BoSung_ThemMoi(Int32 Nam, Int32 idKeHoachNam, String SoDeNghi, String MaChiNhanh, DateTime ThoiGian, String LyDo, String NguoiTao, DateTime NgayTao, Int32 iddmTrangThai, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoDeNghi",
                    Value = SoDeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThoiGian",
                    Value = ThoiGian
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LyDo",
                    Value = LyDo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iddmTrangThai",
                    Value = iddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable DeNghi_BoSung_CT_ThemMoi(Int32 ID_DeNghi, Int32 ID_ChungLoai, Int32 ID_NoiDung, Int32 ID_HangMuc, Int32 SoLuong, Double DonGIa, Double TyGiaVND, Int32 idLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DeNghi",
                    Value = ID_DeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoai",
                    Value = ID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NoiDung",
                    Value = ID_NoiDung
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
                    ParameterName = "@DonGIa",
                    Value = DonGIa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TyGiaVND",
                    Value = TyGiaVND
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiDonGia",
                    Value = idLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CT_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CT_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable DeNghi_BoSung_CT_CapNhat(Int32 iID_ChiTiet, Int32 iID_DeNghi, Int32 iID_ChungLoai, Int32 iID_NoiDung, Int32 iID_HangMuc, Int32 iSoLuong, Double fDonGIa, Double TyGia, Int32 iidLoaiDonGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChiTiet",
                    Value = iID_ChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DeNghi",
                    Value = iID_DeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoai",
                    Value = iID_ChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NoiDung",
                    Value = iID_NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_HangMuc",
                    Value = iID_HangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iSoLuong",
                    Value = iSoLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGIa",
                    Value = fDonGIa
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TyGia",
                    Value = TyGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidLoaiDonGia",
                    Value = iidLoaiDonGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CT_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CT_CapNhat::Error occured.", ex);
            }
        }

        public DataTable DeNghi_BoSung_CapNhat(Int32 iID_DeNghi, DateTime daThoiGian, String sLyDo, String sNguoiSua, DateTime daNgaySua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DeNghi",
                    Value = iID_DeNghi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daThoiGian",
                    Value = daThoiGian
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sLyDo",
                    Value = sLyDo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiSua",
                    Value = sNguoiSua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgaySua",
                    Value = daNgaySua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CapNhat::Error occured.", ex);
            }
        }

        public DataTable UpdateisDauTu(Int32 ID_ChiTiet, Boolean isDauTu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChiTiet",
                    Value = ID_ChiTiet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDauTu",
                    Value = isDauTu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DeNghi_BoSung_CT_UpdateisDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DeNghi_BoSung_CT_UpdateisDauTu::Error occured.", ex);
            }
        }
    }
}
