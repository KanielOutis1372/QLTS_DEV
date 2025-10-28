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
using TNG_TaiSan.DanhSachTaiSan;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmQuyetDinhDieuChuyen : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        private int SLThe, SLthietbi;
        public frmQuyetDinhDieuChuyen()
        {
            InitializeComponent();
            fg_DanhSach.AutoSizeRow(0);
            btnThemMoi.KiemTraChucNang(88);
            btnSua.KiemTraChucNang(89);
            btnXoa.KiemTraChucNang(90);
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg_DanhSach);
            m_oLocList.AddFilterControl(txtSoDon);
        }

        private void frmQuyetDinhDieuChuyen_Load(object sender, EventArgs e)
        {
            //Chi nhánh gửi
            clsHeThong_Append cls = new clsHeThong_Append();
            //DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanhGui.Properties.DataSource = dt;
            cbbChiNhanhGui.Tag = 0;
            cbbChiNhanhGui.Tag = 1;
            cbbChiNhanhGui.EditValue = "";

            cbbLoai.Text = "Gửi";


            //ccb trang thai
            clsKho_QuyetDinhDieuChuyen keHoach = new clsKho_QuyetDinhDieuChuyen();
            DataTable dtQD = keHoach.TrangThai_QuyetDinhDieuChuyen();
            DataRow newRowQD = dtQD.NewRow();
            newRowQD[0] = 0;
            newRowQD[1] = "Tất cả";
            dtQD.Rows.InsertAt(newRowQD, 0);
            cbbTrangThai.Properties.DataSource = dtQD;
            cbbTrangThai.EditValue = 0;


        }

        #region LOAD DANH SÁCH
        private void LoadDanhSach()
        {
            if (cbbChiNhanhGui.EditValue == null)
            {
                return;
            }
            int loai = 0;
            if (cbbLoai.Text == "Gửi")
            {
                loai = 1;
            }
            if (cbbLoai.Text == "Nhận")
            {
                loai = 0;
            }
            clsKho_QuyetDinhDieuChuyen keHoach = new clsKho_QuyetDinhDieuChuyen();
            DataTable data = keHoach.DanhSach(Convert.ToString(cbbChiNhanhGui.EditValue), loai, GlobalModuls.Global.glbUName, Convert.ToInt32(cbbTrangThai.EditValue));
            fg_DanhSach.SetDataSource(data, true);
            fg_DanhSach.ChangeColorStatus("", "TrangThai", "MauNen", "MauChu");
            Load_TrinhDuyet();
            fg_DanhSach.AutoSizeRows();
        }

        #endregion

        #region LOAD CHI TIẾT
       
        private void Load_ChiTiet()
        {
            if (fg_DanhSach.Row < 0)
            {
                fg_ChiTiet.DeleteAllRows();
                fgTheTaiSan.DeleteAllRows();
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            DataTable dtChiTiet = new clsKho_QuyetDinhDieuChuyen().ChiTiet(idQuyetDinh);
            fg_ChiTiet.SetDataSource(dtChiTiet, true);
            fg_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_ChiTiet.Tree.Show(3);
            fg_ChiTiet.AutoSizeRows();
            //KiemTraSoLuongThe();

            // Load FG thẻ tài sản 
            DataTable dtTheTaiSan = new clsKho_QuyetDinhDieuChuyen().DanhSachTheTaiSanDieuChuyen(idQuyetDinh);
            fgTheTaiSan.SetDataSource(dtTheTaiSan, true);
            fgTheTaiSan.AddSummaryRowAuto();
        }
        private void KiemTraSoLuongThe()
        {
            SLthietbi = 0;
            SLThe = 0;
            clsKho_QuyetDinhDieuChuyen_TaiSan taisan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                if (!fg_ChiTiet.Rows[i].IsNode)
                {
                    DataTable dt = taisan.DanhSachTheTaiSan(fg_ChiTiet.GetIntValue(i, "ID"));
                    SLThe += dt.Rows.Count;
                    SLthietbi += fg_ChiTiet.GetIntValue(i, "SoLuong");
                }
            }
            if (SLthietbi == SLThe)
            {
                ucPheDuyet1.Enabled = true;
            }
            else
            {
                ucPheDuyet1.Enabled = false;
            }
        }
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }
        #endregion

        #region sự kiện
        private void fg_ChiTiet_DoubleClick(object sender, EventArgs e)
        {

        }
        private void cbbChiNhanhGui_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            Load_TrinhDuyet();
            Load_ChiTiet();
        }
        private void fgTheTaiSan_DoubleClick(object sender, EventArgs e)
        {
            //if (fgTheTaiSan.Row > 0)
            //{
            //    var frm = new frmChiTietTaiSan(fgTheTaiSan.GetIntValue(fgTheTaiSan.Row, "ID_TaiSan"));
            //    frm.isOnlyView = true;
            //    frm.ShowDialog();
            //}
        }

        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            var frmThemMoi = new frmThemMoi_QuyetDinhDieuChuyen();
            if (cbbChiNhanhGui.EditValue != null)
            {
                frmThemMoi.maChiNhanh = cbbChiNhanhGui.EditValue.ToString();
            }
            frmThemMoi.Show();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn dòng cần sửa");
                return;
            }
            var frmCapNhat = new frmCapNhat_QuyetDinhDieuChuyen();
            frmCapNhat.idDieuChuyen = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (frmCapNhat.ShowDialog() == DialogResult.OK)
            {
                Load_ChiTiet();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0 || fg_DanhSach.Rows[fg_DanhSach.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn dòng cần xóa");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_QuyetDinhDieuChuyen kho = new clsKho_QuyetDinhDieuChuyen();
                int iID = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
                kho.UpdateTonTai(iID, false);
                ucPheDuyet1.HuyTrinh();
                LoadDanhSach();
                Functions.Fg_ClearAll(fg_ChiTiet);
            }
        }

        private void btnXemIn_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn quyết định điều chuyển muốn in");
            }
            else
            {
                rptDieuChuyen_QuyetDinh rpt = new rptDieuChuyen_QuyetDinh(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet()
        {
            if (fg_DanhSach.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            else
            {
                int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
                ucPheDuyet1.tenBangThongTin = "QuyetDinhDieuChuyen";
                ucPheDuyet1.idThongTin = idQuyetDinh.ToString();
                ucPheDuyet1.LoadView();
                int iddmTrangThai = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "iddmTrangThai"));
                LoadButton(iddmTrangThai);
            }
        }
        private void LoadButton(int iddmTrangThai)
        {
            //int clickedRow = fg_ToTrinh.Row;
            //int clickedCol = fg_ToTrinh.Col;
            if (GlobalModuls.Global.glbUName == "haipm")
            {
                return;
            }
            if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed)
            {
                return;
            }
            int iID_QD = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            var cls = new clsKho_QuyetDinhDieuChuyen();
            cls.iID = iID_QD;
            cls.SelectOne();
            var nguoiTao = cls.sNguoiTao;
            //nguoi khac hoac da co nguoi duyet
            if (ucPheDuyet1.thuTuDaDuyet > 0
                || GlobalModuls.Global.glbUName != nguoiTao
                || iddmTrangThai > 49 && iddmTrangThai <= 53)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va chua trinh duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 48)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va da trinh duyet va chua ai duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 49)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            }
        }
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idQuyetDinh, 49);
            LoadButton(49);
        }
        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idQuyetDinh, 48);
            LoadButton(48);
        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 50);
                LoadButton(50);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 51);
                LoadButton(51);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 52);
                LoadButton(52);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 53);
                LoadButton(53);
            }

            LoadDanhSach();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idQuyetDinh, 49);
            LoadButton(49);
        }
        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idQuyetDinh, 53);
            //cls.CapNhatTrangThaiTaiSanDieuChuyen(idQuyetDinh);

            cls.TaoPhieuXuatDieuChuyen_v3(idQuyetDinh);
            new Alert().ShowSuccess("Đã tạo phiếu xuất tự động");
            cls.DuyetTuDongPhieuXuatDieuChuyen(idQuyetDinh);
            new Alert().ShowSuccess("Đã duyệt phiếu xuất tự động");

            LoadButton(53);

            LoadDanhSach();

        }

        #endregion

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen cls = new clsKho_QuyetDinhDieuChuyen();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            cls.CapNhatTrangThai(idQuyetDinh, 48);
            LoadButton(48);

            clsPheDuyet pheDuyet = new clsPheDuyet();
            pheDuyet.HuyTrinhDuyet("QuyetDinhDieuChuyen", idQuyetDinh.ToString());
        }
    }
}
