using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsPD_ThietLap : clsDBInteractionTaiSan
	{
        public DataTable BangThongTin()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_BangThongTin", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_BangThongTin::Error occured.", ex);
            }
        }
        
        public DataTable DanhSach(String bangthongtin, String Machinhanh, Int32 idKho, Int32 idLoaiPhieuXuat, Int32 idLoaiPhieuNhap, Int32 idLoaiToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bangthongtin",
                    Value = bangthongtin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Machinhanh",
                    Value = Machinhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuXuat",
                    Value = idLoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuNhap",
                    Value = idLoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiToTrinh",
                    Value = idLoaiToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_DanhSach::Error occured.", ex);
            }
        }

        public DataTable DanhSachChiNhanhDaPhanQuyen(String bangthongtin, Int32 idLoaiPhieuXuat, Int32 idLoaiPhieuNhap, Int32 idLoaiToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@bangthongtin",
                    Value = bangthongtin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuXuat",
                    Value = idLoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuNhap",
                    Value = idLoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiToTrinh",
                    Value = idLoaiToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_DanhSachChiNhanhDaPhanQuyen", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_DanhSachChiNhanhDaPhanQuyen::Error occured.", ex);
            }
        }
    
        public DataTable BangThongTin_GetOne(String BangThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@BangThongTin",
                    Value = BangThongTin
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_BangThongTin_GetOne", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_BangThongTin_GetOne::Error occured.", ex);
            }
        }

        public DataTable QuyenDuyet_DanhSach(Int32 iID_ThietLap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ThietLap",
                    Value = iID_ThietLap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_QuyenDuyet_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_QuyenDuyet_DanhSach::Error occured.", ex);
            }
        }

        public DataTable PD_QuyenDuyet_Insert(Int32 iID_ThietLap, String sMaNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_ThietLap",
                    Value = iID_ThietLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaNhanVien",
                    Value = sMaNhanVien
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_QuyenDuyet_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_QuyenDuyet_Insert::Error occured.", ex);
            }
        }

        public DataTable PD_ThietLap_Insert(String sBangThongTin, String sMaChiNhanh, Int32 iID_Kho, Int32 iID_LoaiPhieuXuat, Int32 iID_LoaiPhieuNhap, Int32 iThuTuDuyet, String sChucVu, Int32 iID_LoaiToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sBangThongTin",
                    Value = sBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sMaChiNhanh",
                    Value = sMaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_Kho",
                    Value = iID_Kho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiPhieuXuat",
                    Value = iID_LoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiPhieuNhap",
                    Value = iID_LoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuDuyet",
                    Value = iThuTuDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sChucVu",
                    Value = sChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID_LoaiToTrinh",
                    Value = iID_LoaiToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_Insert", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_Insert::Error occured.", ex);
            }
        }

        public DataTable PD_ThietLap_Delete(Int32 iID)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iID",
                    Value = iID
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_Delete", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_Delete::Error occured.", ex);
            }
        }

        public DataTable PD_ThietLap_CapNhat(Int32 iThuTuDuyet, String sChucVu, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@iThuTuDuyet",
                    Value = iThuTuDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@sChucVu",
                    Value = sChucVu
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThietLap_CapNhat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThietLap_CapNhat::Error occured.", ex);
            }
        }
    
    
	}
}
