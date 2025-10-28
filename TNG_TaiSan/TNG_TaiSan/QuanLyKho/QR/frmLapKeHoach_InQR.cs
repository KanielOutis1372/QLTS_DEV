using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan.DSTheTaiSan;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.DanhSachTaiSan;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class frmLapKeHoach_InQR : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmLapKeHoach_InQR()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_ct);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTenChungLoai);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter.AddFilterControl(txtSoThe);
            fg_ct.AutoSizeRow(0);
            fg.AutoSizeRows();

            fg_ct.SetCellCheck(0, fg_ct.Cols["Chon"].Index, CheckEnum.Unchecked);
        }

        private void frmLapKeHoach_InQR_Load(object sender, EventArgs e)
        {
            Load_DanhSachIn();
        }

        #region Load dữ liệu
        private void Load_DanhSachIn()
        {
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.InQRCode_DanhSach();
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            Functions.Fg_ClearAll(fg_ct);
        }

        private void Load_DanhSachIn_ChiTiet()
        {
            if (fg.Row < 0)
            {
                Functions.Fg_ClearAll(fg_ct);
                return;
            }
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.InQRCode_ChiTiet(fg.GetIntValue(fg.Row, "ID_LanIn"));
            fg_ct.SetDataSource(dt, true);
            fg_ct.AddSummaryRowAuto();
        }

        private void ChangeState(CheckEnum state)
        {
            for (int row = fg_ct.Rows.Fixed; row < fg_ct.Rows.Count; row++)
            {
                if(row != 1) fg_ct.SetCellCheck(row, fg_ct.Cols["Chon"].Index, state);
            }
        }
        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi thêm tài sản mới!!!");
                return;
            }
            clsTaiSan cls = new clsTaiSan();
            bool DaIn = false;
            bool DaQuet = false;
            frmThemMoiTheTaiSan frm = new frmThemMoiTheTaiSan();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                int idLanIn = fg.GetIntValue(fg.Row, "ID_LanIn");
                int idTaiSan_New = frm.NewAssetID;
                cls.InQRCode_Them(idLanIn, idTaiSan_New, DaIn, DaQuet);
                Load_DanhSachIn_ChiTiet();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSachIn();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi inQR code!!!");
                return;
            }
            List<ThongTinTaiSan> listThietBi = new List<ThongTinTaiSan>();
            int Dem = 0;
            for (int i = fg_ct.Rows.Fixed; i < fg_ct.Rows.Count; i++)
            {
                if (fg_ct.GetBoolValue(i, "Chon") == true)
                {
                    var thietBi = new ThongTinTaiSan();
                    if (fg_ct.GetDataDisplay(i, "ID_TaiSan") != "")
                    {
                        thietBi.ID_TaiSan = fg_ct.GetIntValue(i, "ID_TaiSan");
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "TenTaiSan") != "")
                    {
                        thietBi.TenTS = fg_ct.GetData(i, "TenTaiSan").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "SoThe_TaiSan") != "")
                    {
                        thietBi.SoThe = fg_ct.GetData(i, "SoThe_TaiSan").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "TenHangSX") != "")
                    {
                        thietBi.HangSX = fg_ct.GetData(i, "TenHangSX").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "NamSanXuat") != "")
                    {
                        thietBi.Nam = fg_ct.GetData(i, "NamSanXuat").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "SoMay") != "")
                    {
                        thietBi.SoMay = fg_ct.GetData(i, "SoMay").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    listThietBi.Add(thietBi);
                }
            }
            if (listThietBi.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_TheTaiSan();
            do
            {
                var listPage = listThietBi.Skip((page - 1) * 8).Take(8).ToList();
                var rpt1 = new rptQRcode_TheTaiSan();
                rpt1.listTaiSan = listPage;
                //rpt1.TenChiNhanh = fg.GetDataDisplay(fg.Row, "TenChiNhanh");
                rpt1.Run();
                if (listPage.Count != 0)
                {
                    for (int i = 0; i < rpt1.Document.Pages.Count; i++)
                    {
                        rpt.Document.Pages.Add(rpt1.Document.Pages[i]);
                    }
                }
                count = listPage.Count();
                page++;
            }
            while (count == 8);

            var view = new frmPreviewForm(rpt.Document);
            view.isInQR = true;
            view.list = listThietBi;
            view.idLanIn = fg.GetIntValue(fg.Row, "ID_LanIn");
            view.ShowDialog();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmLapKeHoach_InQRCodeThemMoi frm = new frmLapKeHoach_InQRCodeThemMoi();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSachIn();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi tìm kiếm!!!");
                return;
            }
            frmLapKeHoach_InQRCode_DSTaiSan frm = new frmLapKeHoach_InQRCode_DSTaiSan();
            frm.idLanIn = fg.GetIntValue(fg.Row, "ID_LanIn");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSachIn_ChiTiet();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            clsTaiSan cls = new clsTaiSan();
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá  không???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                cls.TaiSan_LanInQR_Xoa(fg.GetIntValue(fg.Row, "ID_LanIn"));
                fg.Rows[fg.Row].Visible = false;
                Functions.Fg_ClearAll(fg_ct);
                new Alert().ShowWarning("Xóa thành công!!!");
            }
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi xóa!!!");
                return;
            }
            int selectedCount = 0;
            clsTaiSan cls = new clsTaiSan();

            for (int i = fg_ct.Rows.Fixed; i < fg_ct.Rows.Count; i++)
            {
                object value = fg_ct.GetBoolValue(i, "Chon");
                if (value != null && (bool)value == true)
                {
                    selectedCount++;
                    int idLanIn = fg_ct.GetIntValue(i, "ID_LanIn");
                    int idTaiSan = fg_ct.GetIntValue(i, "ID_TaiSan");
                    cls.TaiSan_InQRCode_Xoa(idLanIn, idTaiSan);
                }
            }

            if (selectedCount == 0)
            {
                new Alert().ShowWarning("Không có hàng nào được chọn!!!");
            }
            else
            {
                new Alert().ShowWarning("Xóa thành công!!!");
                Load_DanhSachIn_ChiTiet(); // Bạn cần cung cấp đủ thông tin cho hàm này
                fg_ct.SetCellCheck(0, fg_ct.Cols["Chon"].Index, CheckEnum.Unchecked);
            }
        }
        #endregion

        #region sự kiện
        private void fg_Click(object sender, EventArgs e)
        {
            Load_DanhSachIn_ChiTiet();
        }

        private void fg_ct_Click(object sender, EventArgs e)
        {

        }

        private void fg_ct_AfterEdit(object sender, RowColEventArgs e)
        {
            if (e.Row == 0 && e.Col == fg_ct.Cols["Chon"].Index)
            {
                ChangeState(fg_ct.GetCellCheck(e.Row, fg_ct.Cols["Chon"].Index));
            }

            if (fg_ct.Cols[e.Col].Name == "isDaIn1")
            {
                clsTaiSan cls = new clsTaiSan();
                int idLanIn = fg_ct.GetIntValue(e.Row, "ID_LanIn");
                int idTaiSan = fg_ct.GetIntValue(e.Row, "ID_TaiSan");
                bool DaIn = fg_ct.GetBoolValue(e.Row, "isDaIn1");
                cls.UpdateDaIn(idLanIn, idTaiSan, DaIn);

                new Alert().ShowSuccess("Đã in");
            }
        }

        private void fg_ct_DoubleClick(object sender, EventArgs e)
        {
            if (fg_ct.Row > 0)
            {
                int idTaiSan = fg_ct.GetIntValue(fg_ct.Row, "ID_TaiSan");
                if (idTaiSan == 0)
                {
                    return;
                }
                var frm = new frmChiTietTaiSan(fg_ct.GetIntValue(fg_ct.Row, "ID_TaiSan"));
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    Load_DanhSachIn_ChiTiet();
                }
            }
        }
        #endregion

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi tìm kiếm!!!");
                return;
            }
            frmLapKeHoach_InQRCodeCapNhat frm = new frmLapKeHoach_InQRCodeCapNhat();
            frm.idLanIn = fg.GetIntValue(fg.Row, "ID_LanIn");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSachIn();
            }
        }

        private void btnInQR85x40_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Chọn tên người lấy mã trước khi inQR code!!!");
                return;
            }
            List<ThongTinTaiSan> listThietBi = new List<ThongTinTaiSan>();
            int Dem = 0;
            for (int i = fg_ct.Rows.Fixed; i < fg_ct.Rows.Count; i++)
            {
                if (fg_ct.GetBoolValue(i, "Chon") == true)
                {
                    var thietBi = new ThongTinTaiSan();
                    if (fg_ct.GetDataDisplay(i, "ID_TaiSan") != "")
                    {
                        thietBi.ID_TaiSan = fg_ct.GetIntValue(i, "ID_TaiSan");
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "TenTaiSan") != "")
                    {
                        thietBi.TenTS = fg_ct.GetData(i, "TenTaiSan").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "SoThe_TaiSan") != "")
                    {
                        thietBi.SoThe = fg_ct.GetData(i, "SoThe_TaiSan").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "TenHangSX") != "")
                    {
                        thietBi.HangSX = fg_ct.GetData(i, "TenHangSX").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "NamSanXuat") != "")
                    {
                        thietBi.Nam = fg_ct.GetData(i, "NamSanXuat").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg_ct.GetDataDisplay(i, "SoMay") != "")
                    {
                        thietBi.SoMay = fg_ct.GetData(i, "SoMay").ToString();
                        thietBi.tenchinhanh = fg_ct.GetDataDisplay(i, "TenChiNhanh");
                    }
                    listThietBi.Add(thietBi);
                }
            }
            if (listThietBi.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_TheTaiSan();
            do
            {
                var listPage = listThietBi.Skip((page - 1) * 2).Take(2).ToList();
                var rpt1 = new rptQRcode_TheTaiSan_85x40();
                rpt1.listTaiSan = listPage;
                //rpt1.TenChiNhanh = fg.GetDataDisplay(fg.Row, "TenChiNhanh");
                rpt1.Run();
                if (listPage.Count != 0)
                {
                    for (int i = 0; i < rpt1.Document.Pages.Count; i++)
                    {
                        rpt.Document.Pages.Add(rpt1.Document.Pages[i]);
                    }
                }
                count = listPage.Count();
                page++;
            }
            while (count == 2);

            var view = new frmPreviewForm(rpt.Document);
            view.isInQR = true;
            view.list = listThietBi;
            view.idLanIn = fg.GetIntValue(fg.Row, "ID_LanIn");
            view.ShowDialog();
        }

        private void PreviewItemPage(int itemOfPage, object rpt1)
        {
            
        }
    }
}
