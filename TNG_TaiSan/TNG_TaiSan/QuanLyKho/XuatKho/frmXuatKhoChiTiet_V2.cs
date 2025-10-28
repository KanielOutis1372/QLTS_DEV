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
using TNG_TaiSan.DanhMuc;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using VSCM.Base.Controls;
using TNG_TaiSan.Classes.DonHang;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class frmXuatKhoChiTiet_V2 : Form
    {
        public bool isUpdate;
        public int idLoaiPhieu = 0, iID_PhieuXuat = 0, iID_DeNghiCap = 0;
        public int idKho = 0;
        public string sMaChiNhanh = "";
        private List<ListChon> ListTheTaiSan = new List<ListChon>();

        #region FORM LOAD
        public frmXuatKhoChiTiet_V2()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }
        private void frmXuatKhoChiTiet_V2_Load(object sender, EventArgs e)
        {
            cbbKho.EditValueChanged -= cbbKho_EditValueChanged;
            Load_cbbChiNhanh();
            Load_cbbNhaCC();
            Load_cbbLoaiPhieuXuat();
            cbbChiNhanhNhan.Enabled = cbbNhanVienNhan.Enabled = cbbNhaCC.Enabled = btnChonChungLoai.Enabled = btnChonMMTB.Enabled = false;
            if (isUpdate)
            {
                Load_ThongTinPhieuXuat();
                cbbChiNhanh.Enabled = cbbKho.Enabled = cbbLoaiPhieu.Enabled = false;
            }

            if (iID_DeNghiCap != 0 & !isUpdate)
            {
                Load_ThongTinDeNghiCap();
            }

            cbbKho.EditValueChanged += cbbKho_EditValueChanged;
        }

        private void Load_ThongTinDeNghiCap()
        {
            clsDeNghiCap dnc = new clsDeNghiCap();
            var dtDeNghi = dnc.DeNghiCap_SelectOne(iID_DeNghiCap);
            cbbChiNhanhNhan.EditValue = dtDeNghi.Rows[0]["MaChiNhanh"].ToString();
            txtLyDo.Text = dtDeNghi.Rows[0]["NoiDung"].ToString();
            cbbLoaiPhieu.EditValue = 36; /// điều chuyển nội bộ
            int iID_Kho = cbbKho.EditValue == null ? 0 : Convert.ToInt32(cbbKho.EditValue.ToString());
            var dtDeNghiCT = new clsDeNghiCap().DeNghiCap_ChiTiet_DanhSachTonKho_WID(iID_Kho, iID_DeNghiCap);
            fg.SetDataSource(dtDeNghiCT, true);

            //fg.Cols["SoThe_TaiSan"].Visible = false;
            //fg.Cols["TenMay"].Visible = false;
            //fg.Cols["SoMay"].Visible = false;
        }

        private void Load_cbbChiNhanh()
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            cbbChiNhanh.Properties.DataSource = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.EditValue = sMaChiNhanh;
            DataTable dtnhan = new clsDM_ChiNhanh_Append().DanhSach();
            cbbChiNhanhNhan.Properties.DataSource = dtnhan;
        }
        private void Load_cbbNhaCC()
        {
            //cbb don vi ngoai
            clsDM_NhaCungCap nhacc = new clsDM_NhaCungCap();
            cbbNhaCC.Properties.DataSource = nhacc.DanhSach();
        }
        private void Load_cbbLoaiPhieuXuat()
        {
            //Load loại phiếu 
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuXuat");
            cbbLoaiPhieu.Properties.DataSource = dtLoaiPN;
            cbbLoaiPhieu.Tag = 0;
            cbbLoaiPhieu.Tag = 1;
        }
       
        private void Load_ThongTinPhieuXuat()
        {
            clsKho_PhieuXuat kho = new clsKho_PhieuXuat();
            DataTable dt = kho.PhieuXuat_SelectOne(iID_PhieuXuat);
            if (dt.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = sMaChiNhanh;
                iID_DeNghiCap = Convert.ToInt32(dt.Rows[0]["ID_DeNghiCap"]);
                cbbKho.EditValue = dt.Rows[0]["ID_KhoXuat"];
                cbbLoaiPhieu.EditValue = dt.Rows[0]["iddmLoaiPhieuXuat"];
                txtSoPhieuXuat.Text = dt.Rows[0]["SoPhieuXuat"].ToString();
                dateNgayXuat.Value = Convert.ToDateTime(dt.Rows[0]["NgayXuat"]);
                cbbChiNhanhNhan.EditValue = dt.Rows[0]["ChiNhanh_Nhan"];
                cbbNhaCC.EditValue = string.IsNullOrEmpty(dt.Rows[0]["ID_DonViNgoai"].ToString()) ? 0 : Convert.ToInt32(dt.Rows[0]["ID_DonViNgoai"].ToString());
                if (!string.IsNullOrEmpty(cbbChiNhanhNhan.Text))
                {
                    Load_NVNhan();
                }
                cbbNhanVienNhan.EditValue = dt.Rows[0]["NhanVien_Nhan"]; 
                txtLyDo.Text = dt.Rows[0]["LyDo"].ToString();
            }

            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dtCT = xuat.PhieuXuat_ChiTiet_ChiTiet(iID_PhieuXuat);
            fg.SetDataSource(dtCT, true);
        }
        private void Load_NVNhan()
        {
            //Load nhân viên nhận
            if (cbbChiNhanhNhan.EditValue == null)
            {
                cbbNhanVienNhan.Properties.DataSource = null;
                cbbNhanVienNhan.EditValue = null;
                return;
            }
            clsDanhMucChung chung = new clsDanhMucChung();
            DataTable dtNhanVien = chung.DanhSachNhanVien_TheoMaChiNhanh("");
            cbbNhanVienNhan.Properties.DataSource = dtNhanVien;
            cbbNhanVienNhan.EditValue = null;
        }
        #endregion

        #region SỰ KIỆN
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null || string.IsNullOrEmpty(cbbChiNhanh.Text)) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;

            if (dt.Rows.Count == 1 && idKho == 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
            if (idKho != 0)
            {
                cbbKho.EditValue = idKho;
            }
        }

        private void cbbLoaiPhieu_EditValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg);
            LoadUI();
        }

        private void LoadUI()
        {
            fg.Cols["SoThe_TaiSan"].Visible = false;
            fg.Cols["TenMay"].Visible = false;
            fg.Cols["SoMay"].Visible = false;
            fg.Cols["SL_TrongKho"].Visible = false;
            fg.Cols["SoLuong"].Visible = false;
            cbbChiNhanhNhan.Enabled = cbbNhanVienNhan.Enabled = cbbNhaCC.Enabled = btnChonChungLoai.Enabled = btnChonMMTB.Enabled = false;
            int iID_LoaiPhieuXuat = (int)cbbLoaiPhieu.EditValue;
            switch (iID_LoaiPhieuXuat)
            {
                case 38: /// Xuất thanh lý MMTB
                    fg.Cols["SoThe_TaiSan"].Visible = true;
                    fg.Cols["TenMay"].Visible = true;
                    fg.Cols["SoMay"].Visible = true;
                    break;
                case 39: /// Xuất trả thuê đơn vị ngoài
                case 170: /// Xuất MMTB đi sửa chữa
                case 230: /// Xuất cho đơn vị ngoài mượn
                case 281: /// Xuất chuyển đơn vị quản lý
                case 312: /// Xuất trả nhà cung cấp
                case 313: /// Xuất trả mượn đơn vị ngoài
                case 387: /// Xuất MMTB phục vụ sản xuất
                case 392: /// Xuất MMTB đi bảo hành
                    fg.Cols["SoThe_TaiSan"].Visible = true;
                    fg.Cols["TenMay"].Visible = true;
                    fg.Cols["SoMay"].Visible = true;
                    btnChonMMTB.Enabled = true;
                    break;
                case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                case 315: /// Xuất phụ tùng(VTK) đi tiêu hủy / thanh lý
                case 338: /// Xuất sử dụng PT (VTK)
                    fg.Cols["SL_TrongKho"].Visible = true;
                    fg.Cols["SoLuong"].Visible = true;
                    btnChonChungLoai.Enabled = true;
                    break;
                case 36:/// Xuất điều chuyển nội bộ
                    if (iID_DeNghiCap == 0)
                    {
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["SL_TrongKho"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                        btnChonChungLoai.Enabled = true;
                        btnChonMMTB.Enabled = true;
                    }
                    else
                    {
                        fg.Cols["SL_TrongKho"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                    }
                    break;
            }

            switch (iID_LoaiPhieuXuat)
            {
                case 36: /// Xuất điều chuyển nội bộ
                    cbbChiNhanhNhan.Enabled = cbbNhanVienNhan.Enabled = true;
                    break;
                case 38: /// Xuất thanh lý
                    cbbToTrinh.Enabled = true;
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    fg.KeyUp -= fg_KeyUp;
                    xoa1DongToolStripMenuItem.Visible = false;
                    LoadDSToTrinhThanhLy();
                    break;
                case 39: /// Xuất trả thuê đơn vị ngoài
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 170: /// Xuất MMTB đi sửa chữa
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;     
                case 230: /// Xuất cho đơn vị ngoài mượn
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 281: /// Xuất chuyển đơn vị quản lý
                    cbbChiNhanhNhan.Enabled = cbbNhanVienNhan.Enabled = true;
                    break;
                case 312: /// Xuất trả nhà cung cấp
                    layoutControlItem16.Text = "Nhà cung cấp *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 313: /// Xuất trả mượn đơn vị ngoài
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 392: /// Xuất MMTB đi bảo hành
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                    layoutControlItem16.Text = "Đơn vị ngoài *";
                    cbbNhaCC.Enabled = true;
                    break;
                case 338: /// Xuất sử dụng PT.VTK
                    fg.Cols["SoLuong"].AllowEditing = false;
                    fg.Cols["GhiChu"].AllowEditing = false;
                    fg.KeyUp -= fg_KeyUp;
                    xoa1DongToolStripMenuItem.Visible = false;
                    break;
            }
        }

        private void LoadDSToTrinhThanhLy()
        {
            var dt = new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_DanhSach_ByMaChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbToTrinh.Properties.DataSource = dt;
        }

        private void cbbChiNhanhNhan_EditValueChanged(object sender, EventArgs e)
        {
            Load_NVNhan();
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }
      
        private void dateNgayXuat_ValueChanged(object sender, EventArgs e)
        {
            if (fg.Rows.Count > 0)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    fg.SetData(i, "NgayBatDau", dateNgayXuat.Value.Date);
                    int NgayThue = (Convert.ToDateTime(fg.GetData(i, "NgayKetThuc")) -
                    Convert.ToDateTime(fg.GetData(i, "NgayBatDau"))).Days;
                    fg.SetData(i, "ThoiGianDung", NgayThue);
                }
            }
        }

        private void xoa1DongToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.RemoveItem(fg.RowSel);
            fg.SetSTT();
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            if (iID_DeNghiCap > 0)
            {
                Load_ThongTinDeNghiCap();
            }
        }

        private void cbbToTrinh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbToTrinh.EditValue == null)
            {
                fg.ClearRows(); return;
            }
            var dt = new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_SelectOne(Convert.ToInt32(cbbToTrinh.EditValue.ToString()));
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
        }
       
        #endregion

        #region LOAD CĂN CỨ

        private void Load_fg_TheoToTrinhThanhLy()
        {
            if (cbbToTrinh.EditValue != null && !string.IsNullOrEmpty(cbbToTrinh.EditValue.ToString()))
            {
                clsKho_ToTrinhThanhLy thanhly = new clsKho_ToTrinhThanhLy();
                DataTable dt = thanhly.DanhSachTheTaiSan(Convert.ToInt32(cbbToTrinh.EditValue));
                fg.SetDataSource(dt, true);
                //Grouping_fg(); 
            }

        }
        
        #endregion

        #region NHẬP CHI TIẾT
        private void btnChonChungLoai_Click(object sender, EventArgs e)
        {
            if (cbbKho.Text == "")
            {
                MessageBox.Show("Chọn kho xuất!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbKho.Focus();
                return;
            }

            KhoTaiSan.frmLuaChonTaiSan_TrongKho frmChon = new KhoTaiSan.frmLuaChonTaiSan_TrongKho();
            frmChon.idKho = Convert.ToInt32(cbbKho.EditValue);
            //DataTable dtDaco = fg.ToDataTable();
            //if (dtDaco != null && dtDaco.Rows.Count > 0)
            //{
            //    frmChon.dtDaCo = fg.ToDataTable();
            //}
            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frmChon.lstChungLoai)
                {
                    bool isExist = false;
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (item.iID_ChungLoai == fg.GetIntValue(i, "ID_ChungLoaiTS"))
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        int irow = fg.Rows.Count;
                        fg.Rows.Add();
                        fg[irow, "ID_ChungLoaiTS"] = item.iID_ChungLoai;
                        fg[irow, "TenTaiSan"] = item.sTenChungLoai;
                        fg[irow, "KyHieu"] = item;
                        fg[irow, "DonViTinh"] = item.sDVT;
                        fg[irow, "TenHangSX"] = item.tenhangSX;
                        fg[irow, "SL_TrongKho"] = item.SoLuongTon;
                        fg[irow, "SoLuong"] = item.SoLuongSD;
                        fg[irow, "GhiChu"] = item.GhiChu;
                    }
                }
                fg.SetSTT();
            }
        }
        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue.ToString() == "" || cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh xuất!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return;
            }

            frmLuaChonTaiSan frmChon = new frmLuaChonTaiSan();
            frmChon.sMaChiNhanh_TT = cbbChiNhanh.EditValue.ToString();
            int iID_LoaiPhieu = Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString());
            frmChon.iID_LoaiPhieu = iID_LoaiPhieu;
            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frmChon.lstTaiSanSelected)
                {
                    bool isExist = false;
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (item.iDTaiSan == fg.GetIntValue(i, "ID_TaiSan"))
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        int irow = fg.Rows.Count;
                        fg.Rows.Add();
                        fg[irow, "ID_TaiSan"] = item.iDTaiSan;
                        fg[irow, "ID_ChungLoaiTS"] = item.iD_ChungLoaiTS;
                        fg[irow, "TenTaiSan"] = item.sTenChungLoai;
                        fg[irow, "TenMay"] = item.sTenMay;
                        fg[irow, "SoThe_TaiSan"] = item.SoTheTaiSan;
                        fg[irow, "SoMay"] = item.sSoMay;
                        fg[irow, "KyHieu"] = item.sKyHieu;
                        fg[irow, "DonViTinh"] = item.sDVT;
                        fg[irow, "TenHangSX"] = item.sTenHangSX;
                        fg[irow, "SoLuong"] = item.iSoLuong;
                        fg[irow, "SL_TrongKho"] = item.iSL_TonKho;
                        fg[irow, "GhiChu"] = item.GhiChu;
                    }
                }
                fg.SetSTT();
            }
        }
        private void fg_TinhLaiThanhTien()
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                int idLoaiPhieu = (cbbLoaiPhieu.EditValue != null && !string.IsNullOrEmpty(cbbLoaiPhieu.EditValue.ToString())) ? Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString()) : 0;
                //if (idLoaiPhieu == (int)LOAIPHIEUXUAT.XUAT_CHO_THUE_NOI_BO)
                //{ 
                //    var ngayBatDau = Convert.ToDateTime(fg.GetData(i, "NgayBatDau"));
                //    var ngayKetThuc = Convert.ToDateTime(fg.GetData(i, "NgayKetThuc"));

                //    int NgayThue = (ngayKetThuc - ngayBatDau).Days;
                //    fg.SetData(i, "ThoiGianDung", NgayThue);

                //    double ThangThue = 0.0;
                //    double ThangThueTT = 0.0;
                //    if (ngayBatDau.Date != ngayKetThuc.Date)
                //    {
                //        ThangThueTT = TinhSoThang(ngayBatDau, ngayKetThuc);
                //        ThangThue = TinhSoThangLamTron(ngayBatDau, ngayKetThuc);
                //    } 

                //    decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                //    decimal dDonGia = fg.GetDecimalValue(i, "DonGia"); 
                //    decimal dThanhTienThueMuon = dSoLuong * (decimal)ThangThueTT * dDonGia;
                //    fg.SetData(i, "ThanhTien", dThanhTienThueMuon);
                //} 
            }
        }
        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            int iID_LoaiPhieu = Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString());
            switch (iID_LoaiPhieu)
            {
                case 36:
                case 314:
                case 315:
                    if (fg.GetDataDisplay(e.Row, "ID_TaiSan") == "")
                    {
                        int iID_SoLuong = fg.GetIntValue(e.Row, "SoLuong");
                        int iSL_TrongKho = fg.GetIntValue(e.Row, "SL_TrongKho");
                        if (iID_SoLuong <= 0)
                        {
                            MessageBox.Show("Số lượng xuất <= 0!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            fg.SetData(e.Row, "SoLuong", 1);
                        }

                        if (iID_SoLuong > iSL_TrongKho)
                        {
                            MessageBox.Show("Số lượng xuất > số lượng trong kho!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            fg.SetData(e.Row, "SoLuong", iSL_TrongKho);
                        }
                    }
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region BUTTON
        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.EditValue.ToString()))
            {
                MessageBox.Show("Chọn chi nhánh xuất!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cbbKho.EditValue.ToString()))
            {
                MessageBox.Show("Chọn kho xuất!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbKho.Focus();
                return false;
            }

            if (cbbLoaiPhieu.EditValue == null || cbbLoaiPhieu.EditValue.ToString() == "")
            {
                MessageBox.Show("Chọn loại phiếu xuất!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbLoaiPhieu.Focus();
                return false;
            }

            #region THEO LOẠI PHIẾU XUẤT

            int iID_LoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString());
            switch (iID_LoaiPhieuXuat)
            {
                case 38: /// Xuất thanh lý MMTB
                    if (cbbToTrinh.EditValue == null)
                    {
                        MessageBox.Show("Chọn tờ trình thanh lý!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbToTrinh.Focus();
                        return false;
                    }

                    if (cbbNhaCC.EditValue == null)
                    {
                        MessageBox.Show("Chọn đơn vị thanh lý!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbNhaCC.Focus();
                        return false;
                    }
                    break;
                case 39: /// Xuất trả thuê đơn vị ngoài
                case 170: /// Xuất MMTB đi sửa chữa
                case 230: /// Xuất cho đơn vị ngoài mượn
                case 312: /// Xuất trả nhà cung cấp
                case 313: /// Xuất trả mượn đơn vị ngoài
                case 392: /// Xuất MMTB đi bảo hành
                case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                    if (cbbNhaCC.EditValue == null || cbbNhaCC.EditValue.ToString() == "")
                    {
                        MessageBox.Show("Chọn đơn vị ngoài!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbNhaCC.Focus();
                        return false;
                    }
                    break;
                case 36: /// Xuất điều chuyển nội bộ
                case 281: /// Xuất chuyển đơn vị quản lý
                    if (cbbChiNhanhNhan.EditValue == null || cbbChiNhanhNhan.EditValue.ToString() == "")
                    {
                        MessageBox.Show("Chọn chi nhánh nhận!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbChiNhanhNhan.Focus();
                        return false;
                    }
                    if (cbbNhanVienNhan.EditValue == null || cbbNhanVienNhan.EditValue.ToString() == "")
                    {
                        MessageBox.Show("Chọn nhân viên nhận!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbNhanVienNhan.Focus();
                        return false;
                    }
                    break;
            }

            #endregion

            if (fg.Rows.Count <= 1)
            {
                MessageBox.Show("Danh sách chủng loại/Tài sản trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            switch (iID_LoaiPhieuXuat)
            {
                case 36:
                case 314:
                case 315:
                case 338:
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode) continue;
                        
                        int iSL_TonKho = fg.GetIntValue(i, "SL_TrongKho");
                        int iSL_Xuat = fg.GetIntValue(i, "SoLuong");
                        
                        if (iSL_Xuat <= 0 && fg.GetDataDisplay(i, "ID_TaiSan") == "")
                        {
                            MessageBox.Show("Số lượng xuất <= 0 tại dòng " + fg.GetIntValue(i, "STT"), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        if (iSL_TonKho < iSL_Xuat && fg.GetDataDisplay(i, "ID_TaiSan") == "")
                        {
                            MessageBox.Show("Số lượng xuất > số lượng tồn kho tại dòng " + fg.GetIntValue(i, "STT"), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    break;
            }
            return true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingSaving();
        }

        private void HandlingSaving()
        {
            
            if (!ValidateData())
            {
                return;
            }

            #region Get thông tin phiếu xuất
            clsKho_PhieuXuat kho = new clsKho_PhieuXuat();
            int iID_KhoXuat = Convert.ToInt32(cbbKho.EditValue);
            int iID_LoaiPhieuXuat = Convert.ToInt32(cbbLoaiPhieu.EditValue);
            DateTime daNgayXuat = Convert.ToDateTime(dateNgayXuat.Text);
            string sLyDo = txtLyDo.Text.Trim();
            string sNguoiTao = GlobalModuls.Global.glbUName;
            string sNguoiSua = GlobalModuls.Global.glbUName;

            string sMaChiNhanh_Nhan = "";
            string sNhanVien_Nhan = "";
            int iID_DonViNgoai = 0;
            int iID_ToTrinh = 0;

            switch (iID_LoaiPhieuXuat)
            {
                case 38:
                    iID_ToTrinh = Convert.ToInt32(cbbToTrinh.EditValue.ToString());
                    break;
                case 39: /// Xuất trả thuê đơn vị ngoài
                case 170: /// Xuất MMTB đi sửa chữa
                case 230: /// Xuất cho đơn vị ngoài mượn
                case 312: /// Xuất trả nhà cung cấp
                case 313: /// Xuất trả mượn đơn vị ngoài
                case 392: /// Xuất MMTB đi bảo hành
                case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                    iID_DonViNgoai = Convert.ToInt32(cbbNhaCC.EditValue);
                    break;
                case 36: /// Xuất điều chuyển nội bộ
                case 281: /// Xuất chuyển đơn vị quản lý
                    sMaChiNhanh_Nhan = cbbChiNhanhNhan.EditValue.ToString();
                    sNhanVien_Nhan = cbbNhanVienNhan.EditValue.ToString();
                    break;
            }

            /// Define Kho_PhieuXuat_ChiTiet
            DataTable dtPhieuXuatCT = new DataTable();
            dtPhieuXuatCT.Columns.Add("ID", typeof(int));
            dtPhieuXuatCT.Columns.Add("ID_PhieuXuat", typeof(int));
            dtPhieuXuatCT.Columns.Add("ID_ChungLoaiTS", typeof(int));
            dtPhieuXuatCT.Columns.Add("SoLuong", typeof(int));
            dtPhieuXuatCT.Columns.Add("GhiChu", typeof(string));

            #endregion

            #region Thêm mới
            if (!isUpdate)
            { /// xử lý thêm mới phiếu
                try
                {
                    #region Insert phiếu xuất

                    DataTable dtPhieuXuat = kho.PhieuXuat_Insert(iID_KhoXuat, iID_LoaiPhieuXuat, daNgayXuat
                                                                                    , sMaChiNhanh_Nhan, sNhanVien_Nhan, iID_DonViNgoai
                                                                                    , sLyDo, sNguoiTao, iID_ToTrinh, iID_DeNghiCap);

                    #endregion

                    #region Insert phiếu xuất: chi tiết + tài sản
                    int iID_PhieuXuat = Convert.ToInt32(dtPhieuXuat.Rows[0]["New_ID"].ToString());
                    switch (iID_LoaiPhieuXuat)
                    {
                        case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                        case 315: /// Xuất phụ tùng(VTK) đi tiêu hủy / thanh lý
                        case 338: /// Xuất sử dụng PT (VTK)
                            // insert dt phiếu xuất chi tiết
                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                            {
                                int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                                int iSoLuong = fg.GetIntValue(i, "SoLuong");
                                string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                dtPhieuXuatCT.Rows.Add(0, iID_PhieuXuat, iID_ChungLoaiTS, iSoLuong, sGhiChu);
                            }

                            //insert phiếu xuất chi tiết
                            kho.PhieuXuat_ChiTiet_Insert(dtPhieuXuatCT);
                            break;
                        case 36: /// Xuất điều chuyển nội bộ
                        case 38: /// Xuất thanh lý MMTB
                        case 39: /// Xuất trả thuê đơn vị ngoài
                        case 170: /// Xuất MMTB đi sửa chữa
                        case 230: /// Xuất cho đơn vị ngoài mượn
                        case 281: /// Xuất cho đơn vị ngoài mượn
                        case 312: /// Xuất trả nhà cung cấp
                        case 313: /// Xuất trả mượn đơn vị ngoài
                        case 387: /// Xuất MMTB phục vụ sản xuất
                        case 392: /// Xuất MMTB đi bảo hành
                            var listChungLoai = new Dictionary<int, int>();
                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                            {
                                if (fg.GetDataDisplay(i, "ID_TaiSan") == "")
                                {
                                    listChungLoai.Add(fg.GetIntValue(i, "ID_ChungLoaiTS"), fg.GetIntValue(i, "SoLuong"));
                                }
                                else
                                {
                                    int iSL = 0;
                                    for (int x = fg.Rows.Fixed; x < fg.Rows.Count; x++)
                                    {
                                        if (fg.GetDataDisplay(i, "ID_ChungLoaiTS") == fg.GetDataDisplay(x, "ID_ChungLoaiTS")) iSL++;
                                    }
                                    listChungLoai.Add(fg.GetIntValue(i, "ID_ChungLoaiTS"), iSL);
                                }
                            }


                            /// duyệt lstIDCL -> insert row -> new id PN chitiet
                            /// lấy ra listID_TaiSan có cùng idchungloai -> insert pn tài sản
                            /// 
                            foreach (var item in listChungLoai)
                            {
                                // insert PX chi tiết => ID_PhieuNhapCT
                                var dtPXCT = kho.PhieuXuat_ChiTiet_Insert(iID_PhieuXuat, item.Key, item.Value, "");
                                int iID_PhieuXuatCT = Convert.ToInt32(dtPXCT.Rows[0]["New_ID"].ToString());

                                // insert PX tài sản
                                /// Define Kho_PhieuXuat_TaiSan
                                DataTable dtPhieuXuatTS = new DataTable();
                                dtPhieuXuatTS.Columns.Add("ID_PhieuXuatCT", typeof(int));
                                dtPhieuXuatTS.Columns.Add("ID_TaiSan", typeof(int));
                                dtPhieuXuatTS.Columns.Add("GhiChu", typeof(string));

                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    if (item.Key == fg.GetIntValue(i, "ID_ChungLoaiTS") && fg.GetDataDisplay(i, "ID_TaiSan") != "")
                                    {
                                        int _iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                        string _sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                        dtPhieuXuatTS.Rows.Add(iID_PhieuXuatCT, _iID_TaiSan, _sGhiChu);
                                    }
                                }

                                if(dtPhieuXuatTS.Rows.Count > 0) kho.PhieuXuat_TaiSan_Insert(dtPhieuXuatTS);
                            }
                            break;
                    }

                    #endregion

                    new Alert().ShowSuccess("Tạo phiếu xuất thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch
                {
                    new Alert().ShowError("Đã xảy ra lỗi!");
                }
            }
            #endregion

            #region Cập nhật
            else /// Xử lý cập nhật phiếu
            {
                try
                {
                    #region Cập nhật phiếu xuất

                    DataTable dtPhieuXuat = kho.Kho_PhieuXuat_CapNhat(iID_PhieuXuat, daNgayXuat
                                                                    , sMaChiNhanh_Nhan, sNhanVien_Nhan, iID_DonViNgoai
                                                                    , sLyDo, sNguoiSua);

                    #endregion

                    #region Cập nhật phiếu xuất: chi tiết + tài sản
                    switch (iID_LoaiPhieuXuat)
                    {
                        case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                        case 315: /// Xuất phụ tùng(VTK) đi tiêu hủy / thanh lý
                        case 338: /// Xuất sử dụng PT (VTK)
                            // cập nhật dt phiếu xuất chi tiết
                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                            {
                                if (fg.Rows[i].IsNode) continue;
                                int iID_PhieuXuatCT = fg.GetIntValue(i, "ID");
                                int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                                int iSoLuong = fg.GetIntValue(i, "SoLuong");
                                string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                dtPhieuXuatCT.Rows.Add(iID_PhieuXuatCT, iID_PhieuXuat, iID_ChungLoaiTS, iSoLuong, sGhiChu);
                            }
                            kho.PhieuXuat_ChiTiet_Update(iID_PhieuXuat, dtPhieuXuatCT);
                            break;
                        case 36: /// Xuất điều chuyển nội bộ
                        case 38: /// Xuất thanh lý MMTB
                        case 39: /// Xuất trả thuê đơn vị ngoài
                        case 170: /// Xuất MMTB đi sửa chữa
                        case 230: /// Xuất cho đơn vị ngoài mượn
                        case 281: /// Xuất cho đơn vị ngoài mượn
                        case 312: /// Xuất trả nhà cung cấp
                        case 313: /// Xuất trả mượn đơn vị ngoài
                        case 387: /// Xuất MMTB phục vụ sản xuất
                        case 392: /// Xuất MMTB đi bảo hành
                            //Phiếu nhập CT: xóa list cũ
                            kho.PhieuXuat_ChiTiet_Delete(iID_PhieuXuat);

                            var listChungLoai = new Dictionary<int, int>();
                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                            {
                                if (fg.GetDataDisplay(i, "ID_TaiSan") == "")
                                {
                                    listChungLoai.Add(fg.GetIntValue(i, "ID_ChungLoaiTS"), fg.GetIntValue(i, "SoLuong"));
                                }
                                else
                                {
                                    int iSL = 0;
                                    for (int x = fg.Rows.Fixed; x < fg.Rows.Count; x++)
                                    {
                                        if (fg.GetDataDisplay(i, "ID_ChungLoaiTS") == fg.GetDataDisplay(x, "ID_ChungLoaiTS")) iSL++;
                                    }
                                    listChungLoai.Add(fg.GetIntValue(i, "ID_ChungLoaiTS"), iSL);
                                }
                            }


                            /// duyệt lstIDCL -> insert row -> new id PN chitiet
                            /// lấy ra listID_TaiSan có cùng idchungloai -> insert pn tài sản
                            /// 
                            foreach (var item in listChungLoai)
                            {
                                // insert PX chi tiết => ID_PhieuNhapCT
                                var dtPXCT = kho.PhieuXuat_ChiTiet_Insert(iID_PhieuXuat, item.Key, item.Value, "");
                                int iID_PhieuXuatCT = Convert.ToInt32(dtPXCT.Rows[0]["New_ID"].ToString());

                                // insert PX tài sản
                                /// Define Kho_PhieuXuat_TaiSan
                                DataTable dtPhieuXuatTS = new DataTable();
                                dtPhieuXuatTS.Columns.Add("ID_PhieuXuatCT", typeof(int));
                                dtPhieuXuatTS.Columns.Add("ID_TaiSan", typeof(int));
                                dtPhieuXuatTS.Columns.Add("GhiChu", typeof(string));

                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    if (item.Key == fg.GetIntValue(i, "ID_ChungLoaiTS") && fg.GetDataDisplay(i, "ID_TaiSan") != "")
                                    {
                                        int _iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                        string _sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                        dtPhieuXuatTS.Rows.Add(iID_PhieuXuatCT, _iID_TaiSan, _sGhiChu);
                                    }
                                }

                                if(dtPhieuXuatTS.Rows.Count > 0) kho.PhieuXuat_TaiSan_Insert(dtPhieuXuatTS);
                            }
                            break;
                    }

                    #endregion

                    new Alert().ShowSuccess("Tạo phiếu xuất thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch
                {
                    new Alert().ShowError("Đã xảy ra lỗi!");
                }

            }
            #endregion
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region FUNC HELPER
        private double TinhSoThang(DateTime startDate, DateTime endDate)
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
        private double TinhSoThangLamTron(DateTime startDate, DateTime endDate)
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

    }
    
}
