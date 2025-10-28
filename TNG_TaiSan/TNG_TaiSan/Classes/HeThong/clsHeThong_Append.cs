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
    public class clsHeThong_Append : clsDBInteractionTaiSan
    {
        public DataTable GetThongTinDangNhap(string tenDangNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sTenDangNhap",
                    Value = tenDangNhap
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_ThongTin_wUser_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_ThongTin_wUser_DG::Error occured.", ex);
            }
        }

        public DataTable ChiNhanhDuocPhanQuyen(String tenDangNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = tenDangNhap
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("spChiNhanhDuocPhanQuyen_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("spChiNhanhDuocPhanQuyen_DG::Error occured.", ex);
            }
        }

        public DataTable GetDanhSach_ChiNhanh()
        {

            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_DanhSachChiNhanh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_DanhSachChiNhanh_DG::Error occured.", ex);
            }
        }

        public DataTable Get_DanhSach_ChiNhanh_May()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_DanhSach_ChiNhanh_May_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_DanhSach_ChiNhanh_May_DG::Error occured.", ex);
            }
        }

        public DataTable GetBoPhan_wChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_BoPhan_wChiNhanh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_BoPhan_wChiNhanh_DG::Error occured.", ex);
            }
        }
    

        public DataTable GetDVT_ThoiGian()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_DanhSachDVT_ThoiGian", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_DanhSachDVT_ThoiGian::Error occured.", ex);
            }
        }

        public DataTable GetDanhSach_NhaCungCap()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_GetDanhSach_NhaCungCap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_GetDanhSach_NhaCungCap::Error occured.", ex);
            }
        }

        public DataTable Select_WMaChiNhanh(String sMaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHINHANH_Select_WMaChiNhanh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHINHANH_Select_WMaChiNhanh_DG::Error occured.", ex);
            }
        }

        public string TaoMaSoMacDinh(string bangThongTin, string idThongTin)
        {
            string result = "";
            SqlCommand scmCmdToExecute = new SqlCommand();
            scmCmdToExecute.CommandText = "dbo.[pr_TaoMaSoMacDinh]";
            scmCmdToExecute.CommandType = CommandType.StoredProcedure;
            scmCmdToExecute.Connection = m_scoMainConnection;

            try
            {
                scmCmdToExecute.Parameters.Add(new SqlParameter("@bangThongTin", bangThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@idThongTin", idThongTin));
                scmCmdToExecute.Parameters.Add(new SqlParameter("@maSoMacDinh", SqlDbType.NVarChar, 100, ParameterDirection.Output, false, 10, 0, "", DataRowVersion.Proposed, result));
                m_scoMainConnection.Open();
                // Execute query.
                scmCmdToExecute.ExecuteNonQuery();
                result = (string)scmCmdToExecute.Parameters["@maSoMacDinh"].Value;
                return result;
            }
            catch (Exception ex)
            {
                return "";
                throw new Exception("clsBD_DoiTacThucHien::Insert::Error occured.", ex);
            }
            finally
            {
                if (m_bMainConnectionIsCreatedLocal)
                {
                    m_scoMainConnection.Close();
                }
                scmCmdToExecute.Dispose();
            }
        }

        public DataTable TaoMaSoMacDinh_v2(String bangThongTin, String idThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bangThongTin",
                    Value = bangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idThongTin",
                    Value = idThongTin
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_TaoMaSoMacDinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TaoMaSoMacDinh::Error occured.", ex);
            }
        }
    

        public DataTable DanhSachChucVu()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DM_CHUCVU_DanhSachChucVu_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DM_CHUCVU_DanhSachChucVu_DG::Error occured.", ex);
            }
        }

        public DataTable ThemNhanVienChoChucNang(Int32 idChucNang, String machucvu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChucNang",
                    Value = idChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@machucvu",
                    Value = machucvu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_ThemNhanVienChoChucNang_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_ThemNhanVienChoChucNang_DG::Error occured.", ex);
            }
        }

        public DataTable PQ_PhanQuyen_XoaTheoChucVu(Int32 iidChucNang, String smaChucVu)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iidChucNang",
                    Value = iidChucNang
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@smaChucVu",
                    Value = smaChucVu
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PQ_PhanQuyen_XoaTheoChucVu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PQ_PhanQuyen_XoaTheoChucVu::Error occured.", ex);
            }
        }
    

        #region  XỬ LÝ ẢNH
        public DataTable Get_HinhAnh_wChucNang(string maCn, int id, int sId)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maCn",
                    Value = maCn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sId",
                    Value = sId
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_HeThong_Get_HinhAnh_wChucNang_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Get_HinhAnh_wChucNang_DG::Error occured.", ex);
            }
        }

        public bool Insert_HinhAnh_wChucNang(string maCn, int id, string sId, string anh1, string anh2)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maCn",
                    Value = maCn
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sId",
                    Value = sId
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@anh1",
                    Value = anh1
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@anh2",
                    Value = anh2
                });
                bool dt = new clsDB_Helper().ExcuteStoreNonQuery("pr_HeThong_Insert_HinhAnh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Insert_HinhAnh_DG::Error occured.", ex);
            }
        }

        public bool Update_HinhAnh_wChucNang(int id, string anh1, string anh2)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@anh1",
                    Value = anh1
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@anh2",
                    Value = anh2
                });
                bool dt = new clsDB_Helper().ExcuteStoreNonQuery("pr_HeThong_Insert_HinhAnh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Insert_HinhAnh_DG::Error occured.", ex);
            }
        }

        public bool Delete_HinhAnh_wChucNang(int id)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                });
                bool dt = new clsDB_Helper().ExcuteStoreNonQuery("pr_HeThong_Delete_HinhAnh_DG", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_HeThong_Insert_HinhAnh_DG::Error occured.", ex);
            }
        }
        #endregion
    }
}
