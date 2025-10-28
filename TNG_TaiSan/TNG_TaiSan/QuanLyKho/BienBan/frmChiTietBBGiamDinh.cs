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

namespace TNG_TaiSan.QuanLyKho.BienBan
{
    public partial class frmChiTietBBGiamDinh : HeThong.FormBaseTNG
    {

        public int m_idGiamDinh;
        public DataTable dtList;
        public DataTable dtdh;
        public DataTable dtClick;
        public frmChiTietBBGiamDinh()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmChiTietBBGiamDinh_Load(object sender, EventArgs e)
        {
            LoadDataMap_ChatLuong();
            Load_cbbChiNhanh();

            Check_TrangThai();
            Load_ChiTietBienBan();
        }

        #region Xu ly hien thi

        private void Check_TrangThai()
        {
            //if (GlobalModuls.Global.glbUName == "haipm")
            //{
            //    return;
            //}
            //clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            //cls.iID_BienBanGD = m_idGiamDinh;
            //cls.SelectOne();
            //if (cls.byTrangThai.Value == 104 || cls.byTrangThai.Value == 105 || cls.byTrangThai.Value == 106)
            //{
            //    btnLuu.Enabled = false;
            //}
            //else
            //{
            //    btnLuu.Enabled = true;
            //}
        }

        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append clsct = new clsHeThong_Append();
            DataTable dt = clsct.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
        }

        private void Load_cbbList()
        {
            clsListNhap cls = new clsListNhap();
            DataTable dtt = cls.ListNhapTheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbList.Tag = 0;
            cbbList.Properties.DataSource = dtt;
            cbbList.Tag = 1;

        }

        private void Load_ChiTietBienBan()
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.BienBan_GiamDinh_WID_BienBanGD(m_idGiamDinh);
            if (dt.Rows.Count > 0)
            {
                txtTieuDe.Text = dt.Rows[0]["TieuDe"].ToString();
                txtSoBienBan.Text = dt.Rows[0]["SoBienBan"].ToString();
                txtGhiChu.Text = dt.Rows[0]["GhiChu"].ToString();
                cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"];
                cbbList.EditValue = dt.Rows[0]["ID_ListNhap"];
                dtpNgayNhap.Value = Convert.ToDateTime(dt.Rows[0]["NgayTao"]);
            }
            DataTable dtbb = cls.ChiTietBienBanGiamDinh(m_idGiamDinh);
            fg.SetDataSource(dtbb, true);
            fg.AddSummaryRowAuto();
        }

        private void LoadDataMap_ChatLuong()
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.DM_TinhTrangTaiSan_Select();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_TinhTrang", dt, "ID_TinhTrang", "TenTinhTrang", true);
            fg.EndUpdate();
            fg.Tag = 1;

        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;

            if (fg.GetIntValue(e.Row, "SL_HangVe") < fg.GetIntValue(e.Row, "SoLuong"))
            {
                MessageBox.Show("Số lượng chủng loại dòng " + e.Row + " vượt quá số lượng cho phép, vui lòng nhập lại!!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fg.SetData(e.Row, "SoLuong", fg.GetIntValue(e.Row, "SL_HangVe"));
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {

            int demDong = 0;
            int idCL = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetIntValue(i, "ID_ChungLoaiTS") == idCL)
                {
                    demDong++;
                }
            }
            if (demDong >= 2)
            {
                return;
            }

            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Row + 1);
                fg[fg.Row + 1, "ID_ChungLoaiTS"] = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
                fg[fg.Row + 1, "ID_BienBanGD"] = fg.GetIntValue(fg.Row, "ID_BienBanGD");
                fg[fg.Row + 1, "ID_ListNhap"] = fg.GetIntValue(fg.Row, "ID_ListNhap");
                fg[fg.Row + 1, "TenTaiSan"] = fg.GetDataDisplay(fg.Row, "TenTaiSan");
                fg[fg.Row + 1, "TenHangSX"] = fg.GetDataDisplay(fg.Row, "TenHangSX");
                fg[fg.Row + 1, "KyHieu"] = fg.GetDataDisplay(fg.Row, "KyHieu");
                fg[fg.Row + 1, "DonViTinh"] = fg.GetDataDisplay(fg.Row, "DonViTinh");
                fg[fg.Row + 1, "SL_HangVe"] = fg.GetIntValue(fg.Row, "SL_HangVe");
                fg[fg.Row + 1, "SoLuong"] = fg.GetIntValue(fg.Row, "SoLuong");
                fg[fg.Row + 1, "GhiChu_fg"] = fg.GetDataDisplay(fg.Row, "GhiChu_fg");
                fg[fg.Row + 1, "IsAdd"] = true;
                fg.SetSTT();
            }

            if (e.KeyCode == Keys.Delete)
            {
                fg.HideSelectedRows();
                fg.SetSTT();
            }
        }

        private void ClearText()
        {
            txtGhiChu.Text = "";
            txtSoBienBan.Text = "";
            txtTieuDe.Text = "";
            dtpNgayNhap.Value = GlobalModuls.Global.NgayLV();
            cbbChiNhanh.EditValue = "";
            cbbList.EditValue = "";
            Functions.Fg_ClearAll(fg);
        }

        #endregion

        #region button

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            int tongSL = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                tongSL += fg.GetIntValue(i, "SoLuong");
                if (fg.GetDataDisplay(i, "SoLuong") == "")
                {
                    fg.SetData(i, "SoLuong", 0);
                }
            }
            if (tongSL == 0)
            {
                MessageBox.Show("Tổng số lượng tài sản giám định không thể bằng 0.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtTieuDe.Text.Trim() == "" || txtSoBienBan.Text.Trim() == "")
            {
                if (txtTieuDe.Text.Trim() == "")
                {
                    MessageBox.Show("Hãy nhập tiêu đề!!!!");
                }
                if (txtSoBienBan.Text.Trim() == "")
                {
                    MessageBox.Show("Hãy nhập số biên bản!!!!");
                }
                return;
            }
            else
            {
                #region xu ly bien ban giam dinh
                string tieude = txtTieuDe.Text;
                string GhiChu = txtGhiChu.Text;
                DateTime daNgayTao = dtpNgayNhap.Value;
                string sNguoiSua = GlobalModuls.Global.glbUName;
                DateTime daNgaySua = GlobalModuls.Global.NgayLV();
                cls.BienBan_GiamDinh_Update(m_idGiamDinh, tieude, GhiChu, daNgayTao, sNguoiSua, daNgaySua);

                #endregion

                #region xu ly bien ban giam dinh chi tiet
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    int iID = fg.GetIntValue(i, "ID");
                    if (fg.GetBoolValue(i, "IsEdit") == true)
                    {
                        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        int iID_TinhTrang = Convert.ToInt32(fg.GetData(i, "ID_TinhTrang"));
                        string sGhiChu = fg.GetDataDisplay(i, "GhiChu_fg");
                        int iSoLuong = fg.GetIntValue(i, "SoLuong");
                        cls.BienBan_GiamDinh_CT_Update(iID, m_idGiamDinh, iID_ChungLoaiTS, iID_TinhTrang, sGhiChu, iSoLuong);
                    }
                    if (fg.GetBoolValue(i, "IsDelete") == true)
                    {
                        cls.BienBan_GiamDinh_CT_Delete(iID);
                    }
                }
                #endregion

            }
            new Alert().ShowSuccess("Lưu thành công");
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #endregion

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.HideSelectedRows();
            fg.SetSTT();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_cbbList();
        }

    }

}