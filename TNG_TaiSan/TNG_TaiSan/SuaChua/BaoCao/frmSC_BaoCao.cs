using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.SuaChua.BaoCao
{
    public partial class frmSC_BaoCao : Form
    {
        DataTable dtCN = new DataTable();
        DataTable dtBP = new DataTable();
        public frmSC_BaoCao()
        {
            InitializeComponent();
            fg_thuchien.AutoSizeRow(0);
            fg_ViTri.AutoSizeRow(0);
        }

        private void frmSC_BaoCao_Load(object sender, EventArgs e)
        {
            //Từ ngày
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;    

            fg.AllowEditing = false;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;

        }
        private void LoadData()
        {
            if (dtpTuNgay.Value != null && dtpDenNgay != null)
            {
                clsBaoCaoSuaChua cls = new clsBaoCaoSuaChua();
                DataTable dt = cls.DSYeuCau_TheoThoiGian((DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value);
                fg.SetDataSource(dt, true);

                //if((DateTime)dtpDenNgay.EditValue > ((DateTime)GlobalModuls.Global.NgayLV))
                //DataTable dtSoNgayLV = cls.SoNgay_LamViec((DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value);
                //int SoNgayLV = Convert.ToInt32(dtSoNgayLV.Rows[0]["SoNgay_LamViec"]);

                //int TongSLYeuCau = 0;
                //for (int i = 1; i < fg.Rows.Count; i++)
                //{
                //    TongSLYeuCau += Convert.ToInt32(fg.Rows[i]["TongSL"]);
                //}
                //for (int i = 1; i < fg.Rows.Count; i++)
                //{
                //    if (!fg.Rows[i].IsNode)
                //    {
                //        fg.Rows[i]["TiLeHoanThanh"] =
                //            Convert.ToDouble(Convert.ToDouble(fg.Rows[i]["SLDaSua"]) * 100 /
                //            (Convert.ToInt32(fg.Rows[i]["TongSL"]) - Convert.ToInt32(fg.Rows[i]["SLDaHuy"])));
                //        fg.Rows[i]["ThoiGianTB"] = Convert.ToDouble(fg.Rows[i]["TongThoiGian"]) / SoNgayLV;
                //    }
                //}

                fg.Tree.Column = fg.Cols["TenChiNhanh"].Index;
                fg.Tree.Style = TreeStyleFlags.SimpleLeaf;

                //Lấy danh sách các cột kiểu int hoặc decimal
                List<string> cols = new List<string>();
                for (int i = 0; i < fg.Cols.Count; i++)
                {
                    //bỏ qua cột ẩn
                    //if (fg_ChiTiet.Cols[i].Visible == false) continue;
                    if (fg.Cols[i].DataType == typeof(int) ||
                    fg.Cols[i].DataType == typeof(decimal) ||
                    fg.Cols[i].DataType == typeof(double))
                        cols.Add(fg.Cols[i].Name);
                }
                //thêm dòng tổng cho tất cả các cột trên
                foreach (string col in cols)
                {
                    fg.Subtotal(AggregateEnum.Sum, 0, -1, fg.Cols[col].Index, "Tổng");
                }
                fg.Subtotal(AggregateEnum.Average, 0, -1, fg.Cols["TiLeHoanThanh"].Index, "Tổng");
                fg.AutoSizeRows();

            }
            else
            {
                MessageBox.Show("Hãy chọn thời gian muốn xem", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadData();
            Load_fg_thuchien();
            Load_fg_ViTri();
            Load_fg_PhuTung();
        }

        private void Load_fg_PhuTung()
        {
            DataTable dt = new clsBaoCaoSuaChua().SC_BaoCaoCapPhatPT(Convert.ToString(cbbChiNhanh.EditValue), (DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value);
            fg_PhuTung.SetDataSource(dt, true);
            fg_PhuTung.AddSummaryRowAuto();
            fg_PhuTung.FlexGrid_RemoveZero("SoLuong", "SoLuong");
        }

        private void btnXemInBC_Click(object sender, EventArgs e)
        {

        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                return;
            }
            try
            {
                var frm = new frmSC_BaoCao_ChiTiet(
                    fg.GetDataDisplay(fg.Row, "MaChiNhanh").ToString(),
                    Convert.ToDateTime(dtpTuNgay.Value),
                    Convert.ToDateTime(dtpDenNgay.Value));
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Row < fg.Rows.Fixed)
            //{
            //    return;
            //}
            //try
            //{
            //    var frm = new frmSC_BaoCao_ChiTiet(
            //        fg.GetDataDisplay(fg.Row, "MaChiNhanh").ToString(),
            //        Convert.ToDateTime(dtpTuNgay.Value),
            //        Convert.ToDateTime(dtpDenNgay.Value));
            //    frm.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("" + ex.ToString(), "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void dtpTuNgay_EditValueChanged(object sender, EventArgs e)
        {
            LoadData();
            Load_fg_thuchien();
        }

        private void dtpDenNgay_EditValueChanged(object sender, EventArgs e)
        {
            LoadData();
            Load_fg_thuchien();
        }

        private void Load_fg_thuchien() {
            clsBaoCaoSuaChua cls = new clsBaoCaoSuaChua();
            DataTable dt = cls.BaoCaoThucHienSuaChua(Convert.ToString(cbbChiNhanh.EditValue), (DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value);
            fg_thuchien.SetDataSource(dt, true);

            fg_thuchien.AddSummaryRowAuto();

            fg_thuchien.FlexGrid_RemoveZero("SL_QuanLy", "SL_ConLai");
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_thuchien();
            Load_fg_ViTri();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
            Load_fg_thuchien();
            Load_fg_ViTri();
            Load_fg_PhuTung();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
            Load_fg_thuchien();
            Load_fg_ViTri();
            Load_fg_PhuTung();
        }

        private void Load_fg_ViTri() {
            clsBaoCaoSuaChua cls = new clsBaoCaoSuaChua();
            DataTable dt = cls.BaoCaoChiTietTheoToMay(Convert.ToString(cbbChiNhanh.EditValue), (DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value);
            fg_ViTri.SetDataSource(dt, true);
            fg_ViTri.FlexGrid_RemoveZero("SL_CanSC", "SL_ConLai");
            fg_ViTri.FlexGrid_AddGrandAndSubTotalRow("TenViTri", "NhanVien", 2);
        }

        private void fg_thuchien_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_thuchien.Row < 0)
            //{
            //    return;
            //}
            //frmSC_BaoCao_ChiTietMay frm = new frmSC_BaoCao_ChiTietMay();
            //frm.Machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            //frm.idChungLoaiTS = fg_thuchien.GetIntValue(fg_thuchien.Row, "ID_ChungLoaiTS");
            //frm.tuNgay = Convert.ToDateTime(dtpTuNgay.Value);
            //frm.denNgay = Convert.ToDateTime(dtpDenNgay.Value);
            //frm.ShowDialog();
        }
    }
}