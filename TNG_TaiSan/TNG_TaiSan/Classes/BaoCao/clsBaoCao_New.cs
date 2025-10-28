using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.BaoCao
{
    public class clsBaoCao_New
    {
        #region báo cáo số luọng
        public DataTable BCSoLuong_TheoDonViSuDung(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCSoLuong_TheoDonViSuDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCSoLuong_TheoDonViSuDung::Error occured.", ex);
            }
        }
        public DataTable BCSoLuong_TheoDonViSuDung_ChiTiet(string maChiNhanh, int loaiTaiSan, string loaiChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = loaiTaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiChiTiet",
                    Value = loaiChiTiet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCSoLuong_TheoDonViSuDung_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCSoLuong_TheoDonViSuDung_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable BCSoLuong_TheoDonViQuanLy(Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCSoLuong_TheoDonViQuanLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCSoLuong_TheoDonViQuanLy::Error occured.", ex);
            }
        }
        public DataTable BCSoLuong_TheoDonViQuanLy_ChiTiet(string maChiNhanh, int loaiTaiSan, string loaiChiTiet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = loaiTaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiChiTiet",
                    Value = loaiChiTiet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCSoLuong_TheoDonViQuanLy_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCSoLuong_TheoDonViQuanLy_ChiTiet::Error occured.", ex);
            }
        }


        public DataTable BCSoLuong_TongSoLuongTheoLoaiTS()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCSoLuong_TongSoLuongTheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCSoLuong_TongSoLuongTheoLoaiTS::Error occured.", ex);
            }
        }
    
    
        #endregion

        #region báo cao luân chuyển
        public DataTable BCLuanChuyen_ChoMuon(String MaChiNhanh_TT,  int loaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_TT",
                    Value = MaChiNhanh_TT
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LoaiTaiSan",
                    Value = loaiTS
                }); 
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCLuanChuyen_ChoMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCLuanChuyen_ChoMuon::Error occured.", ex);
            }
        }

        public DataTable BCLuanChuyen_DiMuon(String MaChiNhanh_QL, int loaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh_QL",
                    Value = MaChiNhanh_QL
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@LoaiTaiSan",
                    Value = loaiTS
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCLuanChuyen_DiMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCLuanChuyen_DiMuon::Error occured.", ex);
            }
        }


        public DataTable BCLuanChuyen_ChiTiet(String MaChiNhanh_QL, bool isMuon, int idLoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh_QL
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isMuon",
                    Value = isMuon
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTaiSan
                });

                
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCLuanChuyen_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCLuanChuyen_ChiTiet::Error occured.", ex);
            }
        }


    
        #endregion

        #region báo cáo thuê mượn

        public DataTable BCThueMuon_Muon_TheoDonViNgoai_ChiTiet(String MaChiNhanh, Int32 idLoaiTS, Int32 idDonViNgoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonViNgoai",
                    Value = idDonViNgoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCThueMuon_Muon_TheoDonViNgoai_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCThueMuon_TheoDonViNgoai_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable BCThueMuon_Thue_TheoDonViNgoai_ChiTiet(String MaChiNhanh, Int32 idLoaiTS, Int32 idDonViNgoai)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDonViNgoai",
                    Value = idDonViNgoai
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCThueMuon_Thue_TheoDonViNgoai_ChiTiet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCThueMuon_Thue_TheoDonViNgoai_ChiTiet::Error occured.", ex);
            }
        }

        public DataTable BCThueMuon_TongSoLuongTheoLoaiTS()
        {
            try
            {
                var listParam = new List<SqlParameter>(); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCThueMuon_TongSoLuongTheoLoaiTS", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCThueMuon_TongSoLuongTheoLoaiTS::Error occured.", ex);
            }
        }

        public DataTable BCThueMuon(Int32 ID_LoaiTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiTaiSan",
                    Value = ID_LoaiTaiSan
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCThueMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCThueMuon::Error occured.", ex);
            }
        }

        public DataTable BCThueMuon_TheoDonViNgoai(String MaChiNhanh, Int32 idLoaiTS)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiTS",
                    Value = idLoaiTS
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_BCThueMuon_TheoDonViNgoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_BCThueMuon_TheoDonViNgoai::Error occured.", ex);
            }
        }

        #endregion báo cáo thuê mượn

        #region Dashboard
        public DataTable rptSoLuongTheTaiSanQuanLy()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongTheTaiSanQuanLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongTheTaiSanQuanLy::Error occured.", ex);
            }
        }

        public DataTable rptSoLuongTheTaiSanSuDung()
        {
            try
            {
                var listParam = new List<SqlParameter>();
                DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongTheTaiSanSuDung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongTheTaiSanSuDung::Error occured.", ex);
            }
        }

        public DataTable rptSoLuongBaoDuongTheoThang(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongBaoDuongTheoThang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongBaoDuongTheoThang::Error occured.", ex);
            }
        }


        public DataTable rptSoLuongSuaChuaTheoThang(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("rptSoLuongSuaChuaTheoThang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptSoLuongSuaChuaTheoThang::Error occured.", ex);
            }
        }


        public DataTable rptGiaTriMuaPhuTung(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("rptGiaTriMuaPhuTung", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptGiaTriMuaPhuTung::Error occured.", ex);
            }
        }


        public DataTable rptTyLe_MuaThueMuon(Int32 Nam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@Nam",
                    Value = Nam
                }); DataTable dt = new clsDB_Helper().ExcuteStore("rptTyLe_MuaThueMuon", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptTyLe_MuaThueMuon::Error occured.", ex);
            }
        }

        public DataTable rptGiaTriMuaMMTB(String MaChiNhanh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = MaChiNhanh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("rptGiaTriMuaMMTB", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("rptGiaTriMuaMMTB::Error occured.", ex);
            }
        }

        #endregion

        #region Báo cáo khấu hao
        public DataTable BCKhauHao_ChiTietTaiSan(String MaChiNhanh, Int32 nam, Int32 thang, Int32 loaiTS, Int32 NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>(); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@chiNhanh",
                    Value = MaChiNhanh
                }); 
                
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                }); 
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thang",
                    Value = thang
                }); 
                 listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiTS",
                    Value = loaiTS
                }); 
                 listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhomTS",
                    Value = NhomTaiSan
                });
                 DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachKhauHaoTheoChungLoai", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachKhauHaoTheoChungLoai::Error occured.", ex);
            }
        }
        public DataTable BCKhauHao_ChiTietTaiSan2(String MaChiNhanh, DateTime ngayChot, Int32 loaiTS, Int32 NhomTaiSan)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@chiNhanh",
                    Value = MaChiNhanh
                });

                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayXet",
                    Value = ngayChot
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@loaiTS",
                    Value = loaiTS
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhomTS",
                    Value = NhomTaiSan
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachKhauHaoTheoChungLoaiByDate", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachKhauHaoTheoChungLoaiByDate::Error occured.", ex);
            }
        }
        public DataTable BCKhauHao_ChiTietChiNhanh(Int32 nam)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nam",
                    Value = nam
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_DanhSachKhauHaoTheoChiNhanh2", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DanhSachKhauHaoTheoChungLoai2::Error occured.", ex);
            }
        }
        public int BCKhauHao_InsertChotKhauHaoTheoNgay(string maChiNhanh, DateTime ngayChot, decimal tongNguyenGia, decimal tongKhauHao, decimal tongConLai)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = maChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@NgayChot",
                    Value = ngayChot
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TongNguyenGia",
                    Value = tongNguyenGia
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TongKhauHao",
                    Value = tongKhauHao
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TongConLai",
                    Value = tongConLai
                });
                listParam.Add(
                    new SqlParameter("@NewID", SqlDbType.Int) { Direction = ParameterDirection.Output }
                    );
                new clsDB_Helper().ExcuteStoreNonQuery("pr_KhauHao_insertChotKhauHao", listParam);
                int newID = Convert.ToInt32(listParam[5].Value);

                return newID;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KhauHao_insertChotKhauHao::Error occured.", ex);
            }
        }
        public bool BCKhauHao_InsertChotKhauHaoChiTiet(int idChotKhauHao, decimal idTaiSan, decimal kyHienTai, decimal khauHao, decimal conLai)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idChotKhauHao",
                    Value = idChotKhauHao
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idTaiSan",
                    Value = idTaiSan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@kyHienTai",
                    Value = kyHienTai
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@khauHao",
                    Value = khauHao
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@conLai",
                    Value = conLai
                });
                new clsDB_Helper().ExcuteStoreNonQuery("pr_KhauHao_insertChotKhauHaoChiTiet", listParam);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_KhauHao_insertChotKhauHaoChiTiet::Error occured.", ex);
            }
        }
        #endregion
    }
}
