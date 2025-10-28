using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_SYSDB;
using VSCM.Base.Utils;
using TNG_TaiSan.QuanLyKho.BienBan;

namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{

    public partial class frmChiTietHangVe : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public int m_idList;
        public DataTable dtList;
        public frmChiTietHangVe()
        {
            InitializeComponent();
            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList2.AddFilterControl(txtKyHieu);
            m_oLocList2.AddFilterControl(txtTenChungLoai);
            fg.AutoSizeRow(0);
        }

        private void frmChiTietHangVe_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dtXuat;

            dtpNgayNhap.Value = DateTime.Now;
            Load_CbbDonDatHang();
            Load_cbbToTrinh();
            Load_ThongTinListNhap();
            Lock_Edit();
        }

        #region xu ly hien thi

        private void Load_ThongTinListNhap()
        {
            clsListNhap list = new clsListNhap();
            dtList = list.Select_WID_ListNhap(m_idList);
            if (dtList.Rows.Count > 0)
            {
                txtSoList.Text = dtList.Rows[0]["So_ListNhap"].ToString();
                cbbDonDatHang.EditValue = dtList.Rows[0]["ID_DonDatHang"];
                cbbToTrinh.EditValue = dtList.Rows[0]["ID_ToTrinh"];
                dtpNgayNhap.Value = Convert.ToDateTime(dtList.Rows[0]["NgayNhap"]);
                txtNoiDung.Text = dtList.Rows[0]["NoiDung"].ToString();
                cbbChiNhanh.EditValue = dtList.Rows[0]["MaChiNhanh"].ToString();
                DataTable dt = list.Select_WSL_DonDatHang(m_idList);
                fg.SetDataSource(dt, true);
                fg.AddSummaryRowAuto();
            }
            else
            {
                Functions.Fg_ClearAll(fg);
            }
        }

        private void Load_CbbDonDatHang()
        {
            clsDonDatHang cls = new clsDonDatHang();
            DataTable dtDonDatHang = cls.DanhSachDonDatHang();
            cbbDonDatHang.Tag = 0;
            cbbDonDatHang.Properties.DataSource = dtDonDatHang;
            cbbDonDatHang.Tag = 1;
        }

        private void Load_cbbToTrinh()
        {
            //clsListNhap cls = new clsListNhap();
            //DataTable dtToTrinh = cls.ToTrinh_Select_WLoai();
            //cbbToTrinh.Tag = 0;
            //cbbToTrinh.Properties.DataSource = dtToTrinh;
            //cbbToTrinh.Tag = 1;
        }

        private void Lock_Edit()
        {

            //clsListNhap list = new clsListNhap();
            //list.iID_ListNhap = m_idList;
            //DataTable dt = list.SelectOne();
            //int trangthai = Convert.ToInt32(dt.Rows[0]["TrangThai"]);
            //if (trangthai == 101)
            //{
            //    btnGiamDinh.Enabled = true;
            //    btnLuu.Enabled = btnHuy.Enabled = false;
            //}
            //else
            //{
            //    btnGiamDinh.Enabled = false;
            //    btnLuu.Enabled = btnHuy.Enabled = true;
            //}
        }

        #endregion

        #region button
        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            #region//xu ly list nhap
            string sSo_ListNhap = txtSoList.Text;
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            DateTime daNgayNhap = dtpNgayNhap.Value;
            string sNoiDung = txtNoiDung.Text;
            string sNguoiSua = GlobalModuls.Global.glbUName;
            DateTime daNgaySua = GlobalModuls.Global.NgayLV();
            int iID_DonDatHang = Convert.ToInt32(cbbDonDatHang.EditValue);
            cls.ListNhap_Update(m_idList, sSo_ListNhap, sMaChiNhanh, daNgayNhap, sNoiDung, sNguoiSua, daNgaySua, iID_DonDatHang);
            #endregion

            #region//Xu ly list nhap chi tiet
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                int iID = fg.GetIntValue(i, "ID");
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    int iID_ListNhap = m_idList;
                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    string MaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
                    int iSoLuong = fg.GetIntValue(i, "SoLuong");
                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    int iID_NhaCC = fg.GetIntValue(i, "ID_NhaCC");
                    DateTime daNgayGiaoHang = dtpNgayNhap.Value;
                    cls.ListNhap_ChiTiet_Update(iID, iID_ListNhap, iID_ChungLoaiTS, MaChiNhanh, iSoLuong, sGhiChu, iID_NhaCC, daNgayGiaoHang);
                }
                if (fg.GetBoolValue(i, "IsDelete") == true)
                {
                    cls.ListNhap_ChiTiet_Delete(iID);
                }
            }
            #endregion
            new Alert().ShowSuccess("Lưu thành công");
        }

        private void btnGiamDinh_Click(object sender, EventArgs e)
        {
            frmBienBanGiamDinh_ThemMoi frm = new frmBienBanGiamDinh_ThemMoi();
            frm.idListnhap = m_idList;
            frm.ShowDialog();
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.HideSelectedRows();
            fg.SetSTT();
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region sự kiện
        private void fg_AfterEdit_1(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            int SL_DonHang = fg.GetIntValue(e.Row, "SL_ChuaNhap") + fg.GetIntValue(e.Row, "SLdondathang");
            if (fg.GetIntValue(e.Row, "SoLuong") > SL_DonHang)
            {
                MessageBox.Show("Số lượng đang vượt quá số lượng chưa nhập!!!");
                int SoLuong = fg.GetIntValue(e.Row, "SLdondathang") - fg.GetIntValue(e.Row, "SL_ChuaNhap");
                fg.SetData(e.Row, "SoLuong", SoLuong);
            }
        }

        private void fg_KeyUp_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.HideSelectedRows();
                fg.SetSTT();
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;

            if (fg.GetIntValue(e.Row, fg.Cols["SL_ChuaNhap"].Index) < fg.GetIntValue(e.Row, fg.Cols["SoLuong"].Index))
            {
                MessageBox.Show("Số lượng chủng loại dòng " + e.Row + " vượt quá số lượng cho phép, vui lòng nhập lại", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            }
        }

        private void cbbToTrinh_EditValueChanged(object sender, EventArgs e)
        {
            if (m_idList < 0)
            {
                if (string.IsNullOrWhiteSpace(cbbToTrinh.Text) == false)
                {
                    cbbDonDatHang.Enabled = false;
                }
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Delete)
            {
                clsListNhap_ChiTiet chitiet = new clsListNhap_ChiTiet();
                chitiet.iID = fg.GetIntValue(fg.Row, "ID");
                chitiet.Delete();
            }
            Load_ThongTinListNhap();
        }

        private void dtpNgayNhap_ValueChanged(object sender, EventArgs e)
        {
            if (dtpNgayNhap.Tag != null && dtpNgayNhap.Tag.ToString() == "0")
            {
                return;
            }
        }

        private void cbbDonDatHang_EditValueChanged(object sender, EventArgs e)
        {
            if (m_idList < 0)
            {
                if (string.IsNullOrWhiteSpace(cbbDonDatHang.Text) == false)
                {
                    cbbToTrinh.Enabled = false;
                }
            }
        }
        #endregion
    }
}

