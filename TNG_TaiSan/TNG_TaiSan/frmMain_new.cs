using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.NhapKho;
using TNG_TaiSan.QuanLyKho.DanhMucHangVe; 
using TNG_TaiSan.BaoDuong;
using TNG_TaiSan.DanhMuc;
using TNG_TaiSan.QuanLyKho.BienBan;
using TNG_TaiSan.QuanLyKho.XuatKho;
using TNG_TaiSan.BaoDuong.ThoiGianDinhMuc;
using TNG_TaiSan.BaoDuong.KeHoach;
using TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen;
using TNG_TaiSan.QuanLyKho.KiemKe;
using TNG_TaiSan.DonHang.ToTrinh;
using TNG_TaiSan.DonHang.LapDonDatHang;
using TNG_TaiSan.DonHang.HanMuc;
using TNG_TaiSan.MuaSamThietBi.DauThau;
using TNG_TaiSan.DauThau.DonGiaTaiSan;
using TNG_TaiSan.PheDuyet;
using TNG_TaiSan.ThanhLyTaiSan;
using TNG_TaiSan.BaoCao.ThietBi;
using TNG_TaiSan.PhanQuyen;
using TNG_TaiSan.DanhSachTaiSan;
using TNG_TaiSan.QuanLyKho.QR;
using TNG_TaiSan.DangNhap;
using TNG_TaiSan.DanhMuc.QR;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan;
using TNG_TaiSan.TroGiup.BoHuongDan;
using TNG_TaiSan.DanhMuc.NhanSuCoDien;
using System.Runtime.InteropServices;
using System.Diagnostics;
using TNG_TaiSan;
using TNG_SYSDB; 
using TNG_TaiSan.BaoCao;
using TNG_TaiSan.BaoDuong.BaoCao;
using TNG_TaiSan.QuanLyKho.ThanhLyTaiSan; 
using TNG_TaiSan.BaoCao.ThietBi.BC_TheoDoiDieuChuyen;
using TNG_TaiSan.DanhMuc.TaiKhoan;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan.DSTheTaiSan;
using TNG_TaiSan.BaoCao.BaoCao_New;
using TNG_TaiSan.BangCanDoi.MaHang;
using TNG_TaiSan.CanDoi.KeHoachDieuDong;
using TNG_TaiSan.KeToan.KeToanTaiSan;
using TNG_TaiSan.KeToan.ChotKhauHaoThang;
using TNG_TaiSan.QuanLyKho.KhoTaiSan;

