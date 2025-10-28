using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmQuyetDinhDieuChuyen_ChiTiet : Form
    {
        public int idquyetdinh;
        public frmQuyetDinhDieuChuyen_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmQuyetDinhDieuChuyen_ChiTiet_Load(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen quyetdinh = new clsKho_QuyetDinhDieuChuyen();
            DataTable dt = quyetdinh.ThongTinQuyetDinh(idquyetdinh);
            if (dt.Rows.Count > 0)
            {
                lblTieuDe.Text = dt.Rows[0]["TieuDe"].ToString();
                lblSoQD.Text = dt.Rows[0]["SoQuyetDinh"].ToString();
                lblNguoiLap.Text = dt.Rows[0]["NhanVienTao"].ToString();
                lblKhoGui.Text = dt.Rows[0]["TenKhoGui"].ToString();
                lblKhoNhan.Text = dt.Rows[0]["TenKhoNhan"].ToString();
                lblNgayLap.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["NgayLap"]));
                DataTable dtChiTiet = new clsKho_QuyetDinhDieuChuyen().ChiTiet(idquyetdinh);
                fg_ChiTiet.SetDataSource(dtChiTiet, true);
            }
            Load_ChiTiet();
            Load_TrinhDuyet();
        }

        private void Load_ChiTiet()
        {

            int idQuyetDinh = idquyetdinh;
            DataTable dtChiTiet = new clsKho_QuyetDinhDieuChuyen().ChiTiet(idQuyetDinh);
            fg_ChiTiet.SetDataSource(dtChiTiet, true);
            Grouping_fg();
            fg_ChiTiet.AutoSizeRows();

            // Load FG thẻ tài sản 
            DataTable dtTheTaiSan = new clsKho_QuyetDinhDieuChuyen().DanhSachTheTaiSanDieuChuyen(idQuyetDinh);
            fgTheTaiSan.SetDataSource(dtTheTaiSan, true);
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }

        #region TRÌNH DUYỆT

        private void Load_TrinhDuyet()
        {

            int idQuyetDinh = idquyetdinh;
            ucPheDuyet1.tenBangThongTin = "QuyetDinhDieuChuyen";
            ucPheDuyet1.idThongTin = idQuyetDinh.ToString();
            ucPheDuyet1.LoadView();
        }
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            int idQuyetDinh = idquyetdinh;
            cls.CapNhatTrangThai(idQuyetDinh, 49);
        }
        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            int idQuyetDinh = idquyetdinh;
            cls.CapNhatTrangThai(idQuyetDinh, 48);
        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            int idQuyetDinh = idquyetdinh;
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 50);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 51);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 52);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 53);
            }
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            int idQuyetDinh = idquyetdinh;
            cls.CapNhatTrangThai(idQuyetDinh, 49);
        }
        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            int idQuyetDinh = idquyetdinh;
            cls.CapNhatTrangThai(idQuyetDinh, 53);
            //cls.CapNhatTrangThaiTaiSanDieuChuyen(idQuyetDinh);
            if (idQuyetDinh == 169)
            {
                cls.TaoPhieuXuatDieuChuyen_TraDonVingoai(idQuyetDinh);
                new Alert().ShowSuccess("Đã tạo phiếu xuất tự động");
            }
            else
            {
                cls.TaoPhieuXuatDieuChuyenTuDong(idQuyetDinh);
                new Alert().ShowSuccess("Đã tạo phiếu xuất tự động");
            }

            cls.DuyetTuDongPhieuXuatDieuChuyen(idQuyetDinh);
            new Alert().ShowSuccess("Đã duyệt phiếu xuất tự động");
        }

        #endregion

        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fgTheTaiSan_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
