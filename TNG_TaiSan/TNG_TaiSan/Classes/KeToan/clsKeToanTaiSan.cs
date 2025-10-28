using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.KeToan
{
    class clsKeToanTaiSan
    {
        public DataTable KeToanTaiSan(string maChiNhanh_QL)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_QL",
                    Value = maChiNhanh_QL
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_KeToanTaiSan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KeToanTaiSan::Error occured.", ex);
            }
        }
        public DataTable DanhSachChotKhauHao(string maChiNhanh_QL, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ChiNhanh",
                    Value = maChiNhanh_QL
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tuNgay",
                    Value = tuNgay
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@denNgay",
                    Value = denNgay
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_XemChotKhauHao", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_XemChotKhauHao::Error occured.", ex);
            }
        }
        public DataTable DanhSachChotKhauHaoChiTiet(int id)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChotKhauHao",
                    Value = id
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_XemChotKhauHaoChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_XemChotKhauHaoChiTiet::Error occured.", ex);
            }
        }


    }
}
