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
using VSCM.Base.Controls;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class frmXuatKhoMain_V2 : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter3;
        public int SLthietbi, SLThe;
        public int idLoaiPhieuXuat = 0;
        public frmXuatKhoMain_V2()
        {
            InitializeComponent();
            fg_DanhSach.AutoSizeRow(0);
            fg_ChiTiet.AutoSizeRow(0);
            fgTheTaiSan.AutoSizeRow(0);
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg_DanhSach);
            m_oLocList.AddFilterControl(txtSoPhieu);
            m_oLocList.AddFilterControl(cbbTrangThai);
            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_ChiTiet);
            m_oFilter3 = new VSCM.Base.Utils.FlexGridFilterManager(fgTheTaiSan);

            btnThemMoi.KiemTraChucNang(411);
            btnSua.KiemTraChucNang(411);
            btnXoa.KiemTraChucNang(412);

            fg_ChiTiet.Cols.Frozen = fg_ChiTiet.Cols["DonViTinh"].Index + 1;
            fgTheTaiSan.Cols.Frozen = fgTheTaiSan.Cols["DonViTinh"].Index + 1;
        }

        private void frmXuatKhoMain_Load(object sender, EventArgs e)
        {

            cbbKho.Tag = 0;
            // Load chi nhánh
            loadChiNhanh();

            //Load loại phiếu nhập
            Load_LoaiPhieuXuat();

            // Load từ ngày đến ngày 
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            //dtpTuNgay.Value = new DateTime(GlobalModuls.Global.NgayLV().Year - 1, GlobalModuls.Global.NgayLV().Month, 1);
            cbbKho.Tag = 1;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

        }
        private void loadChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow nRow = dtXuat.NewRow();
            nRow[0] = "";
            nRow[1] = "Tất cả";
            dtXuat.Rows.InsertAt(nRow, 0);
            cbbChiNhanh_Xuat.Properties.DataSource = dtXuat;
            cbbChiNhanh_Xuat.Tag = 0;
            cbbChiNhanh_Xuat.Tag = 1;
            cbbChiNhanh_Xuat.EditValue = "";
        }

        #region sự kiện
        private void fg_ChiTiet_Click(object sender, EventArgs e)
        {

        }
        private void cbbChiNhanh_Xuat_EditValueChanged(object sender, EventArgs e)
        {
            //Get bộ phận
            if (cbbChiNhanh_Xuat.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh xuất!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_DanhSach);
                Functions.Fg_ClearAll(fg_ChiTiet);
                cbbChiNhanh_Xuat.EditValue = "";
                return;
            }
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh_Xuat.EditValue.ToString());

            DataRow newRow = dt.NewRow();
            newRow["ID_DMKhoTS"] = 0;
            newRow["TenKho"] = "Tất cả";
            newRow["MaChiNhanh"] = "";
            newRow["TonTai"] = 1;
            dt.Rows.InsertAt(newRow, 0);

            cbbKho.Properties.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
            Load_fg_DanhSach();
        }
        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbKho.EditValue == null)
            {
                MessageBox.Show("Chọn kho tài sản!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_DanhSach);
                Functions.Fg_ClearAll(fg_ChiTiet);
                cbbKho.EditValue = 0;
                return;
            }
            Load_fg_DanhSach();
        }
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_DanhSach();
        }
        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_DanhSach();
        }
        private void cbbLoaiPX_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiPX.EditValue == null)
            {
                MessageBox.Show("Chọn loại phiếu xuất!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fg_DanhSach);
                Functions.Fg_ClearAll(fg_ChiTiet);
                cbbLoaiPX.EditValue = 0;
            }
            if (Convert.ToInt32(cbbLoaiPX.EditValue) == 0)
            {
                fg_DanhSach.Cols["LoaiPhieu"].Visible = true;
            }
            else
            {
                fg_DanhSach.Cols["LoaiPhieu"].Visible = false;
            }
            Load_fg_DanhSach();
        }
        
        private void cbbLoaiTaiSan_EditValueChanged_1(object sender, EventArgs e)
        {
            Load_fg_DanhSach();
        }
        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.RowSel <= fg_DanhSach.Rows.Fixed) return;
            idLoaiPhieuXuat = fg_DanhSach.GetIntValue(fg_DanhSach.RowSel, "iddmLoaiPhieuXuat");
            Load_fg_ChiTiet();
            Load_fg_totrinh();
            Load_TrinhDuyet();
            Load_fg_DanhSachThe();
        }
       
        private void fg_DanhSach_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fg_DanhSach_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            //{
            //    return;
            //}
            //frmXuatKho_ChiTiet frm = new frmXuatKho_ChiTiet();
            //frm.idPhieuXuat = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat");
            ////frm.maChiNhanh = fg_DanhSach.GetDataDisplay(fg_DanhSach.Row, "MaChiNhanhXuat");
            //frm.ShowDialog();
            //Load_fg_DanhSach();
            //Load_fg_ChiTiet();
            //Load_fg_DanhSachThe();
        }
        private void fg_ChiTiet_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_ChiTiet.Row < 0 || fg_ChiTiet.Rows[fg_ChiTiet.Row].IsNode == true)
            //{
            //    return;
            //}
            //frmDanhSachTaiSan_XuatKho frm = new frmDanhSachTaiSan_XuatKho();
            //frm.idphieuxuat = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "ID_PhieuXuat");
            //frm.idphieuxuat_chitiet = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "ID");
            //frm.idkho = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "ID_KhoXuat");
            //frm.iDchungloai = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "ID_ChungLoaiTS");
            //frm.idQuyetDinhDieuChuyen = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "idQuyetDinhDieuChuyen");
            //frm.SLthietbi = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "SoLuong");
            //frm.ShowDialog();
            ////Load_fg_ChiTiet();

        }

        #endregion

        #region load danh sách phiếu xuất
        private void Load_LoaiPhieuXuat()
        {
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("Loai_PhieuXuat");
            //DataTable dtLoai = new DataTable();
            //dtLoai.Columns.Add("ID", typeof(int));
            //dtLoai.Columns.Add("TenDanhMuc", typeof(string));
            //foreach (DataRow dr in dtLoaiPN.Rows)
            //{
            //    if (Convert.ToInt32(dr["ID"]) == idLoaiPhieuXuat)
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
            cbbLoaiPX.Properties.DataSource = dtLoaiPN;
            cbbLoaiPX.Tag = 0;
            cbbLoaiPX.Tag = 1;
            cbbLoaiPX.EditValue = idLoaiPhieuXuat;

        }
        private void Load_fg_DanhSach()
        {
            if (cbbKho.Tag.ToString() == "0")
            {
                return;
            }
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dt = cls.DanhSachPhieuXuat((string)cbbChiNhanh_Xuat.EditValue, (int)cbbKho.EditValue, (int)cbbLoaiPX.EditValue, 0, dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, GlobalModuls.Global.glbUName);

            fg_DanhSach.SetDataSource(dt, true);
            m_oLocList.SetDataSource(dt);
            m_oLocList.Load_AllCombo();
            m_oLocList.FilterGrid();
            fg_DanhSach.ApplyFilters();
            fg_DanhSach.AutoSizeRows();
            fg_DanhSach.AddSummaryRowAuto();
            fg_DanhSach.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
            Functions.Fg_ClearAll(fg_ChiTiet);
            Functions.Fg_ClearAll(fgTheTaiSan);
            Load_TrinhDuyet();
        }
        #endregion

        #region LOAd CHI TIẾT
        public void LoadThongTinPhieuXuat()
        {
            Load_fg_ChiTiet();
            Load_fg_DanhSachThe(); 
            Load_TrinhDuyet();
        }
        private void Load_fg_ChiTiet()
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            } 
            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dt = xuat.PhieuXuat_ChiTiet_ChiTiet(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat")); 
            fg_ChiTiet.SetDataSource(dt, true);
            fg_ChiTiet.AutoSizeRows(); 
            fg_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_ChiTiet.Tree.Show(3);
            LoadCOls_fg_ChiTiet();
        }
        private void Load_fg_DanhSachThe()
        {
            Functions.Fg_ClearAll(fgTheTaiSan);
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }

            DataTable dtTheTS = new DataTable();

            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dtChiTiet = xuat.ChiTietPhieuXuat(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            foreach (DataRow dr in dtChiTiet.Rows)
            {
                clsKho_PhieuXuat taisan = new clsKho_PhieuXuat();
                DataTable dt = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                if (dt.Rows.Count > 0)
                    dtTheTS.Merge(dt);
            }
            if (dtTheTS.Rows.Count > 0)
            {
                fgTheTaiSan.SetDataSource(dtTheTS, true);
                //fg_TheTS.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
            }

            //else
            //{
            //    fgTheTaiSan.Cols["NgayBatDau"].Visible = false;
            //    fgTheTaiSan.Cols["NgayKetThuc"].Visible = false;
            //    fgTheTaiSan.Cols["NguoiSuDung2"].Visible = false;
            //}
            fgTheTaiSan.AutoSizeRows();
            fgTheTaiSan.AddSummaryRowAuto();
        }

        private void KiemTraSoLuongThe()
        {
            if (fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_LoaiTaiSan") == 3)
            {
                SLthietbi = 0;
                SLThe = 0;
                clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
                for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
                {
                    if (!fg_ChiTiet.Rows[i].IsNode)
                    {
                        DataTable dt = phieuxuat.DanhSachTheTaiSan(fg_ChiTiet.GetIntValue(i, "ID"));
                        SLThe += dt.Rows.Count;
                        SLthietbi += fg_ChiTiet.GetIntValue(i, "SoLuong");
                    }
                }
                if (SLthietbi == SLThe)
                {
                    ucPheDuyet1.Enabled = true;
                }
                else
                {
                    ucPheDuyet1.Enabled = false;
                }
            }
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
            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void Load_fg_totrinh()
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
            DataTable dt = phieuxuat.ToTrinhKemTheo(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            fg_totrinh.SetDataSource(dt, true);
        }

        private void LoadCOls_fg_ChiTiet()
        {
            fg_ChiTiet.Cols["SoLuong"].Visible = false;
            fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = false;
            int iID_LoaiPhieuXuat = fg_DanhSach.GetIntValue(fg_DanhSach.RowSel, "iddmLoaiPhieuXuat");
            switch (iID_LoaiPhieuXuat)
            {
                case 314: /// Xuất linh kiện đi sửa chữa/ bảo hành
                case 315: /// Xuất phụ tùng(VTK) đi tiêu hủy / thanh lý
                case 338: /// Xuất sử dụng PT (VTK)
                    fg_ChiTiet.Cols["SoLuong"].Visible = true;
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
                    fg_ChiTiet.Cols["SoLuong"].Visible = true;
                    fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                    break;
            }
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

        #region button
        private void btnXemIn_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Đang trong quá trình chỉnh sửa!!!", "Updating", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //return;

            if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn phiếu xuất kho muốn in");
            }
            else
            {

                switch (idLoaiPhieuXuat)
                {
                    case 314: // Phiếu xuất PT
                    case 315: // Phiếu xuất PT
                    case 338: // Phiếu xuất PT
                        rptPhieuXuatKho_XuatPT rptPT = new rptPhieuXuatKho_XuatPT(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
                        TienIch.PreviewForm frmPT = new TienIch.PreviewForm(rptPT.Document, this);
                        rptPT.Run(true);
                        frmPT.Show();
                        break;
                    default: // Phiếu xuất thường
                        rptPhieuXuatKho rpt = new rptPhieuXuatKho(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
                        TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                        rpt.Run(true);
                        frm.Show();
                        break;
                }
            }
        }
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmXuatKhoChiTiet_V2 frmChiTiet = new frmXuatKhoChiTiet_V2();
            frmChiTiet.Text = "Tạo mới phiếu xuất";
            if (Convert.ToInt32(cbbLoaiPX.EditValue) != 0)
            {
                frmChiTiet.idLoaiPhieu = Convert.ToInt32(cbbLoaiPX.EditValue);
            }
            if (Convert.ToString(cbbChiNhanh_Xuat.EditValue) != "")
            {
                frmChiTiet.sMaChiNhanh = Convert.ToString(cbbChiNhanh_Xuat.EditValue);
            }
            if (Convert.ToInt32(cbbKho.EditValue) != 0)
            {
                frmChiTiet.idKho = Convert.ToInt32(cbbKho.EditValue);
            }
            if (frmChiTiet.ShowDialog() == DialogResult.OK)
            {
                Load_fg_DanhSach();
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Chọn phiếu xuất bạn muốn sửa!!");
                return;
            }
            int idPhieuXuat = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat");
            frmXuatKhoChiTiet_V2 frmSua = new frmXuatKhoChiTiet_V2();
            frmSua.iID_PhieuXuat = idPhieuXuat;
            frmSua.Text = "Sửa phiếu xuất";
            frmSua.idLoaiPhieu = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "iddmLoaiPhieuXuat");
            frmSua.sMaChiNhanh = fg_DanhSach.GetDataDisplay(fg_DanhSach.Row, "MaChiNhanhXuat");
            frmSua.isUpdate = true;
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                Load_fg_DanhSach();
                fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
                LoadThongTinPhieuXuat();
            }
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_DanhSach();

        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá phiếu xuất này???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_PhieuXuat khoPX = new clsKho_PhieuXuat();
                khoPX.Update_TonTai(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
                fg_DanhSach.Rows[fg_DanhSach.Row].Visible = false;
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fgTheTaiSan);
            }
        }
        #endregion

        #region phe duyet
        private void Load_TrinhDuyet()
        {
            if (fg_DanhSach.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat");
            ucPheDuyet1.tenBangThongTin = "PhieuXuat";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
            LoadButton(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "iddmTrangThai"));
        }

        private void LoadButton(int iddmTrangThai)
        {
            int iID_PX = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat");
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            DataTable dt = cls.PhieuXuat_SelectOne(iID_PX);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
                if (ucPheDuyet1.thuTuDaDuyet > 0
                    || GlobalModuls.Global.glbUName != nguoiTao
                    || iddmTrangThai > 62 && iddmTrangThai <= 66)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va chua trinh duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 61)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va da trinh duyet va chua ai duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 62)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                }

            }

        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("PhieuXuat", idPhieuXuat.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatTrangThai(idPhieuXuat, 62);

            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat();

        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            cls.CapNhatTrangThai(idPhieuXuat, 61);

            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat(); 
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 63);
                LoadButton(63);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 64);
                LoadButton(64);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 65);
                LoadButton(65);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 66);
                LoadButton(66);
            }
            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 62);
                LoadButton(62);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 63);
                LoadButton(63);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 64);
                LoadButton(64);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idPhieuXuat, 65);
                LoadButton(65);
            }
            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat();
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            cls.CapNhatTrangThai(idPhieuXuat, 66);
            //Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            cls.CapNhatSauDuyet(idPhieuXuat);
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của phiếu xuất");
            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat(); 
        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idPhieuXuat = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID_PhieuXuat"));
            cls.CapNhatTrangThai(idPhieuXuat, 61);
            Load_fg_DanhSach();
            fg_DanhSach.ScrollToRowByID("ID_PhieuXuat", idPhieuXuat);
            LoadThongTinPhieuXuat();  
        }
        #endregion
    }
}
