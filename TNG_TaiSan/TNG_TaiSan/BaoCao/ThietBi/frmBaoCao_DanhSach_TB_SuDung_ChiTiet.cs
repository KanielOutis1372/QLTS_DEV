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
namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_DanhSach_TB_SuDung_ChiTiet : Form
    {
        public string maChiNhanh = "";
      
        public frmBaoCao_DanhSach_TB_SuDung_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmBaoCao_DanhSach_TB_SuDung_ChiTiet_Load(object sender, EventArgs e)
        {
            Load_fg(maChiNhanh,0);
        }

        private void Load_fg(string maChiNhanh, int id)
        {
            clsViTri vitri = new clsViTri();
            int idvitri = id;
            DataTable dt = vitri.DanhSachTaiSan_TheoViTri_SD(maChiNhanh, idvitri, GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            Grouping_fg();
            //fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "VT");
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["VT"].Index, fg.Cols["VT"].Index, 1, "Nhóm: {0}");
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["VT"].Index, fg.Cols["VT"].Index, fg.Cols["STT"].Index, "{0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
            //cột tổng cộng
            fg.AddSummaryRowAuto();
        
      
        }


    }
}
