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

namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    public partial class frmDonDatHang_ThongTin : Form
    {
        public int iDonHang = 0;
        public frmDonDatHang_ThongTin()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmLapDonDatHang_ThongTin_Load(object sender, EventArgs e)
        {
            Load_cbbNhaCC();
            Load_ccbLoaiDonHang();
            Load_ThongTinDonHang();
            //Load_Cols_HienThi();
            fg.AutoSizeRows();
        }

        #region LOAD DATA
        private void Load_Cols_HienThi()
        {
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên chủng loại");
            fg.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fg.Merge(0, 1, "DonViTinh", "DonViTinh", "DVT");
            fg.Merge(1, 1, "SL_TheoToTrinh", "SL_TheoToTrinh", "Theo tờ trình");
            fg.Merge(1, 1, "SL_DaDatHang", "SL_DaDatHang", "Đã đặt hàng");
            fg.Merge(1, 1, "SoLuong", "SoLuong", "Đặt hàng");
            fg.Merge(0, 0, "SL_TheoToTrinh", "SoLuong", "Số lượng");
            fg.Merge(0, 1, "DonGia", "DonGia", "Đơn giá");
            fg.Merge(0, 1, "NgayThueDuKien", "NgayThueDuKien", "Ngày thuê dự kiến");
            fg.Merge(0, 1, "NgayTraDuKien", "NgayTraDuKien", "Ngày kết thúc sử dụng");
            fg.Merge(0, 1, "ThoiGianThue", "ThoiGianThue", "Thời gian thuê (tháng)");
            fg.Merge(0, 1, "ThanhTien", "ThanhTien", "Thành tiền");
            fg.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh đề nghị");
            fg.Merge(0, 1, "GhiChu", "GhiChu", "Ghi chú");
        }

        private void Load_ViTriCot()
        {
            fg.Cols["ThoiGianThue"].Visible = false;
            fg.Cols["ThueTuNgay"].Visible = false;
            fg.Cols["ThueDenNgay"].Visible = false;
            fg.Cols["DonGia"].Visible = true;
            fg.Cols["ThanhTien"].Visible = true;
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 14)// thuê
            {
                fg.Cols["ThoiGianThue"].Visible = true;
                fg.Cols["ThueTuNgay"].Visible = true;
                fg.Cols["ThueDenNgay"].Visible = true;
            }
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) == 13) //mua
            {
                fg.Cols["DonGia"].Visible = true;
                fg.Cols["ThanhTien"].Visible = true;
            }
        }

        private void Load_cbbNhaCC()
        {
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
            DataTable dtNcc = cls.DanhSach();
            cbbNhaCC.Tag = 0;
            cbbNhaCC.Properties.DataSource = dtNcc;
            cbbNhaCC.Tag = 1;
        }

        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            cbbLoaiDonHang.Properties.DataSource = dt;
        }

        private void Load_cbbNhaCungCap_v2()
        {
            //clsToTrinh NhaCungCap = new clsToTrinh();
            //DataTable dtTS = NhaCungCap.DanhSachNhaCungCapTheoLoai(Convert.ToInt32(cbbLoaiDonHang.EditValue));
            //cbbNhaCC.Properties.DataSource = dtTS;
        }

        private void Load_ThongTinDonHang()
        {
            clsDonDatHang donHang = new clsDonDatHang();
            DataTable dtTT = donHang.DonDatHang_SelectOne(iDonHang);
            if (dtTT.Rows.Count > 0)
            {
                txtSoDonHang.Text = dtTT.Rows[0]["So_DonDatHang"].ToString();
                txtTenDonHang.Text = dtTT.Rows[0]["TenDonHang"].ToString();
                dtpNgayDatHang.Value = Convert.ToDateTime(dtTT.Rows[0]["NgayDatHang"]);
                cbbNhaCC.EditValue = dtTT.Rows[0]["ID_NhaCC"];
                cbbLoaiDonHang.EditValue = dtTT.Rows[0]["iddmLoaiDonHang"];
                clsDonDatHang cls = new clsDonDatHang();
                DataTable dt = cls.DonDatHang_ChiTiet(iDonHang);
                fg.SetDataSource(dt, true);
                TinhThanhTien();
                fg.AddSummaryRowAuto();
                Load_TrinhDuyet();
            }
        }

        private void TinhThanhTien()
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode)
                    continue;
                double thanhtien = Convert.ToDouble(fg.GetData(i, "DonGia")) * Convert.ToDouble(fg.GetData(i, "SoLuong"));
                fg.SetData(i, "ThanhTien", thanhtien);
            }
        }
        #endregion

        #region EVENT
        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            var idToTrinhCT = fg.GetIntValue(e.Row, "ID_ToTrinhCT");
            var soLuong = fg.GetDecimalValue(e.Row, "SoLuong");

            clsToTrinh cls= new clsToTrinh();
            DataTable dt = cls.ToTrinh_ChiTiet_SelectOne(idToTrinhCT);
            if (dt.Rows.Count > 0)
            {
                if (soLuong > Convert.ToDecimal(dt.Rows[0]["SoLuong"]))
                {
                    MessageBox.Show("Số lượng không được vượt quá số lượng trình");
                    fg.SetData(fg.Row, "SoLuong", Convert.ToDecimal(dt.Rows[0]["SoLuong"]));
                    return;
                }
            }
            double thanhtien = Convert.ToDouble(fg.GetData(e.Row, "DonGia")) * Convert.ToDouble(fg.GetData(e.Row, "SoLuong"));
            fg.SetData(e.Row, "ThanhTien", thanhtien);
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Delete)
                {
                    fg.DeleteSelectedRows();
                    fg.SetSTT();
                }
            }
            catch { }
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                fg.RemoveItem(fg.RowSel);
                fg.SetSTT();
            }
            catch { }
        }

        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            Load_ViTriCot();
            Load_cbbNhaCungCap_v2();
        }
        private void frmLapDonDatHang_ThongTin_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        #endregion

        #region BUTTON

        private void btnSua_Click(object sender, EventArgs e)
        {
            CapNhatDonHang();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if ((MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes))
                {

                    clsDonDatHang cls = new clsDonDatHang();
                    cls.DonDatHang_Xoa(iDonHang);
                    new Alert().ShowSuccess("Xóa thành công!");   
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }

            }
            catch (Exception)
            {
                new Alert().ShowError("Đã xảy ra lỗi!!!");
            }
        }

        private void CapNhatDonHang()
        {
            frmDonDatHang_Sua frmSua = new frmDonDatHang_Sua();
            frmSua.iDonHang = iDonHang;
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                Load_ThongTinDonHang();
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            rptDonHangMua rpt = new rptDonHangMua(iDonHang);
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }

        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet()
        {
            ucPheDuyet1.tenBangThongTin = "DonHang";
            ucPheDuyet1.idThongTin = iDonHang.ToString();
            ucPheDuyet1.LoadView();
            LoadButton();
        }
        private void LoadButton()
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            clsDonDatHang cls = new clsDonDatHang();
            DataTable dt = cls.DonDatHang_SelectOne(iDonHang);
            int iddmTrangThai = (int)dt.Rows[0]["iddmTrangThai"];
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();

                /// chưa trình duyệt, user đăng nhập = người tạo => sửa + xóa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 82)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// trình duyệt, nếu là duyệt 1:
                /// người trình: bật: hủy trình + sửa, tắt xóa
                /// người trong bước duyệt: bật sửa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 83)
                {
                    if (QuyenSua(iddmTrangThai))
                    {
                        btnSua.Enabled = true;
                        ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                        return;
                    }
                    else
                    {
                        ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                        return;
                    }
                }

                /// user khác người tạo, từ duyệt 2 đến duyệt 4, có trong list duyệt => bật sửa
                if (iddmTrangThai >= 83 && iddmTrangThai <= 86 && QuyenSua(iddmTrangThai))
                {
                    btnSua.Enabled = true;
                    return;
                }
            }
        }
        private bool QuyenSua(int iddmTrangThai)
        {
            //lần duyệt nào cũng có thể sửa 
            string sBangThongTin = "DonHang";
            string sMaChiNhanh = "";
            string sMaBoPhan = "";
            int iID_LoaiToTrinh = 0;
            int iThuTuDuyet = 0;
            switch (iddmTrangThai)
            {
                case 83:
                    iThuTuDuyet = 1;
                    break;
                case 84:
                    iThuTuDuyet = 2;
                    break;
                case 85:
                    iThuTuDuyet = 3;
                    break;
                case 86:
                    iThuTuDuyet = 4;
                    break;
            }
            var listDuyet = new clsPheDuyet().PD_ListNguoiDuyet_TheoThuTu(sBangThongTin, sMaChiNhanh, iThuTuDuyet, sMaBoPhan, iID_LoaiToTrinh);
            bool exist = listDuyet.AsEnumerable().Any(row => row["MaNhanVien"].ToString() == GlobalModuls.Global.glbUName);
            return exist;
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iDonHang, 84);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iDonHang, 85);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iDonHang, 86);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(iDonHang, 87);
            }
            Load_TrinhDuyet(); 
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            
            cls.CapNhatTrangThai(iDonHang, 87);
            Load_TrinhDuyet();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(iDonHang, 83);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iDonHang, 84);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iDonHang, 85);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iDonHang, 86);
            }
            Load_TrinhDuyet();
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            cls.CapNhatTrangThai(iDonHang, 82);
            Load_TrinhDuyet();
        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
           
            cls.CapNhatTrangThai(iDonHang, 82);
            Load_TrinhDuyet();
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
           
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("DonHang", iDonHang.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatTrangThai(iDonHang, 83);
            Load_TrinhDuyet();
        }
        #endregion
    }
}
