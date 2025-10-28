using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.BienBan
{
    public partial class frmBienBanGiamDinh_ThemMoi : Form
    {
        public int idListnhap;
        public string sMaChiNhanh = "";
        public frmBienBanGiamDinh_ThemMoi()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBienBanGiamDinh_ThemMoi_Load(object sender, EventArgs e)
        {
            //cbb chi nhanh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            cbbChiNhanh.EditValue = sMaChiNhanh;

            // ngay nhap = ngay hien tai
            dtpNgayNhap.Value = DateTime.Now;

            //so bien ban tu dong
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dt = clsHT.TaoMaSoMacDinh_v2("BienBanGiamDinh", "");
            if (dt.Rows.Count > 0)
            {
                txtSoBienBan.Text = dt.Rows[0]["MaSo"].ToString();
            }
            //load datamap tinh trang 
            LoadDataMap_ChatLuong();

            //thong tin list nhap
            Load_TT_ListNhap();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg.SetData(i, "ID_TinhTrang", 1);
                fg.SetData(i, "SoLuong", fg.GetIntValue(i, "SL_ChuaGD"));
                fg[i, "IsAdd"] = true;
            }
        }

        private void Load_TT_ListNhap()
        {
            Classes.clsBienBan_GiamDinh bienban = new Classes.clsBienBan_GiamDinh();
            DataTable dtList = bienban.ChiTiet(idListnhap);
            fg.SetDataSource(dtList, true);
            if (dtList.Rows.Count > 0)
            {
                cbbList.EditValue = idListnhap;
            }
        }

        private void Load_ChiTietfg()
        {
            Classes.clsBienBan_GiamDinh bienban = new Classes.clsBienBan_GiamDinh();
            DataTable dtList = bienban.ChiTiet(Convert.ToInt32(cbbList.EditValue));
            fg.SetDataSource(dtList, true);
            fg.AddSummaryRowAuto();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg.SetData(i, "ID_TinhTrang", 1);
                fg.SetData(i, "SoLuong", fg.GetIntValue(i, "SL_ChuaGD"));
                fg[i, "IsAdd"] = true;
            }
        }

        private void Load_cbbList()
        {

            clsListNhap cls = new clsListNhap();
            DataTable dtt = cls.ListNhapTheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbList.Tag = 0;
            cbbList.Properties.DataSource = dtt;
            cbbList.Tag = 1;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTieuDe.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tiêu đề", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTieuDe.Focus();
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
                //if (fg.GetIntValue(i, "SoLuong") == 0)
                //{
                //    MessageBox.Show("Thiếu số lượng dòng " + i, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}
                tongSL += fg.GetIntValue(i, "SoLuong");
                if (fg.GetIntValue(i, "SoLuong") > fg.GetIntValue(i, "SL_ChuaGD"))
                {
                    MessageBox.Show("Số lượng dòng " + i + "vượt quá số lượng chưa giám định", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            if (tongSL == 0)
            {
                MessageBox.Show("Tổng số lượng tài sản giám định không thể bằng 0.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsBienBan_GiamDinh bienban = new clsBienBan_GiamDinh();
            string sSoBienBan = txtSoBienBan.Text;
            string sTieuDe = txtTieuDe.Text;
            string sGhiChu = txtGhiChu.Text;
            string sNguoiTao = GlobalModuls.Global.glbUName;
            DateTime daNgayTao = dtpNgayNhap.Value;
            byte byTrangThai = 102;
            bool bTonTai = true;
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            int iID_ListNhap = Convert.ToInt32(cbbList.EditValue);
            DataTable dtBB = bienban.BienBan_GiamDinh_Insert(sSoBienBan, sTieuDe, sGhiChu, sNguoiTao, daNgayTao,
                                             byTrangThai, bTonTai, sMaChiNhanh, iID_ListNhap);
            if (dtBB.Rows.Count > 0)
            {
                int iID_BienBanGD = Convert.ToInt32( dtBB.Rows[0]["New_ID"]); 
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetIntValue(i, "SoLuong") == 0)
                    {
                        continue;
                    }
                    if (fg.GetIntValue(i, "ID_ChungLoaiTS") == 0)
                    {
                        continue;
                    }
                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    int iID_TinhTrang = Convert.ToInt32(fg.GetData(i, "ID_TinhTrang"));
                    string GhiChu = fg.GetDataDisplay(i, "GhiChu_fg");
                    int iSoLuong = fg.GetIntValue(i, "SoLuong");
                    bienban.BienBan_GiamDinh_CT_Insert(iID_BienBanGD, iID_ChungLoaiTS, iID_TinhTrang, GhiChu, iSoLuong);
                }
                new Alert().ShowSuccess("Lưu thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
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

        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.PrintScreen)
            {
                return;
            }
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
                return;
            }

            int demDong = 0;
            if (fg.Row < 0)
            {
                return;
            }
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
                if (fg.Row < 0)
                {
                    MessageBox.Show("Mời chọn chủng loại!!!");
                    return;
                }
                fg.Rows.Insert(fg.Row + 1);
                fg[fg.Row + 1, "ID_ChungLoaiTS"] = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
                fg[fg.Row + 1, "ID_BienBanGD"] = fg.GetIntValue(fg.Row, "ID_BienBanGD");
                fg[fg.Row + 1, "ID_ListNhap"] = fg.GetIntValue(fg.Row, "ID_ListNhap");
                fg[fg.Row + 1, "TenTaiSan"] = fg.GetDataDisplay(fg.Row, "TenTaiSan");
                fg[fg.Row + 1, "TenHangSX"] = fg.GetDataDisplay(fg.Row, "TenHangSX");
                fg[fg.Row + 1, "KyHieu"] = fg.GetDataDisplay(fg.Row, "KyHieu");
                fg[fg.Row + 1, "DonViTinh"] = fg.GetDataDisplay(fg.Row, "DonViTinh");
                fg[fg.Row + 1, "SL_HangVe"] = fg.GetIntValue(fg.Row, "SL_HangVe");
                fg[fg.Row + 1, "SL_ChuaGD"] = fg.GetIntValue(fg.Row, "SL_ChuaGD");
                //fg[fg.Row + 1, "SoLuong"] = fg.GetIntValue(fg.Row, "SoLuong");
                fg[fg.Row + 1, "GhiChu_fg"] = fg.GetDataDisplay(fg.Row, "GhiChu_fg");
                fg[fg.Row + 1, "IsAdd"] = true;
                fg.SetSTT();
                return;
            }

        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }

        private void cbbList_EditValueChanged(object sender, EventArgs e)
        {
            Load_ChiTietfg();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //cbb list nhap
            Load_cbbList();
        }
    }
}
