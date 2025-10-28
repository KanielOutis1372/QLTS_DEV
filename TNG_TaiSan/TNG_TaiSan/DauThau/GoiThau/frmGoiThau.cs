using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmGoiThau : DevExpress.XtraEditors.XtraForm
    {
        public bool m_bCheck = false;

        public frmGoiThau()
        {
            InitializeComponent();

            btnTaoDon.KiemTraChucNang(50);
            btnSua.KiemTraChucNang(51);
            btnXoa.KiemTraChucNang(52);
            btnThemTienLuong.KiemTraChucNang(53);
            btnThemMoiHoSo.KiemTraChucNang(239);
            btnSuaHoSo.KiemTraChucNang(240);
            btnXoaHoSo.KiemTraChucNang(241);
            btnBaoGia.KiemTraChucNang(242);
            btnLuaChon.KiemTraChucNang(243);
        }

        private void frmGoiThau_Load(object sender, EventArgs e)
        {
            for (int i = DateTime.Now.Year; i >= 2020; i--)
            {
                cbbNam.Items.Add(i);
            }
            cbbNam.SelectedItem = DateTime.Now.Year;
            Load_ccbLoaiTS();

        }

        #region xu ly hien thi

        public void LoadGoiThau()
        {
            if (cbbLoaiTS.EditValue == null)
            {
                return;
            }
            int nam = (int)cbbNam.SelectedItem;
            int loaiTS = Convert.ToInt32(cbbLoaiTS.EditValue);
            DataTable dtGoiThau = new clsDT_GoiThau_Append().DanhSachTheoNam(nam, loaiTS);
            fg_GoiThau.SetDataSource(dtGoiThau, true);
            fg_GoiThau.AutoSizeRows();
            //fg_GoiThau.ChangeColorStatus("TrangThai","MauNen","MauChu");
        }
    
        private void LoadHoSoDuThau()
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            else
            {
                clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
                int idGoiThau = (int)fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
                DataTable dtHoSo = hoSo.DanhSachTheo_idGoiThau(idGoiThau);
                fg_HoSo.SetDataSource(dtHoSo, true);
                fg_HoSo.AutoSizeRows();
            }

        }

        private void gvDauThau_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {

        }

        private void Load_fg_TienLuong()
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            var tienLuong = new clsDT_TienLuong_Append();
            DataTable dtTienLuong = tienLuong.DanhSach(idGoiThau);
            fg_TienLuong.SetDataSource(dtTienLuong, true);
            fg_TienLuong.AutoSizeRows();
            Grouping_fg_TienLuong();

        }

        private void fg_GoiThau_Click(object sender, EventArgs e)
        {
            Load_fg_TienLuong();
            LoadHoSoDuThau();
            Load_fg_KetQua();
            Load_TrinhDuyet();
            LoadButton();
        }

        private void fg_GoiThau_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
            return;
        }

        private void Load_fg_KetQua()
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            clsDT_GoiThau_Append goiThau = new clsDT_GoiThau_Append();
            int idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            DataTable dtKetQua = goiThau.KetQuaLuaChonChaoGia(idGoiThau);
            fg_KetQua.SetDataSource(dtKetQua, true);
            fg_KetQua.AutoSizeRows();
            Grouping_fg_KetQua();
            fg_KetQua.SetSTT(true);
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID_LoaiTaiSan", typeof(int));
            dt.Columns.Add("TenLoai", typeof(string));
            dt.Columns.Add("MaLoai", typeof(string));
            dt.Rows.Add(new Object[] { "0", "Tất cả", "0" });
            dt.Merge(dtTS, true);

            cbbLoaiTS.Properties.DataSource = dt;
            cbbLoaiTS.EditValue = 0;
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadGoiThau();
        }

        private void fg_HoSo_DoubleClick(object sender, EventArgs e)
        {

            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            if (fg_HoSo.Row < 0)
            {
                //MessageBox.Show("Vui lòng chọn hồ sơ cập nhật !!!");
                return;
            }
            if (fg_HoSo.Rows[fg_HoSo.Row].IsNode == true)
            {
                return;
            }

            frmHoSoDuThau_BaoGia frmBaoGia = new frmHoSoDuThau_BaoGia();
            frmBaoGia.idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmBaoGia.iDHoSo = fg_HoSo.GetIntValue(fg_HoSo.Row, "ID");
            frmBaoGia.TenNCC = fg_HoSo.GetDataDisplay(fg_HoSo.Row, "TenNhaCC");
            frmBaoGia.ShowDialog();

        }

        private void fg_TienLuong_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_HoSo_BeforeEdit(object sender, RowColEventArgs e)
        {

            e.Cancel = true;
        }

        private void fg_KetQua_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void Lock_Edit(bool check)
        {
            btnSua.Enabled = btnXoa.Enabled = btnThemTienLuong.Enabled
               = btnThemMoiHoSo.Enabled = btnSuaHoSo.Enabled
               = btnXoaHoSo.Enabled = btnBaoGia.Enabled = btnLuaChon.Enabled =
               !check;
        }

        private void fg_TienLuong_KeyUp(object sender, KeyEventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            clsDT_GoiThau goithau = new clsDT_GoiThau();
            goithau.iID = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            goithau.SelectOne();
            if (goithau.iIddmTrangThai.Value == 94 || goithau.iIddmTrangThai.Value == 95 || goithau.iIddmTrangThai.Value == 96 || goithau.iIddmTrangThai.Value == 97)
            {
                return;
            }
            else
            {
                if (e.KeyCode == Keys.Delete)
                {
                    fg_TienLuong.HideSelectedRows();
                    clsDT_TienLuong tienluong = new clsDT_TienLuong();

                    for (int i = fg_TienLuong.Rows.Fixed; i < fg_TienLuong.Rows.Count; i++)
                    {
                        if (fg_TienLuong.GetBoolValue(i, "IsDelete") == true)
                        {
                            tienluong.lID = fg_TienLuong.GetIntValue(fg_TienLuong.Row, "ID");
                            tienluong.Delete();
                        }
                    }
                    Load_fg_TienLuong();
                }
            }
            
        }

        #endregion

        #region GROUP

        public void Grouping_fg_TienLuong()
        {
            //Cột hiển thị group
            fg_TienLuong.Tree.Column = fg_TienLuong.Cols["TenTaiSan"].Index;
            fg_TienLuong.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_TienLuong.Tree.Show(1);
            //Cột bị group
            fg_TienLuong.Subtotal(AggregateEnum.Clear);
            fg_TienLuong.Subtotal(AggregateEnum.Count, 2, fg_TienLuong.Cols["TenNhomTS"].Index, fg_TienLuong.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}" );
            fg_TienLuong.AllowMerging = AllowMergingEnum.Nodes;
            fg_TienLuong.AutoSizeRows();
        }

        public void Grouping_fg_KetQua()
        {
            
            //Cột hiển thị group
            fg_KetQua.Tree.Column = fg_KetQua.Cols["ChungLoai"].Index;
            fg_KetQua.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_KetQua.Tree.Show(1);
            //Cột bị group
            fg_KetQua.Subtotal(AggregateEnum.Clear);
            fg_KetQua.Subtotal(AggregateEnum.Count, 2, fg_KetQua.Cols["TenNhaCC"].Index, fg_KetQua.Cols["TenNhaCC"].Index, 1, "Nhà cung cấp: {0}");
            
            fg_KetQua.AllowMerging = AllowMergingEnum.Nodes;
            fg_KetQua.AutoSizeRows();
        }

        #endregion

        #region Button
        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGoiThau();
        }

        private void btnTaoDon_Click(object sender, EventArgs e)
        {
            frmGoiThau_ThemMoi frmThemMoi = new frmGoiThau_ThemMoi();
            frmThemMoi.iDLoaiTS = Convert.ToInt32(cbbLoaiTS.EditValue);
            frmThemMoi.ShowDialog();
            LoadGoiThau();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            }
            int idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmGoiThau_CapNhat frmCapNhat = new frmGoiThau_CapNhat();
            frmCapNhat.idGoiThau = idGoiThau;
            frmCapNhat.trangThai = Convert.ToByte(fg_GoiThau.GetData(fg_GoiThau.Row, "TrangThaiDuyet"));
            frmCapNhat.ShowDialog();
            LoadGoiThau();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Hãy chọn dòng cần xóa");
            }
            else
            {
                if (MessageBox.Show("Xóa danh mục đã chọn?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    clsDT_GoiThau goithau = new clsDT_GoiThau();
                    goithau.iID = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
                    goithau.Delete();
                }
                LoadGoiThau();
            }
        }

        private void btnThemTienLuong_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật tiên lượng");
                return;
            }
            int idTienLuong = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmLuaChonTienLuong frmChon_TL = new frmLuaChonTienLuong();
            frmChon_TL.idGoiThau = idTienLuong;
            frmChon_TL.ShowDialog();
            Load_fg_TienLuong();
        }

        private void btnThemMoiHoSo_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            frmHoSoDuThau_ThemMoi frmThem_HoSo = new frmHoSoDuThau_ThemMoi();
            frmThem_HoSo.idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmThem_HoSo.ShowDialog();
            LoadHoSoDuThau();

        }

        private void btnSuaHoSo_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            if (fg_HoSo.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ cập nhật !!!");
                return;
            }
            frmHoSoDuThau_CapNhat frmHoSo = new frmHoSoDuThau_CapNhat();
            frmHoSo.idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmHoSo.iDHoSo = fg_HoSo.GetIntValue(fg_HoSo.Row, "ID");
            frmHoSo.ShowDialog();
            LoadHoSoDuThau();
        }

        private void ucButton3_Click(object sender, EventArgs e)
        {


        }

        private void btnXoaHoSo_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            if (fg_HoSo.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ cập nhật !!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
                hoSo.iID = fg_HoSo.GetIntValue(fg_HoSo.Row, "ID");
                hoSo.Delete();
                LoadHoSoDuThau();
            }
            else
            {
                return;
            }
        }

        private void btnBaoGia_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            if (fg_HoSo.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn hồ sơ cập nhật !!!");
                return;
            }
            frmHoSoDuThau_BaoGia frmBaoGia = new frmHoSoDuThau_BaoGia();
            frmBaoGia.idGoiThau = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            frmBaoGia.iDHoSo = fg_HoSo.GetIntValue(fg_HoSo.Row, "ID");
            frmBaoGia.TenNCC = fg_HoSo.GetDataDisplay(fg_HoSo.Row, "TenNhaCC");
            frmBaoGia.ShowDialog();
        }

        private void btnLuaChon_Click(object sender, EventArgs e)
        {
            if (fg_GoiThau.Row < 0)
            {
                MessageBox.Show("Vui lòng chọn gói thầu cập nhật hồ sơ!!!");
                return;
            }
            frmLuaChonChaoGia frmLuaChon = new frmLuaChonChaoGia();
            frmLuaChon.iDGoiThau = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
            frmLuaChon.ShowDialog();
            Load_fg_KetQua();
        }

        private void btnXoaTienLuong_Click(object sender, EventArgs e)
        {
            fg_TienLuong.Cols["Xoa"].Visible = true;
        }

        private void btnLuu_TienLuong_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá những tiên lượng đã chọn bên dưới??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                {

                }
                clsDT_TienLuong tienluong = new clsDT_TienLuong();
                tienluong.iIdGoiThau = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
                for (int i = fg_TienLuong.Rows.Fixed; i < fg_TienLuong.Rows.Count; i++)
                {
                    if (fg_TienLuong.GetBoolValue(i, "Xoa") == true)
                    {
                        tienluong.iIdChungLoaiTaiSan = fg_TienLuong.GetIntValue(i, "idChungLoaiTaiSan");
                        clsDT_TienLuong_Append tienLuong_ap = new clsDT_TienLuong_Append();
                        tienLuong_ap.Delete_WidGoiThau_idChungLoaiTaiSan(Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID")), fg_TienLuong.GetIntValue(i, "idChungLoaiTaiSan"));
                    }
                }
                Load_fg_TienLuong();

                fg_TienLuong.Cols["Xoa"].Visible = false;
            }
        }

        private void btnHuy_TienLuong_Click(object sender, EventArgs e)
        {

            Load_fg_TienLuong();
        }
        #endregion

        #region VIEW BUTTON
        public void LoadButton()
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            clsDT_GoiThau goithau = new clsDT_GoiThau();
            goithau.iID = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
            goithau.SelectOne();
            if (goithau.iIddmTrangThai.Value == 94 || goithau.iIddmTrangThai.Value == 95 || goithau.iIddmTrangThai.Value == 96 || goithau.iIddmTrangThai.Value == 97)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnThemTienLuong.Enabled = false;
                btnThemMoiHoSo.Enabled = false;
                btnSuaHoSo.Enabled = false;
                btnXoaHoSo.Enabled = false;
                btnBaoGia.Enabled = false;
                btnLuaChon.Enabled = false;
            }
            else {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnThemTienLuong.Enabled = true;
                btnThemMoiHoSo.Enabled = true;
                btnSuaHoSo.Enabled = true;
                btnXoaHoSo.Enabled = true;
                btnBaoGia.Enabled = true;
                btnLuaChon.Enabled = true;
            }
            
        }
        #endregion

        #region Phe duyet

        private void Load_TrinhDuyet()
        {
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
            ucPheDuyet1.tenBangThongTin = "GoiThau";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();

            clsDT_GoiThau goithau = new clsDT_GoiThau();
            goithau.iID = fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID");
            goithau.SelectOne();
            if (goithau.iIddmTrangThai.Value > 93 && goithau.iIddmTrangThai.Value < 97)
            {
                Lock_Edit(true);
            }
            else
            {
                Lock_Edit(false);
            }
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 93);

        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 92);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 94);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 95);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(id, 96);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(id, 97);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 93);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 97);
            cls.LuuDonGiaDauThau_DuyetXong(id);
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 92);
            cls.HuyDonGiaDauThau_DuyetXong(id);
        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            if (fg_GoiThau.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg_GoiThau.GetIntValue(fg_GoiThau.Row, "ID"));
            cls.CapNhatTrangThai(id, 92);
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadGoiThau();
            Functions.Fg_ClearAll(fg_TienLuong);
            Functions.Fg_ClearAll(fg_HoSo);
            Functions.Fg_ClearAll(fg_KetQua);
        }

        #endregion


    }
}