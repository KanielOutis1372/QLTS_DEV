using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.BienBan
{
    public partial class frmBienBanGiamDinh_ChiTiet : Form
    {
        public int idbienban;
        public frmBienBanGiamDinh_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmBienBanGiamDinh_ChiTiet_Load(object sender, EventArgs e)
        {
            Classes.clsBienBan_GiamDinh bienban = new Classes.clsBienBan_GiamDinh();
            DataTable dt = bienban.ThongTinBienBanGD(idbienban);
            if (dt.Rows.Count > 0)
            {
                lblTieuDe.Text = dt.Rows[0]["TieuDe"].ToString();
                lblSoBB.Text = dt.Rows[0]["SoBienBan"].ToString();
                lblSoList.Text = dt.Rows[0]["So_ListNhap"].ToString();
                lblChiNhanh.Text = dt.Rows[0]["TenChiNhanh"].ToString();
                lblGhiChu.Text = dt.Rows[0]["GhiChu"].ToString();
                lblNguoiLap.Text = dt.Rows[0]["TenDayDu"].ToString();
                lblNgayLap.Text = string.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(dt.Rows[0]["NgayTao"]));
            }

            DataTable dtbb = bienban.ChiTietBienBanGiamDinh(idbienban);
            fg_ChiTietGD.SetDataSource(dtbb, true);
            fg_ChiTietGD.AddSummaryRowAuto();

            Load_TrinhDuyet();
        }

        private void fg_ChiTietGD_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        #region phe duyet
        private void Load_TrinhDuyet()
        {
            int id = idbienban;
            ucPheDuyet1.tenBangThongTin = "BienBanGiamDinh";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            cls.CapNhatTrangThai(idbienban, 103);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            cls.CapNhatTrangThai(idbienban, 102);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idbienban, 104);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idbienban, 105);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idbienban, 188);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idbienban, 106);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            cls.CapNhatTrangThai(idbienban, 103);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            cls.CapNhatTrangThai(idbienban, 106);
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            cls.CapNhatTrangThai(idbienban, 102);
        }
        #endregion

        private void btnXemIn_Click(object sender, EventArgs e)
        {
            rptBienBanGiamDinh rpt = new rptBienBanGiamDinh(idbienban);
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }
    }
}
