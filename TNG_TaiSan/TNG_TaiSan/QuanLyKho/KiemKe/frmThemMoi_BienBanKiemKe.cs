using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmThemMoi_BienBanKiemKe : Form
    {
        public string sMaChiNhanh = "";
        public int idKho = 0;
        public frmThemMoi_BienBanKiemKe()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmThemMoi_BienBanKiemKe_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            if (sMaChiNhanh == "")
            {
                cbbChiNhanh.EditValue = null;
            }
            else
            {
                cbbChiNhanh.EditValue = sMaChiNhanh;
            }

            //Tao so phieu tu dong
            txtSoBienBan.Text = new clsHeThong_Append().TaoMaSoMacDinh("KiemKe", "");

            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;


        }

        private void btnChonChungLoai_Click(object sender, EventArgs e)
        {

            //if (string.IsNullOrEmpty(cbbKho.Text))
            //{
            //    MessageBox.Show("Mời chọn kho", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    cbbKho.Focus();
            //    return;
            //}
            //KhoTaiSan.frmLuaChonTaiSan_TrongKho frmChon = new KhoTaiSan.frmLuaChonTaiSan_TrongKho();
            //frmChon.idKho = Convert.ToInt32(cbbKho.EditValue);
            //frmChon.ShowDialog();

            //foreach (var item in frmChon.lstTaiSan)
            //{
            //    int irow = fg.Rows.Count;
            //    fg.Rows.Add();
            //    //fg[irow, "ID"] = item.ID;
            //    fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
            //    fg[irow, "TenTaiSan"] = item.TenChungLoai;
            //    fg[irow, "KyHieu"] = item.KyHieu;
            //    fg[irow, "DonViTinh"] = item.DonViTinh;
            //    fg[irow, "TenHangSX"] = item.TenHangSX;
            //    fg[irow, "SoLuong"] = item.SoLuong;
            //    fg[irow, "IsEdit"] = true;
            //}
            //fg.SetSTT();
            //fg.AutoSizeRows();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void Load_DanhSach_MMTB()
        {
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            DataTable dtKK = kiemke.DanhSachTaiSan_TheoChiNhanh(cbbChiNhanh.EditValue.ToString(), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg.SetDataSource(dtKK, true);
            fg.AddSummaryRowAuto();

            fg.FlexGrid_RemoveZero("SL_DangSuDung", "SL_ChoMuon");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtSoBienBan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Số biên bản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoBienBan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTenBienBan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên biên bản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBienBan.Focus();
                return;
            }
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
            kiemke.sSoBienBan = txtSoBienBan.Text;
            kiemke.sTenBienBan = txtTenBienBan.Text;
            kiemke.sNoiDung = txtNoiDung.Text;
            kiemke.daThoiGianBatDau = Convert.ToDateTime(dtpBatDau.Value);
            kiemke.daThoiGianKetThuc = Convert.ToDateTime(dtpKetThuc.Value);
            kiemke.sNguoiTao = GlobalModuls.Global.glbUName;
            kiemke.daNgayTao = GlobalModuls.Global.NgayLV();
            kiemke.iIddmTrangThai = 68;
            kiemke.bTonTai = true;
            kiemke.iIdLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            kiemke.Insert();

            if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 5 || Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 9)
            {
                clsKho_KiemKe_ChiTiet clsct = new clsKho_KiemKe_ChiTiet();
                clsct.iID_KiemKe = kiemke.iID;
                clsct.iID_NhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
                clsct.Insert();

                clsKho_KiemKe_ChungLoaiTS clsCL = new clsKho_KiemKe_ChungLoaiTS();
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetBoolValue(i, "IsEdit") == true)
                    {
                        clsCL.iID_ChiTietKiemKe = clsct.iID;
                        clsCL.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        clsCL.fSoLuongTonKho = Convert.ToDouble(fg.GetData(i, "SL_TrongKho"));
                        clsCL.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        clsCL.Insert();
                    }
                }
                new Alert().ShowSuccess("Lưu thành công!!!");
                this.Close();
            }
            else
            {
                clsKho_KiemKe_ChiTiet kiemke_ct = new clsKho_KiemKe_ChiTiet();
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetBoolValue(i, "IsDelete") == true)
                    {
                        continue;
                    }
                    if (fg.GetBoolValue(i, "IsEdit") == true)
                    {
                        kiemke_ct.iID_KiemKe = kiemke.iID;
                        kiemke_ct.iID_NhomTS = fg.GetIntValue(i, "ID_NhomTaiSan");
                        kiemke_ct.fSoLuongTonKho = Convert.ToDouble(fg.GetData(i, "SL_SoSach"));
                        kiemke_ct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        kiemke_ct.Insert();
                    }

                }
                new Alert().ShowSuccess("Lưu thành công!!!");
                this.Close();
            }
            
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {

        }

        private void xoá1DòngToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            fg.Rows[fg.Row].Visible = false;
            fg[fg.Row, "IsDelete"] = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn dòng muốn xóa.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            fg.Rows[fg.Row].Visible = false;
            fg[fg.Row, "IsDelete"] = true;
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }

        private void cbbLoaiTaiSan_EditValueChanged_1(object sender, EventArgs e)
        {
            if (Convert.ToInt32( cbbLoaiTaiSan.EditValue) == 5 ||  Convert.ToInt32( cbbLoaiTaiSan.EditValue) == 9)
            {
                cbbNhomTS.Enabled = true;

                clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                DataTable dt = cls.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
                cbbNhomTS.Properties.DataSource = dt;

                fg.Cols["KyHieu"].Visible = true;
                fg.Cols["SL_TrongKho"].Visible = true;
                fg.Cols["SL_NhapMoi"].Visible = true;
                fg.Cols["SL_Xuat"].Visible = true;

                fg.Cols["SL_SoSach"].Visible = false;
                fg.Cols["SL_DangSuDung"].Visible = false;
                fg.Cols["SL_DiMuon"].Visible = false;
                fg.Cols["SL_ChoMuon"].Visible = false;
            }
            else
            {
                cbbNhomTS.Enabled = false;

                fg.Cols["KyHieu"].Visible = false;
                fg.Cols["SL_TrongKho"].Visible = false;
                fg.Cols["SL_NhapMoi"].Visible = false;
                fg.Cols["SL_Xuat"].Visible = false;

                fg.Cols["SL_SoSach"].Visible = true;
                fg.Cols["SL_DangSuDung"].Visible = true;
                fg.Cols["SL_DiMuon"].Visible = true;
                fg.Cols["SL_ChoMuon"].Visible = true;

                //Load_DanhSach_MMTB();
            }
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 0)
            {
                MessageBox.Show("Mời chọn loại tài sản!!!");
                cbbChiNhanh.EditValue = null;
                return;
            }
            if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 5 || Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 9)
            {
                
                Load_DanhSachPhuTung();
            }
            
        }
        private void Load_DanhSachPhuTung() {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            DataTable dt = cls.DanhSachPhuTungChiNhanh(Convert.ToInt32(cbbKho.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(dt, true);
        }

        private void cbbChiNhanh_EditValueChanged_1(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 0)
            {
                MessageBox.Show("Mời chọn loại tài sản!!!");
                cbbChiNhanh.EditValue = null;
                return;
            }
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0 && idKho == 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
            else
            {
                cbbKho.EditValue = idKho;
            }
            if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 3 || Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 11)
            {
                Load_DanhSach_MMTB();
            }
        }

    }
}
