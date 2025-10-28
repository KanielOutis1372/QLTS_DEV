using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDT_ChaoGia : clsDBInteractionTaiSan
	{
        public  bool Update_WbisChon()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DT_ChaoGia_Update_WbisChon]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Input, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bisChon", SqlDbType.Bit, 1, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_bIsChon));
               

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
                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDT_ChaoGia::Update_WbisChon::Error occured.", ex);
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

        public DataTable DonGia(int Nam, int idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_DonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_DonGia::Error occured.", ex);
            }
        }
        public DataTable DonGiaApDung(DateTime ngayApDung, Int32 idLoaiTaiSan, int iID_NhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ngayApDung",
                    Value = ngayApDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = iID_NhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_DonGiaApDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_DonGiaApDung::Error occured.", ex);
            }
        }
        public DataTable pr_DT_ChaoGia_Import(Int32 iidHoSo, Int64 lidTienLuong, String sThongTin, Double fDonGia, Int16 siID_DMLoaiDonGia, String sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidHoSo",
                    Value = iidHoSo
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@lidTienLuong",
                    Value = lidTienLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sThongTin",
                    Value = sThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fDonGia",
                    Value = fDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@siID_DMLoaiDonGia",
                    Value = siID_DMLoaiDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_ChaoGia_Import", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_ChaoGia_Import::Error occured.", ex);
            }
        }
        public DataTable DonGiaApDung_Insert(int iID_ChungLoaiTS, int iID_NhaCC, int iDonGia, DateTime daApDungTuNgay, DateTime daApDungDenNgay, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = iDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDungTuNgay",
                    Value = daApDungTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDungDenNgay",
                    Value = daApDungDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonGiaApDung_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonGiaApDung_Insert::Error occured.", ex);
            }
        }
        public DataTable DonGiaApDung_Update(int iID, int iID_ChungLoaiTS, int iID_NhaCC, int iDonGia, DateTime daApDungTuNgay, DateTime daApDungDenNgay, string sGhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonGiaApDung",
                    Value = iID
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = iDonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDungTuNgay",
                    Value = daApDungTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDungDenNgay",
                    Value = daApDungDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = sGhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonGiaApDung_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonGiaApDung_Update::Error occured.", ex);
            }
        }
        public DataTable DonGiaApDung_Delete(int iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonGiaApDung_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonGiaApDung_Delete::Error occured.", ex);
            }
        }
	}
}
