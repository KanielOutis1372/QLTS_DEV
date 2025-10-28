using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmThongKeSoLuongPhuTung : Form
    {
        public DateTime daTuNgay, daDenNgay;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public string sMaChiNhanh = "";
        public int iID_Kho = 0, iID_LoaiTaiSan = 0;
        public frmThongKeSoLuongPhuTung()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fgCapPhat);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);

            fgCapPhat.AllowEditing = false;
        }

        private void frmThongKeSoLuongPhuTung_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_CapPhat_EditValueChanged;
            cbbKho.EditValueChanged -= cbbKho_EditValueChanged;
            dtpTuNgay2.ValueChanged -= dtpTuNgay2_ValueChanged;
            dtpDenNgay2.ValueChanged -= dtpDenNgay2_ValueChanged;
            cbbViTri.EditValueChanged -= cbbViTri_EditValueChanged;
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = sMaChiNhanh;

            dtpTuNgay2.Tag = dtpDenNgay2.Tag = 0;
            DateTime daTuNgay2 = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay2 = daTuNgay2.AddMonths(1).AddDays(-1);
            dtpTuNgay2.Value = daTuNgay2;
            dtpDenNgay2.Value = daDenNgay2;
            dtpTuNgay2.Tag = dtpDenNgay2.Tag = 1;

            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh_v2(Convert.ToString(cbbChiNhanh.EditValue));
            DataRow dRow2 = dtViTri.NewRow();
            dRow2[0] = 0;
            dRow2[1] = "Tất cả";
            dtViTri.Rows.InsertAt(dRow2, 0);
            cbbViTri.Properties.DataSource = dtViTri;
            cbbViTri.EditValue = 0;

            DataTable dtKho = new clsDM_KhoTaiSan().pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            DataRow newRowK = dtKho.NewRow();
            newRowK[0] = 0;
            newRowK[1] = "Tất cả";
            dtKho.Rows.InsertAt(newRowK, 0);
            cbbKho.Properties.DataSource = dtKho;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            cbbKho.EditValue = iID_Kho;
            //if (dtKho.Rows.Count > 0)
            //{
            //    cbbKho.EditValue = dtKho.Rows[0]["ID_DMKhoTS"];
            //}

            clsDanhMucChung chung = new clsDanhMucChung();
            DataTable dtNhanVien = chung.DanhSachNhanVien_TheoMaChiNhanh("");
            cbbNhanVienNhan.Properties.DataSource = dtNhanVien;
            cbbNhanVienNhan.EditValue = null;


            cbbChiNhanh.EditValueChanged += cbbChiNhanh_CapPhat_EditValueChanged;
            cbbKho.EditValueChanged += cbbKho_EditValueChanged;
            dtpTuNgay2.ValueChanged += dtpTuNgay2_ValueChanged;
            dtpDenNgay2.ValueChanged += dtpDenNgay2_ValueChanged;
            cbbViTri.EditValueChanged += cbbViTri_EditValueChanged;

            Load_fgCapPhat();
            Check_ChotSo2();
        }

        #region cap phat nhanh

        private void Load_fgCapPhat()
        {
            clsSC_CapPhatNhanh capphat = new clsSC_CapPhatNhanh();
            DataTable dt = capphat.DanhSachCapPhat(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbKho.EditValue),
                                                   Convert.ToDateTime(dtpTuNgay2.Value), Convert.ToDateTime(dtpDenNgay2.Value)
                                                   , Convert.ToInt32(cbbViTri.EditValue));
            fgCapPhat.SetDataSource(dt, true);
            //fgCapPhat.AddSummaryRowAuto();
            fgCapPhat.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai");
            fgCapPhat.Tree.Show(3);
        }

        private void cbbChiNhanh_CapPhat_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh_v2(Convert.ToString(cbbChiNhanh.EditValue));
            DataRow dRow2 = dtViTri.NewRow();
            dRow2[0] = 0;
            dRow2[1] = "Tất cả";
            dtViTri.Rows.InsertAt(dRow2, 0);
            cbbViTri.Properties.DataSource = dtViTri;
            cbbViTri.EditValue = 0;

            DataTable dtKho = new clsDM_KhoTaiSan().pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            DataRow newRowK = dtKho.NewRow();
            newRowK[0] = 0;
            newRowK[1] = "Tất cả";
            dtKho.Rows.InsertAt(newRowK, 0);
            cbbKho.Properties.DataSource = dtKho;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dtKho.Rows.Count > 0)
            {
                cbbKho.EditValue = dtKho.Rows[0]["ID_DMKhoTS"];
            }

            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void dtpTuNgay2_ValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void dtpDenNgay2_ValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void fgCapPhat_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (btnCapNhat.Visible == true)
            {
                e.Cancel = true;
            }
        }

        private void Button_Edit(bool b)
        {
            btnCapNhat.Visible = btnXoa.Visible = btnCapNhat.Enabled = btnXoa.Enabled = b;
            btnLuu.Visible = btnHuy.Visible = !b;
            fgCapPhat.AllowEditing = !b;
        }
        #endregion

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            Button_Edit(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Button_Edit(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (fgCapPhat.Row < 0)
            {
                MessageBox.Show("Mời chọn phụ tùng muốn chỉnh sửa!!!");
                return;
            }
            clsSC_CapPhatNhanh capphat = new clsSC_CapPhatNhanh();

            for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            {
                if (fgCapPhat.GetBoolValue(i, "IsEdit") == true)
                {
                    capphat.iID = fgCapPhat.GetIntValue(i, "ID");
                    DataTable dt = capphat.SelectOne();
                    if (dt.Rows.Count > 0)
                    {
                        capphat.fSoLuong = Convert.ToDouble(fgCapPhat.GetData(i, "SoLuong"));
                        capphat.sGhiChu = fgCapPhat.GetDataDisplay(i, "GhiChu");
                        capphat.Update();
                    }

                }
            }
            Load_fgCapPhat();
            new Alert().ShowSuccess("Cập nhật thành công");

            Button_Edit(true);
        }

        private void fgCapPhat_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (btnCapNhat.Visible == false)
            {
                fgCapPhat[e.Row, "IsEdit"] = true;
                //if (fgCapPhat.Cols[e.Col].Name == "IsChotSo")
                //{

                //}
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            //fgCapPhat.HideSelectedRows();
            //fgCapPhat.SetSTT();
            clsSC_CapPhatNhanh capphat = new clsSC_CapPhatNhanh();
            //for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            //{
            //    if (fgCapPhat.GetBoolValue(i,"IsDelete") == true)
            //    {
            //        capphat.iID = fgCapPhat.GetIntValue(i, "ID");
            //        capphat.Delete();
            //    }
            //}

            capphat.iID = fgCapPhat.GetIntValue(fgCapPhat.Row, "ID");
            capphat.Delete();

            Load_fgCapPhat();
            new Alert().ShowSuccess("Xoá thành công");
        }

        private void btnChotSo_Click_1(object sender, EventArgs e)
        {
            var rangeDay = (DateTime)dtpDenNgay2.Value - (DateTime)dtpTuNgay2.Value;
            if (rangeDay.TotalDays > 31)
            {
                MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsSC_CapPhuTung cls = new clsSC_CapPhuTung();
        }

        private void btnChot_2_Click(object sender, EventArgs e)
        {
            var rangeDay = (DateTime)dtpDenNgay2.Value - (DateTime)dtpTuNgay2.Value;
            if (rangeDay.TotalDays > 31)
            {
                MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
            for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            {
                if (fgCapPhat.GetBoolValue(i, "IsChotSo") == false)
                {
                    cls.Update_ChotSo(fgCapPhat.GetIntValue(i, "ID"), true);
                }
            }
            new Alert().ShowSuccess("Đã chốt sổ");
            Load_fgCapPhat();
            Check_ChotSo2();
        }

        private void btnBoChot_2_Click(object sender, EventArgs e)
        {
            clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
            for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            {
                if (fgCapPhat.GetBoolValue(i, "IsChotSo") == true)
                {
                    cls.Update_ChotSo(fgCapPhat.GetIntValue(i, "ID"), false);
                }
            }
            new Alert().ShowWarning("Đã bỏ chốt sổ");
            Load_fgCapPhat();
            Check_ChotSo2();
        }

        private void Check_ChotSo2()
        {
            int demChot = 0;
            int demBoChot = 0;
            for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            {
                if (i <= 1) continue;
                if (fgCapPhat.Rows[i].IsNode) continue;
                if (fgCapPhat.GetBoolValue(i, "IsChotSo") == true)
                {
                    demChot++;
                }
                if (fgCapPhat.GetBoolValue(i, "IsChotSo") == false)
                {
                    demBoChot++;
                }
            }

            if (demBoChot < demChot)
            {
                btnChot_2.Enabled = false;
                btnBoChot_2.Enabled = true;
            }
            else
            {
                btnChot_2.Enabled = true;
                btnBoChot_2.Enabled = false;
            }

        }

        private void btnTaoPhieuXuat_Click(object sender, EventArgs e)
        {
            //ctmTaoPhieuXuat.Visible = true;
            //// Lấy vị trí tuyệt đối của DropDownButton trên màn hình
            //Point location = btnTaoPhieuXuat.PointToScreen(Point.Empty);

            //// Đặt vị trí hiển thị của ContextMenuStrip dưới DropDownButton
            //ctmTaoPhieuXuat.Show(location.X, location.Y + btnTaoPhieuXuat.Height);
            TaoPhieuXuatTuDong();
        }

        private void TaoPhieuXuatTuDong()
        {
            
            if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (Convert.ToInt32(cbbKho.EditValue) == 0)
            {
                MessageBox.Show("Mời chọn kho tài sản!!!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
         
            if (Convert.ToInt32(cbbViTri.EditValue) == 0)
            {
                DialogResult res = MessageBox.Show("Bạn có muốn lập phiếu xuất chung cho tất cả vị trí của chi nhánh " + cbbChiNhanh.Text + "?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    ThucHienTaoPhieuXuat();
                }
            }
            else ThucHienTaoPhieuXuat();
            
        }

        private void ThucHienTaoPhieuXuat()
        {
            int iID_PhieuXuat = 0;
            var rangeDay = (DateTime)dtpDenNgay2.Value - (DateTime)dtpTuNgay2.Value;
            if (rangeDay.TotalDays > 31)
            {
                MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int dem = 0;
            for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
            {
                if (fgCapPhat.GetBoolValue(i, "IsChotSo") == true)
                {
                    dem++;
                }
            }
            
            if ((fgCapPhat.Rows.Count > 1 && dem == 0) )
            {
                MessageBox.Show("Hãy chốt sổ phụ tùng(VTK) trong tháng trước khi tạo phiếu xuất");
                return;
            }

            iID_PhieuXuat = 338;

            clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
            cls.PhieuXuatSuDung_TuDong(Convert.ToString(cbbChiNhanh.EditValue),
                                       GlobalModuls.Global.glbUName, Convert.ToDateTime(dtpTuNgay2.Value),
                                       Convert.ToDateTime(dtpDenNgay2.Value),
                                       iID_PhieuXuat, Convert.ToInt32(cbbKho.EditValue), Convert.ToInt32(cbbViTri.EditValue));
            Load_fgCapPhat();

            new Alert().ShowSuccess("Tạo phiếu xuất sử dụng thành công");
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue.ToString() == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                return;
            }
            
            var rangeDay = (DateTime)dtpDenNgay2.Value - (DateTime)dtpTuNgay2.Value;
            if (rangeDay.TotalDays > 31)
            {
                MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmCapPhuTung_ChotSoBoSung frm = new frmCapPhuTung_ChotSoBoSung();
            frm.tungay = (DateTime)dtpTuNgay2.Value;
            frm.denngay = (DateTime)dtpDenNgay2.Value;
            frm.machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.ShowDialog();
        }

        private void tsmXuatCapUng_Click(object sender, EventArgs e)
        {
            //TaoPhieuXuatTuDong(362);
        }

        private void tsmXuatSD_Click(object sender, EventArgs e)
        {
            //TaoPhieuXuatTuDong(1);
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fgCapPhat();
            Check_ChotSo2();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
    }
}
