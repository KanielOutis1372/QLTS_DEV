using C1.Win.C1FlexGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.XuatKho;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmNhapKhoMain : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public int idLoaiPhieuNhap = 0;
        public string SoHoaDonSelect = "";
        private int iID_PhieuNhap = 0, iID_TrangThai = 0, iID_LoaiDonHang = 0;

        public frmNhapKhoMain()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoPhieuNhap);
            m_oFilter.AddFilterControl(cbbTrangThai);

            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_ChiTiet);

            btnTaoMoi.KiemTraChucNang(399);
            btnSua.KiemTraChucNang(399);
            btnXoa.KiemTraChucNang(400);

            fg.AllowEditing = fg_ChiTiet.AllowEditing = fg_TheTS.AllowEditing = false;
            fg.AutoSizeRows();
            fg_ChiTiet.AutoSizeRows();
            fg_TheTS.AutoSizeRows();
        }

        private void frmNhapKhoMain_Load(object sender, EventArgs e)
        {
            // Load từ ngày đến ngày 
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpTuNgay.Value = new DateTime(GlobalModuls.Global.NgayLV().Year-1, GlobalModuls.Global.NgayLV().Month, 1);
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;

            //Load loại phiếu nhập
            Load_LoaiPhieuNhap();
            
        }

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                //Get bộ phận
                clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
                DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
                DataRow newRow = dt.NewRow();
                newRow["ID_DMKhoTS"] = 0;
                newRow["TenKho"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);
                //dt.Merge(dt);

                cbbKho.Properties.DataSource = dt;
                cbbKho.Tag = 0;
                cbbKho.Tag = 1;
                if (dt.Rows.Count > 0)
                {
                    cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
                }
                LoadDanhSach();
            }
            catch
            {
                MessageBox.Show("Chọn chi nhánh lập!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg);
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fg_TheTS);
                return;
            }
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbLoaiNhapKho_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cbbLoaiNhapKho.EditValue) == 0)
            {
                fg.Cols["LoaiPhieu"].Visible = true;
            }
            else
            {
                fg.Cols["LoaiPhieu"].Visible = false;
            }
            LoadDanhSach();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            try
            {
                if (fg.RowSel <= fg.Rows.Fixed) return;
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                iID_PhieuNhap = fg.GetIntValue(fg.RowSel, "ID_PhieuNhap");
                iID_TrangThai = fg.GetIntValue(fg.RowSel, "iddmTrangThai");
                idLoaiPhieuNhap = fg.GetIntValue(fg.RowSel, "iddmLoaiPhieuNhap");
                iID_LoaiDonHang = fg.GetIntValue(fg.RowSel, "iddmLoaiDonHang");
                Load_TrinhDuyet();
                Load_fgChiTiet();
                Load_fg_TheTS();
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
            catch
            {
                VSCM.Base.Forms.WaitForm.CloseForm();
                return;
            }
        }

        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }

            frmNhapKho_ChiTiet frmSua = new frmNhapKho_ChiTiet();
            frmSua.iID_PhieuNhap = fg.GetIntValue(fg.Row, "ID_PhieuNhap");
            var dt = fg.ToDataTable();
            frmSua.idLoaiPhieuNhap = fg.GetIntValue(fg.Row, "iddmLoaiPhieuNhap");
            frmSua.MaChiNhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            //frmSua.ShowDialog();
            LoadDanhSach();
            Functions.Fg_ClearAll(fg_ChiTiet);
        }

        private void fg_ChiTiet_DoubleClick(object sender, EventArgs e)
        {
            if (fg_ChiTiet.RowSel < 0 || fg_ChiTiet.Rows[fg_ChiTiet.RowSel].IsNode == true)
            {
                return;
            }
            if (fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_LoaiTaiSan") == 3)
            {
                frmDanhSachTheTaiSan_NhapKho frm = new frmDanhSachTheTaiSan_NhapKho();
                frm.idphieunhap = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_PhieuNhap");
                frm.idLoaiNhapKho = fg.GetIntValue(fg.RowSel, "iddmLoaiPhieuNhap");
                frm.idPhieuNhap_chitiet = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID");
                frm.idkho = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_DMKhoTS");
                frm.iDchungloai = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_ChungLoaiTS");
                frm.sTenTaiSan = fg_ChiTiet.GetDataDisplay(fg_ChiTiet.RowSel, "TenTaiSan").ToString();
                frm.SLthietbi = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "SoLuong");
                frm.idNhaCC = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_NhaCC");
                frm.iDonGia = Convert.ToInt64(fg_ChiTiet.GetDecimalValue(fg_ChiTiet.RowSel, "DonGia").ToString());
                frm.iThanhTien = Convert.ToInt64(fg_ChiTiet.GetDecimalValue(fg_ChiTiet.RowSel, "ThanhTien").ToString());
                frm.SLthietbi = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "SoLuong");
                frm.ShowDialog();
                LoadThongTinPhieuNhap();
            }
        }
        #endregion

        #region LOAD DATA
        private void Load_LoaiPhieuNhap()
        {
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuNhap");
            //DataTable dtLoai = new DataTable();
            //dtLoai.Columns.Add("ID", typeof(int));
            //dtLoai.Columns.Add("TenDanhMuc", typeof(string));
            //foreach (DataRow dr in dtLoaiPN.Rows)
            //{
            //    if (Convert.ToInt32(dr["ID"]) == idLoaiPhieuNhap)
            //    {
            //        DataRow row = dtLoai.NewRow();
            //        row["ID"] = dr["ID"];
            //        row["TenDanhMuc"] = dr["TenDanhMuc"];
            //        dtLoai.Rows.Add(row);
            //    }
            //}
            DataRow newRow = dtLoaiPN.NewRow();
            newRow["ID"] = 0;
            newRow["TenDanhMuc"] = "Tất cả";
            dtLoaiPN.Rows.InsertAt(newRow, 0);
            cbbLoaiNhapKho.Properties.DataSource = dtLoaiPN;
            cbbLoaiNhapKho.Tag = 0;
            cbbLoaiNhapKho.Tag = 1;
            cbbLoaiNhapKho.EditValue = idLoaiPhieuNhap;

        }
        private void LoadDanhSach()
        {
            try
            {
                if (cbbKho.EditValue == null || cbbLoaiNhapKho.EditValue == null)
                {
                    return;
                }
                if (cbbChiNhanh.Tag.ToString() == "1" && cbbLoaiNhapKho.Tag.ToString() == "1")
                {
                    //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                    var cls = new clsKho_PhieuNhap();
                    DataTable dt = cls.GetAll((int)cbbKho.EditValue,
                                                (int)cbbLoaiNhapKho.EditValue,
                                                dtpTuNgay.Value.Date,
                                                dtpDenNgay.Value.Date,
                                                cbbChiNhanh.EditValue.ToString(),
                                                GlobalModuls.Global.glbUName);
                    fg.SetDataSource(dt, true);
                    m_oFilter.SetDataSource(dt);
                    m_oFilter.Load_AllCombo();
                    m_oFilter.FilterGrid();
                    fg.ApplyFilters();
                    VSCM.Base.Forms.WaitForm.CloseForm();
                    fg.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.Rows[i].IsNode) continue;
                        if (fg.GetIntValue(i, "ID_PhieuNhap") == iID_PhieuNhap)
                        {
                            iID_TrangThai = fg.GetIntValue(i, "iddmTrangThai");
                            break;
                        }
                    }

                }
                fg.AddSummaryRowAuto();
                fg.AutoSizeRows();
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fg_TheTS);
            }
            catch {
                MessageBox.Show("Chọn đầy đủ thông tin bộ lọc!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void Load_fgChiTiet()
        {
            if (fg.RowSel < 0 || fg.Rows[fg.RowSel].IsNode == true)
            {
                return;
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.Select_WID_PhieuNhap(iID_PhieuNhap);
            fg_ChiTiet.SetDataSource(dt, true);
            fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = false;
            fg_ChiTiet.Cols["DonGia"].Visible = false;
            fg_ChiTiet.Cols["ThanhTien"].Visible = false;
            fg_ChiTiet.Cols["TenTinhTrang"].Visible = false;
            fg_ChiTiet.Cols["NhaCC"].Visible = false;
            fg_ChiTiet.Cols["ThueTuNgay"].Visible = false;
            fg_ChiTiet.Cols["ThueDenNgay"].Visible = false;
            fg_ChiTiet.Cols["ThoiGianThue"].Visible = false;
            SoHoaDonSelect = fg.GetDataDisplay(fg.Row, "SoHoaDon").ToString();
            int iID_LoaiPhieuNhap = fg.GetIntValue(fg.RowSel, "iddmLoaiPhieuNhap");

            switch (iID_LoaiPhieuNhap)
            {
                case 40: // Mua mới tài sản
                    {
                        fg_ChiTiet.Cols["DonGia"].Visible = true;
                        fg_ChiTiet.Cols["ThanhTien"].Visible = true;
                        fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        break;
                    }
                case 41: //  Nhập thuê đơn vị ngoài
                    {
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                        fg_ChiTiet.Cols["NhaCC"].Visible = true;
                        fg_ChiTiet.Cols["ThueTuNgay"].Visible = true;
                        fg_ChiTiet.Cols["ThueDenNgay"].Visible = true;
                        fg_ChiTiet.Cols["ThoiGianThue"].Visible = true;
                        fg_ChiTiet.Cols["DonGia"].Visible = true;
                        fg_ChiTiet.Cols["ThanhTien"].Visible = true;
                        break;
                    }
                case 42: //  Nhập mượn đơn vị ngoài
                    {
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                        fg_ChiTiet.Cols["NhaCC"].Visible = true;
                        break;
                    }
                case 43: //  Đơn vị ngoài hoàn trả thiết bị
                case 44: //  Nhập điều chuyển nội bộ
                case 282: //  Nhập chuyển đơn vị quản lý
                    {
                        fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        break;
                    }
                case 186: //  Nhập thiết bị chế tạo
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        break;
                    }
                case 309: //  Nhập MMTB sau sửa chữa
                case 319: //  Nhập MMTB sau bảo hành
                    {   // Đổi dt Nhà cung cấp -> dt Đơn vị ngoài
                        fg_ChiTiet.Cols["NhaCC"].Visible = false;
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        break;
                    }
                case 320: //  Nhập linh kiện sau sửa chữa/bảo hành
                    {
                        fg_ChiTiet.Cols["NhaCC"].Visible = false;
                        break;
                    }

                case 381: //  Nhập lại PT/VTK sau sản xuất
                    {
                        break;
                    }
                case 388: //  Nhập lại MMTB sau sản xuất
                    {
                        fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                        break;
                    }
            }
            fg_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai"); 
            fg_ChiTiet.Tree.Show(3);
            fg_ChiTiet.Cols.Frozen = fg_ChiTiet.Cols["DonViTinh"].Index + 1;
        }

        private void Load_fg_TheTS()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            Functions.Fg_ClearAll(fg_TheTS);
            clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            DataTable dt = taisan.TaiSan_DanhSachTheTaiSan(fg.GetIntValue(fg.RowSel, "ID_PhieuNhap"));
            fg_TheTS.SetDataSource(dt, true);
            fg_TheTS.AddSummaryRowAuto();
            fg_TheTS.AutoSizeRows();
            fg_TheTS.Cols.Frozen = fg_TheTS.Cols["KyHieu"].Index + 1;
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");

            //Lấy danh sách các cột kiểu int hoặc decimal
            List<string> cols = new List<string>();
            for (int i = 0; i < fg_ChiTiet.Cols.Count; i++)
            {
                //bỏ qua cột ẩn
                //if (fg_ChiTiet.Cols[i].Visible == false) continue;
                if (fg_ChiTiet.Cols[i].DataType == typeof(int) ||
                    fg_ChiTiet.Cols[i].DataType == typeof(decimal))
                    cols.Add(fg_ChiTiet.Cols[i].Name);
            }
            //thêm dòng tổng cho tất cả các cột trên
            foreach (string col in cols)
            {
                fg_ChiTiet.Subtotal(AggregateEnum.Sum, 0, -1, fg_ChiTiet.Cols[col].Index, "Tổng:");
            }

            CellStyle cs;
            cs = fg_ChiTiet.Styles[CellStyleEnum.Subtotal0];
            cs.BackColor = Color.Blue;
            cs.ForeColor = Color.White;
            cs.Font = new Font(Font, FontStyle.Bold);

            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }
        
        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            //var frm = new frmNhapKhoChiTiet(-1, true);
            //frm.ShowDialog();
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            frmNhapKhoChiTiet_v2 frm = new frmNhapKhoChiTiet_v2();
            frm.Text = "Tạo mới phiếu nhập";
            if (cbbChiNhanh.EditValue != "")
            {
                frm.sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (Convert.ToInt32(cbbKho.EditValue) != 0)
            {
                frm.idKho = Convert.ToInt32(cbbKho.EditValue);
            }
            if (Convert.ToInt32(cbbLoaiNhapKho.EditValue) != 0)
            {
                frm.idLoaiPhieu = Convert.ToInt32(cbbLoaiNhapKho.EditValue);
            }
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSach();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn phiếu nhập bạn muốn xoá!!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
                kho.Xoa(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
                fg.Rows[fg.Row].Visible = false;
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fg_TheTS);
            }
        }

        private void btnDaDuyetXong_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập muốn duyệt!!!");
                return;
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            kho.iID_PhieuNhap = fg.GetIntValue(fg.Row, "ID_PhieuNhap");
            DataTable dt = kho.SelectOne();
            if (kho.sNguoiTao.IsNull == false)
            {

                kho.iIddmTrangThai = (int)Common.TrangThai.PheDuyet4;
                kho.Update();
            }
            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                clsKho_TaiSan khoTS = new clsKho_TaiSan();
                khoTS.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
                khoTS.iID_ChungLoaiTS = fg_ChiTiet.GetIntValue(i, "ID_ChungLoaiTS");
                khoTS.sTenChungLoai = fg_ChiTiet.GetDataDisplay(i, "TenTaiSan");
                khoTS.sKyHieu = fg_ChiTiet.GetDataDisplay(i, "KyHieu");
                khoTS.sDonViTinh = fg_ChiTiet.GetDataDisplay(i, "DonViTinh");
                khoTS.fSoLuong = Convert.ToDouble(fg_ChiTiet.GetData(i, "SoLuong"));
                khoTS.ThemMoi();
            }
            MessageBox.Show("Đã nhập kho tài sản");

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn phiếu nhập bạn muốn cập nhật!!!");
                return;
            }
            frmNhapKhoChiTiet_v2 frmSua = new frmNhapKhoChiTiet_v2();
            frmSua.Text = "Sửa phiếu nhập";
            frmSua.bIsUpdate = true;
            frmSua.iID_PN = fg.GetIntValue(fg.Row, "ID_PhieuNhap");
            frmSua.sMaChiNhanh = fg.GetData(fg.Row, "MaChiNhanh").ToString();
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSach();
                if (iID_PhieuNhap > 0)
                {
                    fg.ScrollToRowByID("ID_PhieuNhap", iID_PhieuNhap);
                }
                Load_fgChiTiet();
                Load_fg_TheTS();
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
            Load_TrinhDuyet();

        }
        private void btnXemIn_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Đang trong quá trình chỉnh sửa!!!", "Updating", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //return;

            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn phiếu nhập kho muốn in");
            }
            rptPhieuNhap rpt = new rptPhieuNhap(fg.GetIntValue(fg.Row, "ID_PhieuNhap"), Convert.ToDateTime(fg.GetDataDisplay(fg.Row, "NgayNhap").ToString()));
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }
        private void btnInChiTiet_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn phiếu nhập kho muốn in");
            }
            else
            {
                rptPhieuNhapChiTiet rpt = new rptPhieuNhapChiTiet(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }

        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet()
        {
            if (fg.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            else
            {
                ucPheDuyet1.tenBangThongTin = "PhieuNhap";
                ucPheDuyet1.idThongTin = iID_PhieuNhap.ToString();
                ucPheDuyet1.LoadView();
                LoadButton(iID_TrangThai);
            }
        }

        private void LoadButton(int iddmTrangThai)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();

                /// chưa trình duyệt, user đăng nhập = người tạo => sửa + xóa
                if (GlobalModuls.Global.glbUName.ToLower() == nguoiTao.ToLower() && iddmTrangThai == 54)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// trình duyệt, nếu là duyệt 1:
                /// người trình: bật: hủy trình + sửa, tắt xóa
                /// người trong bước duyệt: bật sửa
                if (GlobalModuls.Global.glbUName.ToLower() == nguoiTao.ToLower() && iddmTrangThai == 55)
                {
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// user khác người tạo, từ duyệt 2 đến duyệt 4, có trong list duyệt => bật sửa
                if (iddmTrangThai == 55 || iddmTrangThai == 56 || iddmTrangThai == 322 || iddmTrangThai == 323)
                {
                    return;
                }
            }
        }

        private void Check_MMTBVPCT()
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.CheckSoLuongMMTB_VPCT();
            if (dt.Rows.Count > 0)
            {
                int check = Convert.ToInt32(dt.Rows[0]["checkDL"]);
            }
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            if (fg.RowSel < 0)
            {
                return;
            }

            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                if (fg_ChiTiet.Rows[i].IsNode) continue;
                int iID_LoaiTaiSan = fg_ChiTiet.GetIntValue(i, "ID_LoaiTaiSan");
                int iSoLuongThe = fg_ChiTiet.GetIntValue(i, "SoLuongTheTaiSan");
                int iSoLuongNhap = fg_ChiTiet.GetIntValue(i, "SoLuong");
                if (iID_LoaiTaiSan != 9 && iSoLuongThe < iSoLuongNhap)
                {
                    MessageBox.Show("Số lượng thẻ tài sản < số lượng thiết bị nhập tại dòng " + (fg_ChiTiet.GetIntValue(i, "STT")) + 
                                    ".\n Vui lòng nhập đủ trước khi trình duyệt", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    clsPheDuyet pheDuyet = new clsPheDuyet();
                    pheDuyet.KhongDuyet(iID_PhieuNhap.ToString(), "PhieuNhap");
                    Load_TrinhDuyet();
                    return;
                }
            }
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("PhieuNhap", iID_PhieuNhap.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            cls.CapNhatTrangThai(iID_PhieuNhap, 55);
            LoadThongTinPhieuNhap();
        }

        private void LoadThongTinPhieuNhap()
        {
            LoadDanhSach();
            fg.ScrollToRowByID("ID_PhieuNhap", iID_PhieuNhap);
            Load_TrinhDuyet();
            Load_fgChiTiet();
            Load_fg_TheTS();
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
            cls.CapNhatTrangThai(idQuyetDinh, 54);
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 56);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 322);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 323);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 59);
            }
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (fg.Row < 0)
            {
                return;
            }
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 55);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 56);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 322);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 323);
            }
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {

            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            int idQuyetDinh = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
            cls.CapNhatTrangThai(idQuyetDinh,59);
            LoadButton(59);

            ////Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            cls.CapNhatSauDuyet(idQuyetDinh);
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của phiếu nhập");
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            ////Cập nhật thông tin , trừ số lượng trong kho tài sản
            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                if (fg_ChiTiet.Rows[i].IsNode || fg_ChiTiet.GetIntValue(i, "ID_ChungLoaiTS") == 0)
                {
                    continue;
                }
                clsKho_TaiSan khoTS = new clsKho_TaiSan();
                if (fg.GetIntValue(fg.Row, "ID_DMKhoTS") == 0)
                {
                    MessageBox.Show("Thông tin kho nhập không hợp lệ. \nHãy liên hệ quản trị viên để kiểm tra.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                khoTS.TaiSan_TruSoLuongTrongKho(fg.GetIntValue(fg.Row, "ID_DMKhoTS"),
                    fg_ChiTiet.GetIntValue(i, "ID_ChungLoaiTS"),
                    Convert.ToDouble(fg_ChiTiet.GetData(i, "SoLuong")));
            }
            new Alert().ShowSuccess("Đã cập nhật số lượng tài sản vào trong kho");
            LoadThongTinPhieuNhap();

        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
            cls.CapNhatTrangThai(idQuyetDinh, 54);
            LoadThongTinPhieuNhap();
        }
        #endregion

        #region TÀI SẢN
        private void fg_TheTS_DoubleClick(object sender, EventArgs e)
        {
            if (fg_TheTS.RowSel < 0 || fg_TheTS.Rows[fg_TheTS.RowSel].IsNode)
            {
                return;
            }
            //check quyền
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString(); 
                if (GlobalModuls.Global.glbUName != nguoiTao  )
                {
                    new Alert().ShowWarning("Chỉ người tạo phiếu được sửa thông tin tài sản");
                    return;
                } 
            } 
            //
            frmThemTheTaiSan frmCapNhat = new frmThemTheTaiSan();
            frmCapNhat.isUpdate = true;
            frmCapNhat.Text = "Cập nhật thẻ tài sản";
            frmCapNhat.iID_TaiSan = fg_TheTS.GetIntValue(fg_TheTS.Row, "idTheTaiSan");
            if (frmCapNhat.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinPhieuNhap();
            }
        }
        #endregion

    }
}
