using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmLuaChonChaoGia : Form
    {
        public int iDGoiThau = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmLuaChonChaoGia()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            
        }

        private void frmLuaChonChaoGia_Load(object sender, EventArgs e)
        {
            clsDT_GoiThau goiThau = new clsDT_GoiThau();
            goiThau.iID = iDGoiThau;
            DataTable dt = goiThau.SelectOne();
            this.Text += "Lựa chọn chào giá gói thầu:  " + dt.Rows[0]["TenGoiThau"].ToString();
            Load_fg();
            Grouping_fg();
        }

        private void Load_fg()
        {
            clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
            DataTable dtChaogia = hoSo.LuaChonChaoGia(iDGoiThau);
            fg.SetDataSource(dtChaogia, true);
            m_oFilter.SetDataSource(dtChaogia);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.AutoSizeRows();
            CellStyle cs0 = fg.Styles.Add("isMin");
            cs0.BackColor = Color.LightGreen;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"isMin") == true)
                {
                    var col = fg.GetCellRange(i, fg.Cols["isChon"].Index, i, fg.Cols["isChon"].Index);
                    col.Style = cs0;
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDT_ChaoGia chaoGia = new clsDT_ChaoGia();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                chaoGia.lID = Convert.ToInt64(fg.GetData(i, "idChaoGia"));
                if (chaoGia.lID > 0)
                {
                    chaoGia.bIsChon = fg.GetBoolValue(i, "isChon");
                    chaoGia.Update_WbisChon();
                }
            }
            new Alert().ShowSuccess("Lưu thành công");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuaChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "isMin") == true & Convert.ToDouble( fg.GetData(i, "DonGia")) != 0)
                {
                    fg[i, "isChon"] = true;
                }
            }
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenDayDu"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenTaiSan"].Index, fg.Cols["TenTaiSan"].Index, 1, "Chủng loại : {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "isMin") == true )
                {
                    fg[i, "isChon"] = false;
                }
            }
        }   
    }
}
