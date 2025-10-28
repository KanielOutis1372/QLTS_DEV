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
    public partial class clsDM_NhomTaiSan : clsDBInteractionTaiSan
	{
        public DataTable LoadDS()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_NhomTaiSan_LoadDS]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DM_NhomTaiSan");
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
                    throw new Exception("Stored Procedure 'pr_DM_NhomTaiSan_LoadDS' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_NhomTaiSan::LoadDS::Error occured.", ex);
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
        public DataTable DanhSachTheoLoai(Int32 idLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoai",
                    Value = idLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_DanhSachTheoLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_DanhSachTheoLoai::Error occured.", ex);
            }
        }

        public DataTable DanhSachNhomCoTaiSan(Int32 idLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoai",
                    Value = idLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_DanhSachNhomCoTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_DanhSachNhomCoTaiSan::Error occured.", ex);
            }
        }
    
    
        public DataTable Get_List_wCanDoi_LamKH(int nam, string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_NhomTaiSan_Get_wCanDoi]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_List_wCanDoi_LamKH");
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
                    throw new Exception("Stored Procedure 'pr_DM_NhomTaiSan_Get_wCanDoi' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_NhomTaiSan::Get_List_wCanDoi_LamKH::Error occured.", ex);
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

        public DataTable funcSoLuongMayTheoCanDoi(Int32 ID_NhomTaiSan, Int32 nam, String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = ID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("funcSoLuongMayTheoCanDoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("funcSoLuongMayTheoCanDoi::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoLoaiTS(Int32 idloaits)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idloaits",
                    Value = idloaits
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_DanhSachTheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_DanhSachTheoLoaiTS::Error occured.", ex);
            }
        }
        public DataTable NhomTaiSan_ThemKeHoachDauTu(Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_ThemKeHoachDauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_ThemKeHoachDauTu::Error occured.", ex);
            }
        }
    

        public DataTable Update_SuDung(Boolean isSuDung, Int32 id_nhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isSuDung",
                    Value = isSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id_nhomTS",
                    Value = id_nhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_Update_SuDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_Update_SuDung::Error occured.", ex);
            }
        }

        public DataTable SelecALL()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMuc_DM_BoPhan_SelecALL", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMuc_DM_BoPhan_SelecALL::Error occured.", ex);
            }
        }

        public DataTable Update_ID_BoPhan(Int32 idBoPhan, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idBoPhan",
                    Value = idBoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_Update_ID_BoPhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_Update_ID_BoPhan::Error occured.", ex);
            }
        }

        public DataTable Update_CongSuat(Int32 idNhomTS, Decimal dCongSuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dCongSuat",
                    Value = dCongSuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_Update_CongSuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_Update_CongSuat::Error occured.", ex);
            }
        }

        public DataTable Update_SuDungNenKhi(Int32 idNhomTS, Boolean bSuDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_Update_SuDungNenKhi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_Update_SuDungNenKhi::Error occured.", ex);
            }
        }

        public DataTable BaoCaoTongHopCongSuatMay()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoTongHopCongSuatMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoTongHopCongSuatMay::Error occured.", ex);
            }
        }

        public DataTable BaoCaoTongHopCongSuatMay_ChiTiet(String machinhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machinhanh",
                    Value = machinhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BaoCaoTongHopCongSuatMay_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BaoCaoTongHopCongSuatMay_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable DM_LoaiMayCN_DongBo()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("spDM_LoaiMayCN_DongBo", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDM_LoaiMayCN_DongBo::Error occured.", ex);
            }
        }
        public DataTable DM_LoaiMayCN_CapNhat(Int32 idLoaiMayCN, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiMayCN",
                    Value = idLoaiMayCN
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spDM_LoaiMayCN_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spDM_LoaiMayCN_CapNhat::Error occured.", ex);
            }
        }

        public DataTable NhomTaiSanTheoHanMuc(Int32 idKeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKeHoachNam",
                    Value = idKeHoachNam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_NhomTaiSanTheoHanMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_NhomTaiSanTheoHanMuc::Error occured.", ex);
            }
        }

        // mới
        public DataTable ThemMoi(String sTenNhomTS, Int32 iID_LoaiTaiSan, String sDonViTinh, Boolean bIsSuDung, Int32 iID_BoPhan, Decimal dcCongSuat, Boolean bSuDungNenKhi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenNhomTS",
                    Value = sTenNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bIsSuDung",
                    Value = bIsSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BoPhan",
                    Value = iID_BoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDungNenKhi",
                    Value = bSuDungNenKhi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_ThemMoi::Error occured.", ex);
            }
        }

        public DataTable CapNhat(Int32 iID_NhomTaiSan, String sTenNhomTS, Int32 iID_LoaiTaiSan, String sDonViTinh, Boolean bIsSuDung, Int32 iID_BoPhan, Decimal dcCongSuat, Boolean bSuDungNenKhi)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenNhomTS",
                    Value = sTenNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bIsSuDung",
                    Value = bIsSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_BoPhan",
                    Value = iID_BoPhan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDungNenKhi",
                    Value = bSuDungNenKhi
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_CapNhat::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_NhomTaiSan_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_NhomTaiSan_Xoa::Error occured.", ex);
            }
        }
    
    }
}
