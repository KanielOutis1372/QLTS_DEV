using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmLuaChonTaiSan : Form
    {
        public string sMaChiNhanh;
        public int iID_LoaiPhieuNhap;
        private int iID_TrangThaiTaiSan = 0;
        public DataTable dtChon = new DataTable();
        public List<int> lstIDTS = new List<int>();
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmLuaChonTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenMay);
            m_oFilter.AddFilterControl(txtSoThe);
            m_oFilter.AddFilterControl(txtKyHieu);
        }

        private void frmLuaChonTaiSan_Load(object sender, EventArgs e)
        {

            /// define dtChon
            /// 
            dtChon.Columns.Add("ID_TaiSan", typeof(int));
            dtChon.Columns.Add("ID_ChungLoaiTS", typeof(int));
            dtChon.Columns.Add("SoThe_TaiSan", typeof(string));
            dtChon.Columns.Add("TenTaiSan", typeof(string));
            dtChon.Columns.Add("TenMay", typeof(string));
            dtChon.Columns.Add("KyHieu", typeof(string));
            dtChon.Columns.Add("TenHangSX", typeof(string));
            dtChon.Columns.Add("DonViTinh", typeof(string));
            dtChon.Columns.Add("SoMay", typeof(string));
            dtChon.Columns.Add("ID_TinhTrang", typeof(int));
            dtChon.Columns.Add("GhiChu", typeof(string));

            switch(iID_LoaiPhieuNhap) {
                case 43: /// Đơn vị ngoài hoàn trả thiết bị
                         /// Load danh sách tài sản trạng thái cho mượn
                    iID_TrangThaiTaiSan = 337;
                    break;
                case 309: /// Nhập MMTB sau sửa chữa
                          /// Load danh sách tài sản trạng thái đang sửa chữa
                    iID_TrangThaiTaiSan = 389;
                    break;
                case 319: /// Nhập MMTB sau bảo hành
                          /// Load danh sách tài sản trạng thái đang bảo hành
                    iID_TrangThaiTaiSan = 390;
                    break;
                case 388: /// Nhập lại MMTB sau sản xuất
                          /// Load danh sách tài sản đang sử dụng
                    iID_TrangThaiTaiSan = 116;
                    break;
            }
            Load_fg();
        }

        private void Load_fg()
        {
            var dt = new clsTaiSan().TaiSan_DanhSach_ByTrangThai(sMaChiNhanh, iID_TrangThaiTaiSan);
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.AddSummaryRowAuto();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                
                foreach(var item in lstIDTS) 
                {
                    if (item == fg.GetIntValue(i, "ID_TaiSan"))
                    {
                        fg.SetData(i, "Chon", true);
                        int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                        string sSoThe_TaiSan = fg.GetDataDisplay(i, "SoThe_TaiSan");
                        string sTenTaiSan = fg.GetDataDisplay(i, "TenTaiSan");
                        string sTenMay = fg.GetDataDisplay(i, "TenMay");
                        string sTenHangSX = fg.GetDataDisplay(i, "TenHangSX");
                        string sKyHieu = fg.GetDataDisplay(i, "KyHieu");
                        string sDVT = fg.GetDataDisplay(i, "DonViTinh");
                        string sSoMay = fg.GetDataDisplay(i, "SoMay");
                        int iID_TrangThai = fg.GetIntValue(i, "iddmTinhTrang");
                        dtChon.Rows.Add(iID_TaiSan, iID_ChungLoaiTS, sSoThe_TaiSan, sTenTaiSan, sTenMay, sKyHieu, sTenHangSX, sDVT, sSoMay, iID_TrangThai, "");
                        break;
                    }
                }
            }
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void XuLyChon(RowColEventArgs e)
        {
            int iID_TaiSan = fg.GetIntValue(e.Row, "ID_TaiSan");
            if (fg.GetBoolValue(e.Row, "Chon") == true)
            {
                int iID_ChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
                string sSoThe_TaiSan = fg.GetDataDisplay(e.Row, "SoThe_TaiSan");
                string sTenTaiSan = fg.GetDataDisplay(e.Row, "TenTaiSan");
                string sTenMay = fg.GetDataDisplay(e.Row, "TenMay");
                string sTenHangSX = fg.GetDataDisplay(e.Row, "TenHangSX");
                string sKyHieu = fg.GetDataDisplay(e.Row, "KyHieu");
                string sDVT = fg.GetDataDisplay(e.Row, "DonViTinh");
                string sSoMay = fg.GetDataDisplay(e.Row, "SoMay");
                int iID_TrangThai = fg.GetIntValue(e.Row, "iddmTinhTrang");
                dtChon.Rows.Add(iID_TaiSan, iID_ChungLoaiTS, sSoThe_TaiSan, sTenTaiSan, sTenMay, sKyHieu, sTenHangSX, sDVT, sSoMay, iID_TrangThai, "");
            }
            else
            {
                var rowsToDelete = dtChon.AsEnumerable()
                                 .Where(row => row.Field<int>("ID_TaiSan") == iID_TaiSan)
                                 .ToList();

                foreach (var row in rowsToDelete)
                {
                    dtChon.Rows.Remove(row); // Xóa hẳn khỏi DataTable
                }
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            XuLyChon(e);
        }
    }
}
