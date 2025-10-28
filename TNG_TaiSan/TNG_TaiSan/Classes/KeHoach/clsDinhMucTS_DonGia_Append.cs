using System;
using System.Data;
using System.Data.SqlTypes;
using System.Data.SqlClient;
using TNG_SYSDB;
using System.Collections.Generic;

namespace TNG_TaiSan
{
    public partial class clsDinhMucTS_DonGia : clsDBInteractionTaiSan
	{
        public DataTable DanhSachDonGia(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_DonGia_DanhSachDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_DonGia_DanhSachDonGia::Error occured.", ex);
            }
        }

        public DataTable DonGiaDinhMuc(Int32 idDinhMuc, Int32 idChuyenMay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDinhMuc",
                    Value = idDinhMuc
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChuyenMay",
                    Value = idChuyenMay
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_ChiTiet_DonGiaDinhMuc", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_ChiTiet_DonGiaDinhMuc::Error occured.", ex);
            }
        }
    

        public DataTable ChungLoai_DonGia(Int32 idChungloai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChungloai",
                    Value = idChungloai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KHDT_DonGiaNhomTaiSan_ChungLoai_DonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KHDT_DonGiaNhomTaiSan_ChungLoai_DonGia::Error occured.", ex);
            }
        }

        public DataTable Update_DonGia(Double donGia, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@donGia",
                    Value = donGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_DonGia_Update_DonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_DonGia_Update_DonGia::Error occured.", ex);
            }
        }

        public DataTable Update_LoaiDonGia(Double LoaidonGia, Int32 id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LoaidonGia",
                    Value = LoaidonGia
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@id",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DinhMucTS_DonGia_Update_LoaiDonGia", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DinhMucTS_DonGia_Update_LoaiDonGia::Error occured.", ex);
            }
        }
    
	}
}
