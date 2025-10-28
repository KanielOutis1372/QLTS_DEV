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
    public partial class frmKiemKe_ThemMoi_TaiSan : Form
    {
        #region LOAD FORM
        public frmKiemKe_ThemMoi_TaiSan()
        {
            InitializeComponent();
            fg.AutoSizeRows(); 
        }
        private void frmKiemKe_ThemMoi_TaiSan_Load(object sender, EventArgs e)
        {
            Load_cbbChiNhanh();
            dtpTuNgay.DateTime = DateTime.Now;
            dtpDenNgay.DateTime = DateTime.Now;
            txtSoBienBan.Text = "[tự động]";
        }
        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhLap.Properties.DataSource = dt;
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
                DateTime tuNgay =  dtpTuNgay.DateTime;
                DateTime denNgay = dtpDenNgay.DateTime;
                string tenBienBan = txtTenBienBan.Text;
                string noiDung = txtNoiDung.Text;
                int idLoaiKiemKe = (int)LOAIKIEMKE.KIEM_KE_TAI_SAN; 
                string nguoiTao = GlobalModuls.Global.glbUName;

                clsKho_KiemKe bbKiemKe = new clsKho_KiemKe();
                DataTable dt = bbKiemKe.ThemMoi(chiNhanhLap,  0, idLoaiKiemKe,soBienBan,tenBienBan,noiDung,tuNgay,denNgay,nguoiTao);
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
                    string ghiChu = fg.GetDataDisplay(i, "GhiChu");
                    dtChiTiet.Rows.Add(0, idBienBanMoi, idTaiSan, 0, DateTime.Now, "", ghiChu, false);
                }
                var ketQua = bbKiemKe.ThemMoi_ChiTiet_TaiSan(idBienBanMoi, dtChiTiet);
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
