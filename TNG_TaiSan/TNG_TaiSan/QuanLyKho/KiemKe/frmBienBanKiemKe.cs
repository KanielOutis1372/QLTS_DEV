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
using TNG_TaiSan.Classes.CanDoi;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmBienBanKiemKe : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        private int idBienBan = 0;

        #region LOAD FORM
        public frmBienBanKiemKe()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg_DanhSach);
            m_oLocList.AddFilterControl(cbbTrangThai);
            btnThemMoi.KiemTraChucNang(432);
            btnXoa.KiemTraChucNang(433);
            btnChotSo.KiemTraChucNang(434);
        }
        private void frmBienBanKiemKe_v2_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;
        }
        #endregion

        #region LOAD DU LIEU

        private void LoadDanhSach()
        {
            if (cbbKho.EditValue == null)
            {
                return;
            }
            clsKho_KiemKe kiemKe = new clsKho_KiemKe();
            DataTable data = kiemKe.DanhSach(cbbChiNhanh.EditValue.ToString(), Convert.ToInt32(cbbKho.EditValue), GlobalModuls.Global.glbUName);
            fg_DanhSach.SetDataSource(data, true);
            fg_DanhSach.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
            m_oLocList.SetDataSource(data);
            m_oLocList.Load_AllCombo();
            m_oLocList.FilterGrid();
            fg_DanhSach.ApplyFilters();
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            DataRow newRow = dt.NewRow();
            newRow["ID_DMKhoTS"] = 0;
            newRow["TenKho"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            LoadDanhSach();
        }

        #endregion

        #region LOAD CHI TIẾT
        private void LoadThongTinBienBan()
        {
            LoadDanhSach();
            fg_DanhSach.ScrollToRowByID("ID", idBienBan);
            Load_ChiTiet();
            Load_HoiDong();
            Load_TrinhDuyet();
            LoadButton();
        }
        private void Load_ChiTiet()
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
           
            if (bienBan.iIdLoaiKiemKe == (int)LOAIKIEMKE.KIEM_KE_TAI_SAN) /// Biên bản kiểm kê thẻ tài sản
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
            if (bienBan.iIdLoaiKiemKe ==  (int)LOAIKIEMKE.KIEM_KE_KHO) /// Biên bản kiểm kê kho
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
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            int idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            DataTable listChiTiet = new clsKho_KiemKe().HoiDong_DanhSach(idBienBan);
            fg_HoiDong.SetDataSource(listChiTiet, true);

        }
        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID")); ;
            Load_ChiTiet();
            Load_HoiDong();
            Load_TrinhDuyet();
            LoadButton();
        }

        private void fg_DanhSach_DoubleClick(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            var frmChiTiet = new frmKiemKe_ChiTiet();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID")); ;
            frmChiTiet.idBienBan = idBienBan;
            frmChiTiet.ShowDialog();
            LoadThongTinBienBan();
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
        #endregion

        #region BUTTON
        private void LoadButton()
        {

            btnCapNhat.Enabled = false;
            btnXoa.Enabled = false;
            btnChotSo.Enabled = false;
            btnThemHoiDong.Enabled = false;
            menuXoaNguoiKiemKe.Visible = false;
            if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed)
            {
                return;
            }
            //Thông tin
            int idBienBan = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            clsKho_KiemKe toTrinh = new clsKho_KiemKe().ThongTin(idBienBan);
            int idTrangThai = (int)toTrinh.iIddmTrangThai;
            string nguoiTao = (string)toTrinh.sNguoiTao;
            //Đang lập
            if (idTrangThai == 68)
            {
                if (GlobalModuls.Global.glbUName == nguoiTao)
                {
                    btnCapNhat.Enabled = true;
                    btnXoa.Enabled = true;
                    btnChotSo.Enabled = true;
                    btnThemHoiDong.Enabled = true;
                    menuXoaNguoiKiemKe.Visible = true;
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
                    menuXoaNguoiKiemKe.Visible = true;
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
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            Point mousePos = Control.MousePosition;
            ctxThemMoi.Show(mousePos);
        }
        private void menuKiemKeTaiSan_Click(object sender, EventArgs e)
        {
            frmKiemKe_ThemMoi_TaiSan frm = new frmKiemKe_ThemMoi_TaiSan();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSach();
                Functions.Fg_ClearAll(fgKiemKeTaiSan);
            }
        }
        private void menuKiemKeKho_Click(object sender, EventArgs e)
        {
            frmKiemKe_ThemMoi_KiemKeKho frm = new frmKiemKe_ThemMoi_KiemKeKho();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSach();
                Functions.Fg_ClearAll(fgKiemKeTaiSan);
            }
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                return;
            }
            int idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            var bienBan = new clsKho_KiemKe().ThongTin(idBienBan);
            if (bienBan.iIdLoaiKiemKe == (int)LOAIKIEMKE.KIEM_KE_TAI_SAN) /// Biên bản kiểm kê thẻ tài sản
            {
                frmKiemKe_CapNhat_TaiSan frm = new frmKiemKe_CapNhat_TaiSan();
                frm.idBienBan = idBienBan;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadDanhSach();
                    LoadThongTinBienBan();
                }
            }
            if (bienBan.iIdLoaiKiemKe == (int)LOAIKIEMKE.KIEM_KE_KHO) /// Biên bản kiểm kê kho
            {
                frmKiemKe_CapNhat_KiemKeKho frm = new frmKiemKe_CapNhat_KiemKeKho();
                frm.idBienBan = idBienBan;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    
                    LoadThongTinBienBan();
                }
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Chọn biên bản bạn muốn xoá!!!!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xoá biên bản này??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_KiemKe kiemke = new clsKho_KiemKe();
                kiemke.Xoa(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            }
            LoadDanhSach();

        }
        private void btnChotSo_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn biên bản chốt sổ!!!");
                return;
            }
            if (MessageBox.Show("Nhấn chốt sổ để cập lại thông tin chi tiết. \nBạn chắc chắn thực hiện lại?", "Thông báo:", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
                new clsKho_KiemKe().ChotSo(idBienBan);
                new Alert().ShowSuccess("Đã thực hiện lại việc chốt số.");
            }
            LoadDanhSach();
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                int iID_LoaiKiemKe = fg_DanhSach.GetIntValue(fg_DanhSach.RowSel, "idLoaiKiemKe");
                switch (iID_LoaiKiemKe)
                {
                    case (int)LOAIKIEMKE.KIEM_KE_TAI_SAN: // kiểm kê tài sản
                        rptBienBanKiemKe_TaiSan rpt = new rptBienBanKiemKe_TaiSan(fg_DanhSach.GetIntValue(fg_DanhSach.RowSel, "ID"));
                        TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                        rpt.Run(true);
                        frm.Show();
                        break;
                    case (int)LOAIKIEMKE.KIEM_KE_KHO: // kiểm kê kho
                        rptBienBanKiemKe_Kho rpt1 = new rptBienBanKiemKe_Kho(fg_DanhSach.GetIntValue(fg_DanhSach.RowSel, "ID"));
                        TienIch.PreviewForm frm1 = new TienIch.PreviewForm(rpt1.Document, this);
                        rpt1.Run(true);
                        frm1.Show();
                        break;
                }
            }
            catch
            {
                MessageBox.Show("Hãy chọn biên bản xem in!!!", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        #endregion

        #region PHÊ DUYỆT
        private void Load_TrinhDuyet()
        {
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            ucPheDuyet1.tenBangThongTin = "BienBanKiemKe";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idBienBan, 69);
            LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idBienBan, 68);
            LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));

            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idBienBan, 70);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idBienBan, 213);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idBienBan, 214);
            }
            LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            //idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
        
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
           
            LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idBienBan, 214);
            LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            //clsKho_KiemKe cls = new clsKho_KiemKe();
            //idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            //cls.CapNhatTrangThai(idBienBan, 68);
            //LoadThongTinBienBan();
        }
        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_KiemKe cls = new clsKho_KiemKe();
            idBienBan = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idBienBan, 68);
            LoadDanhSach();
            LoadThongTinBienBan();
        }
        #endregion


        #region HỘI
        private void btnThemHoiDong_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn biên bản chốt sổ!!!");
                return;
            }
            frmChonNhanVien frm = new frmChonNhanVien();
            frm.idKiemKe = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinBienBan();
            }
        }
        private void menuXoaNguoiKiemKe_Click(object sender, EventArgs e)
        {
            if (fg_HoiDong.Row < 0 || fg_HoiDong.Rows[fg_HoiDong.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn người kiểm kê cần xóa!!!");
                return;
            }
            new clsKho_KiemKe().HoiDong_Xoa(Convert.ToInt32(fg_HoiDong.GetIntValue(fg_HoiDong.Row, "ID")));
            LoadThongTinBienBan();
        }
        private void fg_HoiDong_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (fg_HoiDong.Row < 0 || fg_HoiDong.Rows[fg_HoiDong.Row].IsNode == true)
                {
                    return;
                }
                new clsKho_KiemKe().HoiDong_Xoa(Convert.ToInt32(fg_HoiDong.GetIntValue(fg_HoiDong.Row, "ID")));
                LoadThongTinBienBan();
            }
        }
        #endregion

    }
}
