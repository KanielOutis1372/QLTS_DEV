using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.DanhMuc;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmKiemKe_CapNhat_KiemKeKho : Form
    {
        #region LOAD FORM
        public int idBienBan = 0;
        public frmKiemKe_CapNhat_KiemKeKho()
        {
            InitializeComponent();
            fg.AutoSizeRows();
        }
        private void frmKiemKe_CapNhat_KiemKeKho_Load(object sender, EventArgs e)
        {
            DisableEnableControl(false);
            Load_cbbChiNhanh();
            Load_ThongTinBienBan(); 
        }
        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhLap.Properties.DataSource = dt;
        }
        private void Load_cbbKho()
        {
            if (cbbChiNhanhLap.EditValue == null)
                return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanhLap.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;

        }
       
        private void Load_ThongTinBienBan()
        {
            if (idBienBan > 0)
            {
                var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
                cbbChiNhanhLap.EditValue = bienBan.sChiNhanhLap.ToString();
                txtSoBienBan.Text = bienBan.sSoBienBan.ToString();
                dtpTuNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianBatDau.ToString()).ToShortDateString();
                dtpDenNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianKetThuc.ToString()).ToShortDateString();
                txtTenBienBan.Text = bienBan.sTenBienBan.ToString();
                txtNoiDung.Text = bienBan.sNoiDung.ToString();

                Load_cbbKho();
                cbbKho.EditValue = bienBan.iID_Kho.ToString();

                Load_DanhSachTaiSan();
            }
        }
        private void Load_DanhSachTaiSan()
        {
            DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_KiemKeKho(idBienBan);
            fg.SetDataSource(listChiTiet, true);
        }
        private void DisableEnableControl(bool disable)
        {
            cbbChiNhanhLap.Enabled = disable;
            cbbKho.Enabled = disable;

        }
        #endregion


        #region LƯU DỮ LIỆU
        private void btnLuu_Click(object sender, EventArgs e)
        {
            LuuDuLieu();
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrEmpty(cbbChiNhanhLap.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanhLap.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSoBienBan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Số biên bản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoBienBan.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(dtpTuNgay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Ngày kiểm kê", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTuNgay.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(dtpDenNgay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Ngày kết thúc", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDenNgay.Focus();
                return false;
            }
            int compate = DateTime.Compare(dtpDenNgay.DateTime, dtpTuNgay.DateTime);
            if (compate < 0)
            {
                MessageBox.Show("Thiếu thông tin: Từ ngày phải nhỏ hơn Đến ngày", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDenNgay.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtTenBienBan.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên biên bản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBienBan.Focus();
                return false;
            }
            if (fg.Rows.Count <= 1)
            {
                MessageBox.Show("Danh sách chủng loại trống", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void LuuDuLieu()
        {
            //gọi hàm kiểm tra
            if (!KiemTraDuLieu())
            {
                return;
            }
            //lưu master 
            try
            {
                #region KIỂM KÊ
                string chiNhanhLap = Convert.ToString(cbbChiNhanhLap.EditValue);
                int idKho = Convert.ToInt32(cbbKho.EditValue);
                string soBienBan = txtSoBienBan.Text;
                DateTime tuNgay = dtpTuNgay.DateTime;
                DateTime denNgay = dtpDenNgay.DateTime;
                string tenBienBan = txtTenBienBan.Text;
                string noiDung = txtNoiDung.Text;
                string nguoiSua = GlobalModuls.Global.glbUName; 
                clsKho_KiemKe bbKiemKe = new clsKho_KiemKe();
                DataTable dt = bbKiemKe.CapNhat(idBienBan, chiNhanhLap, idKho, soBienBan, tenBienBan, noiDung, tuNgay, denNgay, nguoiSua);
                int idBienBanMoi = Convert.ToInt32(dt.Rows[0]["New_ID"].ToString());
                if (idBienBanMoi <= 0)
                {
                    MessageBox.Show("Lưu thất bại, vui lòng điền đầy đủ các thông tin!!!");
                    return;
                }
                #endregion
                #region LƯU CHI TIẾT
                DataTable dtChiTiet = new DataTable();
                //dtChiTiet.Columns.Add("ID", typeof(int));
                dtChiTiet.Columns.Add("ID_KiemKe", typeof(int));
                dtChiTiet.Columns.Add("ID_ChungLoaiTS", typeof(int));
                dtChiTiet.Columns.Add("SoLuongTonKho", typeof(decimal));
                dtChiTiet.Columns.Add("SoLuongKiemKe", typeof(decimal));
                dtChiTiet.Columns.Add("GhiChu", typeof(string));

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    //int id = fg.GetIntValue(i, "ID");
                    int idChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    string ghiChu = fg.GetDataDisplay(i, "GhiChu");
                    decimal soluongTonKho = fg.GetDecimalValue(i, "SoLuongTonKho");
                    decimal soluongKiemKe = fg.GetDecimalValue(i, "SoLuongKiemKe");
                    dtChiTiet.Rows.Add(idBienBanMoi, idChungLoaiTS, soluongTonKho, soluongKiemKe, ghiChu);
                }
                var ketQua = bbKiemKe.CapNhat_ChiTiet_KiemKeKho(idBienBanMoi, dtChiTiet);
                #endregion
                if (ketQua.Rows[0]["KetQua"].ToString() == "OK")
                {
                    new Alert().ShowSuccess("Lưu thành công");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(ketQua.Rows[0]["KetQua"].ToString());
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lưu thất bại, vui lòng điền đầy đủ các thông tin!!!");
            }
            //Lưu chi tiết 

        }
        #endregion

        #region BUTTON CLICK
        private void menuXoaChungLoai_Click(object sender, EventArgs e)
        {
            try
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
            catch { }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (fg.Selection.TopRow < fg.Rows.Fixed)
                {
                    MessageBox.Show("Vui lòng chọn dòng dữ liệu cần xóa!", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbKho.Text))
            {
                MessageBox.Show("Mời chọn kho!!!");
                return;
            }

            frmChonTaiSanTrongKho frmChon = new frmChonTaiSanTrongKho();
            frmChon.idKho = Convert.ToInt32(cbbKho.EditValue);

            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frmChon.lstTaiSan)
                {
                    bool checkTrung = false;
                    for (int i = 1; i < fg.Rows.Count; i++)
                    {
                        int value = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        if (value == item.ID_ChungLoaiTS)
                        {
                            checkTrung = true;
                            break;
                        }
                    }
                    if (checkTrung)
                    {
                        continue;
                    }
                    int irow = fg.Rows.Count;
                    fg.Rows.Add();
                    fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
                    fg[irow, "ID_TaiSan"] = item.ID_TaiSan;
                    fg[irow, "TenTaiSan"] = item.ChungLoai;
                    fg[irow, "KyHieu"] = item.KyHieu;
                    fg[irow, "DonViTinh"] = item.DonViTinh;
                    fg[irow, "TenHangSX"] = item.TenHangSX;
                    fg[irow, "SoLuongKiemKe"] = item.SL_TaiSan;
                    fg[irow, "SoLuongTonKho"] = item.SoLuong;
                }
                fg.SetSTT();
            }
        }

        #endregion


    }
}
