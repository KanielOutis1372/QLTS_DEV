using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TNG_SYSDB;
using System.Data.SqlClient;
using System.Data;

namespace TNG_TaiSan
{
    public class clsPheDuyet : clsDBInteractionTaiSan
    {
        public DataTable DanhSachDuyet(string TenbangThongTin, string ID_ThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenbangThongTin",
                    Value = TenbangThongTin
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ThongTin",
                    Value = ID_ThongTin
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_DanhSachDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_DanhSachDuyet::Error occured.", ex);
            }
        }

        public DataTable TongTien_ToTrinh_or_DonHang(string TenbangThongTin, int ID_ThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBangThongTin",
                    Value = TenbangThongTin
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ThongTin",
                    Value = ID_ThongTin
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_TongTien_ToTrinh_or_DonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_TongTien_ToTrinh_or_DonHang::Error occured.", ex);
            }
        }

        public DataTable DanhSachDuyetCaNhan(String tenBangThongtin, String maChiNhanh, Int32 idKho, String maNhanVien, Boolean isDaDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBangThongtin",
                    Value = tenBangThongtin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@isDaDuyet",
                    Value = isDaDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_DanhSachDuyetCaNhan", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_DanhSachDuyetCaNhan::Error occured.", ex);
            }
        }


        public DataTable ThongTinDuyet(Int32 idDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuyet",
                    Value = idDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ThongTinDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ThongTinDuyet::Error occured.", ex);
            }
        }
        public bool KiemTraQuyenDuyet(Int32 idDuyet, String maNhanVien)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idDuyet",
                    Value = idDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maNhanVien",
                    Value = maNhanVien
                });
                bool result = (bool)new clsDB_Helper().ExecuteScalar("funcCheckQuyenDuyet", listParam);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("funcCheckQuyenDuyet::Error occured.", ex);
            }
        }
        public bool KiemTraHuyDuyetKeHoachNam(Int32 idkeHoachNam)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idkeHoachNam",
                    Value = idkeHoachNam
                });
                bool result = (bool)new clsDB_Helper().ExecuteScalar("funcCheckHuyDuyetKeHoachNam", listParam);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("funcCheckHuyDuyetKeHoachNam::Error occured.", ex);
            }
        }
        public DataTable TrinhDuyet(String tenBangThongTin, String maChiNhanh, Int32 idKho, Int32 idLoaiPhieuXuat, Int32 idLoaiPhieuNhap, String idThongTin, String nhanVienTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBangThongTin",
                    Value = tenBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@maChiNhanh",
                    Value = maChiNhanh
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idKho",
                    Value = idKho
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuXuat",
                    Value = idLoaiPhieuXuat
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idLoaiPhieuNhap",
                    Value = idLoaiPhieuNhap
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idThongTin",
                    Value = idThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienTrinh",
                    Value = nhanVienTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_TrinhDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_TrinhDuyet::Error occured.", ex);
            }
        }


        public DataTable HuyTrinhDuyet(string tenBangThongTin, string idThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBangThongTin",
                    Value = tenBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idThongTin",
                    Value = idThongTin
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_HuyTrinhDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_HuyTrinhDuyet::Error occured.", ex);
            }
        }
        public DataTable Duyet(string tenBangThongTin, string idThongTin, int thuTuDuyet, string nhanVienDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBangThongTin",
                    Value = tenBangThongTin
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idThongTin",
                    Value = idThongTin
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thuTuDuyet",
                    Value = thuTuDuyet
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienDuyet",
                    Value = nhanVienDuyet
                });
                DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_Duyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_Duyet::Error occured.", ex);
            }
        }
        public DataTable HuyDuyet(string tenBangThongTin, string idThongTin, int thuTuDuyet, string nhanVienHuyDuyet)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@tenBangThongTin",
                    Value = tenBangThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@idThongTin",
                    Value = idThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@thuTuDuyet",
                    Value = thuTuDuyet
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@nhanVienHuyDuyet",
                    Value = nhanVienHuyDuyet
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_HuyDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_HuyDuyet::Error occured.", ex);
            }
        }

        public DataTable KhongDuyet(String ID_ThongTin, String TenBangThongTin)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ThongTin",
                    Value = ID_ThongTin
                }); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@TenBangThongTin",
                    Value = TenBangThongTin
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_Duyet_KhongDuyet", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_Duyet_KhongDuyet::Error occured.", ex);
            }
        }

        /// check hủy duyet to trinh
        public DataTable CheckHuyDuyetDonHangChoToTrinh(Int32 ID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
               {
                   ParameterName = "@ID_ToTrinh",
                   Value = ID_ToTrinh
               }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CheckHuyDuyetDonHangChoToTrinh", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CheckHuyDuyetDonHangChoToTrinh::Error occured.", ex);
            }
        }

        /// check hủy duyệt đơn hàng
        public DataTable CheckHuyDuyetChoDonHang(Int32 ID_DonDatHang)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_DonDatHang",
                    Value = ID_DonDatHang
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_DonDatHang_CheckHuyDuyetChoDonHang", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_DonDatHang_CheckHuyDuyetChoDonHang::Error occured.", ex);
            }
        }

        /// check hủy duyệt phiếu xuất
        public DataTable CheckHuyDuyetPhieuXuat(Int32 ID_PhieuXuat)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_PhieuXuat",
                    Value = ID_PhieuXuat
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuNhap_CheckHuyDuyetPhieuXuat", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuNhap_CheckHuyDuyetPhieuXuat::Error occured.", ex);
            }
        }

        /// check hủy duyệt tờ trình thanh lý
        public DataTable CheckHuyDuyetToTrinhThanhLy(Int32 ID_ToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>(); listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_ToTrinh",
                    Value = ID_ToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_Kho_PhieuXuat_CheckHuyDuyetToTrinhThanhLy", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_Kho_PhieuXuat_CheckHuyDuyetToTrinhThanhLy::Error occured.", ex);
            }
        }

        public DataTable PD_ListNguoiDuyet_TheoThuTu(string sBangThongTin, string sMaChiNhanh, int iThuTuDuyet, string sMaBoPhan, int iID_LoaiToTrinh)
        {
            try
            {
                var listParam = new List<SqlParameter>();
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@BangThongTin",
                    Value = sBangThongTin
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaChiNhanh",
                    Value = sMaChiNhanh
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ThuTuDuyet",
                    Value = iThuTuDuyet
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@MaBoPhan",
                    Value = sMaBoPhan
                });
                listParam.Add(new SqlParameter()
                {
                    ParameterName = "@ID_LoaiDonHang",
                    Value = iID_LoaiToTrinh
                }); DataTable dt = new clsDB_Helper().ExcuteStore("pr_PD_ListNguoiDuyet_TheoThuTu", listParam);
                return dt;
            }
            catch (Exception ex)
            {
                throw new Exception("pr_PD_ListNguoiDuyet_TheoThuTu::Error occured.", ex);
            }
        }
    }
}
