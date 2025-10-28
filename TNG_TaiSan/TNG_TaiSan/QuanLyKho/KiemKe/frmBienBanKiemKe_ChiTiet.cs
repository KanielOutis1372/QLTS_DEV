using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmBienBanKiemKe_ChiTiet : Form
    {
        public int idkiemke;
        public frmBienBanKiemKe_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmBienBanKiemKe_ChiTiet_Load(object sender, EventArgs e)
        {
            clsKho_KiemKe kiemke = new clsKho_KiemKe();
            DataTable dt = kiemke.ThongTinBienBanKiemKe(idkiemke);
            if (dt.Rows.Count > 0)
            {
                lblKho.Text = dt.Rows[0]["TenKho"].ToString();
                lblNguoiLap.Text = dt.Rows[0]["NguoiLap"].ToString();
                lblNoiDung.Text = dt.Rows[0]["NoiDung"].ToString();
                lblSoBB.Text = dt.Rows[0]["SoBienBan"].ToString();
                lblTenBB.Text = dt.Rows[0]["TenBienBan"].ToString();
                lblNgayBatDau.Text = string.Format("{0:dd-MM-yyyy}", dt.Rows[0]["ThoiGianBatDau"]);
                lblNgayChotSo.Text = string.Format("{0:dd-MM-yyyy}", dt.Rows[0]["ThoiGianChotSo"]);
                lblNgayKetThuc.Text = string.Format("{0:dd-MM-yyyy}", dt.Rows[0]["ThoiGianKetThuc"]);
                lblNgayLap.Text = string.Format("{0:dd-MM-yyyy}", dt.Rows[0]["NgayTao"]);
            }

            DataTable listChiTiet = new clsKho_KiemKe().ChiTiet(idkiemke);
            fg_ChiTiet.SetDataSource(listChiTiet, true);

            DataTable dthoidong = kiemke.DanhSachHoiDongTheoBienBan(idkiemke);
            fg_HoiDong.SetDataSource(dthoidong, true);

            Load_TrinhDuyet();
        }

        #region Phê duyệt
        private void Load_TrinhDuyet()
        {
            int id = idkiemke;
            ucPheDuyet1.tenBangThongTin = "BienBanKiemKe";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            int id = idkiemke;
            cls.CapNhatTrangThai(id, 69);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            int id = idkiemke;
            cls.CapNhatTrangThai(id, 68);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            int id = idkiemke;
            cls.CapNhatTrangThai(id, 70);
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            int id = idkiemke;
            cls.CapNhatTrangThai(id, 69);
        }
        #endregion

        private void fg_ChiTiet_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_HoiDong_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
