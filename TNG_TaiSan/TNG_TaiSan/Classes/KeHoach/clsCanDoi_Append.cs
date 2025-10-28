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
    public partial class clsCanDoi : clsDBInteractionTaiSan
    {
        public DataTable Get_KeHoach_SuDungChuyen(int nam)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_CanDoi_CoCauChuyen_Get_KeHoach]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_KeHoach_SuDungChuyen");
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
                    throw new Exception("Stored Procedure 'pr_CanDoi_CoCauChuyen_Get_KeHoach' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsCanDoi_Append::Get_KeHoach_SuDungChuyen::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable Get_ChiTiet(int nam, string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_CanDoi_Get_ChiTiet]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_ChiTiet");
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
                    throw new Exception("Stored Procedure 'pr_CanDoi_Get_ChiTiet' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsCanDoi_Append::Get_ChiTiet::Error occured.", ex);
            }
            finally
            {
                // Close connection.
                m_scoMainConnection.Close();
                scmCmdToExecute.Dispose();
                sdaAdapter.Dispose();
            }
        }

        public DataTable CoCauChuyenThucHien(String machinhanh, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_CoCauChuyenThucHien", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_CoCauChuyenThucHien::Error occured.", ex);
            }
        }
        public DataTable SelectOne_ChiTiet(Int32 iNam, String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_SelectOne_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_SelectOne_ChiTiet::Error occured.", ex);
            }
        }
        public DataTable SelectOne_Append(int nam, string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_CanDoi_SelectOne_Append]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("SelectOne_Append");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iNam", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, nam));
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
                    throw new Exception("Stored Procedure 'pr_CanDoi_SelectOne_Append' reported the ErrorCode: " + m_iErrorCode);
                }
                if (dtToReturn.Rows.Count > 0)
                {
                    m_iID_CanDoiTS = (Int32)dtToReturn.Rows[0]["ID_CanDoiTS"];
                    m_sMaChiNhanh = (string)dtToReturn.Rows[0]["MaChiNhanh"];
                    m_iNam = (Int32)dtToReturn.Rows[0]["Nam"];
                    m_sNguoiTao = (string)dtToReturn.Rows[0]["NguoiTao"];
                    m_daNgayTao = (DateTime)dtToReturn.Rows[0]["NgayTao"];
                    m_sNguoiSua = dtToReturn.Rows[0]["NguoiSua"] == System.DBNull.Value ? SqlString.Null : (string)dtToReturn.Rows[0]["NguoiSua"];
                    m_daNgaySua = dtToReturn.Rows[0]["NgaySua"] == System.DBNull.Value ? SqlDateTime.Null : (DateTime)dtToReturn.Rows[0]["NgaySua"];
                    
                    m_byTrangThai = (byte)dtToReturn.Rows[0]["TrangThai"];
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsCanDoi_Append::SelectOne_Append::Error occured.", ex);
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

        public DataTable CanDoi_ChiTiet(Int32 idCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idCanDoi",
                    Value = idCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable Select_WNgayApDung_DinhMuc()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_Select_WNgayApDung_DinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_Select_WNgayApDung_DinhMuc::Error occured.", ex);
            }
        }

        public DataTable ThucHienCanDoi(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prThucHienCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prThucHienCanDoi::Error occured.", ex);
            }
        }

        public DataTable ChoMuon(String machinhanh, Int32 idnhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomTS",
                    Value = idnhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_KeHoachDieuChuyen_ChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_KeHoachDieuChuyen_ChoMuon::Error occured.", ex);
            }
        }
        public DataTable DiMuon(String machinhanh, Int32 idnhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomTS",
                    Value = idnhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_CanDoi_KeHoachDieuChuyen_DiMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_CanDoi_KeHoachDieuChuyen_DiMuon::Error occured.", ex);
            }
        }

        public DataTable TimChiNhanhThua(String maChiNhanh, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prCanDoi_TimChiNhanhThua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prCanDoi_TimChiNhanhThua::Error occured.", ex);
            }
        }

        public DataTable ThucHienCanDoi_TheoNhomTS(String maChiNhanh, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prThucHienCanDoi_TheoNhomTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prThucHienCanDoi_TheoNhomTS::Error occured.", ex);
            }
        }

        

        //hạn mức đầu tư

        public DataTable DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBi_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBi_DanhSach::Error occured.", ex);
            }
        }

        public DataTable ChiTiet(Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable PhuTro(Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_PhuTro", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_PhuTro::Error occured.", ex);
            }
        }

        public DataTable Khac(Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_Khac", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_Khac::Error occured.", ex);
            }
        }

        public DataTable ChiTiet_GiaTri(Int32 idDinhMuc, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_ChiTiet_GiaTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_ChiTiet_GiaTri::Error occured.", ex);
            }
        }
    

        public DataTable ChiTiet_SoLieu(Int32 idDinhMuc, String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu::Error occured.", ex);
            }
        }
        public DataTable ChiTiet_SoLieu_Giam(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu_Giam", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu_Giam::Error occured.", ex);
            }
        }
        public DataTable ChiTiet_SoLieu_CoTheDauTu(Int32 idLanCanDoi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanCanDoi",
                    Value = idLanCanDoi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu_CoTheDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_ChiTiet_SoLieu_CoTheDauTu::Error occured.", ex);
            }
        }

        public DataTable CapNhatSoLuong(Int32 idDinhMuc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HanMucDauTuThietBiCT_CapNhatSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HanMucDauTuThietBiCT_CapNhatSoLuong::Error occured.", ex);
            }
        }
    
    
    }
}
