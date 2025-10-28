using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.QuanLyKho.BienBan;
using TNG_TaiSan.QuanLyKho.DanhMucHangVe;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;
namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    public partial class frmListHangVe : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        public frmListHangVe()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList.AddFilterControl(txtSoDon);
            fg.AutoSizeRow(0);
            fg_ChiTiet.AutoSizeRow(0);

            btnThemTheoDonHang.KiemTraChucNang(399);
            btnCapNhat.KiemTraChucNang(399);
            btnXoa.KiemTraChucNang(400);
            //btnGiamDinh.KiemTraChucNang(244);
        }
        private void frmListHangVe_Load(object sender, EventArgs e)
        {
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay1.Value = daTuNgay;
            dtpDenNgay1.Value = daDenNgay;
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 1;

            Load_ccbChiNhanh();
        }

        #region Xu ly hien thi
        private void Load_fg()
        {
            clsListNhap cls = new clsListNhap();
            DataTable dt = cls.Select_WdaTuNgay_daDenNgay(DateTime.Parse(dtpTuNgay1.Text),
                                                            DateTime.Parse(dtpDenNgay1.Text),
                                                            Convert.ToString(cbbChiNhanh.EditValue),
                                                            GlobalModuls.Global.glbUName
                                                          );
            fg.SetDataSource(dt, true);
            fg.ChangeColorStatus("", "TrangThai", "MauNen", "MauChu");
            m_oLocList.SetDataSource(dt);
            m_oLocList.Load_AllCombo();
            m_oLocList.FilterGrid();
            fg.ApplyFilters();
            fg.AddSummaryRowAuto();
        }

        private void Load_ccbChiNhanh()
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

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            //{
            //    MessageBox.Show("Hãy chọn list nhập bạn muốn cập nhật!!!");
            //    return;
            //}
            //frmChiTietHangVe frm = new frmChiTietHangVe();
            //frm.m_idList = fg.GetIntValue(fg.Row, "ID_ListNhap");
            //frm.ShowDialog();
            //Load_fg();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            //int iHieu = 0;
            //iHieu = fg.GetIntValue(e.Row, fg.Cols["SL_HangVe"].Index) - fg.GetIntValue(e.Row, fg.Cols["SL_GiamDinh"].Index);
            //fg[e.Row, "SL_ConLai"] = iHieu;
            //e.Cancel = true;
        }

        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_GiamDinh_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            Load_TrinhDuyet();
            Load_fg_ChiTiet();
            Load_fg_GiamDinh();
        }

        #endregion

        #region Button
        private void btnXemIn_Click(object sender, EventArgs e)
        {
            if (fg.Row <= fg.Rows.Fixed)
            {
                MessageBox.Show(("Hãy chọn List hàng về muốn in"));
            }
            else
            {
                int id = fg.GetIntValue(fg.Row, "ID_ListNhap");
                rptListHangVe rpt = new rptListHangVe(id);
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmThem_TheoDonDatHang frm = new frmThem_TheoDonDatHang();
            if (cbbChiNhanh.EditValue != null && cbbChiNhanh.Text == "Tất cả")
            {
                frm.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            }
            frm.Show();
            Load_fg();
        }
        private void btnGiamDinh_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn list nhập bạn muốn giám định!!!");
                return;
            }

            clsDanhMucChung dmc = new clsDanhMucChung();
            DataTable dtDmc = dmc.DanhSachTheoNhom("TrangThai_ListNhap");
            int ID_trangthai = 0;
            foreach (DataRow dr in dtDmc.Rows)
            {
                if (Convert.ToInt32(dr["ID"]) > ID_trangthai)
                {
                    ID_trangthai = Convert.ToInt32(dr["ID"]);
                }
            }

            //if (fg.GetIntValue(fg.Row, "TrangThai") < ID_trangthai)
            //{
            //    MessageBox.Show("List nhập hiện tại chưa hoàn tất quá trình duyệt. \nKhông thể tạo biên bản giám định.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            frmBienBanGiamDinh_ThemMoi frm = new frmBienBanGiamDinh_ThemMoi();
            frm.sMaChiNhanh = fg.GetData(fg.Row, "MaChiNhanh").ToString();
            frm.idListnhap = fg.GetIntValue(fg.Row, "ID_ListNhap");

            if (frm.ShowDialog() == DialogResult.OK)
            {
                clsListNhap cls = new clsListNhap();
                int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
                cls.CapNhatTrangThai(id, 101);
            }
        }

        private void btnThemTheoTT_Click(object sender, EventArgs e)
        {

        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_fg();
            Functions.Fg_ClearAll(fg_ChiTiet);
            Functions.Fg_ClearAll(fg_GiamDinh);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn List cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsListNhap list = new clsListNhap();
                DataTable dt = list.CheckTo_Delete(fg.GetIntValue(fg.Row, "ID_ListNhap"), true);
                if (dt.Rows.Count == 0)
                {
                    list.Update_TonTai(fg.GetIntValue(fg.Row, "ID_ListNhap"), false);
                    new Alert().ShowSuccess("Đã xóa List nhập thành công");
                    Load_fg();
                    Functions.Fg_ClearAll(fg_ChiTiet);
                    Functions.Fg_ClearAll(fg_GiamDinh);
                }
                else
                {
                    MessageBox.Show("Đã có Biên bản giám định được tạo từ List nhập này. \nKhông thể xóa List nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn list nhập bạn muốn cập nhật!!!");
                return;
            }
            frmChiTietHangVe frm = new frmChiTietHangVe();
            frm.m_idList = fg.GetIntValue(fg.Row, "ID_ListNhap");
            frm.ShowDialog();
            Load_fg();
        }

        private void btnGĐ_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn danh mục hàng về muốn giám định!!!");
                return;
            }
            if (fg.GetIntValue(fg.Row, "ID_BienBanGD") > 0)
            {
                MessageBox.Show("Đã có biên bản giám định, nếu muốn giám định lại vui lòng xóa biên bản đã có, xin cảm ơn");
                return;
            }
            else
            {
                clsListNhap list = new clsListNhap();
                list.TaoBienBanGiamDinhTuDong(fg.GetIntValue(fg.Row, "ID_ListNhap"));

                new Alert().ShowSuccess("Tạo biên bản giám định thành công");
                Load_fg();
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fg_GiamDinh);
            }
        }
        #endregion

        #region xu ly chi tiet list nhap
        private void Load_fg_ChiTiet()
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsListNhap list = new clsListNhap();
            int idlist = fg.GetIntValue(fg.Row, "ID_ListNhap");
            DataTable dt = list.Select_WSL_DonDatHang(idlist);
            fg_ChiTiet.SetDataSource(dt, true);
            fg_ChiTiet.AddSummaryRowAuto();
        }

        private void Load_fg_GiamDinh()
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsBienBan_GiamDinh cls = new clsBienBan_GiamDinh();
            DataTable dt = cls.BienBan_GiamDinh_Select_WDanhMuc(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            fg_GiamDinh.SetDataSource(dt, true);
            fg_GiamDinh.AddSummaryRowAuto();
        }


        #endregion

        #region xu ly giam dinh
        private void fg_GiamDinh_DoubleClick(object sender, EventArgs e)
        {
            //int idList = -1;
            //int idGiamDinh = fg_GiamDinh.GetIntValue(fg_GiamDinh.Row, "ID_BienBanGD");
            //frmChiTietBBGiamDinh frm = new frmChiTietBBGiamDinh();
            //frm.m_idGiamDinh = fg_GiamDinh.GetIntValue(fg_GiamDinh.Row, "ID_BienBanGD");
            //frm.ShowDialog();
            //Load_fg();
        }
        #endregion

        #region phe duyet
        private void LoadButton(int iddmTrangThai)
        {
            if (GlobalModuls.Global.glbUName == "Admin")
            {
                return;
            }
            int iID_BB = fg.GetIntValue(fg.Row, "ID_ListNhap");
            clsListNhap cls = new clsListNhap();
            DataTable dt = cls.Select_WID_ListNhap(iID_BB);
            if (dt.Rows.Count > 0)
            {
                var nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
                if (ucPheDuyet1.thuTuDaDuyet > 0
                    || GlobalModuls.Global.glbUName != nguoiTao
                    || iddmTrangThai > 99 && iddmTrangThai < 101)
                {
                    btnCapNhat.Enabled = false;
                    btnXoa.Enabled = false;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va chua trinh duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 99)
                {
                    btnCapNhat.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va da trinh duyet va chua ai duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iddmTrangThai == 100)
                {
                    btnCapNhat.Enabled = false;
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
                int id = fg.GetIntValue(fg.Row, "ID_ListNhap");
                ucPheDuyet1.tenBangThongTin = "ListNhap";
                ucPheDuyet1.idThongTin = id.ToString();
                ucPheDuyet1.LoadView();
                LoadButton(fg.GetIntValue(fg.Row, "TrangThai"));
            }
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            cls.CapNhatTrangThai(id, 100);
            LoadButton(100);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            cls.CapNhatTrangThai(id, 99);
            LoadButton(99);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 101);
                LoadButton(101);
            }
            //if (ucPheDuyet1.thuTuDaDuyet == 2)
            //{
            //    cls.CapNhatTrangThai(id, 105);
            //    LoadButton(105);
            //}
            //if (ucPheDuyet1.thuTuDaDuyet == 3)
            //{
            //    cls.CapNhatTrangThai(id, 188);
            //    LoadButton(188);
            //}
            //if (ucPheDuyet1.thuTuDaDuyet == 4)
            //{
            //    cls.CapNhatTrangThai(id, 106);
            //    LoadButton(106);
            //}
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            cls.CapNhatTrangThai(id, 100);
            LoadButton(100);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsListNhap cls = new clsListNhap();
            if (fg.Row < 0)
            {
                return;
            }
            int id = Convert.ToInt32(fg.GetIntValue(fg.Row, "ID_ListNhap"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 101);
                LoadButton(101);
            }
            cls.TaoBienBanGiamDinhTuDong(id);
            new Alert().ShowSuccess("Tạo biên bản giám định thành công");
            Load_fg();
            Functions.Fg_ClearAll(fg_ChiTiet);
            Functions.Fg_ClearAll(fg_GiamDinh);

        }

        #endregion
    }
}

