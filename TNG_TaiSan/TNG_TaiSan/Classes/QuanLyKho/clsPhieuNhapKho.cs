using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.QuanLyKho
{
    public class clsPhieuNhapKho : clsDBInteractionTaiSan
    {
        public DataTable PhieuNhapKho_DanhSach(DateTime dtpTuNgay, DateTime dtpDenNgay, int iIDLoaiPhieuNhap, int iIDLoaiTS, string sMaChiNhanhLap, int iIDKho)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TuNgay",
                    Value = dtpTuNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@DenNgay",
                    Value = dtpDenNgay
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiPhieuNhap",
                    Value = iIDLoaiPhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = iIDLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanhLap",
                    Value = sMaChiNhanhLap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_Kho",
                    Value = iIDKho
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_DanhSach", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_DanhSach::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_Select_WID_PhieuNhap(int iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>();listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_Select_WID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_Select_WID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_ChiTiet_SelectWID_PhieuNhap(int iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_ChiTiet_SelectWID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_ChiTiet_SelectWID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_TaiSan_Select_WID_PhieuNhap(int iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_TaiSan_Select_WID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_TaiSan_Select_WID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_Delete_WID_PhieuNhap(int iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_Delete_WID_PhieuNhap", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_Delete_WID_PhieuNhap::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_Update_TrangThaiDuyet(int iID_PhieuNhap, int iID_TrangThai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_TrangThai",
                    Value = iID_TrangThai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_Update_TrangThaiDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_Update_TrangThaiDuyet::Error occured.", ex);
            }
        }

        public DataTable PhieuNhapKho_Update_SauDuyetXong(int iID_PhieuNhap)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuNhap",
                    Value = iID_PhieuNhap
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PhieuNhapKho_Update_SauDuyetXong", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PhieuNhapKho_Update_SauDuyetXong::Error occured.", ex);
            }
        }
    }
}
