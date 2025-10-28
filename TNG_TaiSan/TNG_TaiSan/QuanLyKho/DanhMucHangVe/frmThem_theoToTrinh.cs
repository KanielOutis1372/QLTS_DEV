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
    public partial class frmThem_theoToTrinh : Form
    {
        public string sMaChiNhanh;
        public frmThem_theoToTrinh()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmThem_theoToTrinh_Load(object sender, EventArgs e)
        {
            //cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            //Load_cbbToTrinh();
            
            if (sMaChiNhanh != "")
            {
                cbbChiNhanh.EditValue = Convert.ToString(sMaChiNhanh);
            }
            else
            {
                cbbChiNhanh.EditValue = null;
            }
            dtpNgayNhap.Value = DateTime.Now;
            Load_SoListNhap();
        }

        private void Load_cbbToTrinh()
        {
            clsListNhap cls = new clsListNhap();
            DataTable dtToTrinh = cls.ToTrinh_Select_WLoai_ByChiNhanh(cbbChiNhanh.EditValue.ToString(), GlobalModuls.Global.glbUName);
            cbbToTrinh.Tag = 0;
            cbbToTrinh.Properties.DataSource = dtToTrinh;
            cbbToTrinh.Tag = 1;
        }

        private void Load_fg_TheoToTrinh()
        {
            //clsListNhap cls = new clsListNhap();
            //cls.iID_ToTrinh = Convert.ToInt32(cbbToTrinh.EditValue);
            //DataTable dt = cls.GetListNhap_WID_ToTrinh();
            //fg.SetDataSource(dt, true);
            //fg.AddSummaryRowAuto();
        }

        private void cbbToTrinh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.Text == "" || cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Mời chọn chi nhánh!!");
                return;
            }
            Load_fg_TheoToTrinh();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbToTrinh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tờ trình", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbToTrinh.Focus();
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
            //clsListNhap cls = new clsListNhap();
            //clsListNhap_ChiTiet clsct = new clsListNhap_ChiTiet();
            //cls.sSo_ListNhap = txtSoList.Text + " - " + dtpNgayNhap.Text;
            //cls.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            //cls.daNgayNhap = dtpNgayNhap.Value;
            //cls.sNoiDung = txtNoiDung.Text;
            //cls.sNguoiTao = GlobalModuls.Global.glbUName;
            //cls.daNgayTao = GlobalModuls.Global.NgayLV();
            //cls.byTrangThai = 0;
            //cls.bTonTai = true;
            //cls.iID_DonDatHang = 0;
            //cls.iID_ToTrinh = Convert.ToInt32(cbbToTrinh.EditValue);
            //cls.Insert();

            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetBoolValue(i, "IsEdit") == true)
            //    {
                    
            //        clsct.iID_ListNhap = cls.iID_ListNhap;
            //        clsct.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        clsct.Delete_WID_ListNhap_ID_ChungLoaiTS();
            //        clsct.sMaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
            //        clsct.iSoLuong = fg.GetIntValue(i, "SoLuong");
            //        clsct.iID_NhaCC = fg.GetIntValue(i, "ID_NhaCC");
            //        clsct.daNgayGiaoHang = dtpNgayNhap.Value;
            //        clsct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
            //        clsct.Insert();
            //    }
            //}
            //this.DialogResult = DialogResult.OK;
            //this.Close();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.GetIntValue(e.Row, fg.Cols["SL_ChuaNhap"].Index) < fg.GetIntValue(e.Row, fg.Cols["SoLuong"].Index))
            {
                MessageBox.Show("Số lượng chủng loại dòng " + e.Row + " vượt quá số lượng cho phép, vui lòng nhập lại", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
        }

        private void Load_SoListNhap()
        {
            //clsListNhap cls = new clsListNhap();
            //cls.daNgayNhap = (Convert.ToDateTime(dtpNgayNhap.Value)).Date;
            //DataTable dtt = cls.Select_WSo_ListNhap();
            //txtSoList.Text = dtt.Rows[0]["SoList"].ToString();

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue != null)
            {
                Load_cbbToTrinh();
            }
        }
    }
}
