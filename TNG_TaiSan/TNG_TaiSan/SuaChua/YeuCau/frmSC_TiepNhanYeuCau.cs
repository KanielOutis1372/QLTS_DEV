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

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmSC_TiepNhanYeuCau : Form
    {
        public frmSC_TiepNhanYeuCau()
        {
            InitializeComponent();
            fg.AllowEditing = false;
            //btnThemMoi.KiemTraChucNang(143);
            //btnCapNhat.KiemTraChucNang(144);
            //btnTiepNhan.KiemTraChucNang(145);
            //btnHuyTiepNhan.KiemTraChucNang(146);
        }

        private void frmSC_TiepNhanYeuCau_Load(object sender, EventArgs e)
        {
            txtBaoVang.Text = Properties.Settings.Default.timeBaoVangYC.ToString();
            txtBaoDo.Text = Properties.Settings.Default.timeBaoDoYC.ToString();

            //Từ ngày
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            //DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month - 1, GlobalModuls.Global.NgayLV().Day);
            //DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(1);
            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            LoadFilter();
            TrangThai();
        }

        #region LOAD DATA
        private void LoadFilter()
        {
            //Chi nhánh
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;

            //Trạng thái
            clsDanhMucChung danhMuc = new clsDanhMucChung();
            DataTable dtTT = danhMuc.DanhSachTheoNhom("TrangThaiYeuCauSuaChua");
            DataRow newRowTT = dtTT.NewRow();
            newRowTT[0] = 0;
            newRowTT[1] = "Tất cả";
            dtTT.Rows.InsertAt(newRowTT, 0);
            cbbTrangThai.Properties.DataSource = dtTT;
            cbbTrangThai.Tag = 0;
            cbbTrangThai.Tag = 1;
            cbbTrangThai.EditValue = 0;
        }

        private void Load_fg()
        {
            if (cbbChiNhanh.EditValue == null || cbbTrangThai.EditValue == null
                || cbbChiNhanh.Tag.ToString() == "0" || cbbTrangThai.Tag.ToString() == "0")
            {
                return;
            }
            clsSC_YeuCau map = new clsSC_YeuCau();
            DataTable dtKh = map.DanhSachYeuCau_PhanQuyen_MaNS(Convert.ToString(cbbChiNhanh.EditValue),
                                                                (int)cbbTrangThai.EditValue, GlobalModuls.Global.glbUName,
                                                                (DateTime)dtpTuNgay.Value,
                                                                (DateTime)dtpDenNgay.Value);

            fg.SetDataSource(dtKh, true);
            fg.FlexGrid_AddGroup("TenTaiSan", "ViTri", "{0}", 0);

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                CellRange rg = fg.GetCellRange(i, fg.Cols["SoPhutYC"].Index, i, fg.Cols["SoPhutYC"].Index);

                if (fg.GetIntValue(i, "iddmTrangThai") == 15
                    && fg.GetIntValue(i, "SoPhut_YeuCau") > Properties.Settings.Default.timeBaoVangYC
                    && fg.GetIntValue(i, "SoPhut_YeuCau") < Properties.Settings.Default.timeBaoDoYC)
                {
                    rg.Style = fg.Styles["CustomStyle1"];
                    fg[i, "SoPhutYC"] = fg.GetDataDisplay(i, "SoPhut_YeuCau");
                }

                if (fg.GetIntValue(i, "iddmTrangThai") == 15
                    && fg.GetIntValue(i, "SoPhut_YeuCau") > Properties.Settings.Default.timeBaoDoYC)
                {
                    rg.Style = fg.Styles["CustomStyle2"];
                    fg[i, "SoPhutYC"] = fg.GetDataDisplay(i, "SoPhut_YeuCau");
                }
            }
        }

        private void TrangThai()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau yc = new clsSC_YeuCau();
            int lID = fg.GetIntValue(fg.Row, "ID");
            DataTable dtyc = yc.SC_YeuCau_SelectOne(lID);
            if (dtyc.Rows.Count > 0)
            {
                int iIddmTrangThai = Convert.ToInt32(dtyc.Rows[0]["iddmTrangThai"]);
                switch (iIddmTrangThai)
                {
                    case 15:
                        btnCapNhat.Enabled = btnTaiDuLieu.Enabled = btnThemMoi.Enabled = btnTiepNhan.Enabled = true;
                        btnHuyTiepNhan.Enabled = false;
                        break;
                    case 16:
                        btnCapNhat.Enabled = btnTiepNhan.Enabled = false;
                        btnHuyTiepNhan.Enabled = true;
                        break;
                    case 17:
                        btnCapNhat.Enabled = btnTiepNhan.Enabled = btnHuyTiepNhan.Enabled = false;
                        btnTaiDuLieu.Enabled = btnThemMoi.Enabled = true;
                        break;
                    case 18:
                        btnCapNhat.Enabled = btnTiepNhan.Enabled = btnHuyTiepNhan.Enabled = false;
                        btnTaiDuLieu.Enabled = btnThemMoi.Enabled = true;
                        break;
                    default:
                        break;
                }
            }
        }

        #endregion

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            TrangThai();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTuNgay.Tag.ToString() == "1")
            {
                Load_fg();
            }
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpDenNgay.Tag.ToString() == "1")
            {
                Load_fg();
            }
        }
        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmSC_ThemMoiYeuCau frm = new frmSC_ThemMoiYeuCau();
            frm.MaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                new Alert().ShowSuccess("Tạo yêu cầu thành công.");
                Load_fg();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            }
            int idYeuCau = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID"));
            frmSC_CapNhatYeuCau frmCapNhat = new frmSC_CapNhatYeuCau();
            frmCapNhat.idYeuCau = idYeuCau;
            if (frmCapNhat.ShowDialog() == DialogResult.OK)
            {
                Load_fg();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {

        }

        private void btnTiepNhan_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau suachua = new clsSC_YeuCau();
            int lID = fg.GetIntValue(fg.Row, "ID");
            DataTable dt = suachua.SC_YeuCau_SelectOne(lID);
            if (dt.Rows.Count > 0)
            {
                try
                {
                    int iIddmTrangThai = 16;
                    suachua.SC_YeuCau_Update_WID(lID, iIddmTrangThai);
                    new Alert().ShowSuccess("Tiếp nhận yêu cầu thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Load_fg();
            TrangThai();
        }

        private void btnHuyTiepNhan_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsSC_YeuCau suachua = new clsSC_YeuCau();
            int lID = fg.GetIntValue(fg.Row, "ID");
            DataTable dt = suachua.SC_YeuCau_SelectOne(lID);
            if (dt.Rows.Count > 0)
            {
                try
                {
                    int iIddmTrangThai = 15;
                    suachua.SC_YeuCau_Update_WID(lID, iIddmTrangThai);
                    new Alert().ShowSuccess("Tiếp nhận yêu cầu thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Load_fg();
            TrangThai();
        }

        private void btnApDung_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.timeBaoVangYC = Convert.ToInt32(txtBaoVang.Text);
            Properties.Settings.Default.timeBaoDoYC = Convert.ToInt32(txtBaoDo.Text);
            Properties.Settings.Default.Save();

            Load_fg();
        }

        private void btnTaiDuLieu_Click_1(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion
    }
}
