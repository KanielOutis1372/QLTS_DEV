using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.SuaChua.BaoCao
{
    public partial class frmSC_BaoCao_ChiTiet : Form
    {
        string sMaChiNhanh;
        DateTime daTuNgay, daDenNgay;
        public frmSC_BaoCao_ChiTiet(string _MaChiNhanh, DateTime TuNgay, DateTime DenNgay)
        {
            InitializeComponent();
            sMaChiNhanh = _MaChiNhanh;
            daTuNgay = TuNgay;
            daDenNgay = DenNgay;
            var cls = new clsHeThong_Append();
            DataTable cn = cls.Select_WMaChiNhanh(sMaChiNhanh);
            this.Text = "Chi tiết - Báo cáo sửa chữa - Chi nhánh " + cn.Rows[0]["TenChiNhanh"].ToString();
            fg.AllowEditing = false;
            fg_NoiDung.AllowEditing = false;
        }

        private void frmSC_BaoCao_ChiTiet_Load(object sender, EventArgs e)
        {
            dtpTuNgay.EditValue = daTuNgay;
            dtpDenNgay.EditValue = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;
            LoadData();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnXemIn_Click(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            if (dtpTuNgay.EditValue != null && dtpDenNgay != null)
            {
                try
                {
                    clsBaoCaoSuaChua cls = new clsBaoCaoSuaChua();
                    DataTable dt = cls.ChiTiet_BaoCaoCS_TheoThoiGian(daTuNgay, daDenNgay, sMaChiNhanh, GlobalModuls.Global.glbUName);
                    fg.SetDataSource(dt, true);
                    fg.AutoSizeRows();
                    Grouping_fg();
                    fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                return;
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
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["ViTri"].Index, fg.Cols["ViTri"].Index, fg.Cols["STT"].Index, "{0}");
            //fg.Subtotal(AggregateEnum.Sum, 1, fg.Cols["SoPhutSua"].Index, fg.Cols["SoPhutSua"].Index, 0, "{0}");
            fg.AutoSizeRows();
            //fg.AllowMerging = AllowMergingEnum.Nodes;
            
        }

        private void fg_Click(object sender, EventArgs e)
        {
            try
            {
                Load_fg_noidung();
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Load_fg_noidung()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsSC_NoiDung_SC_Append noidung = new clsSC_NoiDung_SC_Append();
            DataTable dt = noidung.SelectAll_By_idYC(fg.GetIntValue(fg.Row, "ID"));
            fg_NoiDung.SetDataSource(dt, true);
            fg_NoiDung.AutoSizeRows();

            clsSC_YeuCau yc = new clsSC_YeuCau();
            yc.lID = fg.GetIntValue(fg.Row, "ID");
            DataTable dtyc = yc.SelectOne();
            txtGhiChu.Text = dtyc.Rows[0]["TH_GhiChu"].ToString();
            txtMoTaLoi.Text = dtyc.Rows[0]["MoTaLoi"].ToString();
        }
    }
}
