using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using DevExpress.XtraReports.UI;
using System.Net;
using TNG_TaiSan.Classes.DonHang;
using System.IO;
using System.Web.Script.Serialization;
using RestSharp;
using Newtonsoft.Json;
using HtmlAgilityPack;
using System.Xml; 
using TNG_TaiSan.DanhMuc;
namespace TNG_TaiSan.DonHang.ToTrinh
{
    public partial class frmToTrinh : Form
    {
        private string NguoiTao_VB = GlobalModuls.Global.glbUName;
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        private int iID_ToTrinh = 0, iID_TrangThai = 0, iID_LoaiToTrinh;
        private string NhaCungCap = "", sMaChiNhanh_Lap = "";
        public frmToTrinh()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg_ToTrinh);
            m_oLocList.AddFilterControl(txtSoToTrinh);
            m_oLocList.AddFilterControl(cbbTrangThai);

            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_ChiTiet_TT);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);

            btnThem.KiemTraChucNang(407);
            btnSua.KiemTraChucNang(407);
            btnXoa.KiemTraChucNang(408);
            fg_ChiTiet_TT.AutoSizeRow(0);
        }

        private void frmToTrinh_Load(object sender, EventArgs e)
        {
            cbbLoaiDonHang.Tag = 0;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime daDenNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;
            Load_ccbChiNhanh();
            Load_ccbLoaiDonHang();
            ucThietBi.label1.Text = "TRÌNH DUYỆT";
        }

        #region Combobox
        private void Load_ccbChiNhanh()
        {
            //clsHeThong_Append cls = new clsHeThong_Append();
            //DataTable dt = cls.GetDanhSach_ChiNhanh();
            //DataRow newRow = dt.NewRow();
            //newRow[0] = "";
            //newRow[1] = "Tất cả";
            //dt.Rows.InsertAt(newRow, 0);
            //cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
        }
        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            DataRow newRow = dt.NewRow();
            newRow["ID"] = 0;
            newRow["TenDanhMuc"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbLoaiDonHang.Properties.DataSource = dt;
            cbbLoaiDonHang.Tag = 1;
            cbbLoaiDonHang.EditValue = dt.Rows[0]["ID"];
        }
        #endregion

        #region LOAD DANH SÁCH TỜ TRÌNH
        private void Load_fg_ToTrinh()
        {
            if (string.IsNullOrEmpty(cbbLoaiDonHang.Tag.ToString()))
            {
                return;
            }
            if (cbbLoaiDonHang.Tag.ToString() == "1")
            {
                clsToTrinh toTrinh = new clsToTrinh();
                DataTable dtToTrinh = toTrinh.DanhSach_byLoaiTaiSan(cbbChiNhanh.EditValue.ToString(),
                                                                    Convert.ToInt32(cbbLoaiDonHang.EditValue),
                                                                    Convert.ToDateTime(dtpTuNgay.Value),
                                                                    Convert.ToDateTime(dtpDenNgay.Value),
                                                                    0, // loại tài sản
                                                                    GlobalModuls.Global.glbUName);
                fg_ToTrinh.SetDataSource(dtToTrinh, true);
                m_oLocList.SetDataSource(dtToTrinh);
                m_oLocList.Load_AllCombo();
                m_oLocList.FilterGrid();
                fg_ToTrinh.ApplyFilters();
                fg_ToTrinh.AutoSizeRows();
                fg_ToTrinh.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
                fg_ToTrinh.AddSummaryRowAuto();
                Functions.Fg_ClearAll(fg_ChiTiet_TT);

                for (int i = fg_ToTrinh.Rows.Fixed; i < fg_ToTrinh.Rows.Count; i++)
                {
                    if (fg_ToTrinh.Rows[i].IsNode) continue;
                    if (fg_ToTrinh.GetIntValue(i, "ID_ToTrinh") == iID_ToTrinh)
                    {
                        iID_TrangThai = fg_ToTrinh.GetIntValue(i, "iddmTrangThai");
                        break;
                    }
                }
                
            }
        }
        #endregion

        #region sự kiện
        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                Load_fg_ToTrinh();
            }
            catch
            {
                MessageBox.Show("Đã xảy ra lỗi!\nVui lòng chọn bộ lọc đầy đủ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_ToTrinh);
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
                return;
            }
        }
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                Load_fg_ToTrinh();
            }
            catch
            {
                MessageBox.Show("Chọn chi nhánh!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_ToTrinh);
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
                return;
            }
        }
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                Load_fg_ToTrinh();
            }
            catch
            {
                MessageBox.Show("Đã xảy ra lỗi!\nVui lòng chọn bộ lọc đầy đủ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_ToTrinh);
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
                return;
            }
        }
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ToTrinh();
        }
        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ToTrinh();
        }
        private void fg_ToTrinh_Click(object sender, EventArgs e)
        {
            if (fg_ToTrinh.RowSel < fg_ToTrinh.Rows.Fixed + 1)
            {
                return;
            }
            iID_ToTrinh = fg_ToTrinh.GetIntValue(fg_ToTrinh.RowSel, "ID_ToTrinh");
            iID_LoaiToTrinh = fg_ToTrinh.GetIntValue(fg_ToTrinh.RowSel, "iddmLoaiDonHang");
            sMaChiNhanh_Lap = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.RowSel, "MaChiNhanh_Gui");
            var cls = new clsToTrinh();
            DataTable dt = cls.ToTrinh_SelectOne(iID_ToTrinh);
            iID_TrangThai = (int)dt.Rows[0]["iddmTrangThai"];
            NhaCungCap = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.RowSel, "NhaCungCap");
            LoadChiTietToTrinh(); 
        }
        private void fg_ToTrinh_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_ToTrinh.Row < 0)
            //{
            //    MessageBox.Show("Chọn tờ trình muốn cập nhật!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            //frmToTrinh_ThongTin frmThongTin = new frmToTrinh_ThongTin();
            //frmThongTin.idToTrinh = iID_ToTrinh;
            //if (frmThongTin.ShowDialog() == DialogResult.OK)
            //{
            //    Load_fg_ToTrinh();
            //    fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            //    LoadChiTietToTrinh();
            //}
        }
        
        #endregion

        #region LOAD CHI TIẾT TỜ TRÌNH
        private void LoadChiTietToTrinh()
        {
            Load_fg_ToTrinh_ChiTiet();
            Load_fg_DonDatHang();
            Load_PheDuyet(); 
        }

        private void Load_fg_DonDatHang()
        {
            if (fg_ToTrinh.Row < 0 || fg_ToTrinh.Rows[fg_ToTrinh.Row].IsNode == true)
            {
                return;
            }
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dt_DonHang = toTrinh.DanhSachDonHangDaDat(iID_ToTrinh);
            fg_DonDatHang.SetDataSource(dt_DonHang, true);
            fg_DonDatHang.FlexGrid_AddGrandTotalRow("So_DonDatHang", "Tổng"); 
        }

        private void Load_fg_ToTrinh_ChiTiet()
        {
            try
            {
                DataTable dt_Chitiet = new DataTable();
                int iIDLoaiDonHang = fg_ToTrinh.GetIntValue(fg_ToTrinh.RowSel, "ID_DonHang");
                switch (iIDLoaiDonHang)
                {
                    case 13:
                    case 395:
                        fg_ChiTiet_TT.Cols["ThoiGianThue"].Visible = false;
                        fg_ChiTiet_TT.Cols["NgayTraDuKien"].Visible = false;
                        fg_ChiTiet_TT.Cols["NgayThueDuKien"].Visible = false;
                        break;
                    case 14:
                        fg_ChiTiet_TT.Cols["ThoiGianThue"].Visible = true;
                        fg_ChiTiet_TT.Cols["NgayTraDuKien"].Visible = true;
                        fg_ChiTiet_TT.Cols["NgayThueDuKien"].Visible = true;
                        break;
                }
                dt_Chitiet = new clsToTrinh().Select_ChiTiet_WID_ToTrinh(iID_ToTrinh);
                fg_ChiTiet_TT.SetDataSource(dt_Chitiet, true);
                fg_ChiTiet_TT.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai", 3);
                fg_ChiTiet_TT.AutoSizeRows(); 
            }
            catch
            {
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
                Functions.Fg_ClearAll(fg_DonDatHang);
                return;
            }
        }

        private void Tinh_Tong()
        {
            if (fg_ChiTiet_TT.Rows.Count > fg_ChiTiet_TT.Rows.Fixed)
            {
                if (fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "iddmLoaiDonHang") == 13)
                {
                    for (int i = fg_ChiTiet_TT.Rows.Fixed; i < fg_ChiTiet_TT.Rows.Count; i++)
                    {
                        if (fg_ChiTiet_TT.Rows[i].IsNode)
                            continue;
                        fg_ChiTiet_TT.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg_ChiTiet_TT.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg_ChiTiet_TT.GetData(i, "SoLuong"))));
                    }
                }
                if (fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "iddmLoaiDonHang") == 14 || fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "iddmLoaiDonHang") == 385)
                {
                    for (int i = fg_ChiTiet_TT.Rows.Fixed; i < fg_ChiTiet_TT.Rows.Count; i++)
                    {
                        if (fg_ChiTiet_TT.Rows[i].IsNode)
                            continue;
                        double a = Convert.ToDouble(fg_ChiTiet_TT.GetData(i, "ThoiGianThue"));
                        fg_ChiTiet_TT.SetData(i, "ThanhTien",
                            Convert.ToDouble(Convert.ToInt32(fg_ChiTiet_TT.GetData(i, "DonGia")) *
                            Convert.ToDouble(fg_ChiTiet_TT.GetData(i, "ThoiGianThue")) *
                            Convert.ToDouble(fg_ChiTiet_TT.GetData(i, "SoLuong"))));
                    }
                }
            }
            fg_ChiTiet_TT.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
        }

        private void Load_PheDuyet()
        {
            if (fg_ToTrinh.Row < 0)
            {
                ucThietBi.tenBangThongTin = "";
                ucThietBi.idThongTin = "";
                ucThietBi.LoadView(); 
            }
            ucThietBi.Visible = true;
            Load_TrinhDuyet_ThietBi();
        }
        #endregion

        #region BUTTON
        private void btnThem_Click(object sender, EventArgs e)
        {
            frmToTrinh_Them frmThem = new frmToTrinh_Them();
            if (cbbChiNhanh.EditValue != "")
            {
                frmThem.sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (Convert.ToInt32(cbbLoaiDonHang.EditValue) != 0)
            {
                frmThem.idLoaiDonHang = Convert.ToInt32(cbbLoaiDonHang.EditValue);
            }
            if (frmThem.ShowDialog() == DialogResult.OK)
            {
                Load_fg_ToTrinh();
            }
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg_ToTrinh.Row < 0)
            {
                MessageBox.Show("Chọn tờ trình muốn cập nhật!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmToTrinh_Sua frm_Sua = new frmToTrinh_Sua();
            int iID_TT = fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "ID_ToTrinh");
            frm_Sua.iID_Totrinh = iID_TT;
            if (frm_Sua.ShowDialog() == DialogResult.OK)
            {
                Load_fg_ToTrinh();
                fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
                LoadChiTietToTrinh(); 
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_ToTrinh.Row < 0)
            {
                MessageBox.Show("Chọn tờ trình muốn xoá!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsToTrinh toTrinh = new clsToTrinh();
                toTrinh.Xoa(fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "ID_ToTrinh"), GlobalModuls.Global.glbUName);
                fg_ToTrinh.Rows[fg_ToTrinh.Row].Visible = false;
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
            }
        } 
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                Load_fg_ToTrinh();
                //Load_PheDuyet();
            }
            catch
            {
                MessageBox.Show("Đã xảy ra lỗi!\nVui lòng chọn bộ lọc đầy đủ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_ToTrinh);
                Functions.Fg_ClearAll(fg_ChiTiet_TT);
                return;
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (fg_ToTrinh.RowSel < 0 || fg_ToTrinh.Rows[fg_ToTrinh.RowSel].IsNode == true)
            {
                MessageBox.Show("Hãy chọn tờ trình bạn muốn in!!!");
                return;
            }
            clsToTrinh toTrinh = new clsToTrinh();
            DataTable dtchucvu = toTrinh.ChucVuDuyet(fg_ToTrinh.GetDataDisplay(fg_ToTrinh.Row, "MaChiNhanh_Gui"));
            toTrinh.sSoToTrinh = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.Row, "SoToTrinh");
            toTrinh.sTenToTrinh = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.Row, "TenToTrinh");
            toTrinh.sNoiDung = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.Row, "NoiDung"); 
            DataTable dtct = toTrinh.Select_WID_ToTrinh(fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "ID_ToTrinh"));
            int idTT = fg_ToTrinh.GetIntValue(fg_ToTrinh.Row, "ID_ToTrinh");
            int iID_LoaiDonHang = fg_ToTrinh.GetIntValue(fg_ToTrinh.RowSel, "iddmLoaiDonHang");
            switch (iID_LoaiDonHang)
            {
                case 13: // mua MMTB
                case 395: // mua PT.VTK
                    rptToTrinh rpt = new rptToTrinh(idTT);
                    rpt.sNCC = NhaCungCap;
                    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                    rpt.Run(true);
                    frm.Show();
                    
                    break;
                case 14: //thuê
                    rptToTrinh_Thue rptThue = new rptToTrinh_Thue(idTT);
                    rptThue.sNCC = NhaCungCap;
                    TienIch.PreviewForm frmThue = new TienIch.PreviewForm(rptThue.Document, this);
                    rptThue.Run(true);
                    frmThue.Show();
                    
                    break;
            }
        } 
        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet_ThietBi()
        {
            if (fg_ToTrinh.Row < fg_ToTrinh.Rows.Fixed)
            {
                ucThietBi.tenBangThongTin = "";
                ucThietBi.idThongTin = "";
                ucThietBi.LoadView();
                return;
            }
            else
            {
                ucThietBi.tenBangThongTin = "ToTrinh";
                ucThietBi.idThongTin = iID_ToTrinh.ToString();
                ucThietBi.iID_LoaiToTrinh = iID_LoaiToTrinh;
                ucThietBi.sMaChiNhanh_Lap = sMaChiNhanh_Lap;
                ucThietBi.LoadView();
                LoadButton_ThietBi(iID_TrangThai);
            }
        }

        private void LoadButton_ThietBi(int iddmTrangThai)
        {
            if (fg_ToTrinh.Row < fg_ToTrinh.Rows.Fixed)
            {
                return;
            }
            clsToTrinh cls = new clsToTrinh();
            DataTable dt = cls.ToTrinh_SelectOne(iID_ToTrinh);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();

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
        }

        private bool QuyenSua(int iddmtrangthai)
        {
            string sBangThongTin = "ToTrinhMua_Tbi";
            string sMaChiNhanh = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.RowSel, "MaChiNhanh_Gui");
            string sMaBoPhan = fg_ToTrinh.GetDataDisplay(fg_ToTrinh.RowSel, "MaBoPhan");
            int iID_LoaiToTrinh = fg_ToTrinh.GetIntValue(fg_ToTrinh.RowSel, "ID_DonHang");
            int iThuTuDuyet = 0;
            switch (iddmtrangthai)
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
            var listDuyet = new clsPheDuyet().PD_ListNguoiDuyet_TheoThuTu(sBangThongTin, sMaChiNhanh, iThuTuDuyet, sMaBoPhan, iID_LoaiToTrinh);
            bool exist = listDuyet.AsEnumerable().Any(row => row["MaNhanVien"].ToString() == GlobalModuls.Global.glbUName);
            return exist;
        }

        private void ucThietBi_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("ToTrinh", iID_ToTrinh.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước!", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatTrangThai(iID_ToTrinh, 72); 
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }

        private void ucThietBi_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (iID_ToTrinh == 0) return;
            cls.CapNhatTrangThai(iID_ToTrinh, 71); 
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }

        private void ucThietBi_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (fg_ToTrinh.Row < 0)
            {
                return;
            }
            if (ucThietBi.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 73); 
            }
            if (ucThietBi.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 74); 
            }
            if (ucThietBi.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 75); 
            }
            if (ucThietBi.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 76); 
            } 
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }

        private void ucThietBi_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (fg_ToTrinh.Row < 0)
            {
                return;
            }
            if (ucThietBi.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 72); 
            }
            if (ucThietBi.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 73); 
            }
            if (ucThietBi.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 74); 
            }
            if (ucThietBi.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 75); 
            }
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }

        private void ucThietBi_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (iID_ToTrinh == 0)
            {
                return;
            }
            cls.CapNhatTrangThai(iID_ToTrinh, 76); 
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }

        private void ucThietBi_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsToTrinh cls = new clsToTrinh();
            if (fg_ToTrinh.Row < 0)
            {
                return;
            } 
            cls.CapNhatTrangThai(iID_ToTrinh, 71); 
            Load_fg_ToTrinh();
            fg_ToTrinh.ScrollToRowByID("ID_ToTrinh", iID_ToTrinh);
            LoadChiTietToTrinh();
        }
        #endregion

    }
}
