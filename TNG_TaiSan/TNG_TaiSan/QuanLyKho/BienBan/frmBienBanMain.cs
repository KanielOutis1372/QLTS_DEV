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
using DataDynamics.ActiveReports.Document;

namespace TNG_TaiSan.QuanLyKho.BienBan
{
    public partial class frmBienBanMain : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        public frmBienBanMain()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList.AddFilterControl(txtSoBienBan);
            m_oLocList.AddFilterControl(cbbTrangThai);
            fg_ChiTietGD.AutoSizeRow(0);
            //btnSua.KiemTraChucNang(84);
            //btnXoa.KiemTraChucNang(85);
        }

        private void frmBienBanMain_Load(object sender, EventArgs e)
        {
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay1.Value = daTuNgay;
            dtpDenNgay1.Value = daDenNgay;
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 1;

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
        }

        #region xu ly hiển thị
        private void Load_fg()
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.Select_WdaTuNgay_daDenNgay(DateTime.Parse(dtpTuNgay1.Text),
                DateTime.Parse(dtpDenNgay1.Text),
                Convert.ToString(cbbChiNhanh.EditValue),
                GlobalModuls.Global.glbUName);
            m_oLocList.SetDataSource(dt);
            m_oLocList.Load_AllCombo();
            m_oLocList.FilterGrid();
            fg.ApplyFilters();
            fg.SetDataSource(dt, true);
            fg.ChangeColorStatus("", "TrangThai", "MauNen", "MauChu");
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();

        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {

            Load_ChiTiet();
            Load_TrinhDuyet();
        }

        private void Load_ChiTiet()
        {
            if (fg.Row < 0)
            {
                return;
            }
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dtbb = cls.ChiTietBienBanGiamDinh(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            fg_ChiTietGD.SetDataSource(dtbb, true);
            fg_ChiTietGD.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenTinhTrang");
            //Grouping_fg();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //}
            //frmChiTietBBGiamDinh frm = new frmChiTietBBGiamDinh();
            //frm.m_idGiamDinh = fg.GetIntValue(fg.Row, "ID_BienBanGD");
            //frm.ShowDialog();
            //Load_fg();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
            return;
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTietGD.Tree.Column = fg_ChiTietGD.Cols["TenTaiSan"].Index;
            fg_ChiTietGD.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTietGD.Tree.Show(1);
            //Cột bị group
            fg_ChiTietGD.Subtotal(AggregateEnum.Clear);
            fg_ChiTietGD.Subtotal(AggregateEnum.Count, 2, fg_ChiTietGD.Cols["TenTinhTrang"].Index, fg_ChiTietGD.Cols["TenTinhTrang"].Index, 1, "Chất lượng: {0}");
            fg_ChiTietGD.AutoSizeRows();
            fg_ChiTietGD.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void fg_ChiTietGD_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
        #endregion

        #region phe duyet
        private void LoadButton(int iddmTrangThai)
        {
            if (GlobalModuls.Global.glbUName == "Admin")
            {
                return;
            }
            int iID_BB = fg.GetIntValue(fg.Row, "ID_BienBanGD");
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.BienBan_GiamDinh_SelectOne(iID_BB);
            if (dt.Rows.Count > 0)
            {
                var nguoiTao = dt.Rows[0]["NguoiTao"];
                if (ucPheDuyet1.thuTuDaDuyet > 0
                    || GlobalModuls.Global.glbUName != nguoiTao
                    || iddmTrangThai > 103 && iddmTrangThai < 107)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va chua trinh duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 102)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va da trinh duyet va chua ai duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 103)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                }
            }
        }

        private void Load_TrinhDuyet()
        {

            if (fg.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            else
            {
                int id = fg.GetIntValue(fg.Row, "ID_BienBanGD");
                ucPheDuyet1.tenBangThongTin = "BienBanGiamDinh";
                ucPheDuyet1.idThongTin = id.ToString();
                ucPheDuyet1.LoadView();
                LoadButton(fg.GetIntValue(fg.Row, "TrangThai"));
            }

        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            cls.CapNhatTrangThai(id, 103);
            LoadButton(103);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            cls.CapNhatTrangThai(id, 102);
            LoadButton(102);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 104);
                LoadButton(104);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 105);
                LoadButton(105);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(id, 188);
                LoadButton(188);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(id, 106);
                LoadButton(106);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            cls.CapNhatTrangThai(id, 103);
            LoadButton(103);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            cls.CapNhatTrangThai(id, 106);
            LoadButton(106);
            new Alert().ShowSuccess("Duyệt thành công");
            cls.TaoPhieuNhapPhuTungTuDong(id);
            new Alert().ShowSuccess("Tạo phiếu nhập tự động thành công");
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
            cls.CapNhatTrangThai(id, 102);
            LoadButton(102);
        }
        #endregion

        #region Button
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
                cls.BienBan_GiamDinh_Delete(fg.GetIntValue(fg.Row, "ID_BienBanGD"));

                clsListNhap clsLN = new clsListNhap();
                int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
                clsLN.CapNhatTrangThai(id, 100);
                clsLN.ListNhap_HuyDuyet(id);
                Load_fg();
                Functions.Fg_ClearAll(fg_ChiTietGD);
            }
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fg_ChiTietGD);
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Hãy chọn biên bản bạn muốn cập nhật");
                return;
            }
            frmChiTietBBGiamDinh frm = new frmChiTietBBGiamDinh();
            frm.m_idGiamDinh = fg.GetIntValue(fg.Row, "ID_BienBanGD");
            frm.ShowDialog();
            Load_fg();
        }

        private void btnXemIn_Click_1(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn biên bản muốn in");
            }
            else
            {
                rptBienBanGiamDinh rpt = new rptBienBanGiamDinh(fg.GetIntValue(fg.Row, "ID_BienBanGD"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }
        #endregion

        private void btnThemTheoDonHang_Click(object sender, EventArgs e)
        {
            frmBienBanGiamDinh_ThemMoi frm = new frmBienBanGiamDinh_ThemMoi();
            frm.ShowDialog();
        }
    }
}
