using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    public partial class frmListHangVe_ChiTiet : Form
    {
        public int idlist;
        public frmListHangVe_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmListHangVe_ChiTiet_Load(object sender, EventArgs e)
        {
            clsListNhap list = new clsListNhap();
            DataTable dt = list.ThongTinListNhap(idlist);
            lblSoList.Text = dt.Rows[0]["So_ListNhap"].ToString();
            lblSoDH.Text = dt.Rows[0]["So_DonDatHang"].ToString();
            lblSoTT.Text = dt.Rows[0]["SoToTrinh"].ToString();
            lblChiNhanh.Text = dt.Rows[0]["TenChiNhanh"].ToString();
            lblNguoiNhap.Text = dt.Rows[0]["TenNguoiTao"].ToString();
            lblGhiChu.Text = dt.Rows[0]["NoiDung"].ToString();
            lblNgayNhap.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["NgayNhap"].ToString()));

            Load_fg_ChiTiet();
            Load_TrinhDuyet();
        }

        private void fg_ChiTiet_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_GiamDinh_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void Load_fg_ChiTiet()
        {
            
            clsListNhap list = new clsListNhap();
            DataTable dtList = list.Select_WID_ListNhap(idlist);
            if (dtList.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dtList.Rows[0]["ID_DonDatHang"]);
                if (id > 0)
                {
                    DataTable dt = list.Select_WSL_DonDatHang(idlist);
                    fg_ChiTiet.SetDataSource(dt, true);
                    fg_ChiTiet.AddSummaryRowAuto();
                }
                else
                {
                    DataTable dtt = list.Select_WSL_ToTrinh(idlist);
                    fg_ChiTiet.SetDataSource(dtt, true);
                    fg_ChiTiet.AddSummaryRowAuto();
                }
            }
            
        }

        #region//phe duyet
        private void Load_TrinhDuyet()
        {

            int id = idlist;
            ucPheDuyet1.tenBangThongTin = "ListNhap";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();

        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 100);

        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 99);

        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 101);
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 100);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 101);

        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            int id = idlist;
            cls.CapNhatTrangThai(id, 100);
        }
        #endregion
    }
}
