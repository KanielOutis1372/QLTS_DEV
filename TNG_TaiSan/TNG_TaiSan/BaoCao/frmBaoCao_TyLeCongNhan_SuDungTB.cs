using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using VSCM.Base.Utils;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCao_TyLeCongNhan_SuDungTB : Form
    {
        public frmBaoCao_TyLeCongNhan_SuDungTB()
        {
            InitializeComponent();
        }

        private void frmBaoCao_TyLeCongNhan_SuDungTB_Load(object sender, EventArgs e)
        {
            dtpNgay.Tag = 0;
            DateTime NgayLV = GlobalModuls.Global.NgayLV().AddDays(-1);
            if (NgayLV.DayOfWeek == DayOfWeek.Sunday) NgayLV = NgayLV.AddDays(-1);
            dtpNgay.Value = NgayLV;
            dtpNgay.Tag = 1;

            Load_cmbDonVi();
        }

        private void Load_cmbDonVi()
        {
            cmbChiNhanh.Tag = 0;
            cmbChiNhanh.AddItemSeparator = '|';
            cmbChiNhanh.ClearItems();

            var cls = new TNG_SYSDB.clsDM_CHINHANH();
            var dt = cls.SelectAll();
            dt.DefaultView.RowFilter = "TinhTrangSuDung = 1 AND TinhTrangTonTai = 1 AND ChiNhanh_Ngoai = 0 AND ChiNhanh_May = 1";
            dt.DefaultView.Sort = "STT ASC";
            dt = dt.DefaultView.ToTable();

            if (dt.Rows.Count >= 10)
            {
                cmbChiNhanh.AddItem(String.Format("{0}|{1}", "0", "Tất cả"));
            }

            foreach (DataRow Row in dt.Rows)
            {
                cmbChiNhanh.AddItem(String.Format("{0}|{1}", Row["MaChiNhanh"], Row["TenChiNhanh"]));
            }

            cmbChiNhanh.ColumnWidth = 0;
            cmbChiNhanh.SelectedIndex = -1;
            cmbChiNhanh.Tag = 1;            
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpNgay.Tag.ToString() == "0") return;
            LoadFgBC();
        }

        private void cmbChiNhanh_RowChange(object sender, EventArgs e)
        {
            if (cmbChiNhanh.Tag.ToString() == "0") return;
            cmbChiNhanh.CloseCombo();
            LoadFgBC();
        }

        private void LoadFgBC()
        {
            if (cmbChiNhanh.SelectedIndex == -1) return;

            var fg = fgBC;
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            fg.Tag = 0;
            fg.BeginUpdate();

            string MaChiNhanh = GlobalModuls.Global.GetCode(cmbChiNhanh);

            SqlConnection oConn = new SqlConnection();
            oConn.ConnectionString = GlobalModuls.Global.glbConnectToDatabase_TNG_TAISAN;
            oConn.Open();

            var cmd = new SqlCommand();
            cmd.Connection = oConn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "pr_Reports_ThongKeCongNhan_SuDungThietBi";
            cmd.Parameters.AddWithValue("@MaChiNhanh", GlobalModuls.Global.GetCode(cmbChiNhanh));
            cmd.Parameters.AddWithValue("@Ngay", DateTime.Parse(dtpNgay.Value.ToString()));

            var da = new SqlDataAdapter(cmd);
            var ds = new DataSet();
            da.Fill(ds);

            oConn.Close();
            oConn.Dispose();

            fg.SetDataSource(ds.Tables[0]);

            fg.Tree.Column = fg.Cols["TenPhongBan"].Index;
            fg.Subtotal(C1.Win.C1FlexGrid.AggregateEnum.Sum, 0, fg.Cols["TenDonVi"].Index, fg.Cols["DiLam"].Index, "{0}");
            fg.Subtotal(C1.Win.C1FlexGrid.AggregateEnum.Sum, 0, fg.Cols["TenDonVi"].Index, fg.Cols["May2"].Index, "{0}");
            fg.Subtotal(C1.Win.C1FlexGrid.AggregateEnum.Sum, 0, fg.Cols["TenDonVi"].Index, fg.Cols["May3"].Index, "{0}");
            fg.Subtotal(C1.Win.C1FlexGrid.AggregateEnum.Sum, 0, fg.Cols["TenDonVi"].Index, fg.Cols["May4"].Index, "{0}");
            fg.Subtotal(C1.Win.C1FlexGrid.AggregateEnum.Sum, 0, fg.Cols["TenDonVi"].Index, fg.Cols["Tong"].Index, "{0}");
            fg.AddSummaryRowAuto();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode)
                {
                    Decimal DiLam = fg.GetDecimalValue(i, "DiLam");
                    if (DiLam == 0) continue;
                    Decimal Tong = fg.GetDecimalValue(i, "Tong");
                    fg[i, "TyLe"] = Math.Round(Tong / DiLam, 3, MidpointRounding.AwayFromZero);

                    if (MaChiNhanh == "0" && i != fg.SummaryRow.Index) fg.Rows[i].Node.Collapsed = true;
                }
            }

            fg.EndUpdate();
            fg.Tag = 1;

            fg = fgThongKe;
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.Rows.Count = fg.Rows.Fixed;

            var csBold = fg.Styles.Add("csBold");
            csBold.Font = new Font(fg.Font.FontFamily, fg.Font.Size, FontStyle.Bold);

            var dt = ds.Tables[1];
            var r = fg.Rows.Add();
            int TongTrenChuyen = fgBC.SummaryRow["DiLam"].ConvertToInt() + fgBC.SummaryRow["May2"].ConvertToInt() +
                                 fgBC.SummaryRow["May3"].ConvertToInt() * 2 + fgBC.SummaryRow["May4"].ConvertToInt() * 3;
            r["NoiDung"] = "Tổng thiết bị may theo LĐ trên chuyền";
            r["SoLuong"] = TongTrenChuyen;

            r = fg.Rows.Add();
            r["NoiDung"] = "May mẫu";
            r["SoLuong"] = dt.Rows[0]["MayMau"];

            r = fg.Rows.Add();
            r["NoiDung"] = "Máy phòng công nghệ chế thử";
            r["SoLuong"] = dt.Rows[0]["KTC"];

            r = fg.Rows.Add();
            r["NoiDung"] = "Máy học hàng, chỉnh máy trước khi vào chuyền";
            r["SoLuong"] = dt.Rows[0]["HocHang"];

            r = fg.Rows.Add();
            r["NoiDung"] = "Phụ trợ";
            r["SoLuong"] = dt.Rows[0]["PhuTro"];

            int TongTB = TongTrenChuyen + dt.Rows[0]["MayMau"].ConvertToInt() +
                         dt.Rows[0]["KTC"].ConvertToInt() + dt.Rows[0]["HocHang"].ConvertToInt() + dt.Rows[0]["PhuTro"].ConvertToInt();
            r = fg.Rows.Add();
            r["NoiDung"] = "Tổng";
            r["SoLuong"] = TongTB;
            r.Style = csBold;
            
            r = fg.Rows.Add();
            r["NoiDung"] = "Hiện có";
            r["SoLuong"] = dt.Rows[0]["HienCo"];
            r.Style = csBold;

            r = fg.Rows.Add();
            r["NoiDung"] = "Thừa thiếu";
            r["SoLuong"] = dt.Rows[0]["HienCo"].ConvertToInt() - TongTB;
            r.Style = csBold;

            fg.EndUpdate();
            fg.Tag = 1;

            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            LoadFgBC();
        }
    }
}
