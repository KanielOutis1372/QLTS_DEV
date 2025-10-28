using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DonHang.ToTrinh;
using VSCM.Base.Controls; 

namespace TNG_TaiSan.PheDuyet
{
    public partial class frmDanhSachDuyetCaNhan : Form
    {
        private bool isDaDuyet = false;
        public frmDanhSachDuyetCaNhan()
        {
            InitializeComponent();
        }
        private void frmDanhSachDuyetCaNhan_Load(object sender, EventArgs e)
        {
            Load_LoaiTrinhKy();
            Load_cbbChiNhanh();
            LoadButton();
            //Load_fgPheDuyet();
            fgPheDuyet.AutoSizeRow(0);
        }
        private void LoadButton()
        {
            if (isDaDuyet == false)
            {
                this.btnChoDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Check1;
                this.btnDaDuyet.Image = null;
                Load_fgPheDuyet();
            }
            else
            {
                this.btnDaDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Check1;
                this.btnChoDuyet.Image = null;
            }
        }

        #region LOAD DANH SÁCH
        private void Load_LoaiTrinhKy()
        {
            clsPD_ThietLap thietlap = new clsPD_ThietLap();
            DataTable dtThietLap = thietlap.BangThongTin();
            DataRow dRow = dtThietLap.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dtThietLap.Rows.InsertAt(dRow, 0);
            cbbLoai.Properties.DataSource = dtThietLap;
            cbbLoai.EditValue = "";
        }
        private void Load_cbbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
        }
        private void Load_cbbKho()
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan Kho = new clsDM_KhoTaiSan();
            DataTable dtKHO = Kho.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dtKHO;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1; 
        }
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            cbbKho.EditValue = null;
            Load_cbbKho();
            Load_fgPheDuyet(); 
        }
        private void Load_fgPheDuyet()
        {
            clsPheDuyet thietlap = new clsPheDuyet();
            DataTable dt = thietlap.DanhSachDuyetCaNhan(Convert.ToString(cbbLoai.EditValue), Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbKho.EditValue), GlobalModuls.Global.glbUName, isDaDuyet);
            fgPheDuyet.SetDataSource(dt, true);
            fgPheDuyet.AutoSizeRows();
        }
        private void cbbLoai_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgPheDuyet(); 
        }

        private void btnChoDuyet_Click(object sender, EventArgs e)
        {
            isDaDuyet = false;
            LoadButton();
            Load_fgPheDuyet();
        }
        private void btnDaDuyet_Click(object sender, EventArgs e)
        {
            isDaDuyet = true;
            LoadButton();
            Load_fgPheDuyet();
        }
        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgPheDuyet();
        }
        #endregion

        #region LoadThongTin
        private void fgPheDuyet_Click(object sender, EventArgs e)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            string bangThongTin = Convert.ToString(fgPheDuyet.GetData(fgPheDuyet.Row, "BangThongTin"));
            string idThongTin = Convert.ToString(fgPheDuyet.GetIntValue(fgPheDuyet.Row, "ID_ThongTin"));

        }
        private void fgPheDuyet_DoubleClick(object sender, EventArgs e)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            string bangThongTin = Convert.ToString(fgPheDuyet.GetData(fgPheDuyet.Row, "TenBangThongTin"));
            string idThongTin = Convert.ToString(fgPheDuyet.GetIntValue(fgPheDuyet.Row, "ID_ThongTin"));
            switch (bangThongTin)
            {
                case "ToTrinh":
                    Load_ToTrinh(idThongTin);
                    Load_fgPheDuyet();
                    break; 
                case "GoiThau":
                    Load_GoiThau(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "DonHang":
                    Load_DonHang(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "ListNhap":
                    Load_ListNhap(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "BienBanGiamDinh":
                    Load_BienBanGiamDinh(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "QuyetDinhDieuChuyen":
                    Load_QuyetDinhDieuChuyen(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "PhieuNhap":
                    Load_PhieuNhap(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "PhieuXuat":
                    Load_PhieuXuat(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "BienBanKiemKe":
                    Load_BienBanKiemKe(idThongTin);
                    Load_fgPheDuyet();
                    break;
                case "ToTrinhThanhLy":
                    Load_ToTrinhThanhLy(idThongTin);
                    Load_fgPheDuyet();
                    break; 
                default:
                    break;
            }
        }
 

        private void Load_ToTrinh(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            //DonHang.ToTrinh.frmToTrinh_ChiTiet frm = new frmToTrinh_ChiTiet();
            //frm.idTotrinh = Convert.ToInt32(idThongTin);
            //frm.ShowDialog();
        } 
        private void Load_GoiThau(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            DauThau.GoiThau.frmGoiThau_ChiTiet frm = new DauThau.GoiThau.frmGoiThau_ChiTiet();
            frm.idgoithau = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_DonHang(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            ////DonHang.LapDonDatHang.frmLapDonDatHang_ChiTiet frm = new DonHang.LapDonDatHang.frmLapDonDatHang_ChiTiet();
            //frm.idonhang = Convert.ToInt32(idThongTin);
            //frm.ShowDialog();
        }

        private void Load_ListNhap(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            QuanLyKho.DanhMucHangVe.frmListHangVe_ChiTiet frm = new QuanLyKho.DanhMucHangVe.frmListHangVe_ChiTiet();
            frm.idlist = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_BienBanGiamDinh(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            QuanLyKho.BienBan.frmBienBanGiamDinh_ChiTiet frm = new QuanLyKho.BienBan.frmBienBanGiamDinh_ChiTiet();
            frm.idbienban = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_QuyetDinhDieuChuyen(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            QuanLyKho.QuyetDinhDieuChuyen.frmQuyetDinhDieuChuyen_ChiTiet frm = new QuanLyKho.QuyetDinhDieuChuyen.frmQuyetDinhDieuChuyen_ChiTiet();
            frm.idquyetdinh = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_PhieuNhap(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            //QuanLyKho.NhapKho.frmNhapKho_ChiTietPD frm = new QuanLyKho.NhapKho.frmNhapKho_ChiTietPD();
            //frm.idphieunhap = Convert.ToInt32(idThongTin);
            //frm.ShowDialog();
        }

        private void Load_PhieuXuat(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            QuanLyKho.XuatKho.frmXuatKho_ChiTiet_PD frm = new QuanLyKho.XuatKho.frmXuatKho_ChiTiet_PD();
            frm.idphieuxuat = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_BienBanKiemKe(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            QuanLyKho.KiemKe.frmKiemKe_ChiTiet frm = new QuanLyKho.KiemKe.frmKiemKe_ChiTiet();
            frm.idBienBan = Convert.ToInt32(idThongTin);
            frm.ShowDialog();
        }

        private void Load_ToTrinhThanhLy(string idThongTin)
        {
            if (fgPheDuyet.Row < 0)
            {
                return;
            }
            //QuanLyKho.ThanhLyTaiSan.frmThanhLyTaiSan_ChiTietPD frm = new QuanLyKho.ThanhLyTaiSan.frmThanhLyTaiSan_ChiTietPD();
            //frm.idtotrinh = Convert.ToInt32(idThongTin);
            //frm.ShowDialog();
        } 
        #endregion 

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fgPheDuyet();
        }

    }
}
