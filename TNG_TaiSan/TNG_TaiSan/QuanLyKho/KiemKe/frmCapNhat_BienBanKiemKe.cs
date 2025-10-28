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
    public partial class frmCapNhat_BienBanKiemKe : Form
    {
        private bool thaydoi = false;
        public int iD, SLDaXoa = 0;
        public string Machinhanh;
        public frmCapNhat_BienBanKiemKe()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmCapNhat_BienBanKiemKe_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = null;

            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID = iD;
            DataTable dtKiemKe = kiemke.SelectOne();
            this.Text += "Cập nhật thông tin biên bản: " + dtKiemKe.Rows[0]["SoBienBan"].ToString();

            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;

            Load_ThongTinBienBan();
        }

        private void btnChonChungLoai_Click(object sender, EventArgs e)
        {
            //if (cbbKho.Text == "")
            //{
            //    MessageBox.Show("Mời chọn kho!!!");
            //    return;
            //}
            //KhoTaiSan.frmLuaChonTaiSan_TrongKho frmChon = new KhoTaiSan.frmLuaChonTaiSan_TrongKho();
            //frmChon.idKho = Convert.ToInt32(cbbKho.EditValue);
            //frmChon.ShowDialog();

            //foreach (var item in frmChon.lstTaiSan)
            //{
            //    int irow = fg.Rows.Count;
            //    fg.Rows.Add();
            //    fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
            //    fg[irow, "TenTaiSan"] = item.TenChungLoai;
            //    fg[irow, "KyHieu"] = item.KyHieu;
            //    fg[irow, "DonViTinh"] = item.DonViTinh;
            //    fg[irow, "TenHangSX"] = item.TenHangSX;
            //    fg[irow, "SoLuongTonKho"] = item.SoLuong;
            //    fg[irow, "IsAdd"] = true;
            //}
            //fg.SetSTT();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
        }

        private void Load_ThongTinBienBan()
        {
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            kiemke.iID = iD;
            DataTable dtKiemKe = kiemke.SelectOne();
            if (dtKiemKe.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = Machinhanh;
                cbbKho.EditValue = dtKiemKe.Rows[0]["ID_Kho"];
                txtSoBienBan.Text = dtKiemKe.Rows[0]["SoBienBan"].ToString();
                txtTenBienBan.Text = dtKiemKe.Rows[0]["TenBienBan"].ToString();
                txtNoiDung.Text = dtKiemKe.Rows[0]["NoiDung"].ToString();
                dtpBatDau.Value = Convert.ToDateTime(dtKiemKe.Rows[0]["ThoiGianBatDau"]);
                dtpKetThuc.Value = Convert.ToDateTime(dtKiemKe.Rows[0]["ThoiGianKetThuc"]);
                cbbLoaiTaiSan.EditValue = dtKiemKe.Rows[0]["idLoaiTS"];
            }
            if (Convert.ToInt32(dtKiemKe.Rows[0]["idLoaiTS"]) == 5 || Convert.ToInt32(dtKiemKe.Rows[0]["idLoaiTS"]) == 9)
            {
                DataTable dtCheck2 = kiemke.CheckDL2(iD);
                if (dtCheck2.Rows[0]["SoLuongKiemKe"].ToString() == "")
                {
                    DataTable listChiTietPT = new clsKho_KiemKe().ChiTiet_PhuTung(iD);
                    fg.SetDataSource(listChiTietPT, true);

                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        fg.SetData(i, "SoLuongKiemKe", fg.GetIntValue(i, "SoLuongTonKho"));
                    }
                }
                else
                {
                    DataTable listChiTietPT = new clsKho_KiemKe().ChiTiet_PhuTung(iD);
                    fg.SetDataSource(listChiTietPT, true);
                }
            }
            else
            {
                DataTable dtCheck = kiemke.CheckDL(iD);
                if (dtCheck.Rows[0]["SoLuongKiemKe"].ToString() == "")
                {
                    DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(iD);
                    fg.SetDataSource(listChiTiet, true);

                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        fg.SetData(i, "SoLuongKiemKe", fg.GetIntValue(i, "SoLuongTonKho"));
                    }
                }
                else
                {
                    DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(iD);
                    fg.SetDataSource(listChiTiet, true);
                    
                }
            }

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoBienBan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Số biên bản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoBienBan.Focus();
                return;
            }
            try
            {
                clsKho_KiemKe kiemke = new clsKho_KiemKe();
                kiemke.iID = iD;
                DataTable dt = kiemke.SelectOne();
                if (dt.Rows.Count > 0)
                {
                    kiemke.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
                    kiemke.sSoBienBan = txtSoBienBan.Text;
                    kiemke.sTenBienBan = txtTenBienBan.Text;
                    kiemke.sNoiDung = txtNoiDung.Text;
                    kiemke.daThoiGianBatDau = Convert.ToDateTime(dtpBatDau.Value);
                    kiemke.daThoiGianKetThuc = Convert.ToDateTime(dtpKetThuc.Value);
                    kiemke.Update();
                }
                if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 5 || Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 9)
                {

                    clsKho_KiemKe_ChungLoaiTS clsCL = new clsKho_KiemKe_ChungLoaiTS();
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {

                        clsCL.iID = fg.GetIntValue(i, "ID");
                        clsCL.iID_ChiTietKiemKe = fg.GetIntValue(i, "ID_ChiTietKiemKe");
                        clsCL.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        clsCL.fSoLuongTonKho = Convert.ToDouble(fg.GetData(i, "SoLuongTonKho"));
                        clsCL.fSoLuongKiemKe = Convert.ToDouble(fg.GetData(i, "SoLuongKiemKe"));
                        clsCL.fSoLuongHong = Convert.ToDouble(fg.GetData(i, "SoLuongHong"));
                        clsCL.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        clsCL.Update();
                        thaydoi = true;

                    }
                    new Alert().ShowSuccess("Lưu thành công!!!");
                    this.Close();
                }
                else
                {
                    clsKho_KiemKe_ChiTiet kiemke_ct = new clsKho_KiemKe_ChiTiet();
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {

                        kiemke_ct.iID = fg.GetIntValue(i, "ID");
                        kiemke_ct.iID_KiemKe = kiemke.iID;
                        kiemke_ct.iID_NhomTS = fg.GetIntValue(i, "ID_NhomTS");
                        kiemke_ct.fSoLuongTonKho = Convert.ToDouble(fg.GetData(i, "SoLuongTonKho"));
                        kiemke_ct.fSoLuongKiemKe = Convert.ToDouble(fg.GetData(i, "SoLuongKiemKe"));
                        kiemke_ct.fSoLuongHong = Convert.ToDouble(fg.GetData(i, "SoLuongHong"));
                        kiemke_ct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        kiemke_ct.Update();
                        thaydoi = true;
                    }
                }

                if (thaydoi)
                {
                    new Alert().ShowSuccess("Cập nhật thông tin thành công.");
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi, không thể lưu! \n" + ex.ToString(), "Thông báo lỗi:", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            //clsKho_KiemKe_ChiTiet kiemke = new clsKho_KiemKe_ChiTiet();
            //if (e.KeyCode == Keys.Delete)
            //{
            //    if (MessageBox.Show("Bạn có chắc chắn muốn xoá những chủng loại đã CHỌN???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            //    {
            //        for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //        {
            //            if (fg.GetBoolValue(i, "Xoa") == true)
            //            {
            //                kiemke.iID = fg.GetIntValue(i, "ID");
            //                kiemke.Delete();
            //            }
            //        }
            //        DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(iD);
            //        fg.SetDataSource(listChiTiet, true);
            //    }
            //    else
            //    {
            //        fg[fg.Row, "Xoa"] = false;
            //        return;
            //    }
            //}
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SLDaXoa = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Xoa") == true)
                {
                    SLDaXoa++;
                }
            }
            if (SLDaXoa == 0)
            {
                MessageBox.Show("Hãy chọn chủng loại cần xóa trước.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            clsKho_KiemKe_ChiTiet kiemke = new clsKho_KiemKe_ChiTiet();
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá " + SLDaXoa + " chủng loại đã CHỌN???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                SLDaXoa = 0;
                try
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.GetBoolValue(i, "Xoa") == true)
                        {
                            kiemke.iID = fg.GetIntValue(i, "ID");
                            kiemke.Delete();
                            SLDaXoa++;
                        }
                    }
                    DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(iD);
                    fg.SetDataSource(listChiTiet, true);
                    new Alert().ShowSuccess("Đã xóa " + SLDaXoa + " chủng loại khỏi danh sách kiểm kê.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi, không thể xóa! \n" + ex.ToString(), "Thông báo lỗi:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                fg[fg.Row, "Xoa"] = false;
                return;
            }
        }

        private void fg_AfterEdit_1(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {

        }

        private void fg_AfterEdit_2(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;

            if (fg.Cols[e.Col].Name == "SoLuongKiemKe")
            {
                if (fg.GetIntValue(e.Row, "SoLuongTonKho") > fg.GetIntValue(e.Row, "SoLuongKiemKe"))
                {
                    MessageBox.Show("Số lượng nhóm tài sản này đang nhỏ hơn số lượng tài sản trong kho, mời ghi lý do giải trình vào ô ghi chú!!!");
                    return;
                }

                if (fg.GetIntValue(e.Row, "SoLuongTonKho") < fg.GetIntValue(e.Row, "SoLuongKiemKe"))
                {
                    MessageBox.Show("Số lượng nhóm tài sản này đang lớn hơn số lượng tài sản trong kho, mời ghi lý do giải trình vào ô ghi chú!!!");
                    return;
                }
            }
        }
    }
}
