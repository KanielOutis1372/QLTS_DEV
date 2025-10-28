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
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Controls;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmKiemKe_CapNhat_TaiSan : Form
    {
        public int idBienBan = 0;
        #region LOAD FORM
        public frmKiemKe_CapNhat_TaiSan()
        {
            InitializeComponent();
            fg.AutoSizeRows();
        }
        private void frmKiemKe_ThemMoi_TaiSan_Load(object sender, EventArgs e)
        {
            Load_cbbChiNhanh();
            Load_ThongTinBienBan();
            Load_DanhSachTaiSan();
            LoadDataMap_NhanSu();
        }
        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhLap.Properties.DataSource = dt;
        }
        private void Load_ThongTinBienBan()
        {
            var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
            cbbChiNhanhLap.EditValue = bienBan.sChiNhanhLap.ToString();
            txtSoBienBan.Text = bienBan.sSoBienBan.ToString();
            dtpTuNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianBatDau.ToString()).ToShortDateString();
            dtpDenNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianKetThuc.ToString()).ToShortDateString();
            txtTenBienBan.Text = bienBan.sTenBienBan.ToString();
            txtNoiDung.Text = bienBan.sNoiDung.ToString();
        }
        private void Load_DanhSachTaiSan()
        {
            DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_TaiSanKiemKe(idBienBan);
            fg.SetDataSource(listChiTiet, true);
        }
        private void LoadDataMap_NhanSu()
        {

            DataTable dtNhanSu = new clsKho_KiemKe().HoiDong_DanhSach(idBienBan);
            // Tạo GridLookUpEdit
            GridLookUpEdit combo = new GridLookUpEdit
            {
                Properties =
                {
                    DataSource = dtNhanSu,
                    DisplayMember = "TenNhanVien",  // Hiển thị cột "HoTen"
                    ValueMember = "MaNhanVien",      // Giá trị khi chọn
                    PopupFormSize = new Size(300, 400),
                    NullText = "",
                    ImmediatePopup = true,  // Giữ popup mở khi nhập
                    TextEditStyle = TextEditStyles.Standard,
                    PopupFilterMode = PopupFilterMode.Contains
                }
            };

            // Tạo GridView cho GridLookUpEdit
            GridView gridView = new GridView
            {
                OptionsView = { ShowAutoFilterRow = true }, // 🔥 Bật tìm kiếm dưới header
                OptionsFind = { AllowFindPanel = false },   // ❌ Ẩn thanh tìm kiếm trên cùng
                OptionsBehavior = { Editable = false }      // Không cho phép chỉnh sửa
            };

            // Thêm cột vào GridView
            GridColumn colHoTen = gridView.Columns.AddField("TenNhanVien");
            colHoTen.Caption = "Tên nhân viên";
            colHoTen.Visible = true;
            colHoTen.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng

            GridColumn colMS = gridView.Columns.AddField("MaNhanVien");
            colMS.Caption = "Mã nhân viên";
            colMS.Visible = true;
            colMS.AppearanceCell.Options.UseTextOptions = true;
            colMS.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colMS.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng

            GridColumn colCN = gridView.Columns.AddField("BoPhan");
            colCN.Caption = "Bộ phận";
            colCN.Visible = true;
            colCN.AppearanceCell.Options.UseTextOptions = true;
            colCN.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            colCN.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng


            // Gán GridView vào GridLookUpEdit
            combo.Properties.View = gridView;

            // Căn giữa tiêu đề cột
            gridView.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // Xử lý khi chọn giá trị hoặc nhấn Enter
            combo.Closed += (s, e) =>
            {
                try
                {
                    GridLookUpEdit editor = (GridLookUpEdit)s;
                    object selectedValue = editor.EditValue;
                    string selectedText = editor.Text.Trim();

                    var foundRow = dtNhanSu.AsEnumerable().FirstOrDefault(row =>
                                    row.Field<string>("TenNhanVien").Trim() == selectedText.ToString().Trim()
                                    ||
                                    row.Field<string>("MaNhanVien").Trim() == selectedText.ToString().Trim()
                                );
                    if (foundRow != null)
                    {
                        fg.SetData(fg.RowSel, "TenNguoiQuet", selectedText);
                        fg.SetData(fg.RowSel, "NguoiQuet", selectedValue);
                    }
                    else
                    {
                        fg.SetData(fg.RowSel, "TenNguoiQuet", selectedText);
                        editor.EditValue = null;
                    }
                    gridView.ClearColumnsFilter();
                }
                catch { }
            };

            // Xử lý khi nhấn Enter để chấp nhận giá trị nhập vào
            combo.ProcessNewValue += (s, e) =>
            {
                GridLookUpEdit editor = (GridLookUpEdit)s;
                string enteredText = e.DisplayValue.ToString().Trim();

                if (!string.IsNullOrEmpty(enteredText))
                {
                    // Nếu giá trị nhập vào không có trong danh sách thì vẫn lưu
                    bool exists = dtNhanSu.AsEnumerable().Any(row => row["TenNhanVien"].ToString() == enteredText);

                    if (!exists)
                    {
                        fg.SetData(fg.RowSel, "TenNguoiQuet", "");
                        editor.EditValue = null; // Xóa giá trị chọn, chỉ giữ lại text nhập
                        e.Handled = true; // 🔥 Đánh dấu đã xử lý để tránh lỗi
                    }
                }
            };

            // Gán vào cột trong C1FlexGrid
            fg.Cols["TenNguoiQuet"].Editor = combo;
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
            if (KiemTraDuLieu() == false)
            {
                return;
            }
            //lưu master 
            try
            {
                #region KIỂM KÊ
                string chiNhanhLap = Convert.ToString(cbbChiNhanhLap.EditValue);
                string soBienBan = txtSoBienBan.Text;
                DateTime tuNgay = dtpTuNgay.DateTime;
                DateTime denNgay = dtpDenNgay.DateTime;
                string tenBienBan = txtTenBienBan.Text;
                string noiDung = txtNoiDung.Text;
                string nguoiTao = GlobalModuls.Global.glbUName;
                clsKho_KiemKe bbKiemKe = new clsKho_KiemKe();
                DataTable dt = bbKiemKe.CapNhat(idBienBan, chiNhanhLap, 0, soBienBan, tenBienBan, noiDung, tuNgay, denNgay, nguoiTao);
                int idBienBanMoi = Convert.ToInt32(dt.Rows[0]["New_ID"].ToString());
                if (idBienBanMoi <= 0)
                {
                    MessageBox.Show("Lưu thất bại, vui lòng điền đầy đủ các thông tin!!!");
                    return;
                }
                #endregion

                #region LƯU CHI TIẾT
                DataTable dtChiTiet = new DataTable();
                dtChiTiet.Columns.Add("ID", typeof(int));
                dtChiTiet.Columns.Add("ID_KiemKe", typeof(int));
                dtChiTiet.Columns.Add("ID_TaiSan", typeof(int));
                dtChiTiet.Columns.Add("ID_ViTri", typeof(int));
                dtChiTiet.Columns.Add("NgayQuet", typeof(DateTime));
                dtChiTiet.Columns.Add("NguoiQuet", typeof(string));
                dtChiTiet.Columns.Add("GhiChu", typeof(string));
                dtChiTiet.Columns.Add("XacNhan", typeof(bool));

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    int idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                    int idViTri = 0;// fg.GetIntValue(i, "ID_ViTri");
                    string ghiChu = fg.GetDataDisplay(i, "GhiChu");
                    string nguoiquet = fg.GetDataDisplay(i, "NguoiQuet");
                    DateTime? ngayquet = null;
                    if (!string.IsNullOrEmpty(nguoiquet))
                    {
                        ngayquet = (string.IsNullOrEmpty(fg.GetDataDisplay(i, "NgayQuet")) ? DateTime.Now : Convert.ToDateTime(fg.GetDataDisplay(i, "NgayQuet")));
                    }
                
                    dtChiTiet.Rows.Add(0, idBienBanMoi, idTaiSan, idViTri, ngayquet, nguoiquet, ghiChu, false);
                }
                var ketQua = bbKiemKe.CapNhat_ChiTiet_TaiSan(idBienBanMoi, dtChiTiet);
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

        #region XỬ LÝ NHẬP CHI TIẾT
        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            frmChonTaiSanChiNhanh frm = new frmChonTaiSanChiNhanh();
            if (cbbChiNhanhLap.EditValue != null)
            {
                frm.maChiNhanhQL = cbbChiNhanhLap.EditValue.ToString();
            }
            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frm.lstTaiSan)
                {
                    bool checkTrung = false;
                    for (int i = 1; i < fg.Rows.Count; i++)
                    {
                        int value = fg.GetIntValue(i, "ID_TaiSan");
                        if (value == item.idTaiSan)
                        {
                            checkTrung = true;
                            break;
                        }
                    }
                    if (checkTrung == true)
                    {
                        continue;
                    }
                    int irow = fg.Rows.Count;
                    fg.Rows.Add();
                    fg[irow, "ID_TaiSan"] = item.idTaiSan;
                    fg.SetData(irow, "TenTaiSan", item.tenTaiSan);
                    fg.SetData(irow, "SoThe_TaiSan", item.soThe);
                    fg.SetData(irow, "KyHieu", item.kyHieu);
                    fg.SetData(irow, "SoMay", item.soMay);
                    fg.SetData(irow, "TenHangSX", item.hangSX);
                    fg.SetData(irow, "CN_QuanLy", item.chiNhanhQL);
                    fg.SetData(irow, "CN_SuDung", item.chiNhanhSD);
                    fg.SetData(irow, "TenViTri", item.tenViTri);
                    fg.SetData(irow, "TinhTrang", item.tinhTrang);
                    fg.SetData(irow, "TrangThai", item.trangThai);
                    fg.SetData(irow, "NguonGoc", item.nguonGoc);
                    fg.SetData(irow, "GhiChu", "");
                }
            }
            fg.SetSTT();
        }
        private void menuXoaDong_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }
        #endregion

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
