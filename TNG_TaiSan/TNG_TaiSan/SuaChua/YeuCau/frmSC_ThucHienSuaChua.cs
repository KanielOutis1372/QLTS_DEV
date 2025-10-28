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
using C1.Win.C1FlexGrid.Util.Styles;
using TNG_TaiSan.SuaChua.CapPhuTung;

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmSC_ThucHienSuaChua : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        private bool m_bCheck = false;

        public frmSC_ThucHienSuaChua()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_ThucHien);
            m_oFilter.AddFilterControl(txtTenTaiSan);
            m_oFilter.AddFilterControl(txtSoMay);
            fg_ThucHien.AutoSizeRow(0);

            //btnCapNhat.KiemTraChucNang(148);
            //btnHoanThanh.KiemTraChucNang(149);
            //btnThemMoi_PhuTung.KiemTraChucNang(150);
            //btnCapNhat_PhuTung.KiemTraChucNang(151);
            //xoáYêuCầuToolStripMenuItem.KiemTraChucNangMN(296);

        }

        private void frmSC_ThucHienSuaChua_Load(object sender, EventArgs e)
        {
            Load_Filter();
            txtBaoVang.Text = Properties.Settings.Default.timeBaoVang.ToString();
            txtBaoDo.Text = Properties.Settings.Default.timeBaoDo.ToString();
        }

        #region Load dữ liệu
        private void Load_Filter()
        {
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

            // tu ngay den ngay
            //dtpTuNgay2.Tag = dtpDenNgay2.Tag = 0;
            //DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            //DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            //dtpTuNgay2.Value = daTuNgay;
            //dtpDenNgay2.Value = daDenNgay;
            //dtpTuNgay2.Tag = dtpDenNgay2.Tag = 1;

            //Trang thai
            clsDanhMucChung danhMuc = new clsDanhMucChung();
            DataTable dtTT = danhMuc.DanhSachTheoNhom("TrangThaiYeuCauSuaChua");
            DataRow newRowTT = dtTT.NewRow();
            newRowTT[0] = 0;
            newRowTT[1] = "Tất cả";
            dtTT.Rows.InsertAt(newRowTT, 0);
            cbbTrangThai.Properties.DataSource = dtTT;
            cbbTrangThai.EditValue = 0;
            cbbTrangThai.Tag = 1;
        }

        private void Load_fg_ThucHien()
        {
            //if (dtpTuNgay2.Value == null || dtpDenNgay2.Value == null || cbbChiNhanh.EditValue == null || cbbTrangThai.EditValue == null)
            //    return;
            clsSC_YeuCau yeuCau = new clsSC_YeuCau();
            DataTable dtYeuCau = yeuCau.ThucHienSuaChua_PhanQuyen_MaNS((DateTime)dtpTuNgay2.Value,
                                                                    (DateTime)dtpDenNgay2.Value, Convert.ToString(cbbChiNhanh.EditValue),
                                                                    Convert.ToInt32(cbbTrangThai.EditValue), GlobalModuls.Global.glbUName);
            fg_ThucHien.SetDataSource(dtYeuCau, true);
            m_oFilter.SetDataSource(dtYeuCau);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            DoiMau_fg_ThucHien();
            fg_ThucHien.ApplyFilters();
            fg_ThucHien.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "ViTri");
            fg_ThucHien.Tree.Show(3);
            fg_ThucHien.FlexGrid_RemoveZero("SoPhut", "SLPhuTung");

        }

        private void Load_fg_noidung()
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                return;
            }
            clsSC_NoiDung_SC_Append noidung = new clsSC_NoiDung_SC_Append();
            DataTable dt = noidung.SelectAll_By_idYC(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"));

            clsSC_YeuCau yc = new clsSC_YeuCau();
            int lID = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
            DataTable dtyc = yc.SC_YeuCau_SelectOne(lID);
          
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

        private void TrangThai()
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau yc = new clsSC_YeuCau();
            int lID = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
            DataTable dtyc = yc.SC_YeuCau_SelectOne(lID);
            if (dtyc.Rows.Count > 0)
            {
                int iIddmTrangThai = Convert.ToInt32(dtyc.Rows[0]["iddmTrangThai"]);
                switch (iIddmTrangThai)
                {
                    case 15://Chờ tiếp nhận
                        btnCapNhat.Enabled = btnTaiDuLieu.Enabled  = true;
                        btnHoanThanh.Enabled = false;
                        btnHuyHoanThanh.Enabled = false;
                        m_bCheck = false;
                        break;
                    case 16://Đang sửa chữa
                        btnCapNhat.Enabled = btnTaiDuLieu.Enabled  = true;
                        btnHoanThanh.Visible = btnHoanThanh.Enabled = true;
                        btnHuyHoanThanh.Enabled = false;
                        m_bCheck = false;
                        break;
                    case 17://Đã hoàn thành
                        btnCapNhat.Enabled = false;
                        btnHoanThanh.Visible = false;
                        btnHuyHoanThanh.Visible = btnHuyHoanThanh.Enabled = true;
                        m_bCheck = true;
                        break;
                    case 18://Đã hủy
                        btnCapNhat.Enabled = btnTaiDuLieu.Enabled = true;
                        btnHoanThanh.Visible = btnHoanThanh.Enabled = true;
                        btnHuyHoanThanh.Enabled = false;
                        m_bCheck = false;
                        break;
                    default:
                        break;
                }
            }
        }

        private void TrangThai_ccbTrangThai()
        {

            switch (Convert.ToString(cbbTrangThai.EditValue))
            {
                case "0":
                    btnCapNhat.Enabled = btnTaiDuLieu.Enabled =  true;
                    btnHoanThanh.Visible = btnHoanThanh.Enabled = true;
                    btnHuyHoanThanh.Enabled = false;
                    m_bCheck = false;
                    break;
                case "15":
                    btnCapNhat.Enabled = btnTaiDuLieu.Enabled =  true;
                    btnHoanThanh.Enabled = false;
                    btnHuyHoanThanh.Enabled = false;
                    m_bCheck = false;
                    break;
                case "16":
                    btnCapNhat.Enabled = btnTaiDuLieu.Enabled =  true;
                    btnHoanThanh.Visible = btnHoanThanh.Enabled = true;
                    btnHuyHoanThanh.Enabled = false;
                    m_bCheck = false;
                    break;
                case "17":
                    btnCapNhat.Enabled =  false;
                    btnHoanThanh.Visible = false;
                    btnHuyHoanThanh.Visible = btnHuyHoanThanh.Enabled = true;
                    m_bCheck = true;
                    break;
                case "18":
                    btnCapNhat.Enabled = btnTaiDuLieu.Enabled = true;
                    btnHoanThanh.Visible = btnHoanThanh.Enabled = true;
                    btnHuyHoanThanh.Enabled = false;
                    m_bCheck = false;
                    break;
                default:
                    break;
            }
        }

        private void DoiMau_fg_ThucHien()
        {
            for (int i = fg_ThucHien.Rows.Fixed; i < fg_ThucHien.Rows.Count; i++)
            {
                CellRange rg = fg_ThucHien.GetCellRange(i, fg_ThucHien.Cols["SoPhut"].Index, i, fg_ThucHien.Cols["SoPhut"].Index);
                //Trạng thái chờ tiếp nhận
                if (fg_ThucHien.GetIntValue(i, "iddmTrangThai") == 15
                    && fg_ThucHien.GetIntValue(i, "SoPhut_YeuCau") > Properties.Settings.Default.timeBaoVangYC
                    && fg_ThucHien.GetIntValue(i, "SoPhut_YeuCau") < Properties.Settings.Default.timeBaoDoYC)
                {
                    rg.Style = fg_ThucHien.Styles["CustomStyle1"];
                    fg_ThucHien[i, "SoPhut"] = fg_ThucHien.GetDataDisplay(i, "SoPhut_YeuCau");
                }

                if (fg_ThucHien.GetIntValue(i, "iddmTrangThai") == 15
                    && fg_ThucHien.GetIntValue(i, "SoPhut_YeuCau") > Properties.Settings.Default.timeBaoDoYC)
                {
                    rg.Style = fg_ThucHien.Styles["CustomStyle2"];
                    fg_ThucHien[i, "SoPhut"] = fg_ThucHien.GetDataDisplay(i, "SoPhut_YeuCau");
                }

                //Trạng thái đang sửa
                if (fg_ThucHien.GetIntValue(i, "iddmTrangThai") == 16
                    && fg_ThucHien.GetIntValue(i, "SoPhut_DangSua") > Properties.Settings.Default.timeBaoVang
                    && fg_ThucHien.GetIntValue(i, "SoPhut_DangSua") < Properties.Settings.Default.timeBaoDo)
                {
                    rg.Style = fg_ThucHien.Styles["CustomStyle1"];
                    fg_ThucHien[i, "SoPhut"] = fg_ThucHien.GetDataDisplay(i, "SoPhut_DangSua");
                }

                if (fg_ThucHien.GetIntValue(i, "iddmTrangThai") == 16
                    && fg_ThucHien.GetIntValue(i, "SoPhut_DangSua") > Properties.Settings.Default.timeBaoDo)
                {
                    rg.Style = fg_ThucHien.Styles["CustomStyle2"];
                    fg_ThucHien[i, "SoPhut"] = fg_ThucHien.GetDataDisplay(i, "SoPhut_DangSua");
                }
                //Trạng thái đã sửa xong
                if (fg_ThucHien.GetIntValue(i, "iddmTrangThai") == 17)
                {
                    fg_ThucHien[i, "SoPhut"] = fg_ThucHien.GetDataDisplay(i, "SoPhut_DaSua");
                }
            }
        }

        private void Load_fg_NoiDung()
        {

        }

        private void Load_fg_PhuTung()
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau yeuCau = new clsSC_YeuCau();
            DataTable dtPhuTung = yeuCau.DanhSachPhuTungThayThe(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"));

            // danh sách phiếu xuất
            DataTable dtPX = yeuCau.DanhSachPhieuXuat(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"));
        }

        #endregion

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void dtpTuNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void dtpDenNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void fg_ThucHien_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                return;
            }
            Load_fg_PhuTung();
            TrangThai();
            Load_fg_noidung();
        }


        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fg_ThucHien();
            TrangThai_ccbTrangThai();
        }

        private void dtpTuNgay2_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void dtpDenNgay2_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }
        private void fg_ThucHien_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }
        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                MessageBox.Show("Chọn tài sản muốn cập nhật phụ tùng!!!");
                return;
            }
            frmSC_PhuTung_ThemMoi frmChon = new frmSC_PhuTung_ThemMoi();
            frmChon.iId_YeuCau = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
            frmChon.ShowDialog();
            Load_fg_PhuTung();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
            Load_fg_PhuTung();
            
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                MessageBox.Show("Chọn tài sản muốn cập nhật!!!");
                return;
            }
            if (fg_ThucHien.GetIntValue(fg_ThucHien.Row, "iddmTrangThai") != 16)
            {
                if (MessageBox.Show("Yêu cầu này không ở trạng thái đang sửa chữa. \nBạn chắc chắn muốn cập nhật?", "Thông báo:", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;
            }

            frmCapNhat_NhanVienThucHien frmNhanVien = new frmCapNhat_NhanVienThucHien();
            frmNhanVien.sMaChiNhanh = Convert.ToString(fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "MaChiNhanh"));
            frmNhanVien.iID_ViTri = Convert.ToInt32(fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "ID_ViTri"));
            frmNhanVien.sNhanVienYeuCau = fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "NhanVienYeuCau");
            frmNhanVien.sNhanVienThucHien = fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "TH_NhanVien");
            frmNhanVien.dThoiGianYeuCau = Convert.ToDateTime(fg_ThucHien.GetData(fg_ThucHien.Row, "ThoiGianYeuCau"));
            if (!string.IsNullOrEmpty(fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "TH_ThoiGianBatDau")))
            {
                frmNhanVien.dThoiGianBatDau = Convert.ToDateTime(fg_ThucHien.GetData(fg_ThucHien.Row, "TH_ThoiGianBatDau"));
            }
            if (!string.IsNullOrEmpty(fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "TH_ThoiGianHoanThanh")))
            {
                frmNhanVien.dThoiGianHoanThanh = Convert.ToDateTime(fg_ThucHien.GetData(fg_ThucHien.Row, "TH_ThoiGianHoanThanh"));
            }
            frmNhanVien.sMoTaLoi = fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "MoTaLoi");
            frmNhanVien.iID_TaiSan = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID_TaiSan");
            frmNhanVien.sTenTaiSan = fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "TenTaiSan");
            frmNhanVien.iD_TrangThai = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "iddmTrangThai");
            frmNhanVien.ShowDialog();

            Load_fg_ThucHien();
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                MessageBox.Show("Chọn tài sản muốn xác nhận hoàn thành!!!");
                return;
            }
            clsSC_YeuCau suachua = new clsSC_YeuCau();
            int lID = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
            DataTable dt = suachua.SC_YeuCau_SelectOne(lID);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["TH_NhanVien"].ToString() == "")
                {
                    MessageBox.Show("Hãy cập nhật nhân viên thực hiện trước khi xác nhận hoàn thành!!!");
                    return;
                }
                if (dt.Rows[0]["TH_ThoiGianBatDau"].ToString() == "")
                {
                    MessageBox.Show("Hãy cập nhật thời gian thực hiện trước khi xác nhận hoàn thành!!!");
                    return;
                }
                if (dt.Rows[0]["TH_ThoiGianHoanThanh"].ToString() == "")
                {
                    MessageBox.Show("Hãy cập nhật thời gian hoàn thành trước khi xác nhận hoàn thành!!!");
                    return;
                }
                m_bCheck = true;
                try
                {
                    int iIddmTrangThai = 17;
                    suachua.SC_YeuCau_Update_WID(lID, iIddmTrangThai);
                    new Alert().ShowSuccess("Hoàn thành sửa chữa");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Load_fg_ThucHien();
            TrangThai();
        }

        private void btnHuyHoanThanh_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0 || fg_ThucHien.Rows[fg_ThucHien.Row].IsNode == true)
            {
                MessageBox.Show("Chọn tài sản muốn huỷ hoàn thành!!!");
                return;
            }

            clsSC_YeuCau suachua = new clsSC_YeuCau();
            int lID = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
            DataTable dt = suachua.SC_YeuCau_SelectOne(lID);
            if (dt.Rows.Count > 0)
            {
               try
                {
                    int iIddmTrangThai = 18;
                    suachua.SC_YeuCau_Update_WID(lID, iIddmTrangThai);
                    new Alert().ShowSuccess("Hoàn thành sửa chữa");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Load_fg_ThucHien();
            TrangThai();
        }

        private void btnHuyPhuTung_Click(object sender, EventArgs e)
        {
            Load_fg_PhuTung();
        }

        private void btnThemMoi_PhuTung_Click(object sender, EventArgs e)
        {
            //if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            //{
            //    MessageBox.Show("Mời chọn chi nhánh!!");
            //    return;
                
            //}
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn yêu cầu sửa chữa cần cấp phụ tùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                frmSC_PhuTung_ThemMoi frm = new frmSC_PhuTung_ThemMoi();
                frm.iId_YeuCau = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID");
                frm.machinhanh = fg_ThucHien.GetDataDisplay(fg_ThucHien.Row, "MaChiNhanh");
                //if (dtDaco != null && dtDaco.Rows.Count > 0)
                //{
                //    frm.dtDaCo = fg_PhuTung.ToDataTable();
                //}
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    new Alert().ShowSuccess("Đã cập nhật danh sách phụ tùng thành công.");
                    Load_fg_PhuTung();
                }
            }
        }

        private void btnApDung_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.timeBaoVang = Convert.ToInt32(txtBaoVang.Text);
            Properties.Settings.Default.timeBaoDo = Convert.ToInt32(txtBaoDo.Text);
            Properties.Settings.Default.Save();

            Load_fg_ThucHien();
        }

        private void btnReloadList_Click(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void xoáYêuCầuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0)
            {
                return;
            }
            clsSC_YeuCau cls = new clsSC_YeuCau();
            cls.Xoa(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"));

            new Alert().ShowSuccess("Xoá thành công");

            Load_fg_ThucHien();

        }
       
        private void btnTaoPhieuXuat_Click(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < fg_ThucHien.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn yêu cầu sửa chữa cần tạo phiếu xuất", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsSC_YeuCau cls = new clsSC_YeuCau();
            cls.TaoPhieuXuatSuDungTuDong(fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID"), GlobalModuls.Global.glbUName);
            new Alert().ShowSuccess("Tạo phiếu xuất thành công");
            Load_fg_PhuTung();
        }
        #endregion

        private void btnCapPhatNhanh_Click(object sender, EventArgs e)
        {
            frmSC_CapPhatNhanh frm = new frmSC_CapPhatNhanh();
            frm.ShowDialog();
        }

        private void btnThongKeSL_Click(object sender, EventArgs e)
        {
            var frm = new frmThongKeSoLuongPhuTung();
            frm.daTuNgay = (DateTime)dtpTuNgay2.Value;
            frm.daDenNgay = (DateTime)dtpDenNgay2.Value;
            frm.ShowDialog();
        }
    }
}
