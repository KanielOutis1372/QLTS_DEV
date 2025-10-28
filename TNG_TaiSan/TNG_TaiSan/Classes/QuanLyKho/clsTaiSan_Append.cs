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
    public partial class clsTaiSan : clsDBInteractionTaiSan
    {
        public DataTable GettAll(Int32 iID_TaiSan)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_GetAll]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("GettAll");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_TaiSan", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, iID_TaiSan));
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_GetAll' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::GettAll::Error occured.", ex);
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

        public DataTable Get_ListNhapMoi(string maChiNhanh)
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaiSan_Get_ListNhapMoi]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            DataTable dtToReturn = new DataTable("Get_ListNhapMoi");
            SqlDataAdapter sdaAdapter = new SqlDataAdapter(scmCmdToExecute);

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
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
                    throw new Exception("Stored Procedure 'pr_TaiSan_Get_ListNhapMoi' reported the ErrorCode: " + m_iErrorCode);
                }

                return dtToReturn;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsTaiSan::Get_ListNhapMoi::Error occured.", ex);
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

        public DataTable TaiSanChiNhanh(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_GetDM_TaiSanChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_GetDM_TaiSanChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TaiSanViTri(Int32 iID_ViTri)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ViTri",
                    Value = iID_ViTri
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_GetDM_TaiSanViTri", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_GetDM_TaiSanViTri::Error occured.", ex);
            }
        }

        public DataTable ViTriTaiSan_byChiNhanh(String maChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_GetDM_ViTriTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_GetDM_ViTriTaiSan::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoChiNhanh_v2(Int32 iID_LoaiTaiSan, Int32 idnhomts, String MaChiNhanh, String CNSuDung, Int32 idNguonGoc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@CNSuDung",
                    Value = CNSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable TaiSanInQRCode(Int32 iID_LoaiTaiSan, String MaChiNhanh, Int32 idViTri, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("prTaiSanInQRCode_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("prTaiSanInQRCode_v2::Error occured.", ex);
            }
        }
    
        public DataTable ChuaCo_CLTS_TheoChiNhanh(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_ChuaCo_CLTS_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_ChuaCo_CLTS_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TaiSanThieuChungLoai(String MaChiNhanh, String nhanVienXem)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSanThieuChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSanThieuChungLoai::Error occured.", ex);
            }
        }

        public DataTable LichSuNhapKho(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LichSuNhapKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LichSuNhapKho::Error occured.", ex);
            }
        }

        public DataTable LichSuXuat(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LichSuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LichSuXuat::Error occured.", ex);
            }
        }

        public DataTable LichSuBaoDuong(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LichSuBaoDuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LichSuBaoDuong::Error occured.", ex);
            }
        }

        public DataTable LichSuSuaChua(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LichSuSuaChua", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LichSuSuaChua::Error occured.", ex);
            }
        }

        public DataTable LoadThongTinTheTaiSan(Int64 idchungloai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchungloai",
                    Value = idchungloai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_ChungLoaiTS_LoadThongTinTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_ChungLoaiTS_LoadThongTinTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable MaChiNhanh(Int64 idkho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkho",
                    Value = idkho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_KhoTaiSan_MaChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_KhoTaiSan_MaChiNhanh::Error occured.", ex);
            }
        }

        public DataTable CheckTrung_IDChungLoai_SoMay(Int64 idchungloai, String somay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idchungloai",
                    Value = idchungloai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@somay",
                    Value = somay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_CheckTrung_IDChungLoai_SoMay", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_CheckTrung_IDChungLoai_SoMay::Error occured.", ex);
            }
        }
        public DataTable Update_ChungLoaiTS(Int32 iID_TaiSan, Int32 iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_ChungLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_ChungLoaiTS::Error occured.", ex);
            }
        }

        public DataTable Update_ChungLoai_MaTS(Int32 iID_TaiSan, String sSoMay, Int32 iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_ChungLoai_MaTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_ChungLoai_MaTS::Error occured.", ex);
            }
        }

        public DataTable Update_ChungLoai_MaTS(Int32 iID_TaiSan, Int32 iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_ChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_ChungLoai::Error occured.", ex);
            }
        }

        public DataTable TaiSan_GetOne(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_GetOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_GetOne::Error occured.", ex);
            }
        }

        public DataTable Update_ThongTin(clsTaiSan taiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = taiSan.iID_TaiSan.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = taiSan.iID_NhaCC.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = taiSan.sSoMay.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = taiSan.iID_ChungLoaiTS.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = taiSan.iNamSanXuat.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = taiSan.dcCongSuat.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcKhoiLuong",
                    Value = taiSan.dcKhoiLuong.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKichThuoc",
                    Value = taiSan.sKichThuoc.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daHanBaoHanh",
                    Value = taiSan.daHanBaoHanh.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTinhTrang",
                    Value = taiSan.iIddmTinhTrang.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNienHanSuDung",
                    Value = taiSan.iNienHanSuDung.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = taiSan.iIddmTrangThai.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNguonGoc",
                    Value = taiSan.iIddmNguonGoc.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sNguoiSua",
                    Value = taiSan.sNguoiSua.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@daNgaySua",
                    Value = taiSan.daNgaySua.Value
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bTonTai",
                    Value = taiSan.bTonTai.Value
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_ThongTin", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_ThongTin::Error occured.", ex);
            }
        }

        public void UpdateDanQRCode(Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); new clsDB_Helper().ExcuteStoreNonQuery("prUpdateDanQRCode", listParam);

            }
            catch (Exception ex)
            {
                throw new Exception("prUpdateDanQRCode::Error occured.", ex);
            }
        }

        public void UpdateInQRCode(Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); new clsDB_Helper().ExcuteStoreNonQuery("prUpdateInQRCode", listParam);

            }
            catch (Exception ex)
            {
                throw new Exception("prUpdateInQRCode::Error occured.", ex);
            }
        } 
 
        public DataTable ChonTaiSanDieuCuyen(String MaChiNhanhSD, String MaChiNhanhQL, Int32 idLoaiTaiSan, Int32 idNhomTaiSan, Int32 idChungLoai, String tenTaiSan, String soMay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhSD",
                    Value = MaChiNhanhSD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhQL",
                    Value = MaChiNhanhQL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenTaiSan",
                    Value = tenTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soMay",
                    Value = soMay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ChonTaiSanDieuCuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ChonTaiSanDieuCuyen::Error occured.", ex);
            }
        }

        public DataTable ChonTaiSanDieuChuyen_v2(String MaChiNhanhSD, String MaChiNhanhQL, Int32 idLoaiTaiSan, Int32 idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhSD",
                    Value = MaChiNhanhSD
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhQL",
                    Value = MaChiNhanhQL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ChonTaiSanDieuChuyen_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ChonTaiSanDieuChuyen_v2::Error occured.", ex);
            }
        }

        public DataTable Update_TrangThai(Int32 idTrangThai, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTrangThai",
                    Value = idTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_TrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_TrangThai::Error occured.", ex);
            }
        }

        public DataTable Update_NamSanXuat(Int32 Nam, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_NamSanXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_NamSanXuat::Error occured.", ex);
            }
        }

        public DataTable UpdateNamSD(Int32 iNam, Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNam",
                    Value = iNam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_UpdateNamSD", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_UpdateNamSD::Error occured.", ex);
            }
        }

        public DataTable Update_TinhTrang(Int32 idTinhTrang, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTinhTrang",
                    Value = idTinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_TinhTrang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_TinhTrang::Error occured.", ex);
            }
        }

        public DataTable UpDateTonTai_v2(Int32 idTaiSan, String nguoisua, DateTime ngaysua)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nguoisua",
                    Value = nguoisua
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ngaysua",
                    Value = ngaysua
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_UpDateTonTai_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_UpDateTonTai_v2::Error occured.", ex);
            }
        }

        public DataTable UpdateSoTheTaiSan(Int32 idTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_UpdateSoTheTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_UpdateSoTheTaiSan::Error occured.", ex);
            }
        }

        public DataTable CapNhatTinhTrangTBi(Int32 iID_LoaiTaiSan, String MaChiNhanh, Int32 idViTri, String nhanVienXem, Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idViTri",
                    Value = idViTri
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienXem",
                    Value = nhanVienXem
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_CapNhatTinhTrangTBi", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_CapNhatTinhTrangTBi::Error occured.", ex);
            }
        }

        public DataTable CapNhatTinhTrangTBi_MaSoKT(Int32 iID_LoaiTaiSan, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_CapNhatTinhTrangTBi_MaSoKT", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_CapNhatTinhTrangTBi_MaSoKT::Error occured.", ex);
            }
        }

        public DataTable UpdateMasoKeToan(Int32 ID_TaiSan, String MaSoKeToan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = ID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaSoKeToan",
                    Value = MaSoKeToan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_UpdateMasoKeToan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_UpdateMasoKeToan::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSanTheoNhom(Int32 idNhomTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSanTheoNhom", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSanTheoNhom::Error occured.", ex);
            }
        }
    
        // mới
        public DataTable GetAll_v2(Int32 iID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_GetAll_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_GetAll_v2::Error occured.", ex);
            }
        }

        public DataTable TongSoLuongTheoChiNhanh(Int32 idLoaiTaiSan, Int32 idNhomTS, Int32 idNguonGoc, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_TongSoLuongTheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_TongSoLuongTheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TongSoLuongTheoChiNhanh_v2(Int32 idLoaiTaiSan, Int32 idNhomTS, Int32 idNguonGoc, String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_TongSoLuongTheoChiNhanh_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_TongSoLuongTheoChiNhanh_v2::Error occured.", ex);
            }
        }

        public DataTable TaiSan_TongSoLuongTheoKhuVucCuaChiNhanhTong(Int32 idLoaiTaiSan, Int32 idNhomTS, Int32 idNguonGoc, String MaChiNhanh_Select, string sMaChiNhanh_QL)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTS",
                    Value = idNhomTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_Select",
                    Value = MaChiNhanh_Select
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_QL",
                    Value = sMaChiNhanh_QL
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_TongSoLuongTheoKhuVucCuaChiNhanhTong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_TongSoLuongTheoKhuVucCuaChiNhanhTong::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoChiNhanh(String MaChiNhanh_QL, String MaChiNhanh_TT, Int32 idLoaiTaiSan, Int32 idnhomts, Int32 idNguonGoc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_QL",
                    Value = MaChiNhanh_QL
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_TT",
                    Value = MaChiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh::Error occured.", ex);
            }
        }

        public DataTable TaiSan_DanhSachLuuKho(String MaChiNhanh_TT, int iID_LoaiTaiSan, int iID_NhomTS, int iID_LoaiPhieu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = iID_LoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_NhomTaiSan",
                    Value = iID_NhomTS
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieu",
                    Value = iID_LoaiPhieu
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachLuuKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachLuuKho::Error occured.", ex);
            }
        }

        public DataTable TaiSan_DanhSach_ByID_ChungLoaiTS(String sMaChiNhanh, int iID_ChungLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSach_ByID_ChungLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSach_ByID_ChungLoaiTS::Error occured.", ex);
            }
        }

        public DataTable DanhSachTaiSan_TheoChiNhanh_v3(String MaChiNhanh_QL, String MaChiNhanh_TT, Int32 idLoaiTaiSan, Int32 idnhomts, Int32 idNguonGoc)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_QL",
                    Value = MaChiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_TT",
                    Value = MaChiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idnhomts",
                    Value = idnhomts
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNguonGoc",
                    Value = idNguonGoc
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh_v3", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSachTaiSan_TheoChiNhanh_v3::Error occured.", ex);
            }
        }

        public DataTable TaiSan_Import(Int32 ID_ChungLoaiTS, String MachiNhanh_QL, String MachiNhanh_TT, String SoMay, Int32 NamSX, String NguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ChungLoaiTS",
                    Value = ID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MachiNhanh_QL",
                    Value = MachiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MachiNhanh_TT",
                    Value = MachiNhanh_TT
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@SoMay",
                    Value = SoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NamSX",
                    Value = NamSX
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Import", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Import::Error occured.", ex);
            }
        }

        public DataTable Update_v2(Int32 iID_TaiSan, Int32 iID_ChungLoaiTS, Int32 iID_NhaCC, String sSoMay, Int32 iNamSanXuat, Decimal dcCongSuat, Decimal dcKhoiLuong, String sKichThuoc, Int32 iNienHanSuDung, Int32 iiddmNguonGoc, Int32 iiddmTinhTrang, Int32 iiddmTrangThai, Int32 iID_DonViNgoai_QL, String sMaChiNhanh_QL, String sMaChiNhanh_TT, String sNguoiSua, DateTime daNgaySua, Int32 iNamSuDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcKhoiLuong",
                    Value = dcKhoiLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKichThuoc",
                    Value = sKichThuoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNienHanSuDung",
                    Value = iNienHanSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNguonGoc",
                    Value = iiddmNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTinhTrang",
                    Value = iiddmTinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonViNgoai_QL",
                    Value = iID_DonViNgoai_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_QL",
                    Value = sMaChiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_TT",
                    Value = sMaChiNhanh_TT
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
                    ParameterName = "@iNamSuDung",
                    Value = iNamSuDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_v2::Error occured.", ex);
            }
        }

        public DataTable Update_v2(string sSoThe, string sMaSoKeToan, Int32 iID_TaiSan
                                , Int32 iID_ChungLoaiTS, Int32 iID_NhaCC, String sSoMay
                                , Int32 iNamSanXuat, Decimal dcCongSuat, Decimal dcKhoiLuong
                                , String sKichThuoc, Int32 iNienHanSuDung, Int32 iiddmNguonGoc, Int32 iiddmTinhTrang
                                , Int32 iiddmTrangThai, Int32 iID_DonViNgoai_QL, String sMaChiNhanh_QL
                                , String sMaChiNhanh_TT, String sNguoiSua, DateTime daNgaySua, Int32 iNamSuDung, string sTenMay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoThe",
                    Value = sSoThe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaSoKeToan",
                    Value = sMaSoKeToan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_TaiSan",
                    Value = iID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_NhaCC",
                    Value = iID_NhaCC
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcKhoiLuong",
                    Value = dcKhoiLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKichThuoc",
                    Value = sKichThuoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNienHanSuDung",
                    Value = iNienHanSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNguonGoc",
                    Value = iiddmNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTinhTrang",
                    Value = iiddmTinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonViNgoai_QL",
                    Value = iID_DonViNgoai_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_QL",
                    Value = sMaChiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_TT",
                    Value = sMaChiNhanh_TT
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
                    ParameterName = "@iNamSuDung",
                    Value = iNamSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenMay",
                    Value = sTenMay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Update_v2_new", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Update_v2_new::Error occured.", ex);
            }
        }

        public DataTable TaiSan_Insert(Int32 iID_Kho_QuanLy, Int32 iID_ChungLoaiTS, String sSoKhung, String sSoMay
                                        , Int32 iNamSanXuat, Decimal dcCongSuat, Decimal dcKhoiLuong, String sKichThuoc
                                        , Int32 iiddmNguonGoc, Int32 iiddmTinhTrang, Int32 iiddmTrangThai, Int32 iID_DonViNgoai_QL
                                        , String sMaChiNhanh_QL, String sMaChiNhanh_TT, String sNguoiTao, DateTime daNgayTao
                                        , Boolean bTonTai, Int32 iNamSuDung)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho_QuanLy",
                    Value = iID_Kho_QuanLy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoKhung",
                    Value = sSoKhung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcKhoiLuong",
                    Value = dcKhoiLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKichThuoc",
                    Value = sKichThuoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNguonGoc",
                    Value = iiddmNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTinhTrang",
                    Value = iiddmTinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonViNgoai_QL",
                    Value = iID_DonViNgoai_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_QL",
                    Value = sMaChiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_TT",
                    Value = sMaChiNhanh_TT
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
                    ParameterName = "@iNamSuDung",
                    Value = iNamSuDung
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Insert::Error occured.", ex);
            }
        }

        public DataTable TaiSan_Insert_New(String sSoThe, Int64 iID_Kho_QuanLy, Int64 iID_ChungLoaiTS, String sSoKhung, string sTenMay
                                            , String sSoMay, Int64 iNamSanXuat, Decimal dcCongSuat, Decimal dcKhoiLuong
                                            , String sKichThuoc, Int64 iiddmNguonGoc, Int64 iiddmTinhTrang
                                            , Int64 iiddmTrangThai, Int64 iID_DonViNgoai_QL, String sMaChiNhanh_QL
                                            , String sMaChiNhanh_TT, String sNguoiTao, DateTime daNgayTao
                                            , Boolean bTonTai, DateTime iNamSuDung, Int64 dNguyenGia)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoThe",
                    Value = sSoThe
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho_QuanLy",
                    Value = iID_Kho_QuanLy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoKhung",
                    Value = sSoKhung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenMay",
                    Value = sTenMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sSoMay",
                    Value = sSoMay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iNamSanXuat",
                    Value = iNamSanXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcCongSuat",
                    Value = dcCongSuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dcKhoiLuong",
                    Value = dcKhoiLuong
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sKichThuoc",
                    Value = sKichThuoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmNguonGoc",
                    Value = iiddmNguonGoc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTinhTrang",
                    Value = iiddmTinhTrang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iiddmTrangThai",
                    Value = iiddmTrangThai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_DonViNgoai_QL",
                    Value = iID_DonViNgoai_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_QL",
                    Value = sMaChiNhanh_QL
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh_TT",
                    Value = sMaChiNhanh_TT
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
                    ParameterName = "@iNamSuDung",
                    Value = iNamSuDung
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguyenGia",
                    Value = dNguyenGia
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_Insert_new", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_Insert_new::Error occured.", ex);
            }
        }

        public DataTable BD_ThoiGianBaoDuongCuoi_CapNhat(Int32 ID_TaiSan, DateTime NgayBD)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = ID_TaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayBD",
                    Value = NgayBD
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BD_ThoiGianBaoDuongCuoi_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BD_ThoiGianBaoDuongCuoi_CapNhat::Error occured.", ex);
            }
        }
    
        //lập kế hoạch in QR code
        public DataTable InQRCode_Them(Int32 idLanIn, Int32 ID_TaiSan, bool DaIn, bool DaQuet)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanIn",
                    Value = idLanIn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = ID_TaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DaIn",
                    Value = DaIn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DaQuet",
                    Value = DaQuet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_InQRCode_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_InQRCode_Them::Error occured.", ex);
            }
        }

        public DataTable InQRCode_DanhSach()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_InQRCode_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_InQRCode_DanhSach::Error occured.", ex);
            }
        }

        public DataTable InQRCode_ChiTiet(int ID_LanIn)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LanIn",
                    Value = ID_LanIn
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_InQRCode_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_InQRCode_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable LanInQR_Them(string MaChiNhanh, DateTime NgayLayMa, String NguoiLayMa,
                                       DateTime NgayTao, string GhiChu, String NguoiTao)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLayMa",
                    Value = NgayLayMa
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiLayMa",
                    Value = NguoiLayMa
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayTao",
                    Value = NgayTao
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiTao",
                    Value = NguoiTao
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LanInQR_Them", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LanInQR_Them::Error occured.", ex);
            }
        }

        public DataTable TaiSan_LanInQR_Xoa(int ID_LanIn)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LanIn",
                    Value = ID_LanIn
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LanInQR_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LanInQR_Xoa::Error occured.", ex);
            }
        }

        public DataTable TaiSan_InQRCode_Xoa(int ID_LanIn, Int32 ID_TaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LanIn",
                    Value = ID_LanIn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = ID_TaiSan
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_InQRCode_Xoa", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_InQRCode_Xoa::Error occured.", ex);
            }
        }

        public DataTable UpdateDaIn(int ID_LanIn, Int32 ID_TaiSan, bool DaIn)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LanIn",
                    Value = ID_LanIn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TaiSan",
                    Value = ID_TaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DaIn",
                    Value = DaIn
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_InQRCode_UpdateDaIn", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_InQRCode_UpdateDaIn::Error occured.", ex);
            }
        }

        public DataTable LanInQR_SelectOne(int ID_LanIn)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LanIn",
                    Value = ID_LanIn
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LanInQR_SelectOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LanInQR_SelectOne::Error occured.", ex);
            }
        }

        public DataTable LanInQR_CapNhat(string MaChiNhanh, DateTime NgayLayMa, String NguoiLayMa,
                                        string GhiChu, int idLanIn)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayLayMa",
                    Value = NgayLayMa
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NguoiLayMa",
                    Value = NguoiLayMa
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@GhiChu",
                    Value = GhiChu
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLanIn",
                    Value = idLanIn
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_LanInQR_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_LanInQR_CapNhat::Error occured.", ex);
            }
        }

        public DataTable TaiSan_DanhSach_ByTrangThai(string sMaChiNhanh, int iID_TrangTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = iID_TrangTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaiSan_DanhSach_ByTrangThai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaiSan_DanhSach_ByTrangThai::Error occured.", ex);
            }
        }

    }
}
