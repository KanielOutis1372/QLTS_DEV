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
    public partial class clsKH_DauTu_Nam : clsDBInteractionTaiSan
    {
        public DataTable KHDT_ChiNhanh_ChiTiet(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiNhanh_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiNhanh_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable TongHopKeHoachNam(Int32 nam, Int32 loaiKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiKeHoach",
                    Value = loaiKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopKeHoachNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopKeHoachNam::Error occured.", ex);
            }
        }
        public DataTable TongHopKeHoachNam2(Int32 nam, Int32 loaiKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiKeHoach",
                    Value = loaiKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopKeHoachNam2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopKeHoachNam2::Error occured.", ex);
            }
        }
        public DataTable TongHopKeHoachNam3(Int32 idKehoachNam, Int32 loaiKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKehoachNam",
                    Value = idKehoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiKeHoach",
                    Value = loaiKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTongHopKeHoachNam3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTongHopKeHoachNam3::Error occured.", ex);
            }
        }
    
        public DataTable DongBoKeHoachNamChiNhanh(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDongBoKeHoachNamChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDongBoKeHoachNamChiNhanh::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_KhNam_BoSung(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spChiTiet_KhNam_BoSung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spChiTiet_KhNam_BoSung::Error occured.", ex);
            }
        }

        public DataTable KhNam_BoSung_V2(Int32 nam, Int32 isDT, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDT",
                    Value = isDT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spChiTiet_KhNam_BoSung_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spChiTiet_KhNam_BoSung_V2::Error occured.", ex);
            }
        }

        public DataTable KhNam_BoSung_V3(Int32 idKeHoachNam, Int32 isDT)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDT",
                    Value = isDT
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spChiTiet_KhNam_BoSung_V3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spChiTiet_KhNam_BoSung_V3::Error occured.", ex);
            }
        }
    
    
        public DataTable KeHoachNamTheoNoiDung(Int32 nam,Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>();  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                });  listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_KeHoachNamTheoNoiDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_KeHoachNamTheoNoiDung::Error occured.", ex);
            }
        }

        public DataTable KeHoachNamTheoNoiDung_v2(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_KeHoachNamTheoNoiDung_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_KeHoachNamTheoNoiDung_v2::Error occured.", ex);
            }
        }


        public DataTable KeHoachNamTheoChiNhanh(Int32 idKehoachnam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKehoachnam",
                    Value = idKehoachnam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spBC_KeHoachNamTheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spBC_KeHoachNamTheoChiNhanh::Error occured.", ex);
            }
        }
    
        public DataTable TongHopTheoDuAn(Int32 nam, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_TongHopTheoDuAn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_TongHopTheoDuAn::Error occured.", ex);
            }
        }

        public DataTable TongHopTheoDuAn_v2(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_TongHopTheoDuAn_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_TongHopTheoDuAn_v2::Error occured.", ex);
            }
        }
    

        #region Lập KH năm
        public DataTable KeHoachNam_DanhSachKeHoach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_DanhSachKeHoach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_DanhSachKeHoach::Error occured.", ex);
            }
        }
    
        public DataTable KeHoachNam_DanhSach(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_DanhSach::Error occured.", ex);
            }
        }
        public DataTable KeHoachNam_ThemMoi(String TenKeHoach, Int32 Nam, Int32 Lan, String SoKeHoach, DateTime NgayTao, Int32 TrangThai, String NguoiTao, DateTime TuNgay, DateTime NgayHoanThanh, Boolean TonTai, Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenKeHoach",
                    Value = TenKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoKeHoach",
                    Value = SoKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TrangThai",
                    Value = TrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayHoanThanh",
                    Value = NgayHoanThanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable KeHoachNam_Update(Int32 ID, Int32 nam, Int32 Lan, String TenKeHoach, DateTime TuNgay, DateTime NgayHoanThanh, Int32 idHanMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Lan",
                    Value = Lan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenKeHoach",
                    Value = TenKeHoach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayHoanThanh",
                    Value = NgayHoanThanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHanMuc",
                    Value = idHanMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_Update::Error occured.", ex);
            }
        }
    
        public DataTable KeHoachNam_Xoa(Int32 ID, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = ID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_Xoa::Error occured.", ex);
            }
        }
        public DataTable KeHoachNam_SelectOne(Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_SelectOne::Error occured.", ex);
            }
        }
        public DataTable KeHoachNam_ChiTiet(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LapKeHoachNam_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LapKeHoachNam_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable KeHoachNam_CapNhatTinhTrang(Int32 id, Int32 TrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TrangThai",
                    Value = TrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_CapNhatTinhTrang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_CapNhatTinhTrang::Error occured.", ex);
            }
        }
        public DataTable CopyKeHoachNam(Int32 idKeHoachNam_Moi, Int32 idKeHoachNam_Cu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam_Moi",
                    Value = idKeHoachNam_Moi
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam_Cu",
                    Value = idKeHoachNam_Cu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CopyKeHoachNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CopyKeHoachNam::Error occured.", ex);
            }
        }
        public DataTable KeHoachNam_MaxLan(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_KeHoachNam_MaxLan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_KeHoachNam_MaxLan::Error occured.", ex);
            }
        }
    
        #endregion

        #region//Hạng mục
        public DataTable GetHangMuc_wNam(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_Get_HangMuc_wNam]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetHangMuc_wNam");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_Get_HangMuc_wNam' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::GetHangMuc_wNam::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }
        public bool DeleteangMuc_wNam(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_Delete_HangMuc_wNam]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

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
                scmCmdToExecute.ExecuteNonQuery();
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_Delete_HangMuc_wNam' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::DeleteangMuc_wNam::Error occured.", ex);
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
        public DataTable HangMuc_ThemMoi(Int32 idKeHoachNam, String TenHangMuc, Int32 ThuTu, Boolean IsTaiSan, String NguoiTao, DateTime NgayTao, Int32 SoNamKhauHao, Int32 idPhanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenHangMuc",
                    Value = TenHangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThuTu",
                    Value = ThuTu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@IsTaiSan",
                    Value = IsTaiSan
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
                    ParameterName = "@SoNamKhauHao",
                    Value = SoNamKhauHao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhanLoai",
                    Value = idPhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_HangMuc_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_HangMuc_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable HangMuc_CapNhat(Int32 id, String TenHangMuc, Int32 ThuTu, Boolean IsTaiSan, Int32 SoNamKhauHao, Int32 idPhanLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenHangMuc",
                    Value = TenHangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThuTu",
                    Value = ThuTu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@IsTaiSan",
                    Value = IsTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoNamKhauHao",
                    Value = SoNamKhauHao
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idPhanLoai",
                    Value = idPhanLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_HangMuc_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_HangMuc_CapNhat::Error occured.", ex);
            }
        }
    
    
        #endregion

        #region// Nội dung
        public DataTable GetNoiDung_wNam(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_Get_NoiDungKhac]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetNoiDung_wNam");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_Get_NoiDungKhac' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::GetNoiDung_wNam::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable GetDanhSach(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_GetDanhSach]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetDanhSach");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_GetDanhSach' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::GetDanhSach::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable GetDanhSach_SoLieu(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_GetDanhSach_SoLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetDanhSach_SoLieu");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_GetDanhSach_SoLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::GetDanhSach_SoLieu::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Get_DonGia_TuDong(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_Get_DonGia_TuDong]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_DonGia_TuDong");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_Get_DonGia_TuDong' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Get_DonGia_TuDong::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public bool Delete_ChiTietKH(int nam, string maCN, string maBp, int loai)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_Delete_ChiTiet]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, loai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maCN));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaBoPhan", SqlDbType.VarChar, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maBp));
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_Delete_ChiTiet' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Delete_ChiTietKH::Error occured.", ex);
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

        public bool Insert_ChiTietKH_TS(int nam, int idHangMuc, int idNoiDung, int idChungLoai, string maCN)
        {
            string maBp = maCN.Length > 2 ? maCN : "";
            string ma = maCN.Length == 2 ? maCN : "";
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_ChiTietTS_Insert_Append]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_HangMuc", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idHangMuc));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_NoiDung", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idNoiDung));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoai", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, idChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, ma));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaBoPhan", SqlDbType.VarChar, 4, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maBp));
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_ChiTietTS_Insert_Append' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Insert_ChiTietKH_TS::Error occured.", ex);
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

        public DataTable CapNhatTrangThai_KH_CongTy(Int32 id, Int32 idTrangThai)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable SelectOne_append_cty(Int32 inam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@inam",
                    Value = inam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_SelectOne_append", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_SelectOne_append::Error occured.", ex);
            }
        }

        public DataTable NoiDung_Danhsach(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_Danhsach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_Danhsach::Error occured.", ex);
            }
        }

        public DataTable NoiDung_DanhsachTheoHanMucChiNhanh(Int32 idKeHoachNam, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_DanhsachTheoHanMucChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_DanhsachTheoHanMucChiNhanh::Error occured.", ex);
            }
        }
    

        public DataTable NoiDung_UpdateHangMuc(Int32 id, Int32 idHangMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHangMuc",
                    Value = idHangMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_UpdateHangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_UpdateHangMuc::Error occured.", ex);
            }
        }

        public DataTable NoiDung_ThemMoi(Int32 idHangMuc, String NoiDung, String DonViTinh, Boolean isTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHangMuc",
                    Value = idHangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonViTinh",
                    Value = DonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isTonTai",
                    Value = isTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable NoiDung_CapNhat(Int32 id, Int32 idHangMuc, String NoiDung, String DonViTinh, Boolean isTonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idHangMuc",
                    Value = idHangMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NoiDung",
                    Value = NoiDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonViTinh",
                    Value = DonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isTonTai",
                    Value = isTonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_CapNhat::Error occured.", ex);
            }
        }

        public DataTable dongBoNoiDungTuHanMuc(Int32 idKeHoachNam, Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_NoiDung_dongBoNoiDungTuHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_NoiDung_dongBoNoiDungTuHanMuc::Error occured.", ex);
            }
        }
    
    
        #endregion


        // load kế hoạch từng chi nhánh

        // bản mới
        
        public DataTable DanhSachKHDT_ChiNhanh(Int32 nam, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DanhSach_V2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DanhSach_V2::Error occured.", ex);
            }
        }

        public DataTable DanhSachKHDT_ChiNhanh_V3(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_DanhSach_V3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_DanhSach_V3::Error occured.", ex);
            }
        }
    
        public DataTable ChiTiet_KeHoachDauTuChiNhanh(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DanhSachHangMuc(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_HangMuc_DanhSachHangMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_HangMuc_DanhSachHangMuc::Error occured.", ex);
            }
        }
    
        public DataTable KHDT_ChiTiet(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet2::Error occured.", ex);
            }
        }
        public DataTable KHDT_ChiTiet_ChiNhanh_TheoNam_v2(Int32 nam, String maChiNhanh, Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet_ChiNhanh_TheoNam_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet_ChiNhanh_TheoNam_v2::Error occured.", ex);
            }
        }
    
        public DataTable CapNhat_ChiTiet(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_CapNhat_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_CapNhat_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable ChiNhanhCT_ChiTiet_v2(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_ChiTiet_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_ChiTiet_v2::Error occured.", ex);
            }
        }

        public DataTable ChiNhanhCT_ChiTiet_v3(Int32 idKeHoach_CN)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach_CN",
                    Value = idKeHoach_CN
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_ChiTiet_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_ChiTiet_v3::Error occured.", ex);
            }
        }
    
    
        public DataTable KHDT_ChiTiet_CongTy2(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet_CongTy2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet_CongTy2::Error occured.", ex);
            }
        }

        public DataTable KH_PCCC_ATLD(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet_PCCC_ATLD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet_PCCC_ATLD::Error occured.", ex);
            }
        }


        public DataTable KHDT_ChiTiet_CongTy_TheoNam_v2(Int32 nam, String maChiNhanh, Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet_CongTy_TheoNam_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet_CongTy_TheoNam_v2::Error occured.", ex);
            }
        }

        public DataTable GetChiNhanh_KeHoach()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_HeThong_Get_DanhSachChiNhanh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GetChiNhanh_KeHoach");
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
                    throw new Exception("Stored Procedure 'pr_HeThong_Get_DanhSachChiNhanh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::GetChiNhanh_KeHoach::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable KH_ChiNhanh_GetDanhSach(int nam, string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_ChiNhanh_GetDanhSach]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("KH_ChiNhanh_GetDanhSach");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sMaChiNhanh", SqlDbType.VarChar, 2, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, maChiNhanh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iErrorCode", SqlDbType.Int, 4, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, m_iErrorCode));

                // Open connection.
                m_scoMainConnection.Open();

                // Execute query.
                sdaAdapter.Fill(dtToReturn);
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_ChiNhanh_GetDanhSach' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::KH_ChiNhanh_GetDanhSach::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable CapNhatTrangThai_KH_chiNhanh(Int32 id, Int32 idTrangThai)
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
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_ChiNhanh_CapNhatTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_ChiNhanh_CapNhatTrangThai::Error occured.", ex);
            }
        }

        public DataTable SelectOne_Append(Int32 inam, String smachinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@inam",
                    Value = inam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smachinhanh",
                    Value = smachinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_ChiNhanh_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_ChiNhanh_SelectOne::Error occured.", ex);
            }
        }
    

        // tổng hợp
        public DataTable Get_List_ChiNhanh_TH(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_GetList_ChiNhanh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_List_ChiNhanh");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_GetList_ChiNhanh' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Get_List_ChiNhanh::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Get_NoiDung_TH(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_TH_Get_NoiDung]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_NoiDung");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_TH_Get_NoiDung' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Get_NoiDung::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Get_SoLieu_TH(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_KH_DauTu_Nam_TH_Get_SoLieu]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_SoLieu_TH");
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
                    throw new Exception("Stored Procedure 'pr_KH_DauTu_Nam_TH_Get_SoLieu' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKH_DauTu_Nam::Get_SoLieu_TH::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Select_ID_TheoNam(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_Select_ID_TheoNam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_Select_ID_TheoNam::Error occured.", ex);
            }
        }

        public DataTable KHDT_ChiTiet_CongTy(Int32 idKeHoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoach",
                    Value = idKeHoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spKHDT_ChiTiet_CongTy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spKHDT_ChiTiet_CongTy::Error occured.", ex);
            }
        }

        public DataTable ChiTiet(Int32 idkehoach)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkehoach",
                    Value = idkehoach
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_ChiNhanhCT_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_ChiNhanhCT_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Update_IsDauTu(Boolean isDauTu, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDauTu",
                    Value = isDauTu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_BoSung_Update_IsDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_BoSung_Update_IsDauTu::Error occured.", ex);
            }
        }

        public DataTable Update_GhiChu(Int32 id, String ghichu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ghichu",
                    Value = ghichu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_BoSung_Update_GhiChu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_BoSung_Update_GhiChu::Error occured.", ex);
            }
        }

        public DataTable TenLoaiDauTu()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KH_DauTu_Nam_BoSung_TenLoaiDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KH_DauTu_Nam_BoSung_TenLoaiDauTu::Error occured.", ex);
            }
        }
    
    
        /// check duyệt kế hoạch đầu tư năm
        /// nếu đầu tư duyệt k được phép thực hiện các thao tác khác
        public DataTable CheckDuyet_KDDT_Nam(Int32 nam, Int32 lan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lan",
                    Value = lan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("sqCheckDuyet_KDDT_Nam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("sqCheckDuyet_KDDT_Nam::Error occured.", ex);
            }
        }


        #region v2
        public DataTable LapKeHoachNam_ChiTiet_v2(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_LapKeHoachNam_ChiTiet_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_LapKeHoachNam_ChiTiet_v2::Error occured.", ex);
            }
        }
    
        #endregion
    }
}
