using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_NhapXuat : Form
    {
        public frmBC_NhapXuat()
        {
            InitializeComponent();
            XuLyHienThiBCNX();
            XuLyHienThiBC_CT_PhieuNX();
            XuLyHienThiBC_TheTS_Nhap();
            XuLyHienThiBC_TheTS_Xuat();
            fg_BC_TheTS_Nhap.AutoSizeRows();
            fg_BC_TheTS_Xuat.AutoSizeRows();
        }

        #region XỬ LÝ HIỂN THỊ CÁC FLEXGRID

        private void XuLyHienThiBC_CT_PhieuNX()
        {
            fg_BC_CT_PhieuNX.Merge(0, 1, "STT", "STT", "STT");

            fg_BC_CT_PhieuNX.Merge(1, 1, "LoaiPhieuNhap", "LoaiPhieuNhap", "Loại phiếu ");
            fg_BC_CT_PhieuNX.Merge(1, 1, "SL_PhieuNhap", "SL_PhieuNhap", "Số lượng");
            fg_BC_CT_PhieuNX.Merge(0, 0, "LoaiPhieuNhap", "SL_PhieuNhap", "Nhập");

            fg_BC_CT_PhieuNX.Merge(1, 1, "LoaiPhieuXuat", "LoaiPhieuXuat", "Loại phiếu ");
            fg_BC_CT_PhieuNX.Merge(1, 1, "SL_PhieuXuat", "SL_PhieuXuat", "Số lượng");
            fg_BC_CT_PhieuNX.Merge(0, 0, "LoaiPhieuXuat", "SL_PhieuXuat", "Xuất");

            fg_BC_CT_PhieuNX.Merge(0, 1, "Tong_SL_PhieuNX", "Tong_SL_PhieuNX", "Tổng số lượng phiếu nhập xuất");

            fg_BC_CT_PhieuNX.AutoSizeRows();
        }

        private void XuLyHienThiBCNX()
        {
            fg_BC_NX.Merge(0, 1, "STT", "STT", "STT");
            fg_BC_NX.Merge(0, 1, "MaChiNhanh", "MaChiNhanh", "MaChiNhanh");
            fg_BC_NX.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            fg_BC_NX.Merge(0, 0, "SL_PhieuNhap", "Tong_PhieuNX", "Số lượng phiếu");
            fg_BC_NX.Merge(1, 1, "SL_PhieuNhap", "SL_PhieuNhap", "Nhập");
            fg_BC_NX.Merge(1, 1, "SL_PhieuXuat", "SL_PhieuXuat", "Xuất");
            fg_BC_NX.Merge(1, 1, "Tong_PhieuNX", "Tong_PhieuNX", "Tổng");

            fg_BC_NX.Merge(0, 0, "SL_TheTS_Nhap", "Tong_TheTS_NX", "Số lượng thẻ tài sản");
            fg_BC_NX.Merge(1, 1, "SL_TheTS_Nhap", "SL_TheTS_Nhap", "Nhập");
            fg_BC_NX.Merge(1, 1, "SL_TheTS_Xuat", "SL_TheTS_Xuat", "Xuất");
            fg_BC_NX.Merge(1, 1, "Tong_TheTS_NX", "Tong_TheTS_NX", "Tổng");

            fg_BC_NX.AutoSizeRows();
        }

        private void XuLyHienThiBC_TheTS_Nhap()
        {
            fg_BC_TheTS_Nhap.Merge(0, 1, "STT", "STT", "STT");
            fg_BC_TheTS_Nhap.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên Tài Sản");
            fg_BC_TheTS_Nhap.Merge(0, 1, "SoThe_TaiSan", "SoThe_TaiSan", "Số thẻ TS");
            fg_BC_TheTS_Nhap.Merge(0, 1, "SoMay", "SoMay", "Số máy");
            fg_BC_TheTS_Nhap.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fg_BC_TheTS_Nhap.Merge(0, 1, "SoLuong", "SoLuong", "Số lượng nhập");
            fg_BC_TheTS_Nhap.Merge(0, 1, "SoPhieuNhap", "SoPhieuNhap", "Số phiếu nhập");
            fg_BC_TheTS_Nhap.Merge(0, 1, "TenDanhMuc", "TenDanhMuc", "Tên phiếu nhập");
        }

        private void XuLyHienThiBC_TheTS_Xuat()
        {
            fg_BC_TheTS_Xuat.Merge(0, 1, "STT", "STT", "STT");
            fg_BC_TheTS_Xuat.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên Tài Sản");
            fg_BC_TheTS_Xuat.Merge(0, 1, "SoThe_TaiSan", "SoThe_TaiSan", "Số thẻ TS");
            fg_BC_TheTS_Xuat.Merge(0, 1, "SoMay", "SoMay", "Số máy");
            fg_BC_TheTS_Xuat.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fg_BC_TheTS_Xuat.Merge(0, 1, "SoLuong", "SoLuong", "Số lượng xuất");
            fg_BC_TheTS_Xuat.Merge(0, 1, "SoPhieuXuat", "SoPhieuXuat", "Số phiếu xuất");
            fg_BC_TheTS_Xuat.Merge(0, 1, "TenDanhMuc", "TenDanhMuc", "Tên phiếu xuất");
        }

        #endregion XỬ LÝ HIỂN THỊ CÁC FLEXGRID

        #region LOAD DATA

        private void frmBC_NhapXuat_Load(object sender, EventArgs e)
        {
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            Load_fg_BC_NX();

        }
        private void Load_fg_BC_NX()
        {
            clsBaoCaoNhapXuat cls = new clsBaoCaoNhapXuat();
            DateTime startDay = dtpTuNgay.Value.Date;
            DateTime endDay = dtpDenNgay.Value.Date;
            DataTable dt = cls.BCNhapXuat(startDay, endDay);
            fg_BC_NX.SetDataSource(dt, true);
            fg_BC_NX.AutoSizeRows();
            fg_BC_NX.AddSummaryRowAuto();
            fg_BC_NX.FlexGrid_RemoveZero("SL_PhieuNhap", "Tong_TheTS_NX");
        }

        #endregion LOAD DATA

        #region EVENT

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_BC_NX();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_BC_NX();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_BC_NX();
        }

        private void fg_BC_NX_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            int rowIndex = fg_BC_NX.MouseRow;
            int colIndex = fg_BC_NX.MouseCol;

            if (rowIndex >= 2 && colIndex >= 0)
            {
                string maCN;
                if (rowIndex == 2)
                {
                    maCN = null;
                }
                else
                {
                    maCN = fg_BC_NX[rowIndex, 1].ToString();
                }
                //load fg_BC_CT_PhieuNX
                clsBaoCaoNhapXuat cls = new clsBaoCaoNhapXuat();
                DateTime startDay = dtpTuNgay.Value.Date;
                DateTime endDay = dtpDenNgay.Value.Date;
                DataTable dt = cls.BCNhapXuat_PhieuCT(maCN, startDay, endDay);
                fg_BC_CT_PhieuNX.SetDataSource(dt, true);
                fg_BC_CT_PhieuNX.AutoSizeRows();
                fg_BC_CT_PhieuNX.AddSummaryRowAuto();
                fg_BC_CT_PhieuNX.FlexGrid_RemoveZero("SL_PhieuNhap", "SL_PhieuNhap");
                fg_BC_CT_PhieuNX.FlexGrid_RemoveZero("SL_PhieuXuat", "SL_PhieuXuat");

                //load fg_theTS_Nhap
                DataTable dtTheTSNhap = cls.BCNhapXuat_TheTS_Nhap(maCN, startDay, endDay);
                fg_BC_TheTS_Nhap.SetDataSource(dtTheTSNhap, true);
                fg_BC_TheTS_Nhap.AutoSizeRows();
                fg_BC_TheTS_Nhap.AddSummaryRowAuto();
                fg_BC_TheTS_Nhap.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "SoPhieuNhap");
                fg_BC_TheTS_Nhap.Tree.Show(3);

                //load fg_theTS_Xuat
                DataTable dtTheTSXuat = cls.BCNhapXuat_TheTS_Xuat(maCN, startDay, endDay);
                fg_BC_TheTS_Xuat.SetDataSource(dtTheTSXuat, true);
                fg_BC_TheTS_Xuat.AutoSizeRows();
                fg_BC_TheTS_Xuat.AddSummaryRowAuto();
                fg_BC_TheTS_Xuat.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "SoPhieuXuat");
                fg_BC_TheTS_Xuat.Tree.Show(3);
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #endregion EVENT
    }
}
