using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using System.Data;

namespace TNG_TaiSan
{
    public partial class clsDM_ChungLoaiTS : clsDBInteractionTaiSan
    {
        public DataTable LoadDS()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_DM_ChungLoaiTS_LoadDS]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("DM_ChungLoaiTS");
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
                    throw new Exception("Stored Procedure 'pr_DM_ChungLoaiTS_LoadDS' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsDM_ChungLoaiTS::LoadDS::Error occured.", ex);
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

        public DataTable DanhSachTheoNhom(Int32 idLoaiTaiSan, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DanhSachTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DanhSachTheoNhom::Error occured.", ex);
            }
        }

        public DataTable DM_ChungLoai_DanhSach_ByIDLoaiTS(string sMaChiNhanh, int iID_Kho, Int32 iID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoai_DanhSach_ByIDLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoai_DanhSach_ByIDLoaiTS::Error occured.", ex);
            }
        }

        public void pr_DM_ChungLoaiTS_Import(Int32 iID_NhomTaiSan, String sTenTaiSan, String sKyHieu, String sDonViTinh, String sGhiChu, Boolean bTonTai, Boolean bSuDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenTaiSan",
                    Value = sTenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKyHieu",
                    Value = sKyHieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sGhiChu",
                    Value = sGhiChu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_DM_ChungLoaiTS_Import", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Import::Error occured.", ex);
            }
        }

        public void pr_DM_ChungLoaiTS_Import_v2(int iID_NhomTaiSan, string sTenChungLoai, string sKyHieu, string sDonViTinh, string sHangSanXuat, string sQuyCach, string sNguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenChungLoai",
                    Value = sTenChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKyHieu",
                    Value = sKyHieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sDonViTinh",
                    Value = sDonViTinh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sHangSanXuat",
                    Value = sHangSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sQuyCach",
                    Value = sQuyCach
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiTao",
                    Value = sNguoiTao
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_DM_ChungLoaiTS_Import_v2", listParam);
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Import_v2::Error occured.", ex);
            }
        }


        public DataTable GetAll_WNhomTaiSan()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_GetAll_WNhomTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_GetAll_WNhomTaiSan::Error occured.", ex);
            }
        }

        public DataTable ChungLoaiTS_CoDonGia(Int32 idLoaiTaiSan, Int32 idNhomTaiSan, DateTime daNgayMua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgayMua",
                    Value = daNgayMua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_CoDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_CoDonGia::Error occured.", ex);
            }
        }

        public DataTable Update_SuDung(Int32 idChungLoai, Boolean suDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@suDung",
                    Value = suDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_Update_SuDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Update_SuDung::Error occured.", ex);
            }
        }

        public DataTable ChungLoaiTS_DauTu(Int32 idNhomTaiSan, Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DauTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DauTu::Error occured.", ex);
            }
        }
        public DataTable ChungLoaiTS_TheoNhom(Int32 idLoaiTaiSan, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_TheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_TheoNhom::Error occured.", ex);
            }
        }

        public DataTable DanhSachTheoLoaiTS(Int32 ID_LoaiTaiSan, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = ID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DanhSachTheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DanhSachTheoLoaiTS::Error occured.", ex);
            }
        }

        //ddoong bo

        public DataTable DBDanhSachChungLoai(Int32 idloaits, Int32 idnhomts)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idloaits",
                    Value = idloaits
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DBDanhSachChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DBDanhSachChungLoai::Error occured.", ex);
            }
        }

        public DataTable DBDanhSachTaiSan(Int32 idChungLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_DBDanhSachTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_DBDanhSachTaiSan::Error occured.", ex);
            }
        }

        public DataTable CapNhatIDChungLoai(Int32 idTaiSan, Int32 ID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_CapNhatIDChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_CapNhatIDChungLoai::Error occured.", ex);
            }
        }

        public DataTable ThemMoi(Int32 iID_NhomTaiSan, Int32 iID_HangSanXuat, String sKyHieu, String sTenTaiSan, String sDonViTinh, String sQuiCach, String sGhiChu, String sNguoiTao, DateTime daNgayTao, Boolean bTonTai, Boolean bSuDung, Int32 iNamSanXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_HangSanXuat",
                    Value = iID_HangSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKyHieu",
                    Value = sKyHieu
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
                    ParameterName = "@sQuiCach",
                    Value = sQuiCach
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
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_ThemMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_ThemMoi::Error occured.", ex);
            }
        }


        // mới 
        public DataTable SelectOne(Int32 iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_SelectOne::Error occured.", ex);
            }
        }

        public DataTable Update(Int32 iID_ChungLoaiTS, Int32 iID_NhomTaiSan, Int32 iID_HangSanXuat, String sKyHieu, String sTenTaiSan, String sDonViTinh, String sQuiCach, String sGhiChu, String sNguoiTao, DateTime daNgayTao, Boolean bTonTai, Boolean bSuDung, Int32 iNamSanXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhomTaiSan",
                    Value = iID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_HangSanXuat",
                    Value = iID_HangSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKyHieu",
                    Value = sKyHieu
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
                    ParameterName = "@sQuiCach",
                    Value = sQuiCach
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
                    ParameterName = "@bTonTai",
                    Value = bTonTai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bSuDung",
                    Value = bSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_Update", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Update::Error occured.", ex);
            }
        }

        public DataTable Xoa(Int32 iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_Delete_Append", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_Delete_Append::Error occured.", ex);
            }
        }

        public DataTable TimID_ChungLoaiTS(String TenTaiSan, String KyHieu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTaiSan",
                    Value = TenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@KyHieu",
                    Value = KyHieu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_TimID_ChungLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_TimID_ChungLoaiTS::Error occured.", ex);
            }
        }

        public DataTable DonGiaApDung_Import(DateTime ApDung_TuNgay, DateTime ApDung_DenNgay, Int32 ID_ChungLoaiTS, Int32 ID_NhaCC, Double DonGia, String GhiChu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDung_TuNgay",
                    Value = ApDung_TuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ApDung_DenNgay",
                    Value = ApDung_DenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhaCC",
                    Value = ID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonGia",
                    Value = DonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DT_DonGiaApDung_Import", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DT_DonGiaApDung_Import::Error occured.", ex);
            }
        }

        public DataTable InSertChungLoaiTaiSan(String TenTaiSan, String KyHieu, String NguoiTao, DateTime NgayTao, String TenHangSanXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTaiSan",
                    Value = TenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@KyHieu",
                    Value = KyHieu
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
                    ParameterName = "@TenHangSanXuat",
                    Value = TenHangSanXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_InSertChungLoaiTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_InSertChungLoaiTaiSan::Error occured.", ex);
            }
        }

        public DataTable ImportThemChungLoaiMoi(Int32 ID_NhomTaiSan, String KyHieu, String TenTaiSan, String DonViTinh, String NguoiTao, DateTime NgayTao, Boolean TonTai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = ID_NhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@KyHieu",
                    Value = KyHieu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenTaiSan",
                    Value = TenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DonViTinh",
                    Value = DonViTinh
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
                    ParameterName = "@TonTai",
                    Value = TonTai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_ImportThemChungLoaiMoi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_ImportThemChungLoaiMoi::Error occured.", ex);
            }
        }
    
    }
}
