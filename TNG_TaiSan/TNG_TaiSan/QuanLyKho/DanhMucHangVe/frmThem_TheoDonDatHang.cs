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

namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    public partial class frmThem_TheoDonDatHang : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public string sMaChiNhanh = "";

        public frmThem_TheoDonDatHang()
        {
            InitializeComponent();
            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);
            fg.AutoSizeRow(0);
        }

        private void frmThem_TheoDonDatHang_Load(object sender, EventArgs e)
        {
            dtpNgayNhap.Value = GlobalModuls.Global.NgayLV().Date;
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            if (sMaChiNhanh != "")
            {
                cbbChiNhanh.EditValue = sMaChiNhanh;
            }
            Load_ccbDonDatHang();
            //Load_SoListNhap();
            DataTable dt = cls.TaoMaSoMacDinh_v2("ListNhap", "");
            if (dt.Rows.Count > 0)
            {
                txtSoList.Text = dt.Rows[0]["MaSo"].ToString();
            }
            dtpNgayNhap.Value = DateTime.Now;
        }

        #region Load du lieu
        private void Load_fg_TheoDonDatHang()
        {
            try
            {
                if (cbbChiNhanh.EditValue == null)
                {
                    return;
                }
                clsListNhap cls = new clsListNhap();
                DataTable dt = cls.GetListNhap_WID_DonDatHang(Convert.ToInt32(cbbDonDatHang.EditValue), Convert.ToString(cbbChiNhanh.EditValue));
                fg.SetDataSource(dt, true);
                fg.AddSummaryRowAuto();

                fg.Cols["SoLuong"].Style = fg.Styles["CustomStyle1"];
                fg.AutoSizeRows();

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    fg.SetData(i, "SoLuong", fg.GetIntValue(i, "SL_ChuaNhap"));
                }
            }
            catch { }
        }

        private void Load_ccbDonDatHang()
        {
            clsDonDatHang donhang = new clsDonDatHang();
            cbbDonDatHang.Properties.DataSource = donhang.DonDatHang_CanTaoListNhap();
        }
        #endregion

        #region sự kiện
        private void cbbDonDatHang_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                cbbDonDatHang.EditValue = 0;
                return;
            }
            else
            {
                Load_fg_TheoDonDatHang();
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.GetIntValue(e.Row, fg.Cols["SoLuong"].Index) < 0)
            {
                new Alert().ShowWarning("Số lượng chủng loại dòng " + e.Row + " không thể nhỏ hơn 0, vui lòng nhập lại");
                //fg.SetData(e.Row, "SoLuong", 0);
                CellRange rg = fg.GetCellRange(e.Row, fg.Cols["SoLuong"].Index, e.Row, fg.Cols["SoLuong"].Index);
                rg.Style = fg.Styles["CustomStyle2"];
            }
            else
            {
                if (fg.GetIntValue(e.Row, fg.Cols["SL_ChuaNhap"].Index) < fg.GetIntValue(e.Row, fg.Cols["SoLuong"].Index))
                {
                    new Alert().ShowWarning("Số lượng chủng loại dòng " + e.Row + " vượt quá số lượng cho phép, vui lòng nhập lại");
                    //fg.SetData(e.Row, "SoLuong", fg.GetIntValue(e.Row, fg.Cols["SL_ChuaNhap"].Index));
                    CellRange rg = fg.GetCellRange(e.Row, fg.Cols["SoLuong"].Index, e.Row, fg.Cols["SoLuong"].Index);
                    rg.Style = fg.Styles["CustomStyle2"];
                }
                else
                {
                    CellRange rg = fg.GetCellRange(e.Row, fg.Cols["SoLuong"].Index, e.Row, fg.Cols["SoLuong"].Index);
                    rg.Style = fg.Styles["CustomStyle1"];
                }
            }



            fg.Calculate_SummaryRow();
        }

        private void fg_ValidateEdit(object sender, ValidateEditEventArgs e)
        {

        }

        private void fg_KeyPressEdit(object sender, KeyPressEditEventArgs e)
        {
            if (e.Col == fg.Cols["SoLuong"].Index)
            {
                // If not the characters 0-9, PERIOD, DELETE, or BACKSPACE.
                if (!((e.KeyChar == 48) || (e.KeyChar == 49) ||
                (e.KeyChar == 50) || (e.KeyChar == 51) || (e.KeyChar == 52) ||
                (e.KeyChar == 53) || (e.KeyChar == 54) || (e.KeyChar == 55) ||
                (e.KeyChar == 56) || (e.KeyChar == 57) || (e.KeyChar == 46) ||
                (e.KeyChar == 127) || (e.KeyChar == 8)))

                    // Stop the character from being entered into the
                    // control since it is an invalid key.
                    e.Handled = true;
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
            }
        }

        private void dtpNgayNhap_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region button
        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }

        private void btnThemTheoTT_Click(object sender, EventArgs e)
        {
            frmThem_theoToTrinh frm = new frmThem_theoToTrinh();
            frm.sMaChiNhanh = sMaChiNhanh;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                fg.AutoSizeRows();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbDonDatHang.Text))
            {
                MessageBox.Show("Thiếu thông tin: Đơn đặt hàng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbDonDatHang.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            int tongSL = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                CellRange rg = fg.GetCellRange(i, fg.Cols["SoLuong"].Index, i, fg.Cols["SoLuong"].Index);
                if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "SoLuong").ToString()))
                {
                    fg.SetData(i, "SoLuong", 0);
                }
                if (fg.GetIntValue(i, "SoLuong") < 0)
                {
                    MessageBox.Show("Số lượng dòng " + i + " không thể nhỏ hơn 0.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rg.Style = fg.Styles["CustomStyle2"];
                    return;
                }
                if (fg.GetIntValue(i, fg.Cols["SL_ChuaNhap"].Index) < fg.GetIntValue(i, fg.Cols["SoLuong"].Index))
                {
                    MessageBox.Show("Số lượng dòng " + i + "vượt quá số lượng cho phép, vui lòng nhập lại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    rg.Style = fg.Styles["CustomStyle2"];
                    return;
                }
                tongSL += fg.GetIntValue(i, "SoLuong");
            }
            if (tongSL <= 0)
            {
                MessageBox.Show("Tổng số lượng không thể = 0 \n Vui lòng kiểm tra lại.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsListNhap cls = new clsListNhap();
            string sSo_ListNhap = txtSoList.Text;
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            DateTime daNgayNhap = dtpNgayNhap.Value;
            string sNoiDung = txtNoiDung.Text;
            string sNguoiTao = GlobalModuls.Global.glbUName;
            DateTime daNgayTao = GlobalModuls.Global.NgayLV();
            byte byTrangThai = 99;
            bool bTonTai = true;
            int iID_DonDatHang = Convert.ToInt32(cbbDonDatHang.EditValue);
            DataTable dtList = cls.ListNhap_Insert(sSo_ListNhap, sMaChiNhanh, daNgayNhap, sNoiDung, sNguoiTao, daNgayTao, byTrangThai, bTonTai, iID_DonDatHang);
            if (dtList.Rows.Count > 0)
            {
                int idListNhap = Convert.ToInt32( dtList.Rows[0]["New_ID"]);
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetBoolValue(i, "IsEdit") == true)
                    {

                        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        string MaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
                        int iSoLuong = fg.GetIntValue(i, "SoLuong");
                        string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        int iID_NhaCC = fg.GetIntValue(i, "ID_NhaCC");
                        DateTime daNgayGiaoHang = dtpNgayNhap.Value;
                        cls.ListNhap_ChiTiet_Insert(idListNhap, iID_ChungLoaiTS, MaChiNhanh, iSoLuong, sGhiChu,iID_NhaCC, daNgayGiaoHang);
                    }
                }
            }
            new Alert().ShowSuccess("Lưu thành công");
            this.Close();
        }
        #endregion

    }
}