namespace TNG_TaiSan
{
    public partial class frmMain_new : Form
    {
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
        public frmMain_new()
        {
            InitializeComponent();
            ReloadPQ();
        }
        private void frmMain_new_Load(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen(); 
            Common.GetInfo_byUser();
            Common.GetDVT_TheoThoiGian();
            string kq = Functions.SetThongSoFTP();
            if (string.IsNullOrWhiteSpace(kq) == false)
            {
                MessageBox.Show(kq);
            }
            lblUser.Text = GlobalModuls.Global.glbUTenDayDu;
            var frm = new Component.frmDashboard3();
            ucTabForms.OpenForm(frm, "Tổng quan");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void HideAllPanel()
        { 
            pnDonHang.Visible = false;
            pnQuanLyKho.Visible = false;
            pnQuanLyThietBi.Visible = false;
            pnBaoDuong.Visible = false;
            pnSuaChua.Visible = false;
            pnBaoCao.Visible = false;
            pnDauThau.Visible = false;
            pnCanDoi.Visible = false;
            pnKeToanTS.Visible = false;
            btnTongQuan.ForeColor = Color.Black;
            btnQuanLyDonHang.ForeColor = Color.Black;
            btnQuanLyKho.ForeColor = Color.Black;
            btnQuanLyThietBi.ForeColor = Color.Black;
            btnBaoDuong.ForeColor = Color.Black;
            btnSuaChua.ForeColor = Color.Black;
            btnBaoCao.ForeColor = Color.Black;
            btnMenuDauThau.ForeColor = Color.Black;
            btnCD.ForeColor = Color.Black;
            btnKeToan.ForeColor = Color.Black;
            menuPheDuyet.ForeColor = Color.Black; 
        } 
        private void ReloadPQ()
        {

            btnQuanLyThietBi.KiemTraChucNang(395);
            btnQuanLyDonHang.KiemTraChucNang(403);
            btnQuanLyKho.KiemTraChucNang(397);
            btnBaoDuong.KiemTraChucNang(416);
            btnSuaChua.KiemTraChucNang(419);

            thôngTinVịTríToolStripMenuItem.KiemTraChucNangMN(330);
            phânLoạiTàiSảnToolStripMenuItem.KiemTraChucNangMN(331);
            tàiKhoảnToolStripMenuItem.KiemTraChucNangMN(332);
            MnuDanhMuc.KiemTraChucNangMN(333);
            menuHeThong.KiemTraChucNangMN(334);

            //#region //Đấu thầu
            //btnMenuDauThau.KiemTraChucNang(205);
            //btnDauThau.KiemTraChucNang(217);
            //btnBangDonGia.KiemTraChucNang(56);
            //#endregion

            #region //Đơn hàng
            //btnToTrinh_MuaPhuTung.KiemTraChucNang(409);
            //btnDonHangPhuTung.KiemTraChucNang(409);
            //btnDETT.KiemTraChucNang(409);
            #endregion

            #region Quản lý kho
            //btnKhoTaiSan.KiemTraChucNang(402);
            //btnNhapListHangVe.KiemTraChucNang(402);
            //btnBienBan.KiemTraChucNang(402);
            //btnQuyetDinhDieuChuyen.KiemTraChucNang(402);
            //btnNhapKho.KiemTraChucNang(402);
            //btnXuatKho.KiemTraChucNang(402);
            //btnKiemKe.KiemTraChucNang(402);
            //btnToTrinh_ThanhLy.KiemTraChucNang(402);
            #endregion

            #region Quản lý tài sản
            //btnBaoCaoViTri.KiemTraChucNang(401);
            //btnViTriTaiSan.KiemTraChucNang(401);
            //btnQRCODE.KiemTraChucNang(401);
            #endregion

            //#region //Vận hành
            ////btnVanHanh.KiemTraChucNang(209);
            //btnBCCongSuat.KiemTraChucNang(320);
            //#endregion

            //#region //Bảo dưỡng
            //btnBaoDuong.KiemTraChucNang(210);
            ////btnDanhSachTaiSanBaoDuong.KiemTraChucNang(119);
            //btnTheoDoiBaoDuong.KiemTraChucNang(126);
            //btnKeHoachBaoDuong.KiemTraChucNang(128);
            //btnTheoDoiBaoDuong.KiemTraChucNang(126);
            //btnThucHienBaoDuong.KiemTraChucNang(132);
            //#endregion

            //#region //Sửa chữa
            //btnSuaChua.KiemTraChucNang(211);
            //btnTiepNhanYeuCau.KiemTraChucNang(142);
            //btnThucHienSuaChua.KiemTraChucNang(147);
            //btnBaoCaoThongKe.KiemTraChucNang(221);
            //btnCapPhuTungSC.KiemTraChucNang(262); 
            //#endregion

            //#region //Báo cáo
            //btnBaoCao.KiemTraChucNang(212);
            //btnBaoCao_SoLuongThietBi.KiemTraChucNang(222);
            //btnBaoCao_LuanChuyenThietBi.KiemTraChucNang(255);
            //#endregion

            //#region //Phê duyệt
            //menuPheDuyet.KiemTraChucNangMN(213); 
            //#endregion

            #region //Danh mục
            //thôngTinVịTríToolStripMenuItem.KiemTraChucNangMN(347);
            //phânLoạiTàiSảnToolStripMenuItem.KiemTraChucNangMN(352);
            //tàiKhoảnToolStripMenuItem.KiemTraChucNangMN(393);
            //MnuDanhMuc.KiemTraChucNangMN(394);
            //if (GlobalModuls.Global.glbUName == "Admin")
            //{
            //    menuDM_Chung.Enabled = true;
            //    menuDanhmucChucNang.Enabled = true;
            //    resetMatKhauMenuItem.Visible = true;
            //}
            //else
            //{
            //    menuDM_Chung.Enabled = false;
            //    menuDanhmucChucNang.Enabled = false;
            //    resetMatKhauMenuItem.Visible = false;
            //}
            #endregion

            //#region //Trợ giúp
            //MnuTroGiup.KiemTraChucNangMN(215);
            //menuBoHuongDan.KiemTraChucNangMN(225);
            //menuCatalog.KiemTraChucNangMN(226);
            //menuQuyTrinhPM.KiemTraChucNangMN(227);
            //menuHuongDanSD.KiemTraChucNangMN(228);
            //menuVeCT.KiemTraChucNangMN(229);
            //#endregion

            //#region //Hệ thống 
            //menuPhanQuyenPheDuyet.KiemTraChucNangMN(230);
            //menuDanhmucChucNang.KiemTraChucNangMN(231);
            //menuPhanQuyenChucNang.KiemTraChucNangMN(232);
            //menuThongSoHeThong.KiemTraChucNangMN(233);
            //menuPhanQuyenChiNhanh.KiemTraChucNangMN(268);
            //menuPhanQuyenKho.KiemTraChucNangMN(269);
            //resetMatKhauMenuItem.KiemTraChucNangMN(273);
            //#endregion  
        }
        private void btnTongQuan_Click_1(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            HideAllPanel();
            btnTongQuan.ForeColor = Color.Teal;
            var frm = new Component.frmDashboard3();
            ucTabForms.OpenForm(frm, "Tổng quan");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #region ĐẤU THẦU
        private void btnMenuDauThau_Click(object sender, EventArgs e)
        {
            HideAllPanel();
            pnDauThau.Visible = true;
            pnDauThau.Dock = DockStyle.Top;
            btnMenuDauThau.ForeColor = Color.Teal;
        }
        private void btnDauThau_Click(object sender, EventArgs e)
        {
            var frm = new frmGoiThau();
            ucTabForms.OpenForm(frm, "Đấu thầu");
        }
        private void btnBangDonGia_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmBangDonGia();
            ucTabForms.OpenForm(frm, "Bảng đơn giá");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region  ĐƠN HÀNG
        private void btnQuanLyDonHang_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnDonHang.Visible = true;
            pnDonHang.Dock = DockStyle.Top;
            btnQuanLyDonHang.ForeColor = Color.Teal;
        }
        private void btnHanMucCP_ThietBi_Click(object sender, EventArgs e)
        {
            var frm = new frmHanMucMuaTheoKeHoachNam();
            ucTabForms.OpenForm(frm, "Hạn mức mua theo kế hoạch năm");
        }
        private void btnHanMucCP_PhuTung_Click(object sender, EventArgs e)
        {
            var frm = new frmHanMucChiPhiPhuTung();
            ucTabForms.OpenForm(frm, "Hạn mức CP phụ tùng");
        }
        private void btnToTrinh_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmToTrinh();
            ucTabForms.OpenForm(frm, "Tờ trình");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnDonHang_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDonDatHang frm = new frmDonDatHang();
            ucTabForms.OpenForm(frm, "Đơn đặt hàng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnDETT_Click(object sender, EventArgs e)
        {
            DonHang.DeNghiTT.frmDeNghiTT_Main frm = new DonHang.DeNghiTT.frmDeNghiTT_Main();
            ucTabForms.OpenForm(frm, "Đề nghị thanh toán");
        }

        private void btnTongHopDNTT_Click(object sender, EventArgs e)
        {
            DonHang.DeNghiTT.frmTongHop_DNTT frm = new DonHang.DeNghiTT.frmTongHop_DNTT();
            ucTabForms.OpenForm(frm, "Tổng hợp đề nghị thanh toán");
        }
        #endregion

        #region QUẢN LÝ KHO
        private void btnQuanLyKho_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnQuanLyKho.Visible = true;
            pnQuanLyKho.Dock = DockStyle.Top;
            btnQuanLyKho.ForeColor = Color.Teal;
        }
        private void btnKhoTaiSan_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen(); 
            var frm = new TNG_TaiSan.QuanLyKho.KhoTaiSan.frmKhoTaiSan_new();
            ucTabForms.OpenForm(frm, "Thông tin kho");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnNhapListHangVe_Click(object sender, EventArgs e)
        {
            var frm = new frmListHangVe();
            ucTabForms.OpenForm(frm, "Danh mục hàng về");
        }
        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            //MenuStripPhieuNhap.Visible = true;
            //// Lấy vị trí tuyệt đối của DropDownButton trên màn hình
            //Point location = btnNhapKho.PointToScreen(Point.Empty);

            //// Đặt vị trí hiển thị của ContextMenuStrip dưới DropDownButton
            //MenuStripPhieuNhap.Show(location.X, location.Y + btnNhapKho.Height);

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            //frm.idLoaiPhieuNhap = 0;
            ucTabForms.OpenForm(frm, "Phiếu nhập");
            VSCM.Base.Forms.WaitForm.CloseForm();

        }
        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            //MenuStripPhieuXuat.Visible = true;
            //// Lấy vị trí tuyệt đối của DropDownButton trên màn hình
            //Point location = btnXuatKho.PointToScreen(Point.Empty);

