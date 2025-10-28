using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.DauThau.GoiThau
{
    public partial class frmGoiThau_ChiTiet : Form
    {
        public int idgoithau;
        public frmGoiThau_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmGoiThau_ChiTiet_Load(object sender, EventArgs e)
        {
            clsDT_GoiThau goithau = new clsDT_GoiThau();
            goithau.iID = idgoithau;
            goithau.SelectOne();

            lblTenGoiThau.Text = goithau.sTenGoiThau.Value;
            lblNgayPhatHanh.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(goithau.daThoiGianPhatHanh.Value));
            lblNgayMoThau.Text = string.Format("{0:dd-MM-yyyy}",Convert.ToDateTime(goithau.daThoiGianMoThau.Value));
            lblNgayDongThau.Text = string.Format("{0:dd-MM-yyyy}",Convert.ToDateTime(goithau.daThoiGianDongThau.Value));
            lblNguoiLap.Text = Convert.ToString(goithau.sNguoiTao.Value);

            Load_fg_TienLuong();
            Load_fgHoSoDuThau();
            Load_fg_KetQua();

            Load_TrinhDuyet();
        }

        private void Load_fg_TienLuong()
        {
            var tienLuong = new clsDT_TienLuong_Append();
            DataTable dtTienLuong = tienLuong.DanhSach(idgoithau);
            fg_TienLuong.SetDataSource(dtTienLuong, true);
            Grouping_fg_TienLuong();

        }

        public void Grouping_fg_TienLuong()
        {
            //Cột hiển thị group
            fg_TienLuong.Tree.Column = fg_TienLuong.Cols["TenTaiSan"].Index;
            fg_TienLuong.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_TienLuong.Tree.Show(1);
            //Cột bị group
            fg_TienLuong.Subtotal(AggregateEnum.Clear);
            fg_TienLuong.Subtotal(AggregateEnum.Count, 2, fg_TienLuong.Cols["TenNhomTS"].Index, fg_TienLuong.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_TienLuong.AutoSizeRows();
            fg_TienLuong.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void Load_fg_KetQua()
        {
            
            clsDT_GoiThau_Append goiThau = new clsDT_GoiThau_Append();

            DataTable dtKetQua = goiThau.KetQuaLuaChonChaoGia(idgoithau);
            fg_KetQua.SetDataSource(dtKetQua, true);
            Grouping_fg_KetQua();
            fg_KetQua.SetSTT(true);
        }

        public void Grouping_fg_KetQua()
        {
            //Cột hiển thị group
            fg_KetQua.Tree.Column = fg_KetQua.Cols["ChungLoai"].Index;
            fg_KetQua.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_KetQua.Tree.Show(1);
            //Cột bị group
            fg_KetQua.Subtotal(AggregateEnum.Clear);
            fg_KetQua.Subtotal(AggregateEnum.Count, 2, fg_KetQua.Cols["TenNhomTS"].Index, fg_KetQua.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_KetQua.AutoSizeRows();
            fg_KetQua.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void Load_fgHoSoDuThau() {
            clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
            DataTable dtHoSo = hoSo.DanhSachTheo_idGoiThau(idgoithau);
            fg_HoSo.SetDataSource(dtHoSo, true);
        }

        #region phe duyet
        private void Load_TrinhDuyet()
        {
            int id = idgoithau;
            ucPheDuyet1.tenBangThongTin = "GoiThau";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            int id = idgoithau;
            cls.CapNhatTrangThai(id, 93);

        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            int id = idgoithau;
            cls.CapNhatTrangThai(id, 92);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            int id = idgoithau;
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

            int id = idgoithau;
            cls.CapNhatTrangThai(id, 93);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            int id = idgoithau;
            cls.CapNhatTrangThai(id, 97);
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();

            int id = idgoithau;
            cls.CapNhatTrangThai(id, 92);
        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsDT_GoiThau_Append cls = new clsDT_GoiThau_Append();
            int id = idgoithau;
            cls.CapNhatTrangThai(id, 92);
        }

        #endregion

        private void fg_TienLuong_Click(object sender, EventArgs e)
        {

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
    }
}
