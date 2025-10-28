using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_SYSDB;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.DonHang.ToTrinh;
using TNG_TaiSan.DanhMuc;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmNhapKhoChiTiet_v2 : Form
    {
        public bool bIsUpdate = false;
        private bool bIsKoQuaDonHang = false;
        public string sMaChiNhanh = "";
        public int iID_PN = 0;
        public int idKho = 0;
        public int idLoaiPhieu = 0;
        private int iFirstIDTinhTrang = 0;
        private List<int> listIDTaiSan = new List<int>();
        DataTable dtDonHang = new DataTable();

        #region LOAD FORM
        public frmNhapKhoChiTiet_v2()
        {
            InitializeComponent();
            fg.AutoSizeRows();
        }

        private void frmNhapKhoChiTiet_Load(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_cbbChiNhanh();
            Load_cbbLoaiPhieu();
            Load_cbbNhaCC();
            
            //lblHuongDan.Text = "1.Mời bạn chọn Chi nhánh --> 2.Loại phiếu nhập --> 3.Loại tài sản !!!";
            LoadDataMap_ChatLuong();

            if (bIsUpdate)
            {
                cbbDonDatHang.Enabled = false;
                cbbLoaiPhieu.Enabled = false;
                cbbChiNhanh.Enabled = false;
                cbbKho.Enabled = true;
                LoadPhieuNhap();
            }

            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region LOAD Combobox
        private void Load_cbbNhaCC()
        {
            //nha cung cap
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            DataTable dtncc = ncc.DanhSach();
            cbbDonViChoMuon.Properties.DataSource = dtncc;
        }

        private void Load_cbbLoaiPhieu()
        {
            //Load loại phiếu 
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuNhap");
            cbbLoaiPhieu.Properties.DataSource = dtLoaiPN;
            cbbLoaiPhieu.Tag = 0;
            cbbLoaiPhieu.Tag = 1;
            cbbLoaiPhieu.EditValue = idLoaiPhieu;
        }

        private void Load_cbbChiNhanh()
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            cbbChiNhanh.Properties.DataSource = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = sMaChiNhanh;
        }

        private void LoadPhieuNhap()
        {
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.PhieuNhap_Select_One(iID_PN);
            if (dt.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = sMaChiNhanh;
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
                cbbLoaiPhieu.EditValue = dt.Rows[0]["iddmLoaiPhieuNhap"];
                txtSoPhieuNhap.Text = Convert.ToString(dt.Rows[0]["SoPhieuNhap"]);
                dtpTuNgay.Value = Convert.ToDateTime(dt.Rows[0]["NgayNhap"]);
                txtNoiDung.Text = dt.Rows[0]["NoiDung"].ToString();

                dtDonHang.Columns.Add("ID_DonDatHang", typeof(int));
                dtDonHang.Columns.Add("So_DonDatHang", typeof(string));
                dtDonHang.Columns.Add("TenDonHang", typeof(string));
                dtDonHang.Columns.Add("NgayDatHang", typeof(string));
                var iID_DonHang = dt.Rows[0]["ID_DonDatHang"];

                //bIsKoQuaDonHang = !(iID_DonHang != "" && Convert.ToInt32(iID_DonHang) != 0) || (iID_DonHang == "");
                //if ((int)cbbLoaiPhieu.EditValue == 40 || (int)cbbLoaiPhieu.EditValue == 41) KoQuaDonHang(bIsKoQuaDonHang);
                //if (!bIsKoQuaDonHang)
                //{
                //    DataRow row = dtDonHang.NewRow();
                //    row["ID_DonDatHang"] = Convert.ToInt32(dt.Rows[0]["ID_DonDatHang"]); // giữ đúng kiểu int
                //    row["So_DonDatHang"] = dt.Rows[0]["So_DonDatHang"].ToString();        // đúng kiểu string
                //    row["TenDonHang"] = ""; // nếu bạn chưa có dữ liệu
                //    row["NgayDatHang"] = ""; // nếu bạn chưa có dữ liệu
                //    dtDonHang.Rows.InsertAt(row, 0);
                //    cbbDonDatHang.EditValue = dt.Rows[0]["ID_DonDatHang"];
                //}

                cbbDonViChoMuon.EditValue = dt.Rows[0]["ID_NhaCC"];
                txtSoHoaDon.Text = Convert.ToString(dt.Rows[0]["SoHoaDon"]);

                // load chi tiết phiếu nhập
                switch ((int)cbbLoaiPhieu.EditValue) {
                    case 43:
                    case 309:
                    case 319:
                    case 388:
                    case 282:
                        DataTable dtChiTietTS = kho.PhieuNhap_TaiSan_WID_PhieuNhap(iID_PN);
                        fg.SetDataSource(dtChiTietTS, true);
                        break;
                    default:
                        DataTable dtChiTiet = kho.Select_WID_PhieuNhap(iID_PN);
                        fg.SetDataSource(dtChiTiet, true);
                        fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai", 3);
                        break;
                }
                
            }
        }

        private void Load_cbbKho()
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            if (dt.Rows.Count == 1)
            {
                if (idKho > 0)
                {
                    cbbKho.EditValue = idKho;
                }
                else
                {
                    cbbKho.EditValue = dt.Rows[dt.Rows.Count - 1]["ID_DMKhoTS"];
                }
            }
        }
        #endregion

        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg);
            Load_cbbKho();
            LoadDonDatHang();
            
        }
        private void cbbLoaiPhieu_EditValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg);
            LoadGiaoDien();
        }
        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            LoadDonDatHang();
        }
        
        #endregion

        #region LOAD GIAO DIỆN TỪNG LOẠI PHIẾU
        private void LoadGiaoDien()
        {
            cbbDonViChoMuon.Enabled = false;
            cbbDonDatHang.Enabled = false;
            txtSoHoaDon.Enabled = false;
            //
            btnChonChungLoai.Enabled = false;
            btnChonTaiSan.Enabled = false;
            //
            fg.Cols["SL_DonHang"].Visible = false;
            fg.Cols["SL_DaNhap"].Visible = false;
            fg.Cols["SoLuong"].Visible = false;
            fg.Cols["ID_TinhTrang"].Visible = false;
            fg.Cols["TenMay"].Visible = false;
            fg.Cols["SoMay"].Visible = false;
            fg.Cols["TenHangSX"].Visible = false;
            fg.Cols["ThueTuNgay"].Visible = false;
            fg.Cols["ThueDenNgay"].Visible = false;
            fg.Cols["ThoiGianThue"].Visible = false;
            fg.Cols["DonGia"].Visible = false;
            fg.Cols["ThanhTien"].Visible = false;
            fg.Cols["TenLoai"].Visible = false;
            fg.Cols["SoThe_TaiSan"].Visible = false;
            //
            if (cbbLoaiPhieu.EditValue == null)
            {
                return;
            }
            switch ((int)cbbLoaiPhieu.EditValue)
            {
                case 40: // Mua mới tài sản
                    {
                        //
                        cbbDonDatHang.Enabled = true;
                        txtSoHoaDon.Enabled = true;
                        //
                        btnChonChungLoai.Enabled = true;
                        //
                        fg.Cols["SL_DonHang"].Visible = true;
                        fg.Cols["SL_DaNhap"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["DonGia"].Visible = true;
                        fg.Cols["ThanhTien"].Visible = true;
                        layoutControlItem12.Text = "Nhà cung cấp *";
                        LoadDonDatHang();
                        lblHuongDan.Text = "1.Chọn chi nhánh --> 2.Chọn kho nhập --> 3.Chọn loại phiếu nhập --> 4.Chọn đơn đặt hàng (hoặc chọn chủng loại không theo đơn hàng) !!!";
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.Cols["SoLuong"].AllowEditing = false;
                        }
                        break;
                    }
                case 41: //  Nhập thuê đơn vị ngoài
                    {
                        //
                        cbbDonDatHang.Enabled = true;
                        txtSoHoaDon.Enabled = true;
                        //
                        btnChonChungLoai.Enabled = true;
                        //
                        fg.Cols["SL_DonHang"].Visible = true;
                        fg.Cols["SL_DaNhap"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["DonGia"].Visible = true;
                        fg.Cols["ThanhTien"].Visible = true;
                        fg.Cols["ThueTuNgay"].Visible = true;
                        fg.Cols["ThueDenNgay"].Visible = true;
                        fg.Cols["ThoiGianThue"].Visible = true;
                        layoutControlItem12.Text = "Nhà cung cấp *";
                        LoadDonDatHang();
                        lblHuongDan.Text = "1.Chọn chi nhánh --> 2.Chọn kho nhập --> 3.Chọn loại phiếu nhập --> 4.Chọn đơn đặt hàng (hoặc chọn chủng loại không theo đơn hàng) !!!";
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.Cols["SoLuong"].AllowEditing = false;
                        }
                        break;
                    }
                case 42: //  Nhập mượn đơn vị ngoài
                    {
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                        cbbDonViChoMuon.Enabled = true;
                        btnChonChungLoai.Enabled = true;
                        layoutControlItem12.Text = "Đơn vị ngoài *";
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho nhập --> 3.Chọn loại phiếu nhập --> 4.Chọn chủng loại --> 5.Điền số Lượng!!!";
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.Cols["SoLuong"].AllowEditing = false;
                        }
                        break;
                    }
                case 43: //  Đơn vị ngoài hoàn trả thiết bị
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        cbbDonViChoMuon.Enabled = true;
                        btnChonTaiSan.Enabled = true;
                        layoutControlItem12.Text = "Đơn vị ngoài *";
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho nhập --> 3.Chọn loại phiếu nhập --> 4.Chọn MMTB";
                        break;
                    }
                case 44: //  Điều chuyển nội bộ
                    {
                        fg.Cols["SoLuong"].Visible = true;
                        fg.Cols["SoLuong"].AllowEditing = false;
                        lblHuongDan.Text = "Tự đông tạo phiếu nhập này khi phiếu xuất điều chuyển nội bộ được duyệt!";
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.KeyUp -= fg_KeyUp;
                        }
                        xoá1DòngToolStripMenuItem.Text = "Xóa MMTB";
                        break;
                    }
                case 282: //  Nhập chuyển đơn vị quản lý
                    {
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.KeyUp -= fg_KeyUp;
                        }
                        xoá1DòngToolStripMenuItem.Text = "Xóa MMTB";
                        lblHuongDan.Text = "Tự đông tạo phiếu nhập này khi phiếu xuất chuyển đơn vị quản lý được duyệt!";
                        break;
                    }
                case 186: //  Nhập thiết bị chế tạo
                    {
                        btnChonChungLoai.Enabled = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["SoLuong"].Visible = true;
                        layoutControlItem12.Text = "Nhà cung cấp";
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho nhập --> 3.Chọn loại phiếu nhập --> 4.Chọn chủng loại --> 5.Điền số Lượng!!!";
                        if (bIsUpdate)
                        {
                            xoá1DòngToolStripMenuItem.Visible = false;
                            fg.Cols["SoLuong"].AllowEditing = false;
                        }
                        break;
                    }
                
                case 309: //  Nhập MMTB sau sửa chữa
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        layoutControlItem12.Text = "ĐVN sửa *";
                        cbbDonViChoMuon.Enabled = true;
                        btnChonTaiSan.Enabled = true;
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho --> 3.Chọn loại phiếu nhập  -->  4.Chọn nhà cung cấp !!!";
                        break;
                    }
                case 319: //  Nhập MMTB sau bảo hành
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        cbbDonViChoMuon.Enabled = true;
                        layoutControlItem12.Text = "ĐVN bảo hành *";
                        btnChonTaiSan.Enabled = true;
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho --> 3.Chọn loại phiếu nhập  -->  4.Chọn nhà cung cấp !!!";
                        break;
                    }
                case 320: //  Nhập linh kiện sau sửa chữa/bảo hành
                    {
                        cbbDonViChoMuon.Enabled = true;
                        fg.Cols["SoLuong"].Visible = true;
                        layoutControlItem12.Text = "ĐVN bảo hành *";
                        btnChonChungLoai.Enabled = true;
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho --> 3.Chọn loại phiếu nhập  -->  4.Chọn nhà cung cấp !!!";
                        break;
                    }

                case 381: //  Nhập lại PT/VTK sau sản xuất
                    {
                        fg.Cols["SoLuong"].Visible = true;
                        btnChonChungLoai.Enabled = true;
                        layoutControlItem12.Text = "Nhà cung cấp";
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho --> 3.Chọn loại phiếu nhập  -->  4.Chọn nhà cung cấp --> 5.Điền số lượng";
                        break;
                    }
                case 388: //  Nhập lại MMTB sau sản xuất
                    {
                        fg.Cols["SoThe_TaiSan"].Visible = true;
                        fg.Cols["SoMay"].Visible = true;
                        fg.Cols["TenMay"].Visible = true;
                        fg.Cols["TenHangSX"].Visible = true;
                        fg.Cols["ID_TinhTrang"].Visible = true;
                        layoutControlItem12.Text = "Nhà cung cấp";
                        btnChonTaiSan.Enabled = true;
                        lblHuongDan.Text = "1.Chọn Chi nhánh --> 2.Chọn kho --> 3.Chọn loại phiếu nhập  -->  4.Chọn MMTB --> 5.Điền tình trạng từng MMTB";
                        break;
                    }
            }
        }
        #endregion

        #region LOAD DATA NHẬP LIỆU
        private void LoadDonDatHang()
        {
            cbbDonDatHang.Properties.DataSource = null;
            cbbDonDatHang.EditValue = null;
            if (cbbChiNhanh.EditValue == null || cbbLoaiPhieu.EditValue == null)
            {
                return;
            }
            clsDonDatHang clsDH = new clsDonDatHang();
            DataTable dtfull = new DataTable();
            if (bIsUpdate)
            {
                cbbDonDatHang.Properties.DataSource = dtDonHang;
                return;
            }
            //mua MMTB  , mua PT(VTK) 
            if (Convert.ToInt32(cbbLoaiPhieu.EditValue) == 40 || Convert.ToInt32(cbbLoaiPhieu.EditValue) == 324)
            {
                dtfull = clsDH.DonDatHang_CanTaoPhieuNhap(cbbChiNhanh.EditValue.ToString(), 13, 0); /// store xử lý: lấy ra được loại đơn hàng: 13, 395
                cbbDonDatHang.Properties.DataSource = dtfull;
            }
            //thue MMTB
            if (Convert.ToInt32(cbbLoaiPhieu.EditValue) == 41)
            {
                dtfull = clsDH.DonDatHang_CanTaoPhieuNhap(cbbChiNhanh.EditValue.ToString(), 14, 0);
                cbbDonDatHang.Properties.DataSource = dtfull;
            }
        }
        
        private void Loadfg_TheoID_DonHang()
        {
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = new DataTable();
            // mua mới tài sản (MMTB, PT.VTk),  thuê MMTB 
            if (Convert.ToInt32(cbbLoaiPhieu.EditValue) == 40 || Convert.ToInt32(cbbLoaiPhieu.EditValue) == 41)
            {
                //dt = kho.DonDatHang_ChiTietDonDatHang(Convert.ToInt32(cbbDonDatHang.EditValue));
                clsListNhap clsLst = new clsListNhap();
                int donDatHang = (cbbDonDatHang.EditValue != null && !string.IsNullOrEmpty(cbbDonDatHang.EditValue.ToString())) ? Convert.ToInt32(cbbDonDatHang.EditValue) : 0;
                dt = clsLst.GetListNhap_WID_DonDatHang(donDatHang, Convert.ToString(cbbChiNhanh.EditValue));
                /// chọn đơn hàng --> tự động chọn nhà cung cấp theo đơn hàng 
                clsDonDatHang cls = new clsDonDatHang();
                DataTable dtNCC = cls.DonDatHang_SelectOne(donDatHang);
                if (dtNCC.Rows.Count > 0)
                {
                    int idNhaCungCap = Convert.ToInt32(dtNCC.Rows[0]["ID_NhaCC"]);
                    cbbDonViChoMuon.EditValue = idNhaCungCap;
                    txtSoHoaDon.Enabled = true;
                }
            }
            fg.SetDataSource(dt, true);
            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai", 3);

            // Tạo CellStyle chỉ một lần
            CellStyle infoStyle = fg.Styles.Add("HighlightStyle");
            infoStyle.BackColor = SystemColors.Info; 

            // load tình trạng: tốt
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                fg.SetData(i, "ID_TinhTrang", iFirstIDTinhTrang);

                fg.SetCellStyle(i, fg.Cols["SoLuong"].Index, infoStyle);
                fg.SetCellStyle(i, fg.Cols["DonGia"].Index, infoStyle);
                fg.SetCellStyle(i, fg.Cols["ID_TinhTrang"].Index, infoStyle);
                fg.SetCellStyle(i, fg.Cols["GhiChu"].Index, infoStyle);
            }
            fg.AutoSizeRows();
            //xoá1DòngToolStripMenuItem.Visible = false;
        }
        
        private void LoadDataMap_ChatLuong()
        {
            var dt = new clsDanhMucChung().DanhSachTheoNhom("TaiSan_TinhTrang");
            iFirstIDTinhTrang = Convert.ToInt32(dt.Rows[0]["ID"]);
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_TinhTrang", dt, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }
        private void LoadDataMap_NhaCungCap()
        {
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
            DataTable dt = cls.GetAll(0);
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_DonViNgoai", dt, "ID_NhaCC", "TenDayDu", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }
        #endregion

        #region NHẬP CHI TIẾT
        private void btnChonChungLoaiKoDonHang_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Hãy chọn chi nhánh");
                cbbChiNhanh.Focus();
                return;
            }
            frmChonChungLoai frmluaChon = new frmChonChungLoai();
            frmluaChon.iID_LoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieu.EditValue);
            DataTable dtDaco = fg.ToDataTable();
            if (dtDaco != null && dtDaco.Rows.Count > 0)
            {
                frmluaChon.dtDaCo = fg.ToDataTable();
            }

            if (frmluaChon.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frmluaChon.lst)
                {
                    int irow = fg.Rows.Count;
                    fg.Rows.Add();
                    fg[irow, "ID_ChungLoaiTS"] = item.iID_ChungLoai;
                    fg[irow, "TenTaiSan"] = item.sTenChungLoai;
                    fg[irow, "KyHieu"] = item.sKyHieu;
                    fg[irow, "DonViTinh"] = item.sDVT;
                    fg[irow, "TenHangSX"] = item.tenhangSX;
                    fg[irow, "SoLuong"] = 1;
                    fg[irow, "DonGia"] = 0;
                    fg[irow, "ThanhTien"] = 0;
                }
                fg.SetSTT();
                KoQuaDonHang(true);
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                fg.SetData(i, "ID_TinhTrang", iFirstIDTinhTrang);
            }
            fg_TinhThanhTien();
        }
        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.EditValue.ToString()))
            {
                MessageBox.Show("Chọn chi nhánh!!!", "Yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(cbbLoaiPhieu.EditValue.ToString()))
            {
                MessageBox.Show("Chọn loại phiếu!!!", "Yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            frmLuaChonTaiSan frm = new frmLuaChonTaiSan();
            frm.sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            frm.iID_LoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieu.EditValue);
            frm.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            listIDTaiSan.Clear();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                listIDTaiSan.Add(fg.GetIntValue(i, "ID_TaiSan"));
            }
            frm.lstIDTS.AddRange(listIDTaiSan);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ///

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    DataRow dRow = frm.dtChon.NewRow();
                    dRow["ID_TaiSan"] = fg.GetIntValue(i, "ID_TaiSan");
                    dRow["ID_ChungLoaiTS"] = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    dRow["SoThe_TaiSan"] = fg.GetDataDisplay(i, "SoThe_TaiSan");
                    dRow["TenTaiSan"] = fg.GetDataDisplay(i, "TenTaiSan");
                    dRow["TenMay"] = fg.GetDataDisplay(i, "TenMay");
                    dRow["KyHieu"] = fg.GetDataDisplay(i, "KyHieu");
                    dRow["TenHangSX"] = fg.GetDataDisplay(i, "TenHangSX");
                    dRow["DonViTinh"] = fg.GetDataDisplay(i, "DonViTinh");
                    dRow["SoMay"] = fg.GetDataDisplay(i, "SoMay");
                    dRow["ID_TinhTrang"] = fg.GetIntValue(i, "ID_TinhTrang");
                    dRow["GhiChu"] = fg.GetDataDisplay(i, "GhiChu");
                    frm.dtChon.Rows.Add(dRow);
                }

                ///
                DataTable dtSorted = frm.dtChon.AsEnumerable()
                                    .OrderBy(row => row.Field<int>("ID_ChungLoaiTS"))
                                    .CopyToDataTable();
                fg.SetDataSource(dtSorted, true);
                fg.AutoSizeRows();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Hãy chọn thiết bị cần xóa khỏi danh sách.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn chắc chắn muốn xóa thiết bị này khỏi danh sách?", "Thông báo:", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                fg.RemoveItem(fg.Row);
            }
        }
        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listIDTaiSan.RemoveAll(item => item == fg.GetIntValue(fg.RowSel, "ID_TaiSan"));
            fg.RemoveItem(fg.RowSel);
            fg.SetSTT();
        }
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
           
        }
        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            try
            {
                // mua mới MMTB, mua mới PT(VTK), thuê MMTB
                if ((int)cbbLoaiPhieu.EditValue == 40 || (int)cbbLoaiPhieu.EditValue == 41)
                {
                    if (bIsKoQuaDonHang)
                    {
                        decimal dDonGia = fg.GetDecimalValue(e.Row, "DonGia");
                        decimal dSLNhap = fg.GetDecimalValue(e.Row, "SoLuong");
                        fg.SetData(e.Row, "ThanhTien", dDonGia * dSLNhap);
                        return;
                    }
                    else
                    {
                        decimal TongTheoDonHang = fg.GetDecimalValue(e.Row, "SL_DonHang");
                        decimal TongDaNhap = fg.GetDecimalValue(e.Row, "SL_DaNhap") + fg.GetDecimalValue(e.Row, "SoLuong");
                        if (TongDaNhap > TongTheoDonHang)
                        {
                            MessageBox.Show("Số lượng nhập vượt mức cho phép!!!", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            fg.SetData(e.Row, "SoLuong", TongTheoDonHang - fg.GetDecimalValue(e.Row, "SL_DaNhap"));
                        }
                    }

                    if (Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString()) == 40) // mua mới MMTB
                    {
                        try
                        {
                            decimal dDonGia = fg.GetDecimalValue(e.Row, "DonGia");
                            decimal dSLNhap = fg.GetDecimalValue(e.Row, "SoLuong");
                            fg.SetData(e.Row, "ThanhTien", dDonGia * dSLNhap);
                        }
                        catch { }
                    }

                    if (Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString()) == 41) // thuê MMTB
                    {

                        if (cbbDonDatHang.EditValue == null)
                        {
                            try
                            {
                                /// tự động tính thời gian thuê máy
                                var a = Convert.ToDateTime(fg.GetData(e.Row, "ThueTuNgay"));
                                var b = Convert.ToDateTime(fg.GetData(e.Row, "ThueDenNgay"));
                                double ThangThue = 0.0;
                                double ThangThueTT = 0.0;
                                if (a.Date != b.Date)
                                {
                                    ThangThueTT = TinhSoThang(a, b);
                                    ThangThue = TinhSoThangLamTron(a, b);
                                }

                                fg.SetData(e.Row, "ThoiGianThue", ThangThue);
                                fg.SetData(e.Row, "TG_TT", ThangThueTT);

                                decimal dSoLuong = fg.GetDecimalValue(e.Row, "SoLuong");
                                decimal dDonGia = fg.GetDecimalValue(e.Row, "DonGia");
                                decimal dTG_TT = fg.GetDecimalValue(e.Row, "TG_TT");
                                decimal dThanhTienThueMuon = dSoLuong * dTG_TT * dDonGia;
                                fg.SetData(e.Row, "ThanhTien", dThanhTienThueMuon);
                            }
                            catch { }
                        }
                        else
                        {
                            try
                            {
                                decimal dDonGia = fg.GetDecimalValue(e.Row, "DonGia");
                                decimal dSLNhap = fg.GetDecimalValue(e.Row, "SoLuong");
                                decimal dThoiGianThue = fg.GetDecimalValue(e.Row, "TG_TT");
                                fg.SetData(e.Row, "ThanhTien", dDonGia * dSLNhap * dThoiGianThue);
                            }
                            catch { }
                        }
                    }
                }
                fg.AutoSizeRows();
            }
            catch { }
        }
        private void fg_TinhThanhTien()
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                try
                {
                    // mua mới MMTB, mua mới PT(VTK), thuê MMTB
                    if ((int)cbbLoaiPhieu.EditValue == 40 ||
                        (int)cbbLoaiPhieu.EditValue == 324 ||
                        (int)cbbLoaiPhieu.EditValue == 41)
                    {
                        if (bIsKoQuaDonHang)
                        {
                            decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                            decimal dSLNhap = fg.GetDecimalValue(i, "SoLuong");
                            fg.SetData(i, "ThanhTien", dDonGia * dSLNhap);
                        }
                        if (Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString()) == 40) // mua mới MMTB
                        {
                            try
                            {
                                decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                                decimal dSLNhap = fg.GetDecimalValue(i, "SoLuong");
                                fg.SetData(i, "ThanhTien", dDonGia * dSLNhap);
                            }
                            catch { }
                        }

                        if (Convert.ToInt32(cbbLoaiPhieu.EditValue.ToString()) == 41) // thuê MMTB
                        {

                            if (cbbDonDatHang.EditValue == null)
                            {
                                try
                                {
                                    /// tự động tính thời gian thuê máy
                                    var a = Convert.ToDateTime(fg.GetData(i, "NgayThueDuKien"));
                                    var b = Convert.ToDateTime(fg.GetData(i, "NgayTraDuKien"));
                                    double ThangThue = 0.0;
                                    double ThangThueTT = 0.0;
                                    if (a.Date != b.Date)
                                    {
                                        ThangThueTT = TinhSoThang(a, b);
                                        ThangThue = TinhSoThangLamTron(a, b);
                                    }

                                    fg.SetData(i, "ThoiGianThue", ThangThue);
                                    fg.SetData(i, "TG_TT", ThangThueTT);

                                    decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                                    decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                                    decimal dTG_TT = fg.GetDecimalValue(i, "TG_TT");
                                    decimal dThanhTienThueMuon = dSoLuong * dTG_TT * dDonGia;
                                    fg.SetData(i, "ThanhTien", dThanhTienThueMuon);
                                }
                                catch { }
                            }
                            else
                            {
                                try
                                {
                                    decimal dDonGia = fg.GetDecimalValue(i, "DonGia");
                                    decimal dSLNhap = fg.GetDecimalValue(i, "SoLuong");
                                    decimal dThoiGianThue = fg.GetDecimalValue(i, "TG_TT");
                                    fg.SetData(i, "ThanhTien", dDonGia * dSLNhap * dThoiGianThue);
                                }
                                catch { }
                            }
                        }
                    }
                    fg.AutoSizeRows();
                }
                catch { }

            }
        }
        #endregion

        #region LỰA CHỌN NGUỒN CĂN CỨ
        
        private void cbbDonDatHang_EditValueChanged(object sender, EventArgs e)
        {
            // Lấy danh sách tài sản từ đơn hàng
            Functions.Fg_ClearAll(fg);
            Loadfg_TheoID_DonHang();
            KoQuaDonHang(false);
        }
        private void KoQuaDonHang(bool isKoDonHang)
        {
            btnChonChungLoai.Enabled = isKoDonHang;
            cbbDonDatHang.Enabled = !isKoDonHang;
            txtSoHoaDon.Enabled = !isKoDonHang;
            bIsKoQuaDonHang = isKoDonHang;
        }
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

        #region BUTTON
        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingSaving();
        }

        private void HandlingSaving()
        {
            
            if (ValidateData())
            {
                #region Get thông tin phiếu nhập
                clsKho_PhieuNhap phieunhap = new clsKho_PhieuNhap();
                int iID_KhoNhap = Convert.ToInt32(cbbKho.EditValue);
                string sSoPhieuNhap = txtSoPhieuNhap.Text;
                int iID_LoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieu.EditValue);
                DateTime daNgayNhapKho = Convert.ToDateTime(dtpTuNgay.Text);
                int iID_NhaCC = cbbDonViChoMuon.Text.ToString() == "" ? 0 : Convert.ToInt32(cbbDonViChoMuon.EditValue.ToString());
                string sNoiDung = txtNoiDung.Text;
                string sNguoiTao = GlobalModuls.Global.glbUName;

                /// Căn cứ nhập kho
                int iID_DonHang = (cbbDonDatHang.EditValue != null && !string.IsNullOrEmpty(cbbDonDatHang.EditValue.ToString())) ? Convert.ToInt32(cbbDonDatHang.EditValue) : 0;
                string sSoHoaDon = txtSoHoaDon.Text.Trim();

                /// define Table PhieuNhapCT
                DataTable dtPhieuNhapCT = new DataTable();
                dtPhieuNhapCT.Columns.Add("ID", typeof(int));
                dtPhieuNhapCT.Columns.Add("ID_PhieuNhap", typeof(int));
                dtPhieuNhapCT.Columns.Add("ID_ChungLoaiTS", typeof(int));
                dtPhieuNhapCT.Columns.Add("SoLuong", typeof(double));
                dtPhieuNhapCT.Columns.Add("DonGia", typeof(double));
                dtPhieuNhapCT.Columns.Add("ID_TinhTrang", typeof(int));
                dtPhieuNhapCT.Columns.Add("GhiChu", typeof(string));
                #endregion

                #region Thêm mới
                if (!bIsUpdate)
                {
                    /// Lưu phiếu nhập
                    DataTable dtPhieuNhap = phieunhap.PhieuNhap_Insert(iID_KhoNhap, sSoPhieuNhap, iID_LoaiPhieuNhap, daNgayNhapKho, iID_NhaCC, iID_DonHang, sSoHoaDon, sNoiDung, sNguoiTao);

                    /// Lưu phiếu nhập chi tiết
                    if (dtPhieuNhap.Rows.Count > 0)
                    {
                        int iID_PhieuNhap = Convert.ToInt32(dtPhieuNhap.Rows[0]["New_ID"]);

                        DataTable dtPhieuNhapCT_Inserted = new DataTable();

                        switch (iID_LoaiPhieuNhap)
                        {
                            // chọn chủng loại -> lưu
                            case 40: /// Nhập mua mới tài sản (MMTB, PT/VTK, ...)
                            case 41: /// Nhập thuê đơn vị ngoài
                            case 42: /// Nhập mượn đơn vị ngoài
                            case 186: /// Nhập thiết bị chế tạo
                            case 320: /// Nhập linh kiện sau sửa chữa/bảo hành
                            case 381: /// Nhập lại PT/VTK sau sản xuất
                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    if (fg.Rows[i].IsNode) continue;
                                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                                    int iSoLuong = fg.GetIntValue(i, "SoLuong");
                                    int iDonGia = fg.GetIntValue(i, "DonGia");
                                    int iID_TinhTrang = fg.GetIntValue(i, "ID_TinhTrang");
                                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                    dtPhieuNhapCT.Rows.Add(0, iID_PhieuNhap, iID_ChungLoaiTS, iSoLuong, iDonGia, iID_TinhTrang, sGhiChu);
                                }
                                try
                                {
                                    dtPhieuNhapCT_Inserted = phieunhap.PhieuNhap_ChiTiet_Insert(dtPhieuNhapCT);
                                    if (dtPhieuNhapCT_Inserted.Rows.Count > 0)
                                    {
                                        new Alert().ShowSuccess("Tạo phiếu nhập thành công!");
                                        this.DialogResult = DialogResult.OK;
                                        this.Close();
                                    }
                                }
                                catch
                                {
                                    new Alert().ShowError("Đã xảy ra lỗi!!!");
                                }
                                break;

                            // chọn MMTB -> lưu
                            case 43: /// Đơn vị ngoài hoàn trả thiết bị
                            case 309: /// Nhập MMTB sau sửa chữa
                            case 319: /// Nhập MMTB sau bảo hành
                            case 388: /// Nhập lại MMTB sau sản xuất
                                try
                                {
                                    // lấy ra list ID_ChungLoaiTS unique
                                    var listChungLoai = Enumerable.Range(fg.Rows.Fixed, fg.Rows.Count - fg.Rows.Fixed)
                                                        .Select(row => new
                                                        {
                                                            ID_ChungLoaiTS = fg.GetIntValue(row, "ID_ChungLoaiTS"),
                                                            DonGia = fg.GetIntValue(row, "DonGia") // hoặc GetDoubleValue nếu DonGia là kiểu float
                                                        })
                                                        .GroupBy(x => x.ID_ChungLoaiTS)
                                                        .Select(g => new
                                                        {
                                                            ID_ChungLoaiTS = g.Key,
                                                            SoLuong = g.Count(),
                                                            DonGia = g.First().DonGia  // giả sử DonGia trong cùng nhóm là giống nhau
                                                        })
                                                        .ToList();

                                    /// duyệt lstIDCL -> insert row -> new id PN chitiet
                                    /// lấy ra listID_TaiSan có cùng idchungloai -> insert pn tài sản
                                    /// 
                                    foreach (var item in listChungLoai)
                                    {
                                        // insert PN chi tiết => ID_PhieuNhapCT
                                        dtPhieuNhapCT_Inserted = phieunhap.PhieuNhap_ChiTiet_Insert(iID_PhieuNhap, item.ID_ChungLoaiTS, item.SoLuong, item.DonGia, 0, "");
                                        if (dtPhieuNhapCT_Inserted.Rows.Count > 0)
                                        {
                                            int iID_PhieuNhapCT = Convert.ToInt32(dtPhieuNhapCT_Inserted.Rows[0]["New_ID"]);
                                            DataTable dtPhieuNhapTS = new DataTable();
                                            dtPhieuNhapTS.Columns.Add("ID_PhieuNhapCT", typeof(int));
                                            dtPhieuNhapTS.Columns.Add("ID_TaiSan", typeof(int));
                                            dtPhieuNhapTS.Columns.Add("ID_TinhTrang", typeof(int));
                                            dtPhieuNhapTS.Columns.Add("GhiChu", typeof(string));

                                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                            {
                                                if (item.ID_ChungLoaiTS == fg.GetIntValue(i, "ID_ChungLoaiTS"))
                                                {
                                                    int _iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                                    int _iID_TinhTrang = fg.GetIntValue(i, "ID_TinhTrang");
                                                    string _sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                                    dtPhieuNhapTS.Rows.Add(iID_PhieuNhapCT, _iID_TaiSan, _iID_TinhTrang, _sGhiChu);
                                                }
                                            }

                                            ///insert PhieuNhap_TaiSan
                                            phieunhap.PhieuNhap_TaiSan_Insert(dtPhieuNhapTS);
                                        }
                                    }
                                    new Alert().ShowSuccess("Tạo phiếu nhập thành công!");
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                                catch
                                {
                                    new Alert().ShowError("Đã xảy ra lỗi!!!");
                                }
                                break;
                        }
                    }
                }
                #endregion

                #region cập nhật
                else //update
                {
                    try
                    {
                        string sNguoiSua = GlobalModuls.Global.glbUName;
                        DateTime daNgaySua = GlobalModuls.Global.NgayLV();
                        phieunhap.PhieuNhap_Update(iID_PN, iID_KhoNhap, sNoiDung, daNgayNhapKho, sNguoiSua, sSoHoaDon, iID_NhaCC);

                        DataTable dtPhieuNhapCT_Inserted = new DataTable();

                        switch (iID_LoaiPhieuNhap)
                        {
                            // chọn chủng loại -> lưu
                            case 40: /// Nhập mua mới tài sản (MMTB, PT/VTK, ...)
                            case 41: /// Nhập thuê đơn vị ngoài
                            case 42: /// Nhập mượn đơn vị ngoài
                            case 186: /// Nhập thiết bị chế tạo
                            case 320: /// Nhập linh kiện sau sửa chữa/bảo hành
                            case 381: /// Nhập lại PT/VTK sau sản xuất
                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    if (fg.Rows[i].IsNode) continue;
                                    int iID_PhieuNhapCT = fg.GetIntValue(i, "ID");
                                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                                    int iSoLuong = fg.GetIntValue(i, "SoLuong");
                                    int iDonGia = fg.GetIntValue(i, "DonGia");
                                    int iID_TinhTrang = fg.GetIntValue(i, "ID_TinhTrang");
                                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                    dtPhieuNhapCT.Rows.Add(iID_PhieuNhapCT, iID_PN, iID_ChungLoaiTS, iSoLuong, iDonGia, iID_TinhTrang, sGhiChu);
                                }

                                phieunhap.PhieuNhap_ChiTiet_Update(iID_PN, dtPhieuNhapCT);
                                break;
                            // chọn MMTB -> lưu
                            case 43: /// Đơn vị ngoài hoàn trả thiết bị
                            case 309: /// Nhập MMTB sau sửa chữa
                            case 319: /// Nhập MMTB sau bảo hành
                            case 388: /// Nhập lại MMTB sau sản xuất

                                //Phiếu nhập CT: xóa list cũ
                                phieunhap.PhieuNhap_ChiTiet_Delete(iID_PN);

                                // lấy ra list ID_ChungLoaiTS unique
                                var listChungLoai = Enumerable.Range(fg.Rows.Fixed, fg.Rows.Count - fg.Rows.Fixed)
                                                    .Select(row => new
                                                    {
                                                        ID_ChungLoaiTS = fg.GetIntValue(row, "ID_ChungLoaiTS"),
                                                        DonGia = fg.GetIntValue(row, "DonGia") // hoặc GetDoubleValue nếu DonGia là kiểu float
                                                    })
                                                    .GroupBy(x => x.ID_ChungLoaiTS)
                                                    .Select(g => new
                                                    {
                                                        ID_ChungLoaiTS = g.Key,
                                                        SoLuong = g.Count(),
                                                        DonGia = g.First().DonGia  // giả sử DonGia trong cùng nhóm là giống nhau
                                                    })
                                                    .ToList();


                                /// duyệt lstIDCL -> insert row -> new id PN chitiet
                                /// lấy ra listID_TaiSan có cùng idchungloai -> insert pn tài sản
                                /// 
                                foreach (var item in listChungLoai)
                                {
                                    dtPhieuNhapCT_Inserted = phieunhap.PhieuNhap_ChiTiet_Insert(iID_PN, item.ID_ChungLoaiTS, item.SoLuong, item.DonGia, 0, "");
                                    if (dtPhieuNhapCT_Inserted.Rows.Count > 0)
                                    {
                                        int iID_PhieuNhapCT = Convert.ToInt32(dtPhieuNhapCT_Inserted.Rows[0]["New_ID"]);
                                        DataTable dtPhieuNhapTS = new DataTable();
                                        dtPhieuNhapTS.Columns.Add("ID_PhieuNhapCT", typeof(int));
                                        dtPhieuNhapTS.Columns.Add("ID_TaiSan", typeof(int));
                                        dtPhieuNhapTS.Columns.Add("ID_TinhTrang", typeof(int));
                                        dtPhieuNhapTS.Columns.Add("GhiChu", typeof(string));

                                        for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                        {
                                            if (item.ID_ChungLoaiTS == fg.GetIntValue(i, "ID_ChungLoaiTS"))
                                            {
                                                int _iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                                int _iID_TinhTrang = fg.GetIntValue(i, "ID_TinhTrang");
                                                string _sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                                dtPhieuNhapTS.Rows.Add(iID_PhieuNhapCT, _iID_TaiSan, _iID_TinhTrang, _sGhiChu);
                                            }
                                        }

                                        ///insert PhieuNhap_TaiSan
                                        phieunhap.PhieuNhap_TaiSan_Insert(dtPhieuNhapTS);
                                    }
                                }
                                break;
                            default:
                                break;

                        }

                        new Alert().ShowSuccess("Tạo phiếu nhập thành công!");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch
                    {
                        new Alert().ShowError("Đã xảy ra lỗi!!!");
                    }
                }
                #endregion
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.EditValue.ToString()))
            {
                MessageBox.Show("Chọn chi nhánh!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(cbbKho.EditValue.ToString()))
            {
                MessageBox.Show("Chọn kho nhập!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbKho.Focus();
                return false;
            }

            int iID_LoaiPhieuNhap = Convert.ToInt32(cbbLoaiPhieu.EditValue);
            string sMg = "";
            switch (iID_LoaiPhieuNhap)
            {
                case 40: // Mua mới tài sản
                    {
                        sMg = "Nhà cung cấp";
                        break;
                    }
                case 41: //  Nhập thuê đơn vị ngoài
                    {
                        sMg = "Nhà cung cấp";
                        break;
                    }
                case 42: //  Nhập mượn đơn vị ngoài
                    {
                        sMg = "Đơn vị ngoài";
                        break;
                    }
                case 43: //  Đơn vị ngoài hoàn trả thiết bị
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        sMg = "Đơn vị ngoài";
                        break;
                    }
                case 186: //  Nhập thiết bị chế tạo
                    {
                        sMg = "Nhà cung cấp";
                        break;
                    }

                case 309: //  Nhập MMTB sau sửa chữa
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        sMg = "Đơn vị ngoài sửa";
                        break;
                    }
                case 319: //  Nhập MMTB sau bảo hành
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        sMg = "Đơn vị ngoài bảo hành";
                        break;
                    }
                case 320: //  Nhập linh kiện sau sửa chữa/bảo hành
                    {
                        sMg = "Đơn vị ngoài bảo hành";
                        break;
                    }

                case 381: //  Nhập lại PT/VTK sau sản xuất
                    {
                        sMg = "Nhà cung cấp";
                        break;
                    }
                case 388: //  Nhập lại MMTB sau sản xuất
                    {
                        sMg = "Nhà cung cấp";
                        break;
                    }
            }

            switch (iID_LoaiPhieuNhap) {
                case 43: /// Đơn vị ngoài hoàn trả thiết bị
                case 309: /// Nhập MMTB sau sửa chữa
                case 319: /// Nhập MMTB sau bảo hành
                case 320: /// Nhập linh kiện sau sửa chữa/bảo hành
                    if (cbbDonViChoMuon.Text == "")
                    {
                        MessageBox.Show("Chọn " + sMg + "!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbbDonViChoMuon.Focus();
                        return false;
                    }
                    break;
            
            }

            if (iID_LoaiPhieuNhap != 43 &&
                iID_LoaiPhieuNhap != 44 &&
                iID_LoaiPhieuNhap != 309 &&
                iID_LoaiPhieuNhap != 319 &&
                iID_LoaiPhieuNhap != 282 &&
                iID_LoaiPhieuNhap != 388)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    if (fg.GetDecimalValue(i, "SoLuong") <= 0)
                    {
                        MessageBox.Show("Số lượng <= 0 hoặc trống tại dòng " + (fg.GetIntValue(i, "STT")), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }

            if (fg.Rows.Count <= 1)
            {
                MessageBox.Show("Danh sách chủng loại trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }

    enum LoaiPhieuNhap
    {
        NHAP_MUA_MOI_TAI_SAN = 40,
        NHAP_THUE_DON_VI_NGOAI = 41,
        NHAP_MUON_DON_VI_NGOAI = 42,
        DON_VI_NGOAI_HOAN_TRA_TB = 43,
        NHAP_DIEU_CHUYEN_NOI_BO = 44,
        NHAP_TB_CHE_TAO = 186,
        NHAP_CHUYEN_DON_VI_QUAN_LY = 282,
        NHAP_MMTB_SAU_SUA_CHUA = 309,
        NHAP_MMTB_SAU_BAO_HANH = 319,
        NHAP_LINH_KIEN_SAU_SUA_CHUA_BAO_HANH = 320,
        NHAP_LAI_PHU_TUNG_SAU_SX = 381,
    }
}