            //// Đặt vị trí hiển thị của ContextMenuStrip dưới DropDownButton
            //MenuStripPhieuXuat.Show(location.X, location.Y + btnXuatKho.Height);

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 0;
            ucTabForms.OpenForm(frm, "Phiếu xuất");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnBienBan_Click(object sender, EventArgs e)
        {
            var frm = new frmBienBanMain();
            ucTabForms.OpenForm(frm, "Biên bản");
        }
        private void btnQuyetDinhDieuChuyen_Click(object sender, EventArgs e)
        {
            var frm = new frmQuyetDinhDieuChuyen();
            ucTabForms.OpenForm(frm, "Đề nghị điều động");
        }
        private void btnKiemKe_Click(object sender, EventArgs e)
        {
            var frm = new frmBienBanKiemKe();
            ucTabForms.OpenForm(frm, "Kiểm kê kho");
        }

        private void btnToTrinh_ThanhLy_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmToTrinhThanhLy frm = new frmToTrinhThanhLy();
            ucTabForms.OpenForm(frm, "Tờ trình thanh lý");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void gánChủngLoạiTSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new DanhSachTaiSan.frmThemTSVaoCLTS();
            ucTabForms.OpenForm(frm, "Gán Chủng Loại Tài Sản");
        }
        #endregion

        #region QUẢN LÝ THIẾT BỊ

