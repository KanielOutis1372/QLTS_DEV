using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DanhMuc;
namespace TNG_TaiSan.DonHang.ToTrinh
{
    public partial class frmToTrinh_ThongTin : Form
    {
        public int idToTrinh = 0;
        private int idLoaiDonHang = 0;
        private string maChiNhanh = "";
        private string boPhan = "";
        private string nguoiTao = "";
        private int iddmTrangThai = 0;
        private int idNhaCungCap = 0;

        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public List<ListPhuTung> lstPhuTungDaChon = new List<ListPhuTung>();

        #region LOAD FORM
        public frmToTrinh_ThongTin()
        {
            InitializeComponent();
            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);
            fg.AutoSizeRow(0);
        }
        private void Load_cbbNhaCungCap()
        {
            switch (idLoaiDonHang)
            {
                case 13:
                case 14:
                    Classes.clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
                    DataTable dtncc = ncc.DanhSach();
                    cbbDonViChoMuon.Properties.DataSource = dtncc;
                    break;
                case 385:
                    clsToTrinh NhaCungCap = new clsToTrinh();
                    //DataTable dtTS = NhaCungCap.DanhSachNhaCungCapTheoLoai(Convert.ToInt32(cbbLoaiDonHang.EditValue));
                    //layoutControlItem8.Text = "CN cho thuê *";
                    //cbbDonViChoMuon.Properties.DataSource = dtTS;
                    break;
            }
            cbbDonViChoMuon.EditValue = idNhaCungCap;
        }
        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
        }
        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dt;
        }
        private void Load_ccbLoaiTS()
        {
            //clsDM_KhoiTaiSan khoi = new clsDM_KhoiTaiSan();
            //DataTable dtTS = khoi.DanhSach();
        }
        private void Load_ViTriCot()
        {
            fg.Cols["CungCapDuKien_DenNgay"].Visible = false;
            fg.Cols["CungCapDuKien_TuNgay"].Visible = false;
            fg.Cols["NgayThueDuKien"].Visible = false;
            fg.Cols["NgayTraDuKien"].Visible = false;
            fg.Cols["ThoiGianThue"].Visible = false;
            fg.Cols["TG_TT"].Visible = false;

            switch (Convert.ToInt32(cbbLoaiDonHang.EditValue))
            {
                case 13: //mua
                    {
                        break;
                    }
                case 14: //thuê ngoài
                    {
                        fg.Cols["NgayThueDuKien"].Visible = true;
                        fg.Cols["NgayTraDuKien"].Visible = true;
                        fg.Cols["ThoiGianThue"].Visible = true;
                        break;
                    }
                case 385: //thuê nội bộ
                    {
                        fg.Cols["NgayThueDuKien"].Visible = true;
                        fg.Cols["NgayTraDuKien"].Visible = true;
                        fg.Cols["ThoiGianThue"].Visible = true;
                        break;
                    }
            }
            fg.AutoSizeRows();
        }
        private void Tinh_Tong()
        {
            if (fg.Rows.Count > fg.Rows.Fixed)
            {
                if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13)
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode)
                            continue;
                        fg.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                    }
                }
                if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14)
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode)
                            continue;
                        fg.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg.GetData(i, "ThoiGianThue")) *
                            Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                    }
                }
            }
            fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        }
        private void TinhTongTien()
        {
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    fg.SetData(i, "ThanhTien",
                        Convert.ToDouble(Convert.ToDouble(fg.GetData(i, "DonGia")) *
                        Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                }
            }
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14 | Convert.ToInt32(cbbLoaiDonHang.EditValue) == 385)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    fg.SetData(i, "ThanhTien",
                        Convert.ToDouble(Convert.ToInt32(fg.GetData(i, "DonGia")) *
                        Convert.ToDouble(fg.GetData(i, "ThoiGianThue")) *
                        Convert.ToDouble(fg.GetData(i, "SoLuong"))));
                }
            }
            fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        }
        #endregion

        #region LOAD THÔNG TIN
        private void frmToTrinh_ThongTin_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh();
            Load_ccbLoaiTS();
            Load_ccbLoaiDonHang();
            Load_ThongTin();
        }
        private void Load_ThongTin()
        {
            Load_ToTrinh();
            Load_cbbNhaCungCap();
            Load_ChiTiet();
            Load_PheDuyet();
        }
        private void Load_ToTrinh()
        {
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dtTT = toTrinh.ToTrinh_SelectOne(idToTrinh);
            if (dtTT.Rows.Count > 0)
            {
                idLoaiDonHang = Convert.ToInt32(dtTT.Rows[0]["iddmLoaiDonHang"]);
                maChiNhanh = dtTT.Rows[0]["MaChiNhanh_Gui"].ToString();
                nguoiTao = dtTT.Rows[0]["NguoiTao"].ToString();
                iddmTrangThai = Convert.ToInt32(dtTT.Rows[0]["iddmTrangThai"]);
                idNhaCungCap = Convert.ToInt32(dtTT.Rows[0]["idNhaCungCap"] == null ? 0 : dtTT.Rows[0]["idNhaCungCap"]);

                cbbChiNhanh.EditValue = maChiNhanh;
                cbbLoaiDonHang.EditValue = idLoaiDonHang;
                txtSoToTrinh.Text = dtTT.Rows[0]["SoToTrinh"].ToString();
                dtpNgay.Value = Convert.ToDateTime(dtTT.Rows[0]["NgayLap"]);
                txtTenToTrinh.Text = dtTT.Rows[0]["TenToTrinh"].ToString();
                txtNoiDung.Text = dtTT.Rows[0]["NoiDung"].ToString();
                //
            }
        }
        private void Load_ChiTiet()
        {
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dtChiTiet = new DataTable();
            dtChiTiet = toTrinh.Select_ChiTiet_WID_ToTrinh(idToTrinh);
            fg.SetDataSource(dtChiTiet, true);

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                string sTenTaiSan = fg.GetDataDisplay(i, "TenTaiSan");
                string sKyHieu = fg.GetDataDisplay(i, "KyHieu");
                string sDVT = fg.GetDataDisplay(i, "DonViTinh");
                string sTenHangSX = fg.GetDataDisplay(i, "TenHangSX");
                decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                DateTime? NgayThueDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayThueDuKien"))
                                            ? (DateTime?)null
                                            : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayThueDuKien"));
                DateTime? NgayTraDuKien = string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayTraDuKien"))
                                            ? (DateTime?)null
                                            : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayTraDuKien"));
                decimal dThoiGianThue = fg.GetDecimalValue(i, "ThoiGianThue");
                decimal dTG_TT = fg.GetDecimalValue(i, "TG_TT");
                decimal dThanhTien = fg.GetDecimalValue(i, "ThanhTien");
                string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                lstPhuTungDaChon.Add(new ListPhuTung(iID_ChungLoaiTS, sTenTaiSan, sKyHieu, sDVT, sTenHangSX,
                                              dDonGia, 0, "", dSoLuong, NgayThueDuKien, NgayTraDuKien, dThoiGianThue, dTG_TT, dThanhTien, sGhiChu));
            }
        }
        private void Load_PheDuyet()
        {
            //if (idLoaiTaiSan == 1 || idLoaiTaiSan == 2 || idLoaiTaiSan == 3 || idLoaiTaiSan == 4)
            //{
            //    ucThietBi.Visible = true;
            //    ucTrinhDuyet.Visible = false;
            //    Load_TrinhDuyet_ThietBi();
            //}
            //else
            //{
            //    ucTrinhDuyet.Visible = true;
            //    ucThietBi.Visible = false;
            //    Load_TrinhDuyet();
            //}
            
            ucThietBi.Visible = true;
            Load_TrinhDuyet_ThietBi();
        }
        #endregion

        #region TÍNH TOÁN

        public double TinhSoThang(DateTime startDate, DateTime endDate)
        {
            // Tính số năm và tháng
            int years = endDate.Year - startDate.Year;
            int months = endDate.Month - startDate.Month + (years * 12);

            // Tính phần ngày
            int daysInStartMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
            int daysInEndMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);

            // Tính tỷ lệ ngày trong tháng đầu
            double startMonthFraction = (double)(daysInStartMonth - startDate.Day + 1) / daysInStartMonth;

            // Tính tỷ lệ ngày trong tháng cuối
            double endMonthFraction = (double)endDate.Day / daysInEndMonth;

            // Điều chỉnh số tháng với phần thập phân
            double totalMonths = months + startMonthFraction + endMonthFraction - 1;

            return totalMonths;
        }

        public double TinhSoThangLamTron(DateTime startDate, DateTime endDate)
        {
            // Tính số năm và tháng
            int years = endDate.Year - startDate.Year;
            int months = endDate.Month - startDate.Month + (years * 12);

            // Tính phần ngày
            int daysInStartMonth = DateTime.DaysInMonth(startDate.Year, startDate.Month);
            int daysInEndMonth = DateTime.DaysInMonth(endDate.Year, endDate.Month);

            // Tính tỷ lệ ngày trong tháng đầu
            double startMonthFraction = (double)(daysInStartMonth - startDate.Day + 1) / daysInStartMonth;

            // Tính tỷ lệ ngày trong tháng cuối
            double endMonthFraction = (double)endDate.Day / daysInEndMonth;

            // Điều chỉnh số tháng với phần thập phân
            double totalMonths = months + startMonthFraction + endMonthFraction - 1;

            return Math.Round(totalMonths, 2);
        }
        #endregion

        #region EVENT
        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "IsDelete"] = true;
                fg.Rows[i].Visible = false;
            }
        }

        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Load_ViTriCot();
        }

        private void frmToTrinh_ThongTin_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        #region CHỨC NĂNG
        private void btnSua_Click(object sender, EventArgs e)
        {
            frmToTrinh_Sua frm_Sua = new frmToTrinh_Sua();
            frm_Sua.iID_Totrinh = idToTrinh;
            if (frm_Sua.ShowDialog() == DialogResult.OK)
            {
                Load_ThongTin();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsToTrinh toTrinh = new clsToTrinh();
                toTrinh.Xoa(idToTrinh, GlobalModuls.Global.glbUName);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dt = toTrinh.ToTrinh_SelectOne(idToTrinh);
            int iddmLoaiDonHang = Convert.ToInt32(dt.Rows[0]["iddmLoaiDonHang"].ToString());
            string sTenNhaCC = cbbDonViChoMuon.Text;
            switch (iddmLoaiDonHang)
            {
                case 13: //mua
                    rptToTrinh rpt = new rptToTrinh(idToTrinh);
                    rpt.sNCC = sTenNhaCC;
                    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                    rpt.Run(true);
                    frm.Show();
                    break;
                case 14: //thuê
                    rptToTrinh_Thue rptThue = new rptToTrinh_Thue(idToTrinh);
                    rptThue.sNCC = sTenNhaCC;
                    TienIch.PreviewForm frmThue = new TienIch.PreviewForm(rptThue.Document, this);
                    rptThue.Run(true);
                    frmThue.Show();
                    break;
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        #region TRÌNH DUYỆT MUA THIẾT BỊ
        private void Load_TrinhDuyet_ThietBi()
        {
            ucThietBi.tenBangThongTin = "ToTrinh";
            ucThietBi.idThongTin = idToTrinh.ToString();
            ucThietBi.LoadView();
            LoadButton_ThietBi();
        }

        private void LoadButton_ThietBi()
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucThietBi.btnTrinhDuyet_Set_Enabled(false);
            ucThietBi.btnHuyTrinhDuyet_Set_Enabled(false);

            DataTable dt = new clsToTrinh().ToTrinh_SelectOne(idToTrinh);
            iddmTrangThai = (int)dt.Rows[0]["iddmTrangThai"];
            string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
            //LoadButton_ThietBi(nguoiTao, iddmTrangThai);
            ///// Đang lập
            if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 71)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                ucThietBi.btnTrinhDuyet_Set_Enabled(true);
                return;
            }

            /// Chờ duyệt 1
            if (iddmTrangThai == 72)
            {
                if (nguoiTao == GlobalModuls.Global.glbUName)
                {
                    ucThietBi.btnHuyTrinhDuyet_Set_Enabled(true);
                }
                if (QuyenSua(iddmTrangThai))
                {
                    btnSua.Enabled = true;
                    ucThietBi.btnHuyTrinhDuyet_Set_Enabled(true);
                    return;
                }
            }
            if (new List<int> { 73, 74, 75 }.Contains(iddmTrangThai) && QuyenSua(iddmTrangThai))
            {
                btnSua.Enabled = true;
            }
        }

        private void LoadButton_ThietBi(string nguoiTao, int iddmTrangThai)
        {
             
            /// chưa trình duyệt, user đăng nhập = người tạo => sửa + xóa
            if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 71)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                ucThietBi.btnTrinhDuyet_Set_Enabled(true);
                ucThietBi.btnHuyTrinhDuyet_Set_Enabled(false);
                return;
            }

            /// trình duyệt, nếu là duyệt 1:
            /// người trình: bật: hủy trình + sửa, tắt xóa
            /// người trong bước duyệt: bật sửa
            if (
                //GlobalModuls.Global.glbUName == nguoiTao && 
                iddmTrangThai == 72)
            {
                if (QuyenSua(iddmTrangThai))
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = false;
                    ucThietBi.btnTrinhDuyet_Set_Enabled(false);
                    ucThietBi.btnHuyTrinhDuyet_Set_Enabled(true);
                    return;
                }
                else
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    ucThietBi.btnTrinhDuyet_Set_Enabled(false);
                    ucThietBi.btnHuyTrinhDuyet_Set_Enabled(true);
                    return;
                }
            }

            /// user khác người tạo, từ duyệt 2 đến duyệt 4, có trong list duyệt => bật sửa
            if (//GlobalModuls.Global.glbUName != nguoiTao && 
                iddmTrangThai >= 72 &&
                iddmTrangThai <= 75 &&
                QuyenSua(iddmTrangThai))
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = false;
                ucThietBi.btnTrinhDuyet_Set_Enabled(false);
                ucThietBi.btnHuyTrinhDuyet_Set_Enabled(false);
                return;
            }

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucThietBi.btnTrinhDuyet_Set_Enabled(false);

        }

        private bool QuyenSua(int iddmTrangThai)
        {
            int iThuTuDuyet = 0;
            switch (iddmTrangThai)
            {
                case 72:
                    iThuTuDuyet = 1;
                    break;
                case 73:
                    iThuTuDuyet = 2;
                    break;
                case 74:
                    iThuTuDuyet = 3;
                    break;
                case 75:
                    iThuTuDuyet = 4;
                    break;
            }
            var listDuyet = new clsPheDuyet().PD_ListNguoiDuyet_TheoThuTu("ToTrinhMua_Tbi", maChiNhanh, iThuTuDuyet, boPhan, idLoaiDonHang);
            bool exist = listDuyet.AsEnumerable().Any(row => row["MaNhanVien"].ToString() == GlobalModuls.Global.glbUName);
            return exist;
        }

        private void ucThietBi_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("ToTrinh", idToTrinh.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước!", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsToTrinh cls = new clsToTrinh();
            cls.CapNhatTrangThai(idToTrinh, 72);
            Load_ThongTin();
        }

        private void ucThietBi_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            cls.CapNhatTrangThai(idToTrinh, 71);
            Load_ThongTin();
        }

        private void ucThietBi_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();

            if (ucThietBi.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idToTrinh, 73);
            }
            if (ucThietBi.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idToTrinh, 74);
            }
            if (ucThietBi.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idToTrinh, 75);
            }
            if (ucThietBi.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idToTrinh, 76);
            }
            Load_ThongTin();
        }

        private void ucThietBi_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (ucThietBi.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(idToTrinh, 72);
            }
            if (ucThietBi.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idToTrinh, 73);
            }
            if (ucThietBi.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idToTrinh, 74);
            }
            if (ucThietBi.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idToTrinh, 75);
            }
            Load_ThongTin();
        }

        private void ucThietBi_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            Load_ThongTin();
            cls.CapNhatTrangThai(idToTrinh, 76);
            Load_ThongTin();
        }

        private void ucThietBi_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            cls.CapNhatTrangThai(idToTrinh, 71);
            Load_ThongTin();
        }
        #endregion
    }
}
