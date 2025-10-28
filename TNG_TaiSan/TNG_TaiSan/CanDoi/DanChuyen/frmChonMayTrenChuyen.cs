using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.CanDoi;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.CanDoi.DanChuyen
{
    public partial class frmChonMayTrenChuyen : Form
    {
        public int iID_DanChuyen, iID_NhomTaiSan, iSL_NhuCau, iSL_DaDC, typeForm, iID_ViTri;
        public bool isEdit = false;
        public string sTenNhomTaiSan = "";
        public frmChonMayTrenChuyen()
        {
            InitializeComponent();
        }

        private void frmChonMayTrenChuyen_Load(object sender, EventArgs e)
        {
            lblTenNhomTaiSan.Text = sTenNhomTaiSan;
            lblSL_ConThieu.Text = iSL_NhuCau.ToString();
            lblSL_DaDC.Text = iSL_DaDC.ToString();

            XuLyHienThiColor();

            DataTable dt = new DataTable();
            switch (typeForm) {
                case 1: // chọn MMTB thuộc nhu cầu
                    dt = new clsMaHang().DanChuyen_LuaChonTrenChuyen(iID_DanChuyen, iID_NhomTaiSan);
                    break;
                case 2: // bỏ MMTB không thuộc nhu cầu
                    dt = new clsMaHang().DanChuyen_ThietBi_DanhSachTBiThua(iID_DanChuyen);
                    btnPickAll.Visible = true;
                    break;
                default: break;
            }
            
            fg.SetDataSource(dt, true);

            for (int i = 1; i < fg.Rows.Count; i++)
            {
                if (i == 1) continue;
                int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                DataRow[] matchingRows = dt.Select("ID_TaiSan = " + iID_TaiSan + " AND isChon = 1");
                if (matchingRows.Length > 0)
                {
                    fg.SetCellCheck(i, fg.Cols["isChon"].Index, CheckEnum.Checked);
                }
                else
                {
                    fg.SetCellCheck(i, fg.Cols["isChon"].Index, CheckEnum.Unchecked);
                }
            }
            fg.AddSummaryRowAuto();
        }

        private void XuLyHienThiColor()
        {
            if (iSL_NhuCau < iSL_DaDC) { 
                lblSL_DaDC.ForeColor = Color.Gray;
                lblTrangThai.Text = "( Đang thừa!!! )";
                lblTrangThai.ForeColor = Color.Gray;
            }
            else if (iSL_NhuCau == iSL_DaDC) { 
                lblSL_DaDC.ForeColor = Color.LimeGreen;
                lblTrangThai.Text = "( Đã đủ!!! )";
                lblTrangThai.ForeColor = Color.LimeGreen;
            }
            else { 
                lblSL_DaDC.ForeColor = Color.Red;
                lblTrangThai.Text = "( Thiếu!! Chọn thêm tài sản! )";
                lblTrangThai.ForeColor = Color.Red;
            }
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (fg.Cols[e.Col].Name == "isChon" )
            {
                int iID_TaiSan = fg.GetIntValue(e.Row, "ID_TaiSan");
                if (fg.GetBoolValue(e.Row, "isChon")) {
                    new clsMaHang().DanChuyen_ThietBi_InsertTaiSan(iID_DanChuyen, iID_TaiSan);
                } else {
                    new clsMaHang().DanChuyen_ThietBi_Xoa(iID_DanChuyen, iID_TaiSan);
                    if (typeForm == 2) LoadFg();
                }
            }
            if (typeForm == 1)
            {
                iSL_DaDC = CountCheckedRows(fg, "isChon");
                lblSL_DaDC.Text = iSL_DaDC.ToString();
                XuLyHienThiColor();
            }
            isEdit = true;
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private int CountCheckedRows(C1FlexGrid fg, string columnName)
        {
            int checkedCount = 0;
            int columnIndex = fg.Cols[columnName].Index;

            for (int i = 1; i < fg.Rows.Count; i++)
            {
                // Check if the checkbox is checked
                if (fg.GetCellCheck(i, columnIndex) == CheckEnum.Checked)
                {
                    checkedCount++;
                }
            }

            return checkedCount;
        }

        private void LoadFg()
        {
            var dt = new clsMaHang().DanChuyen_ThietBi_DanhSachTBiThua(iID_DanChuyen);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();

            for (int i = 1; i < fg.Rows.Count; i++)
            {
                if (i == 1) continue;
                int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                DataRow[] matchingRows = dt.Select("ID_TaiSan = " + iID_TaiSan + " AND isChon = 1");
                if (matchingRows.Length > 0)
                {
                    fg.SetCellCheck(i, fg.Cols["isChon"].Index, CheckEnum.Checked);
                }
                else
                {
                    fg.SetCellCheck(i, fg.Cols["isChon"].Index, CheckEnum.Unchecked);
                }
            }
        }

        private void btnPickAll_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (i == 1) continue;
                int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                new clsMaHang().DanChuyen_ThietBi_Xoa(iID_DanChuyen, iID_TaiSan);
            }
            LoadFg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
    }
}