        private void btnQuanLyThietBi_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnQuanLyThietBi.Visible = true;
            pnQuanLyThietBi.Dock = DockStyle.Top;
            btnQuanLyThietBi.ForeColor = Color.Teal;
        }

        private void btnBaoCaoViTri_Click(object sender, EventArgs e)
        {
            //var frm = new DanhSachTaiSan.frmDanhSachTaiSan_Main();
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDanhSachTheTaiSan_new frm = new frmDanhSachTheTaiSan_new();
            ucTabForms.OpenForm(frm, "Danh sách thiết bị");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

      
        private void btnTheTaiSan_Click(object sender, EventArgs e)
        {

        }

        private void btnGanChungLoaiTaiSan_Click(object sender, EventArgs e)
        {
            var frm = new DanhSachTaiSan.frmThemTSVaoCLTS();
            ucTabForms.OpenForm(frm, "Gán Chủng Loại Tài Sản");
        }

        private void btnViTriTaiSan_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmViTriTaiSan frm = new frmViTriTaiSan();
            ucTabForms.OpenForm(frm, "Vị trí tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnQRCODE_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen(); 
            frmTaiSanInQRCode frm = new frmTaiSanInQRCode();
            ucTabForms.OpenForm(frm, "QR Code tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnKeHoachQR_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmLapKeHoach_InQR frm = new frmLapKeHoach_InQR();
            ucTabForms.OpenForm(frm, "Kế hoạch in QR Code");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnSuDungTaiSan_Click(object sender, EventArgs e)
        {
            frmSuDungTaiSan frm = new frmSuDungTaiSan();
            ucTabForms.OpenForm(frm, "Sử dụng thiết bị");
        }

        private void btnSoMayTrongKho_Click(object sender, EventArgs e)
        {
            frmTongHopCongSuatMay frm = new frmTongHopCongSuatMay();
            ucTabForms.OpenForm(frm, "Tổng hợp công suất máy");

        }
        #endregion

        #region VẬN HÀNH
        private void btnVanHanh_Click(object sender, EventArgs e)
        {
            HideAllPanel();
            //btnVanHanh.ForeColor = Color.Teal;
        }
        private void btnThietBiCu_Click(object sender, EventArgs e)
        {
            if (Process.GetProcessesByName("QLTS").Length > 0)
            {
                MessageBox.Show("Bạn đã mở phân hệ Quản lý thiết bị rồi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string ExeFileName = "QLTS.EXE";

            System.Diagnostics.ProcessStartInfo psi_ctl = new System.Diagnostics.ProcessStartInfo();
            if (!System.IO.File.Exists(Application.StartupPath + "\\" + ExeFileName))
            {
                MessageBox.Show("Không tìm thấy file " + ExeFileName, "TNG");
                return;
            }

            if (!GlobalModuls.Global.CheckMatch_FileVersion(GlobalModuls.Global.glbConnectToDatabase_TNG_SYSDB, ExeFileName))
            {
                MessageBox.Show("Phiên bản phần mềm trên máy bạn không phải mới nhất. Vui lòng đăng nhập lại để cập nhật phiên bản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            psi_ctl.FileName = ExeFileName;
            string sCommandLine = System.Environment.CommandLine;
            int iLastIndex = sCommandLine.LastIndexOf('"');
            int iLength = sCommandLine.Length - iLastIndex - 1;

            psi_ctl.Arguments = sCommandLine.Substring(iLastIndex + 1, iLength);

            System.Diagnostics.Process.Start(psi_ctl);
        } 
        #endregion

        #region BẢO DƯỠNG
        private void btnBaoDuong_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnBaoDuong.Visible = true;
            pnBaoDuong.Dock = DockStyle.Top;
            btnBaoDuong.ForeColor = Color.Teal;
        }
        private void btnBaoCaoSoLuong_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmBaoCaoThongKeThietBiBaoDuong();
            ucTabForms.OpenForm(frm, "Báo cáo bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnDanhSachTaiSanBaoDuong_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmDanhSachTaiSanBaoDuong();
            ucTabForms.OpenForm(frm, "Tài sản bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnTheoDoiBaoDuong_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmKeHoachBaoDuong();
            ucTabForms.OpenForm(frm, "Theo dõi bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnKeHoachBaoDuong_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmKeHoachThucHienBaoDuong();
            ucTabForms.OpenForm(frm, "Kế hoạch bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnThucHienBaoDuong_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmBaoCaoThucHienBaoDuong();
            ucTabForms.OpenForm(frm, "Thực hiện bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region SỬA CHỮA
        private void btnSuaChua_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnSuaChua.Visible = true;
            pnSuaChua.Dock = DockStyle.Top;
            btnSuaChua.ForeColor = Color.Teal;
        }
        private void btnTiepNhanYeuCau_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new TNG_TaiSan.SuaChua.YeuCau.frmSC_TiepNhanYeuCau();
            ucTabForms.OpenForm(frm, "Tiếp nhận yêu cầu sửa chữa");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnThucHienSuaChua_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new TNG_TaiSan.SuaChua.YeuCau.frmSC_ThucHienSuaChua();
            ucTabForms.OpenForm(frm, "Thực hiện sửa chữa");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new TNG_TaiSan.SuaChua.BaoCao.frmSC_BaoCao();
            ucTabForms.OpenForm(frm, "Báo cáo sửa chữa");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnCapPhuTungSC_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new TNG_TaiSan.SuaChua.CapPhuTung.frmSC_CapPhuTung();
            ucTabForms.OpenForm(frm, "Cấp phụ tùng SC");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region PHÊ DUYỆT
        private void menuPheDuyet_Click(object sender, EventArgs e)
        {
            menuPheDuyet.ForeColor = Color.Teal;
            frmDanhSachDuyetCaNhan frm = new frmDanhSachDuyetCaNhan();
            ucTabForms.OpenForm(frm, "Danh sách duyệt");
        }
        private void phânQuyềnChứcVụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPQ_chucvu frm = new frmPQ_chucvu();
            frm.Show();
        }
        #endregion

        #region DANH MỤC
        private void menuDM_HangSanXuat_Click(object sender, EventArgs e)
        {
            //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new DanhMuc.frmHangSanXuat();
            frm.Show();
            //VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDM_NhaCungCap_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            DanhMuc.frmNhaCungCap frmNCC = new DanhMuc.frmNhaCungCap();
            ucTabForms.OpenForm(frmNCC, "Nhà cung cấp");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDM_LoaiTaiSan_Click(object sender, EventArgs e)
        {
            var frm = new DanhMuc.frmDM_LoaiTaiSan(); 
            frm.Show();
        }
        private void menuDM_NhomTaiSan_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new DanhMuc.frmDM_NhomTaiSan(); 
            ucTabForms.OpenForm(frm, "Nhóm tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDM_ChungLoaiTaiSan_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new DanhMuc.frmDM_ChungLoaiTaiSan();
            ucTabForms.OpenForm(frm, "Chủng loại tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDM_DonViNgoai_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            DanhMuc.frmDM_DonViNgoai frm = new DanhMuc.frmDM_DonViNgoai();
            frm.ShowDialog();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDM_Chung_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmDanhMucChung();
            ucTabForms.OpenForm(frm, "Danh mục chung");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void menuDM_Kho_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDanhMucKhoTaiSan frm = new frmDanhMucKhoTaiSan();
            ucTabForms.OpenForm(frm, "Danh mục kho");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void menuDM_Vitri_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDanhMucViTri frm = new frmDanhMucViTri();
            ucTabForms.OpenForm(frm, "Danh mục vị trí");
            VSCM.Base.Forms.WaitForm.CloseForm();
        } 
         
        private void menuTGBaoDuongDinhKy_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmThoiGianBaoDuongDinhMuc();
            ucTabForms.OpenForm(frm, "TG bảo dưỡng định kỳ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuNoiDungBaoDuong_Click(object sender, EventArgs e)
        {
            var frm = new BaoDuong.frmNoiDungBaoDuong();
            frm.Show();
        }

        private void menuNoiDungSuaChua_Click(object sender, EventArgs e)
        {
            var frm = new frmDM_NoiDungSuaChua();
            frm.Show();
        }
        private void menuGiaoViTriSuaChua_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmGiaoViTriSuaChua();
            ucTabForms.OpenForm(frm, "Giao vị trí sửa chữa + bảo dưỡng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void danhMụcVịTríToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDanhMucViTri frm = new frmDanhMucViTri();
            ucTabForms.OpenForm(frm, "Danh mục vị trí");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
         
        private void menuNhanSuCoDien_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmNhanSu_CoDien_Main frm = new frmNhanSu_CoDien_Main();
            ucTabForms.OpenForm(frm, "Danh mục nhân sự cơ điện");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

    
        private void danhMụcTàiSảnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        } 
        private void danhMụcĐơnGiáĐịnhMứcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDM_DonGia_DinhMuc frm = new frmDM_DonGia_DinhMuc();
            ucTabForms.OpenForm(frm, "Đơn giá định mức");
        } 
        private void btnDuThi_SC_Click(object sender, EventArgs e)
        {
            SuaChua.BaoCao.frmSC_TayNgheGioi frm = new SuaChua.BaoCao.frmSC_TayNgheGioi();
            ucTabForms.OpenForm(frm, "Xếp hạng tay nghề giỏi");
        }

        private void danhSáchTàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmTaiKhoan_Main frm = new frmTaiKhoan_Main();
            ucTabForms.OpenForm(frm, "Danh sách tài khoản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void danhMụcBộPhậnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDM_BoPhancs frm = new frmDM_BoPhancs();
            ucTabForms.OpenForm(frm, "Danh mục bộ phận");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void danhMụcChứcVụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmDM_ChucVu frm = new frmDM_ChucVu();
            ucTabForms.OpenForm(frm, "Danh mục chức vụ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        #region TRỢ GIÚP
        private void menuBoHuongDan_Click(object sender, EventArgs e)
        {
            HeThong.Forms.frmBHD_TrangChinh frm = new HeThong.Forms.frmBHD_TrangChinh(GlobalModuls.Global.glbConnectToDatabase_TNG_QLTS, GlobalModuls.Global.glbConnectToDatabase_TNG_SYSDB, "ThietBi", GlobalModuls.Global.glbUName, true);
            ucTabForms.OpenForm(frm, "Bộ hướng dẫn");
        }
        private void menuCatalog_Click(object sender, EventArgs e)
        {
            //var frmCatalog_ThietBi = new frmCatalog_ThietBi();
            //ucTabForms.OpenForm(frmCatalog_ThietBi, "Danh Sach Catalog Thiết Bị");
        }
        private void menuHuongDanSD_Click(object sender, EventArgs e)
        {
            frmHuongDan_SuDung frm = new frmHuongDan_SuDung();
            ucTabForms.OpenForm(frm, "Hướng dẫn sử dụng phần mềm");
        }

        #endregion

        #region HỆ THỐNG
        private void menuDM_ChiNhanh_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new TNG_TaiSan.DanhMuc.frmDM_ChiNhanh();
            ucTabForms.OpenForm(frm, "Danh sách chi nhánh");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuPhanQuyenPheDuyet_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmPhanQuyenPheDuyet();
            ucTabForms.OpenForm(frm, "Phân quyền phê duyệt");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuPhanQuyenChucNang_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmPhanQuyenChucNangTheoNguoiDung();
            ucTabForms.OpenForm(frm, "Phân Quyền Chức Năng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuDanhmucChucNang_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmDanhMucChucNang();
            ucTabForms.OpenForm(frm, "Danh Mục Chức Năng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }  
        private void menuPhanQuyenChiNhanh_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmPhanQuyenChiNhanh();
            ucTabForms.OpenForm(frm, "Phân quyền chi nhánh");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void menuPhanQuyenKho_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frm_PhanQuyenKho();
            ucTabForms.OpenForm(frm, "Phân Quyền Quản Lý Kho");
            VSCM.Base.Forms.WaitForm.CloseForm();
        } 
        private void menuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn thoát chương trình") == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void menuReloadPQ_Click(object sender, EventArgs e)
        {
            ReloadPQ();
        }
        private void menuGanChungLoai_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new DanhSachTaiSan.frmThemTSVaoCLTS();
            ucTabForms.OpenForm(frm, "Gán Chủng Loại Tài Sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            var frm = new frmDoiMatKhau();
            frm.ShowDialog();
        }
        private void resetMatKhauMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmReset_MatKhau();
            frm.ShowDialog();
        }
        private void cmdThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Process[] mProcess = System.Diagnostics.Process.GetProcessesByName("QTDN");
            foreach (Process j in mProcess)
            {
                ShowWindowAsync(j.MainWindowHandle, 3);
            }
        }

        private void btnPhieuXuatDen_Click(object sender, EventArgs e)
        {
            var frm = new HeThong.Forms.PhieuXuatDen.frmPXD_PhieuXuat_Main("09");
            ucTabForms.OpenForm(frm, "Phiếu xuất đen");
        } 
         
        #endregion

        #region BÁO CÁO
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            
            //if (new clsPQ_PhanQuyen().KiemTraPhanQuyen(GlobalModuls.Global.glbUName, 320) == false)
            //{
            //    btnBCCongSuat.Visible = false;
            //}
            //if (new clsPQ_PhanQuyen().KiemTraPhanQuyen(GlobalModuls.Global.glbUName, 323) == false)
            //{
            //    btnTheoDoiDC.Visible = false;
            //}
        }

        private void btnBaoCao_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnBaoCao.Visible = true;
            pnBaoCao.Dock = DockStyle.Top;
            btnBaoCao.ForeColor = Color.Teal;
        }

        private void btnBaoCao_SoLuongThietBi_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            //MessageBox.Show("Chúng tôi đang chỉnh sửa báo cáo, xin vui lòng chờ đợi, xin trân thành cảm ơn!!!!");
            //return;
            var frmBaoCao = new frmBaoCao_SoLuongThietBi();
            ucTabForms.OpenForm(frmBaoCao, "Báo cáo số lượng thiết bị");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnBaoCao_LuanChuyenThietBi_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frmBaoCao = new frmBaoCao_LuanChuyenThietBi();
            ucTabForms.OpenForm(frmBaoCao, "Báo cáo luân chuyển thiết bị");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnBaoCao_SuDungTBi_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frmBaoCao = new frmBaoCao_SD_Tbi();
            ucTabForms.OpenForm(frmBaoCao, "Báo cáo sử dụng thiết bị");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnBaoCao_ThueMuon_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frmBaoCao = new frmBaoCao_DeNghiThanhLy();
            ucTabForms.OpenForm(frmBaoCao, "Báo cáo đề nghị thanh lý");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnBaoCao_SoLuongThietBi_SD_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frmBaoCao = new frmBaoCaoThoiGian_SD_Tbi();
            ucTabForms.OpenForm(frmBaoCao, "Báo cáo thời gian sử dụng tbi");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void btnTheoDoiDC_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmTheoDoiDieuChuyen frm = new frmTheoDoiDieuChuyen();
            ucTabForms.OpenForm(frm, "Theo dõi điều chuyển");
            VSCM.Base.Forms.WaitForm.CloseForm();
        } 
        #endregion

        #region Tong Hop
        private void btnCapNhat_TinhTrang_Click(object sender, EventArgs e)
        {
            frmCapNhatTinhTrangThietBi frm = new frmCapNhatTinhTrangThietBi();
            ucTabForms.OpenForm(frm, "Cập nhật tình trạng thiết bị");
        }

        private void btnXepHang_Click(object sender, EventArgs e)
        {
            frmBaoCao_XepHangCoDien frm = new frmBaoCao_XepHangCoDien();
            ucTabForms.OpenForm(frm, "Xếp hạng cơ điện chi nhánh");
        }

        private void DongBoNhomMay_Click(object sender, EventArgs e)
        {
            frmDongBoNhomMay_CN frm = new frmDongBoNhomMay_CN();
            frm.ShowDialog();
        }

        private void danhMụcCơCấuDòngHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDM_CoCauDongHang frm = new frmDM_CoCauDongHang();
            frm.ShowDialog();
        }
    
        private void btnKetQua_DC_Click(object sender, EventArgs e)
        {
            frmBCKetQua_DieuChuyen_CD frm = new frmBCKetQua_DieuChuyen_CD();
            ucTabForms.OpenForm(frm, "Báo cáo kết quả điều chuyển cân đối");
        }

        

        private void button7_Click(object sender, EventArgs e)
        {
        }

        private void btnBCViTri_Click(object sender, EventArgs e)
        {
            frmBaoCaoViTri frm = new frmBaoCaoViTri();
            ucTabForms.OpenForm(frm, "Báo cáo theo dõi vị trí tài sản");
        }

        private void btnBC_CongNhanSuDungTB_Click(object sender, EventArgs e)
        {
            var frm = new frmBaoCao_TyLeCongNhan_SuDungTB();
            ucTabForms.OpenForm(frm, "BC công nhân sử dụng TB");
        }

     

        private void tổngQuanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new Component.ucDashboard1();
            ucTabForms.OpenForm(frm, "Tổng quan");
        }

        private void btnBCCongSuat_Click(object sender, EventArgs e)
        {
            frmTongHopCongSuatMay frm = new frmTongHopCongSuatMay();
            ucTabForms.OpenForm(frm, "Báo cáo tổng hơp công suất máy");
        }
        #endregion

        #region báo cáo new
        private void btnBaoCaoSoLuong_New_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmBC_SoLuong_New frm = new frmBC_SoLuong_New();
            ucTabForms.OpenForm(frm, "Báo cáo số lượng thẻ tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnBCLuanChuyen_new_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmBC_LuanChuyen_New frm = new frmBC_LuanChuyen_New();
            ucTabForms.OpenForm(frm, "Báo cáo luân chuyển nội bộ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion

        private void btnThueMuon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module trong quá trình update!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmBC_ThueMuon_New frm = new frmBC_ThueMuon_New();
            ucTabForms.OpenForm(frm, "Báo cáo thuê mượn ngoài");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Module trong quá trình update!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            frmBC_NhapXuat frm = new frmBC_NhapXuat();
            ucTabForms.OpenForm(frm, "Báo cáo nhập xuất");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #region menu phiếu nhập

        private void allPhieuNhap_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 0;
            ucTabForms.OpenForm(frm, "Nhập mua mới MMTB");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
     
        private void nhậpMuaMớiMMTBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 0;
            ucTabForms.OpenForm(frm, "Tất cả phiếu nhập");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpThuêĐơnVịNgoàiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 41;
            ucTabForms.OpenForm(frm, "Nhập thuê đơn vị ngoài");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpMượnĐơnVịNgoàiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 42;
            ucTabForms.OpenForm(frm, "Nhập mượn đơn vị ngoài");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpThiếtBịChếTạoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 186;
            ucTabForms.OpenForm(frm, "Nhập thiết bị chế tạo");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpMuaMớiPhụTùngVTKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 324;
            ucTabForms.OpenForm(frm, "Nhập mua mới phụ tùng(vtk)");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpMượnNộiBộToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 44;
            ucTabForms.OpenForm(frm, "Nhập mượn nội bộ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpHoànTrảNộiBộToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 318;
            ucTabForms.OpenForm(frm, "Nhập hoàn trả nội bộ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpChuyểnĐơnVịQuảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 282;
            ucTabForms.OpenForm(frm, "Nhập chuyển đơn vị quản lý");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void phiếuNhậpĐơnVịNgoàiHoànTrảThiếtBịToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 43;
            ucTabForms.OpenForm(frm, "Nhập đơn vị ngoài hoàn trả thiết bị");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpMMTBSauSửaChữaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 309;
            ucTabForms.OpenForm(frm, "Nhập MMTB sau sửa chữa");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpMMTBSauBảoHànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 319;
            ucTabForms.OpenForm(frm, "Nhập MMTB sau bảo hành");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void nhậpLinhKiệnĐiSửaChữabảoHànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmNhapKhoMain();
            frm.idLoaiPhieuNhap = 320;
            ucTabForms.OpenForm(frm, "Nhập linh kiện đi sửa chữa/bảo hành");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        #endregion 

        #region menu phiếu xuất

        private void allPhieuXuat_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 0;
            ucTabForms.OpenForm(frm, "Tất cả phiếu xuất");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 317;
            ucTabForms.OpenForm(frm, "Phiếu xuất hoàn trả nội bộ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 36;
            ucTabForms.OpenForm(frm, "Phiếu xuất cho mượn nội bộ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 281;
            ucTabForms.OpenForm(frm, "Phiếu xuất chuyển đơn vị quản lý");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 313;
            ucTabForms.OpenForm(frm, "Phiếu xuất trả mượn đơn vị ngoài");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 39;
            ucTabForms.OpenForm(frm, "Phiếu xuất trả thuê đơn vị ngoài");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 230;
            ucTabForms.OpenForm(frm, "Phiếu xuất cho đơn vị ngoài mượn");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void xuấtTrảNhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 312;
            ucTabForms.OpenForm(frm, "Phiếu xuất trả nhà cung cấp");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void xuấtMMTBĐiSửaChữabảoHànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 170;
            ucTabForms.OpenForm(frm, "Phiếu xuất MMTB đi sửa chữa/bảo hành");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void xuấtLinhKiệnĐiSửaChữabảoHànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 314;
            ucTabForms.OpenForm(frm, "Phiếu xuất linh kiện đi sửa chữa/ bảo hành");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 338;
            ucTabForms.OpenForm(frm, "Phiếu xuất sử dụng  phụ tùng(vtk) ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnPXPT_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 338;
            ucTabForms.OpenForm(frm, "Phiếu xuất sử dụng  phụ tùng(vtk) ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void toolStripMenuItem16_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 315;
            ucTabForms.OpenForm(frm, "Phiếu xuất phụ tùng(VTK) đi tiêu hủy / thanh lý ");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void xuấtThanhLýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 38;
            ucTabForms.OpenForm(frm, "Phiếu xuất thanh lý");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void xuấtChungNguyênPhụLiệuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmXuatKhoMain_V2();
            frm.idLoaiPhieuXuat = 382;
            ucTabForms.OpenForm(frm, "Phiếu xuất chung (Nguyên Phụ liệu,...)");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #endregion

        private void btnXemKhauHao_Click(object sender, EventArgs e)
        {

        }
              

        private void signatureToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        #region CÂN ĐỐI
        private void btnCD_Click(object sender, EventArgs e)
        {
            HideAllPanel();
            pnCanDoi.Visible = true;
            pnCanDoi.Dock = DockStyle.Top;
            btnCD.ForeColor = Color.Teal;
        }

        private void btnKhaiBaoMaHang_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module trong quá trình update!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            ucTabForms.OpenForm(new frmMaHang(), "Khai báo mã hàng");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnDanChuyen_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module trong quá trình update!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            ucTabForms.OpenForm(new frmDanChuyen(), "Dàn chuyền");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnKeHoachDieuDong_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Module trong quá trình update!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            ucTabForms.OpenForm(new frmKeHoachDieuDong(), "Kế hoạch điều động");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #endregion CÂN ĐỐI

        private void khachHangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmDM_KhachHang().ShowDialog();
        }

        #region KẾ TOÁN TÀI SẢN
        
        private void btnKeToan_Click_1(object sender, EventArgs e)
        {
            HideAllPanel();
            pnKeToanTS.Visible = true;
            pnKeToanTS.Dock = DockStyle.Top;
            btnKeToan.ForeColor = Color.Teal;
        }
        private void btnKeToanTS_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmKeToanTaiSan();
            ucTabForms.OpenForm(frm, "Kế toán tài sản");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnBaoCaoKhauHao_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmBC_TheoDoiKhauHao();
            ucTabForms.OpenForm(frm, "Báo cáo khấu hao");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnChotKhauHaoThang_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var frm = new frmKT_ChotKhauHaoThang();
            ucTabForms.OpenForm(frm, "Chốt khấu hao");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        #endregion KẾ TOÁN TÀI SẢN

        private void fg_DanhSachBC_DoubleClick(object sender, EventArgs e)
        {

        }

        private void btnDeNghiCap_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            ucTabForms.OpenForm(new frmDeNghiCap(), "Đề nghị cấp");
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

      
    }
}
