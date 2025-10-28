using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid.Util.Styles;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmSC_CapPhuTung : Form
    {

        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        public frmSC_CapPhuTung()
        {
            InitializeComponent();

            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_ThucHien);
            m_oFilter.AddFilterControl(txtTenTaiSan);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtNhanVienThucHien);
            fg_ThucHien.AutoSizeRow(0);
        }

        private void frmSC_CapPhuTung_Load(object sender, EventArgs e)
        {
            //btnCapNhat.KiemTraChucNang(263);
            //btnThongKeSL.KiemTraChucNang(272);

            //Từ ngày den ngay
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";

            clsDanhMucChung danhMuc = new clsDanhMucChung();
            DataTable dtTT = danhMuc.DanhSachTheoNhom("TrangThaiYeuCauSuaChua");
            DataRow newRowTT = dtTT.NewRow();
            newRowTT[0] = 0;
            newRowTT[1] = "Tất cả";
            dtTT.Rows.InsertAt(newRowTT, 0);
            cbbTrangThai.Properties.DataSource = dtTT;
            cbbTrangThai.Tag = 0;
            cbbTrangThai.Tag = 1;
            cbbTrangThai.EditValue = 16;

            btnCapNhat.KiemTraChucNang(263);
            LockEdit(true);
        }

        #region Load dữ liệu
        private void Load_fg_PhuTung()
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau yeuCau = new clsSC_YeuCau();
            DataTable dtPhuTung = yeuCau.DanhSachPhuTungThayThe(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"));
            fg_PhuTung.SetDataSource(dtPhuTung, true);
            //fg_PhuTung.AllowEditing = false;

            for (int i = fg_PhuTung.Rows.Fixed; i < fg_PhuTung.Rows.Count; i++)
            {
                CellRange rg = fg_PhuTung.GetCellRange(i, fg_PhuTung.Cols["KhoiLuongConLai"].Index, i, fg_PhuTung.Cols["KhoiLuongConLai"].Index);
                if (fg_PhuTung.GetIntValue(i, "KhoiLuongConLai") > 0)
                {
                    rg.Style = fg_PhuTung.Styles["CustomStyle5"];
                }
                else
                {
                    rg.Style = fg_PhuTung.Styles["CustomStyle4"];
                }
            }
        }

        private void Load_fg_ThucHien()
        {
            //if (cbbChiNhanh.EditValue == "" || cbbTrangThai.EditValue == null) return;
            clsSC_YeuCau yeuCau = new clsSC_YeuCau();
            DataTable dtYeuCau = yeuCau.YeuCau_CapPhuTung_PhanQuyen(Convert.ToString(cbbChiNhanh.EditValue),
                Convert.ToInt32(cbbTrangThai.EditValue),
                (DateTime)dtpTuNgay.Value,
                (DateTime)dtpDenNgay.Value,
                GlobalModuls.Global.glbUName);
            fg_ThucHien.SetDataSource(dtYeuCau, true);
            m_oFilter.SetDataSource(dtYeuCau);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_ThucHien.ApplyFilters();
            //DoiMau_fg_ThucHien();
            //DoiMauTrangThai(fg_ThucHien);
            Grouping_fg_ThucHien();
        }

        public void Grouping_fg_ThucHien()
        {
            //Cột hiển thị group
            fg_ThucHien.Tree.Column = fg_ThucHien.Cols["TenTaiSan"].Index;
            fg_ThucHien.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ThucHien.Tree.Show(1);
            //Cột bị group
            fg_ThucHien.Subtotal(AggregateEnum.Clear);
            fg_ThucHien.Subtotal(AggregateEnum.Count, 0, fg_ThucHien.Cols["ViTri"].Index, fg_ThucHien.Cols["ViTri"].Index, 1, "{0}");
            fg_ThucHien.AutoSizeRows();
            fg_ThucHien.AllowMerging = AllowMergingEnum.Nodes;
        }

        #endregion

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void fg_PhuTung_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg_PhuTung[e.Row, "IsEdit"] = true;
        }

        private void fg_PhuTung_DoubleClick(object sender, EventArgs e)
        {
            if (fg_PhuTung.Row < fg_PhuTung.Rows.Fixed)
            {
                return;
            }
            if (fg_PhuTung.AllowEditing == true)
            {
                var frm = new frmThayThePhuTung();
                frm.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                frm.iId_CapPhuTung = fg_PhuTung.GetIntValue(fg_PhuTung.Row, "ID");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    new Alert().ShowSuccess("Thay thế phụ tùng thành công.");
                    Load_fg_PhuTung();
                }
                else
                {
                    return;
                }
            }
        }

        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_PhuTung);
            //Load_fg_ThucHien();
        }

        private void fg_ThucHien_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                return;
            }
            Load_fg_PhuTung();
        }

        private void fg_PhuTung_Change_CellStyle()
        {

            if (fg_PhuTung.AllowEditing == true)
            {
                fg_PhuTung.Cols["KhoiLuongDaCap"].Style = fg_PhuTung.Styles["CustomStyle1"];
                fg_PhuTung.Cols["GhiChu"].Style = fg_PhuTung.Styles["CustomStyle2"];
            }
            else
            {
                fg_PhuTung.Cols["KhoiLuongDaCap"].Style = fg_PhuTung.Styles["CustomStyle3"];
                fg_PhuTung.Cols["GhiChu"].Style = fg_PhuTung.Styles["Normal"];
            }
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_PhuTung);
            //Load_fg_ThucHien();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_PhuTung);
            //Load_fg_ThucHien();
        }
        private void fg_ThucHien_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fg_PhuTung_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Delete)
            {
                if (fg_PhuTung.Row < 0)
                {
                    return;
                }
                clsSC_CapPhuTung cls = new clsSC_CapPhuTung();
                cls.lID = fg_PhuTung.GetIntValue(fg_PhuTung.Row, "ID");
                cls.Delete();
                new Alert().ShowSuccess("Xoá thành công");
                Load_fg_PhuTung();
            }

        }

        #endregion

        #region button
        private void btnReloadList_Click(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_PhuTung);
            Load_fg_ThucHien();
        }

        private void btnThongKeSL_Click(object sender, EventArgs e)
        {
            var frm = new frmThongKeSoLuongPhuTung();
            frm.daTuNgay = (DateTime)dtpTuNgay.Value;
            frm.daDenNgay = (DateTime)dtpDenNgay.Value;
            frm.Show();
        }

        private void btnThemMoi_PhuTung_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn yêu cầu sửa chữa cần cấp phụ tùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                if (cbbChiNhanh.EditValue == "")
                {
                    MessageBox.Show("Mời chọn chi nhánh!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SuaChua.YeuCau.frmSC_PhuTung_ThemMoi frm = new SuaChua.YeuCau.frmSC_PhuTung_ThemMoi();
                frm.iId_YeuCau = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
                frm.machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    new Alert().ShowSuccess("Đã cập nhật danh sách phụ tùng thành công.");
                    Load_fg_PhuTung();
                }
            }
        }

        private void btnCapKim_Click(object sender, EventArgs e)
        {
            frmCapNhat_PhatKim frm = new frmCapNhat_PhatKim();
            frm.ShowDialog();
        }

        private void btnCapNhatNhanh_Click(object sender, EventArgs e)
        {
            frmSC_CapPhatNhanh frm = new frmSC_CapPhatNhanh();
            frm.ShowDialog();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn yêu cầu sửa chữa cần cập nhật", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsSC_CapPhuTung phutung = new clsSC_CapPhuTung();
            bool updated = false;
            for (int i = fg_PhuTung.Rows.Fixed; i < fg_PhuTung.Rows.Count; i++)
            {
                if (fg_PhuTung.GetBoolValue(i, "IsEdit") == true)
                {
                    phutung.lID = fg_PhuTung.GetIntValue(i, "ID");
                    phutung.lID_YeuCau = fg_PhuTung.GetIntValue(i, "ID_YeuCau");
                    phutung.iID_ChungLoaiTS = fg_PhuTung.GetIntValue(i, "ID_ChungLoaiTS");
                    phutung.sDonViTinh = fg_PhuTung.GetDataDisplay(i, "DonViTinh");
                    phutung.fKhoiLuong = Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuong"));
                    phutung.sGhiChu = fg_PhuTung.GetDataDisplay(i, "GhiChu");
                    phutung.daNgayCap = GlobalModuls.Global.NgayLV();
                    phutung.bDaCap = true;
                    phutung.fKhoiLuongDaCap = Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuongDaCap"));

                    CellRange rg = fg_PhuTung.GetCellRange(i, fg_PhuTung.Cols["KhoiLuongDaCap"].Index, i, fg_PhuTung.Cols["KhoiLuongDaCap"].Index);
                    if (Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuongDaCap")) > Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuong")))
                    {
                        MessageBox.Show("Số lượng phụ tùng đã cấp không thể lớn hơn số lượng yêu cầu.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        rg.Style = fg_PhuTung.Styles["CustomStyle6"];
                        return;
                    }
                    if (Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuongDaCap")) < 0)
                    {
                        MessageBox.Show("Số lượng phụ tùng đã cấp không thể nhỏ hơn 0.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        rg.Style = fg_PhuTung.Styles["CustomStyle6"];
                        return;
                    }
                    if (fg_PhuTung.GetIntValue(i, "ID") != 0)
                    {
                        int iID = fg_PhuTung.GetIntValue(i, "ID");
                        double fKhoiLuongDaCap = Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuongDaCap"));
                        string sGhiChu = fg_PhuTung.GetDataDisplay(i, "GhiChu");
                        double fKhoiLuong = Convert.ToDouble(fg_PhuTung.GetData(i, "KhoiLuong"));
                        phutung.SC_CapPhuTung_Update(iID, fKhoiLuong, fKhoiLuongDaCap, sGhiChu);
                        updated = true;
                    }
                    if (fg_PhuTung.GetIntValue(i, "ID") == 0)
                    {
                        phutung.Insert();
                        updated = true;
                    }
                }
                if (fg_PhuTung.GetBoolValue(i, "IsDelete") == true)
                {
                    phutung.lID = fg_PhuTung.GetIntValue(i, "ID");
                    phutung.Delete();
                }
            }

            if (updated)
            {
                new Alert().ShowSuccess("Đã lưu thông tin thành công.");
                Load_fg_PhuTung();
            }

            LockEdit(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Load_fg_PhuTung();
            LockEdit(true);
        }

        private void LockEdit(bool block)
        {
            btnCapNhat.Visible = btnLuu.Visible = btnHuy.Visible = false;
            btnCapNhat.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;

            btnCapNhat.Visible = btnCapNhat.Enabled = btnThemMoi_PhuTung.Visible = btnThemMoi_PhuTung.Enabled = block;
            btnHuy.Visible = btnHuy.Enabled = btnLuu.Visible = btnLuu.Enabled = !block;

            fg_PhuTung.AllowEditing = !block;
            fg_PhuTung_Change_CellStyle();
        }
        #endregion
    }
}
