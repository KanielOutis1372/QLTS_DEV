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
    public partial class frmKiemKe_ChiTiet : Form
    {
        #region LOAD FORM
        public int idBienBan = 0;
        public frmKiemKe_ChiTiet()
        {
            InitializeComponent();
            fgKiemKeKho.AutoSizeRows();
            fgKiemKeTaiSan.AutoSizeRows();
            btnXoa.KiemTraChucNang(105);
            btnChotSo.KiemTraChucNang(106);
        }
        private void frmKiemKe_ChiTiet_KiemKeKho_Load(object sender, EventArgs e)
        {
            Load_ThongTinBienBan();
        }

        private void Load_ThongTinBienBan()
        {
            if (idBienBan > 0)
            {
                var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
                txtSoBienBan.Text = bienBan.sSoBienBan.ToString();
                dtpTuNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianBatDau.ToString()).ToShortDateString();
                dtpDenNgay.EditValue = Convert.ToDateTime(bienBan.daThoiGianKetThuc.ToString()).ToShortDateString();
                txtTenBienBan.Text = bienBan.sTenBienBan.ToString();
                txtNoiDung.Text = bienBan.sNoiDung.IsNull ? string.Empty : bienBan.sNoiDung.ToString();
                var clsCN = new clsDM_ChiNhanh_Append();
                var chinhanh = clsCN.SelectOne(bienBan.sChiNhanhLap.ToString());
                ucTxtChiNhanh.Text = (chinhanh != null && chinhanh.Rows.Count > 0) ? chinhanh.Rows[0]["TenChiNhanh"].ToString() : string.Empty;

                var clsKho = new clsTaiSan();
                var kho = clsKho.MaChiNhanh(Convert.ToInt32(bienBan.iID_Kho.ToString()));
               
                ucTxtKho.Text = (kho != null && kho.Rows.Count > 0) ? kho.Rows[0]["TenKho"].ToString() : string.Empty;

                if (!bienBan.iIdLoaiKiemKe.IsNull)
                {
                    Load_ChiTiet(Convert.ToInt32(bienBan.iIdLoaiKiemKe.ToString()));
                }
                Load_HoiDong();
                LoadButton(bienBan);
                Load_TrinhDuyet();
            }
        }
        private void Load_ChiTiet(int loaiKiemKe)
        {
            if (loaiKiemKe == (int)LOAIKIEMKE.KIEM_KE_TAI_SAN) /// Biên bản kiểm kê thẻ tài sản
            {
                tabControl1.TabPages.Remove(tabChiTietKiemKeKho);
                if (!tabControl1.TabPages.Contains(tabKiemKeTaiSan))
                {
                    tabControl1.TabPages.Insert(0, tabKiemKeTaiSan);
                    tabControl1.SelectedTab = tabKiemKeTaiSan;
                }
                DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_TaiSanKiemKe(idBienBan);
                fgKiemKeTaiSan.SetDataSource(listChiTiet, true);
            }
            if (loaiKiemKe == (int)LOAIKIEMKE.KIEM_KE_KHO) /// Biên bản kiểm kê kho
            {
                tabControl1.TabPages.Remove(tabKiemKeTaiSan);
                if (!tabControl1.TabPages.Contains(tabChiTietKiemKeKho))
                {
                    tabControl1.TabPages.Insert(0, tabChiTietKiemKeKho);
                    tabControl1.SelectedTab = tabChiTietKiemKeKho;
                }
                DataTable listChiTiet = new clsKho_KiemKe().ChiTiet_KiemKeKho(idBienBan);
                fgKiemKeKho.SetDataSource(listChiTiet, true);
            }
        }

        private void Load_HoiDong()
        {
            if (idBienBan <= 0)
            {
                return;
            }
            DataTable listChiTiet = new clsKho_KiemKe().HoiDong_DanhSach(idBienBan);
            fg_HoiDong.SetDataSource(listChiTiet, true);

        }
        private void LoadButton(clsKho_KiemKe bienBan)
        {

            btnCapNhat.Enabled = false;
            btnXoa.Enabled = false;
            btnChotSo.Enabled = false;
            btnThemHoiDong.Enabled = false;
            //menuXoaNguoiKiemKe.Visible = false;
            //if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed)
            //{
            //    return;
            //}
            //Thông tin  
            int idTrangThai = (int)bienBan.iIddmTrangThai;
            string nguoiTao = (string)bienBan.sNguoiTao;
            //Đang lập
            if (idTrangThai == 68)
            {
                if (GlobalModuls.Global.glbUName == nguoiTao)
                {
                    btnCapNhat.Enabled = true;
                    btnXoa.Enabled = true;
                    btnChotSo.Enabled = true;
                    btnThemHoiDong.Enabled = true;
                    //menuXoaNguoiKiemKe.Visible = true;
                }
            }
            //Chờ duyệt 1: Được hủy trình
            if (idTrangThai == 69)
            {
                if (GlobalModuls.Global.glbUName == nguoiTao)
                {
                    btnCapNhat.Enabled = true;
                    btnXoa.Enabled = true;
                    btnChotSo.Enabled = true;
                    btnThemHoiDong.Enabled = true;
                    //menuXoaNguoiKiemKe.Visible = true;
                }
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
            }
            //Chờ duyệt 234: Không làm gì cả
            if (new List<int> { 70, 213, 389 }.Contains(idTrangThai) && GlobalModuls.Global.glbUName == nguoiTao)
            {

            }
            //Đã duyệt: Không làm gì cả
            if (idTrangThai == 214 && GlobalModuls.Global.glbUName == nguoiTao)
            {

            }
        }
        private void Load_TrinhDuyet()
        {
            if (idBienBan <= 0)
            {
                return;
            }
            int id = idBienBan;
            ucPheDuyet1.tenBangThongTin = "BienBanKiemKe";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }
        #endregion

        #region BUTTON CLICK
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            cls.CapNhatTrangThai(idBienBan, 69);
            Load_ThongTinBienBan();

        }
        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            cls.CapNhatTrangThai(idBienBan, 68);
            Load_ThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            int id = idBienBan;

            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 70);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 213);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(id, 214);
            }
            Load_ThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(idBienBan, 69);
            }
            else if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idBienBan, 70);
            }
            else if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idBienBan, 213);
            }
            else if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idBienBan, 214);
            }
            Load_ThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            cls.CapNhatTrangThai(idBienBan, 214);
            Load_ThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            //clsKho_KiemKe cls = new clsKho_KiemKe();
            //cls.CapNhatTrangThai(idBienBan, 68);
            //Load_ThongTinBienBan();

        }
        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            cls.CapNhatTrangThai(idBienBan, 68);
            Load_ThongTinBienBan();
        }


        private void btnThemHoiDong_Click(object sender, EventArgs e)
        {
            frmChonNhanVien frm = new frmChonNhanVien();
            frm.idKiemKe = idBienBan;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_ThongTinBienBan();
            }
        }
        private void btnXemDuThongTin_Click(object sender, EventArgs e)
        {
            fgKiemKeTaiSan.Cols["TenHangSX"].Visible = !fgKiemKeTaiSan.Cols["TenHangSX"].Visible;
            fgKiemKeTaiSan.Cols["CN_QuanLy"].Visible = !fgKiemKeTaiSan.Cols["CN_QuanLy"].Visible; ;
            fgKiemKeTaiSan.Cols["CN_SuDung"].Visible = !fgKiemKeTaiSan.Cols["CN_SuDung"].Visible; ;
            fgKiemKeTaiSan.Cols["TinhTrang"].Visible = !fgKiemKeTaiSan.Cols["TinhTrang"].Visible; ;
            fgKiemKeTaiSan.Cols["TrangThai"].Visible = !fgKiemKeTaiSan.Cols["TrangThai"].Visible; ;
            fgKiemKeTaiSan.Cols["NguonGoc"].Visible = !fgKiemKeTaiSan.Cols["NguonGoc"].Visible; ;
        }

        private void btnChotSo_Click(object sender, EventArgs e)
        {
            if (idBienBan <= 0)
            {
                MessageBox.Show("Hãy chọn biên bản chốt sổ!!!");
                return;
            }
            if (MessageBox.Show("Nhấn chốt sổ để cập lại thông tin chi tiết. \nBạn chắc chắn thực hiện lại?", "Thông báo:", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                new clsKho_KiemKe().ChotSo(idBienBan);
                new Alert().ShowSuccess("Đã thực hiện lại việc chốt số.");
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idBienBan <= 0)
            {
                MessageBox.Show("Hãy chọn biên bản chốt sổ!!!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xoá biên bản này??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_KiemKe kiemke = new clsKho_KiemKe();
                kiemke.Xoa(idBienBan);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
          

        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (idBienBan <= 0)
            {
                return;
            }
            var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
            if (bienBan.iIdLoaiKiemKe ==  (int)LOAIKIEMKE.KIEM_KE_TAI_SAN) /// Biên bản kiểm kê thẻ tài sản
            {
                frmKiemKe_CapNhat_TaiSan frm = new frmKiemKe_CapNhat_TaiSan();
                frm.idBienBan = idBienBan;
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            if (bienBan.iIdLoaiKiemKe ==  (int)LOAIKIEMKE.KIEM_KE_KHO) /// Biên bản kiểm kê thẻ tài sản
            {
                frmKiemKe_CapNhat_KiemKeKho frm = new frmKiemKe_CapNhat_KiemKeKho();
                frm.idBienBan = idBienBan;
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            Load_ThongTinBienBan();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }
        #endregion

    }
    public enum LOAIKIEMKE
    {
        KIEM_KE_TAI_SAN = 393,
        KIEM_KE_KHO = 394,
    }
}
