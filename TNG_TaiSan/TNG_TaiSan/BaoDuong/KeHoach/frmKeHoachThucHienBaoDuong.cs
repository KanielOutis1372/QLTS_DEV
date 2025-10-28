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
using TNG_TaiSan.Enumeration;

namespace TNG_TaiSan.BaoDuong.KeHoach
{
    public partial class frmKeHoachThucHienBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public frmKeHoachThucHienBaoDuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fgSoLuong);
            m_oFilter.AddFilterControl(txtTenTS);

            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_LichBD);
            m_oFilter2.AddFilterControl(txtTenTS);
            m_oFilter2.AddFilterControl(txtSoMay);
            fg_LichBD.AutoSizeRow(0);
            fg_KeHoach.AutoSizeRow(0);
            fgSoLuong.AutoSizeRow(0);
        }

        private void frmKeHoachThucHienBaoDuong_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;
            Load_cbbChiNhanh();
        }

        #region load dữ liệu
        private void Load_cbbChiNhanh()
        {
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }

        private void Load_fg_KeHoach()
        {
            clsBD_LichBaoDuong lich = new clsBD_LichBaoDuong();
            DataTable dtLich = lich.DanhSachLichBaoDuong_v3(Convert.ToString(cbbChiNhanh.EditValue), GlobalModuls.Global.glbUName
                                    , Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value)
                );
            fg_KeHoach.SetDataSource(dtLich, true);

            fg_KeHoach.ChangeColorStatus("", "TrangThai", "MauNen", "MauChu");
            fg_KeHoach.AddSummaryRowAuto();
            fgSoLuong.ClearRows();
            fg_LichBD.ClearRows();
        }

        private void Load_fg_LichBD()
        {
            if (fg_KeHoach.Row < 0 || fg_KeHoach.Rows[fg_KeHoach.Row].IsNode == true)
            {
                return;
            }
            clsBD_LichBaoDuong lich = new clsBD_LichBaoDuong();
            DataTable dt = lich.LichBaoDuongChiTiet(fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID"));
            fg_LichBD.SetDataSource(dt, true);
            fg_LichBD.AddSummaryRowAuto();

            //bool checkBoxColVisible = true;
            //for (int i = fg_LichBD.Rows.Fixed; i < fg_LichBD.Rows.Count; i++)
            //{
            //    if (fg_LichBD.GetDataDisplay(i, "TrangThai").Trim() != "Đã hoàn thành")
            //    {
            //        checkBoxColVisible = false;
            //    }
            //}
            //if (checkBoxColVisible)
            //{
            //    fg_LichBD.Cols["DanhGia"].Visible = true;
            //}
        }

        private void Load_fg_SoLuong()
        {
            if (fg_KeHoach.Row < 0 || fg_KeHoach.Rows[fg_KeHoach.Row].IsNode == true)
            {
                return;
            }
            clsBD_LichBaoDuong_ChiTiet lich = new clsBD_LichBaoDuong_ChiTiet();
            DataTable dt = lich.TongHopSoLuong(fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID"));
            fgSoLuong.SetDataSource(dt, true);
            fgSoLuong.AddSummaryRowAuto();
        }

        private void Load_DuLieu() {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fg_KeHoach();
            Load_fg_LichBD();
            Load_TrinhDuyet();
            Functions.Fg_ClearAll(fg_LichBD);
            Functions.Fg_ClearAll(fgSoLuong);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_ChiTiet() {
            Load_fg_LichBD();
            Load_fg_SoLuong();
        }
        #endregion

        #region sự kiện
        private void fg_KeHoach_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_ChiTiet_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }

        private void fg_KeHoach_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_ChiTiet();
            Load_TrinhDuyet();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void fg_LichBD_BeforeEdit(object sender, RowColEventArgs e)
        {

        }

        private void fg_LichBD_AfterEdit(object sender, RowColEventArgs e)
        {
            clsBD_LichBaoDuong baoduong = new clsBD_LichBaoDuong();
            if (fg_LichBD.Cols[e.Col].Name == "DanhGia")
            {
                var id = fg_LichBD.GetIntValue(e.Row, "ID");
                var danhgia = fg_LichBD.GetBoolValue(e.Row, "DanhGia");
                baoduong.UpdateDanhGia_v2(id, danhgia);
                new Alert().ShowSuccess("Đã đánh giá");
            }
        }

        private void fg_LichBD_ValidateEdit(object sender, ValidateEditEventArgs e)
        {

        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }
        #endregion

        #region phe duyet
        private void Load_TrinhDuyet()
        {
            if (fg_KeHoach.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            ucPheDuyet1.tenBangThongTin = "KeHoachBaoDuong";
            ucPheDuyet1.idThongTin = id.ToString();
            ucPheDuyet1.LoadView();
            LoadButton(fg_KeHoach.GetIntValue(fg_KeHoach.Row, "TrangThai"));
        }

        private void LoadButton(int iddmTrangThai)
        {
            if (GlobalModuls.Global.glbUName == "Admin")
            {
                return;
            }
            if (fg_KeHoach.Row < fg_KeHoach.Rows.Fixed)
            {
                return;
            }
            int iID_QD = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            DataTable dt = cls.LichBaoDuong_GetOne(iID_QD);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
                //nguoi khac hoac da co nguoi duyet
                if (ucPheDuyet1.thuTuDaDuyet > 0
                    || GlobalModuls.Global.glbUName != nguoiTao
                    || iddmTrangThai > 20 && iddmTrangThai <= 23)
                {
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va chua trinh duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 20)
                {
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va da trinh duyet va chua ai duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 21)
                {
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                }
            }
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("KeHoachBaoDuong", id.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatTrangThai(id, 21);
            Load_fg_KeHoach();
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            cls.CapNhatTrangThai(id, 20);
            Load_fg_KeHoach();
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            cls.CapNhatTrangThai(id, 23);
            Load_fg_KeHoach();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            cls.CapNhatTrangThai(id, 21);
            Load_fg_KeHoach();
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            cls.CapNhatTrangThai(id, 23);
            Load_fg_KeHoach();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            if (fg_KeHoach.Row < 0)
            {
                return;
            }
            int id = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
            cls.CapNhatTrangThai(id, 21);
            Load_fg_KeHoach();
        }
        #endregion

        #region button
        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnDanhGia_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong baoduong = new clsBD_LichBaoDuong();
            for (int i = fg_LichBD.Rows.Fixed; i < fg_LichBD.Rows.Count; i++)
            {
                fg_LichBD[i, "DanhGia"] = true;
                if (fg_LichBD.GetBoolValue(i, "DanhGia") == true)
                {
                    var id = fg_LichBD.GetIntValue(i, "ID");
                    var danhgia = fg_LichBD.GetBoolValue(i, "DanhGia");
                    baoduong.UpdateDanhGia_v2(id, danhgia);
                }
            }
            new Alert().ShowSuccess("Đã đánh giá");
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_KeHoach.Row < 0 || fg_KeHoach.Rows[fg_KeHoach.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn dòng cần xóa");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá lịch bảo dưỡng này??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsBD_LichBaoDuong lich = new clsBD_LichBaoDuong();
                lich.iID = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID");
                lich.Delete();
            }
            Load_fg_KeHoach();
            Functions.Fg_ClearAll(fg_LichBD);
        }

        private void btnXemIn_Click(object sender, EventArgs e)
        {
            if (fg_KeHoach.Row < fg_KeHoach.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn kế hoạch muốn in");
            }
            else
            {
                rptBaoDuong_KeHoach rpt = new rptBaoDuong_KeHoach(fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }
        #endregion
    }
}
