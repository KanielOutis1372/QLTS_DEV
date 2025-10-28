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

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class frmLapKeHoach_InQRCode_DSTaiSan : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public int idLanIn = 0;
        public frmLapKeHoach_InQRCode_DSTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTenTaiSan);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter.AddFilterControl(txtSoThe);
            fg.AutoSizeRow(0);

            fg.SetCellCheck(0, fg.Cols["Chon"].Index, CheckEnum.Unchecked);
        }
        private void frmLapKeHoach_InQRCode_DSTaiSan_Load(object sender, EventArgs e)
        {
            LoadDanhSachTaiSan();
        }
        private void LoadDanhSachTaiSan()
        {
            var cls = new clsTaiSan();
            DataTable dt = cls.TaiSanInQRCode(0, "", 0, GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            bool isFilter = false;
            try
            {
                clsTaiSan cls = new clsTaiSan();
                bool DaIn = false;
                bool DaQuet = false;

                // Kiểm tra xem có bộ lọc nào đang được áp dụng không
                isFilter = IsFlexGridFiltered();

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    //if (fg.GetBoolValue(i, "Chon") == true)
                    //{
                    //    int idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                    //    if (fg.Rows[i].Visible)
                    //    {
                    //        cls.InQRCode_Them(idLanIn, idTaiSan, DaIn, DaQuet);
                    //    }
                    //}

                    // Nếu không dùng bộ lọc hoặc hàng đang hiển thị (visible)
                    if (!isFilter || (isFilter && fg.Rows[i].Visible))
                    {
                        if (fg.GetBoolValue(i, "Chon") == true)
                        {
                            int idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                            cls.InQRCode_Them(idLanIn, idTaiSan, DaIn, DaQuet);
                        }
                    }
                }
                new Alert().ShowSuccess("Lưu thành công!!!");
            }
            catch
            {
                new Alert().ShowWarning("Lưu thất bại!!!");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool IsFlexGridFiltered()
        {
            // Kiểm tra xem FlexGrid có bất kỳ bộ lọc nào đang được áp dụng không
            foreach (Column column in fg.Cols)
            {
                if (column.Filter != null && column.Filter.IsActive)
                {
                    return true;
                }
            }
            return false;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSachTaiSan();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (e.Row == 0 && e.Col == fg.Cols["Chon"].Index)
            {
                ChangeState(fg.GetCellCheck(e.Row, fg.Cols["Chon"].Index));
            }
        }
        private void ChangeState(CheckEnum state)
        {
            for (int row = fg.Rows.Fixed; row < fg.Rows.Count; row++)
            {
                if (row != 1) 
                    fg.SetCellCheck(row, fg.Cols["Chon"].Index, state);
            }
        }
        
    }
}
