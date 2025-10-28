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
using TNG_TaiSan.Classes.KeToan;

namespace TNG_TaiSan.KeToan.KeToanTaiSan
{
    public partial class frmKeToanTaiSan : Form
    {
        private bool isShowFgFilter = false;
        private bool isCheckAll = true;
        private List<int> listIDLoaiTS;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmKeToanTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
            pnFilter.Visible = isShowFgFilter;
        }

        private void frmKeToanTaiSan_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong(); ;
            cbbChiNhanh.Properties.DataSource = dt;
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.EditValue = "";

            checkAll.CheckedChanged -= checkAll_CheckedChanged;
            var dtLoaiTS = new clsDM_LoaiTaiSan().DMKeToanTaiSan_DanhSach();
            fgFilter.SetDataSource(dtLoaiTS, true);
            checkAll.Checked = isCheckAll;
            for (int i = fgFilter.Rows.Fixed; i < fgFilter.Rows.Count; i++)
            {
                if (i == fgFilter.Rows.Count - 1)
                {
                    txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc");
                }
                else
                {
                    txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc") + "; ";
                }
            }
            checkAll.CheckedChanged += checkAll_CheckedChanged;
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 0, fg.Cols["TenDanhMuc"].Index, fg.Cols["TenDanhMuc"].Index, fg.Cols["KyHieu"].Index, "Loại: {0}");
            fg.Subtotal(AggregateEnum.Sum, 0, fg.Cols["TenDanhMuc"].Index, fg.Cols["TenDanhMuc"].Index, fg.Cols["NguyenGia"].Index, "Loại: {0}");
            fg.Subtotal(AggregateEnum.Sum, 0, fg.Cols["TenDanhMuc"].Index, fg.Cols["TenDanhMuc"].Index, fg.Cols["GiaTriConLai"].Index, "Loại: {0}");
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["TenLoai"].Index, fg.Cols["TenLoai"].Index, fg.Cols["KyHieu"].Index, "Nhóm: {0}");
            fg.Subtotal(AggregateEnum.Sum, 1, fg.Cols["TenLoai"].Index, fg.Cols["TenLoai"].Index, fg.Cols["NguyenGia"].Index, "Nhóm: {0}");
            fg.Subtotal(AggregateEnum.Sum, 1, fg.Cols["TenLoai"].Index, fg.Cols["TenLoai"].Index, fg.Cols["GiaTriConLai"].Index, "Nhóm: {0}");

            //fg.AllowMerging = AllowMergingEnum.Nodes;
            fg.Tree.Show(1);
            //cột tổng cộng
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("NguyenGia", "GiaTriConLai");
        }

        private DataTable temp;

        private void Load_fg()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var dt = new clsKeToanTaiSan().KeToanTaiSan(Convert.ToString(cbbChiNhanh.EditValue));
            temp = dt;
            fg.SetDataSource(dt, true);
            Grouping_fg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }

        private void txtLoaiTaiSan_Click(object sender, EventArgs e)
        {
            isShowFgFilter = !isShowFgFilter;
            pnFilter.Visible = isShowFgFilter;
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            txtLoaiTaiSan.Text = "";
            if (checkAll.Checked)
            {
                for (int i = fgFilter.Rows.Fixed; i < fgFilter.Rows.Count; i++)
                {
                    fgFilter[i, "isChon"] = true;
                    if (i == fgFilter.Rows.Count - 1)
                    {
                        txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc");
                    }
                    else
                    {
                        txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc") + "; ";
                    }
                }
            }
            else
            {
                for (int i = fgFilter.Rows.Fixed; i < fgFilter.Rows.Count; i++)
                {
                    fgFilter[i, "isChon"] = false;
                }
            }
            LoadFilterDanhMuc();
        }

        private void fgFilter_AfterEdit(object sender, RowColEventArgs e)
        {
            LoadFilterDanhMuc();
            
        }

        private void LoadFilterDanhMuc()
        {
            txtLoaiTaiSan.Text = "";
            listIDLoaiTS = new List<int>();
            for (int i = fgFilter.Rows.Fixed; i < fgFilter.Rows.Count; i++)
            {
                if (fgFilter.GetBoolValue(i, "isChon"))
                {
                    listIDLoaiTS.Add(fgFilter.GetIntValue(i, "ID"));

                    if (i == fgFilter.Rows.Count - 1)
                    {
                        txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc");
                    }
                    else
                    {
                        txtLoaiTaiSan.Text += fgFilter.GetDataDisplay(i, "TenDanhMuc") + "; ";
                    }
                }
            }

            DataTable filteredTable;

            if (listIDLoaiTS.Count == 0)
            {
                // Trả về DataTable rỗng với cấu trúc giống bảng gốc
                fg.ClearRows();

                return; // Hoặc gán cho biến filteredTable
            }
            else
            {
                // Tạo chuỗi điều kiện lọc
                string filterExpression = string.Join(" OR ", listIDLoaiTS.Select(id => "ID = " + id));

                // Lọc các hàng thỏa điều kiện
                DataRow[] filteredRows = temp.Select(filterExpression);

                // Tạo một DataTable mới để lưu trữ các hàng đã lọc
                filteredTable = temp.Clone(); // Tạo cấu trúc giống bảng gốc

                // Thêm các hàng đã lọc vào bảng mới
                foreach (DataRow row in filteredRows)
                {
                    filteredTable.ImportRow(row);
                }
            }
            fg.SetDataSource(filteredTable, true);
            Grouping_fg();
        }

        private void frmKeToanTaiSan_Deactivate(object sender, EventArgs e)
        {
            pnFilter.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnFilter.Visible = false;
        }

    }
}
