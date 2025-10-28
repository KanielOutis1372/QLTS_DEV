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
    public partial class clsKho_TaiSan : clsDBInteractionTaiSan
    {
        public DataTable DanhSach(Int32 idKho, Int32? idLoaiTaiSan, Int32? idNhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan??0
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = idNhomTaiSan ?? 0
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DanhSach_v2(Int32 nam, Int32 idKho, Int32 idLoaiTaiSan, DateTime dTuNgay, DateTime dDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_DanhSach_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_DanhSach_v2::Error occured.", ex);
            }
        }

        public DataTable DanhSach_v3(Int32 idKho, Int32 idLoaiTaiSan, DateTime dTuNgay, DateTime dDenNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dTuNgay",
                    Value = dTuNgay
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@dDenNgay",
                    Value = dDenNgay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_DanhSach_v4", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_DanhSach_v4::Error occured.", ex);
            }
        }

        public DataTable Kho_PhieuXuat_DanhSach_PhuTung(Int32 idKho, Int32 idLoaiTaiSan, int iID_NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTaiSan",
                    Value = idLoaiTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idNhomTaiSan",
                    Value = iID_NhomTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_DanhSach_PhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_DanhSach_PhuTung::Error occured.", ex);
            }
        }
    
        public DataTable TheTaiSanTrongKho(Int32 idKhoQuanLy, Int32 idChungLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKhoQuanLy",
                    Value = idKhoQuanLy
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("spTheTaiSanTrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spTheTaiSanTrongKho::Error occured.", ex);
            }
        }

        public bool ThemMoi()
        {
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_Kho_TaiSan_ThemMoi]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;

            // Use base class' connection object
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_Kho", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_Kho));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@iID_ChungLoaiTS", SqlDbType.Int, 4, ParameterDirection.Input, false, 10, 0, "", DataRowVersion.Proposed, m_iID_ChungLoaiTS));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sTenChungLoai", SqlDbType.NVarChar, 500, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sTenChungLoai));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sKyHieu", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sKyHieu));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@sDonViTinh", SqlDbType.NVarChar, 50, ParameterDirection.Input, false, 0, 0, "", DataRowVersion.Proposed, m_sDonViTinh));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@fSoLuong", SqlDbType.Float, 8, ParameterDirection.Input, false, 38, 0, "", DataRowVersion.Proposed, m_fSoLuong));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@lID", SqlDbType.BigInt, 8, ParameterDirection.Output, false, 19, 0, "", DataRowVersion.Proposed, m_lID));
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
                m_lID = (SqlInt64)scmCmdToExecute.Parameters["@lID"].Value;
                m_iErrorCode = (SqlInt32)scmCmdToExecute.Parameters["@iErrorCode"].Value;

                if (m_iErrorCode != (int)LLBLError.AllOk)
                {
                    // Throw error.
                    throw new Exception("Stored Procedure 'pr_Kho_TaiSan_ThemMoi' reported the ErrorCode: " + m_iErrorCode);
                }

                return true;
            }
            catch (Exception ex)
            {
                // some error occured. Bubble it to caller and encapsulate Exception object
                throw new Exception("clsKho_TaiSan::ThemMoi::Error occured.", ex);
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

        public DataTable TaiSan_NhapKho(Int32 iID_Kho, Int32 iID_ChungLoaiTS, Double fSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_NhapKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_NhapKho::Error occured.", ex);
            }
        }

        public DataTable TaiSan_TruSoLuongTrongKho(Int32 iID_Kho, Int32 iID_ChungLoaiTS, Double fSoLuong)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ChungLoaiTS",
                    Value = iID_ChungLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@fSoLuong",
                    Value = fSoLuong
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_TruSoLuongTrongKho", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_TruSoLuongTrongKho::Error occured.", ex);
            }
        }

        public DataTable LichSuNhap(Int32 idTaiSan, Int32 idKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_LichSuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_LichSuNhap::Error occured.", ex);
            }
        }
    
        public DataTable LichSuNhap_v2(Int32 nam, Int32 idChungLoai, Int32 idKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_LichSuNhap_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_LichSuNhap_v2::Error occured.", ex);
            }
        }

        public DataTable LichSuXuat(Int32 idTaiSan, Int32 idKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_LichSuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_LichSuXuat::Error occured.", ex);
            }
        }
    
        public DataTable LichSuXuat_v2(Int32 nam, Int32 idTaiSan, Int32 idKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_LichSuXuat_v2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_LichSuXuat_v2::Error occured.", ex);
            }
        }

        public DataTable LichSuKiemKe(Int32 idTaiSan, Int32 idChungLoai)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungLoai",
                    Value = idChungLoai
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_LichSuKiemKe", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_LichSuKiemKe::Error occured.", ex);
            }
        }

        public DataTable CapNhatSoLuong(Int32 idTaiSan, Double soLuongTangGiam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@soLuongTangGiam",
                    Value = soLuongTangGiam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_CapNhatSoLuong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_CapNhatSoLuong::Error occured.", ex);
            }
        }

        public DataTable TongSoLuongTheoLoaiTS(Int32 idKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_TaiSan_TongSoLuongTheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_TaiSan_TongSoLuongTheoLoaiTS::Error occured.", ex);
            }
        }
    
    }
}
