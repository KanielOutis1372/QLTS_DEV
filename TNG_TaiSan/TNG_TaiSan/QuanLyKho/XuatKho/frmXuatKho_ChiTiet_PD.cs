using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class frmXuatKho_ChiTiet_PD : Form
    {
        public int idphieuxuat;
        public DataTable dt;
        public int SLthietbi, SLThe;
        public frmXuatKho_ChiTiet_PD()
        {
            InitializeComponent();
        }

        private void frmXuatKho_ChiTiet_PD_Load(object sender, EventArgs e)
        {
            clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
            dt = phieuxuat.ThongTinPhieuXuat(idphieuxuat);
            if (dt.Rows.Count > 0)
            {
                lblLyDo.Text = dt.Rows[0]["LyDo"].ToString();
                lblSoPhieuXuat.Text = dt.Rows[0]["SoPhieuXuat"].ToString();
                lblKhoXuat.Text = dt.Rows[0]["TenKho"].ToString();
                lblChiNhanhXuat.Text = dt.Rows[0]["ChiNhanhXuat"].ToString();
                lblChiNhanhNhan.Text = dt.Rows[0]["ChinhanhNhan"].ToString();
                lblGhiChu.Text = dt.Rows[0]["GhiChu"].ToString();
                lblLoaiTS.Text = dt.Rows[0]["TenLoai"].ToString();
                lblLoaiPhieu.Text = dt.Rows[0]["LoaiPhieu"].ToString();
                lblNhanVienXuat.Text = dt.Rows[0]["nhanvienXuat"].ToString();
                lblNhanVienNhan.Text = dt.Rows[0]["nhanvienNhan"].ToString();
                lblTheoPN.Text = dt.Rows[0]["SoPhieuNhap"].ToString();
                lblTheoQD.Text = dt.Rows[0]["SoQuyetDinh"].ToString();
                lblTheoTT.Text = dt.Rows[0]["SoToTrinh"].ToString();
                lblNgayXuat.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["NgayXuat"]));
            }
            else
            {
                lblLyDo.Text = "";
                lblSoPhieuXuat.Text = "";
                lblKhoXuat.Text = "";
                lblChiNhanhNhan.Text = "";
                lblGhiChu.Text = "";
                lblLoaiPhieu.Text = "";
                lblNhanVienNhan.Text = "";
                lblNhanVienXuat.Text = "";
                lblTheoPN.Text = "";
                lblTheoQD.Text = "";
                lblTheoTT.Text = "";
                lblGhiChu.Text = "";
                lblNgayXuat.Text = "";
                lblLoaiTS.Text = "";
            }
            Load_fg_ChiTiet();
            Load_fg_DanhSachThe();
            Load_fg_totrinh();
            Load_TrinhDuyet();
        }

        private void Load_fg_ChiTiet()
        {
            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dt = xuat.ChiTietPhieuXuat(idphieuxuat);
            fg_ChiTiet.SetDataSource(dt, true);
            Grouping_fg();
            KiemTraSoLuongThe();
        }

        private void Load_fg_DanhSachThe()
        {
            Functions.Fg_ClearAll(fgTheTaiSan);
            DataTable dtTheTS = new DataTable();
            clsKho_PhieuXuat xuat = new clsKho_PhieuXuat();
            DataTable dtChiTiet = xuat.ChiTietPhieuXuat(idphieuxuat);
            foreach (DataRow dr in dtChiTiet.Rows)
            {
                clsKho_PhieuXuat taisan = new clsKho_PhieuXuat();
                DataTable dt = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                if (dt.Rows.Count > 0)
                    dtTheTS.Merge(dt);
            }
            if (dtTheTS.Rows.Count > 0)
            {
                fgTheTaiSan.SetDataSource(dtTheTS, true);
                //fg_TheTS.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
            }

        }

        private void KiemTraSoLuongThe()
        {

            if (dt.Rows.Count > 0 && dt.Rows[0]["ID_LoaiTaiSan"] != null && Convert.ToInt32(dt.Rows[0]["ID_LoaiTaiSan"]) == 3)
            {

                SLthietbi = 0;
                SLThe = 0;
                clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
                for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
                {
                    if (!fg_ChiTiet.Rows[i].IsNode)
                    {
                        DataTable dtPX = phieuxuat.DanhSachTheTaiSan(fg_ChiTiet.GetIntValue(i, "ID"));
                        SLThe += dtPX.Rows.Count;
                        SLthietbi += fg_ChiTiet.GetIntValue(i, "SoLuong");
                    }
                }
                if (SLthietbi == SLThe)
                {
                    ucPheDuyet1.Enabled = true;
                }
                else
                {
                    ucPheDuyet1.Enabled = false;
                }
            }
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

        private void Load_fg_totrinh()
        {
            clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
            DataTable dt = phieuxuat.ToTrinhKemTheo(idphieuxuat);
            fg_totrinh.SetDataSource(dt, true);
        }

        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_totrinh_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fgTheTaiSan_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        #region phe duyet
        private void Load_TrinhDuyet()
        {
            int id = idphieuxuat;
            ucPheDuyet1.tenBangThongTin = "PhieuXuat";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            int id = idphieuxuat;
            cls.CapNhatTrangThai(id, 62);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            int id = idphieuxuat;
            cls.CapNhatTrangThai(id, 61);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            int id = idphieuxuat;
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 63);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 64);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(id, 65);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(id, 66);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            int id = idphieuxuat;
            cls.CapNhatTrangThai(id, 62);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat cls = new clsKho_PhieuXuat();
            int id = idphieuxuat;
            cls.CapNhatTrangThai(id, 66);
            //Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            cls.CapNhatSauDuyet(id);
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của phiếu nhập");
        }
        #endregion
    }
}
