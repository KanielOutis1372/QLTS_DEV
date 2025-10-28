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

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBCKetQua_DieuChuyen_CDKHTang : Form
    {
        public DateTime tungay, denngay;
        public string machinhanh;
        public frmBCKetQua_DieuChuyen_CDKHTang()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmBCKetQua_DieuChuyen_CDKHTang_Load(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void Load_DanhSach() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCao_KQ_DieuChuyen_CanDoiKHTANG(tungay, denngay, machinhanh);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void Load_fgChiTiet()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = new DataTable();


            if (fg.GetIntValue(fg.Row, "iddmLoaiPhieuNhap") == 41) // loại phiếu thuê
            {
                dt = kho.PhieuNhapThue_ChiTiet(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
            }
            else
            {
                dt = kho.Select_WID_PhieuNhap(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
            }
            fg_ChiTiet.SetDataSource(dt, true);
            Grouping_fg();
        }

        private void Load_fg_TheTS()
        {
            Functions.Fg_ClearAll(fg_TheTS);
            if (fg.GetIntValue(fg.Row, "ID_LoaiTaiSan") == 3 || fg.GetIntValue(fg.Row, "ID_LoaiTaiSan") == 10)
            {
                DataTable dtTheTS = new DataTable();
                clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
                DataTable dtChiTiet = kho.Select_WID_PhieuNhap(fg.GetIntValue(fg.Row, "ID_PhieuNhap"));
                foreach (DataRow dr in dtChiTiet.Rows)
                {
                    clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
                    DataTable dt = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                    if (dt.Rows.Count > 0)
                        dtTheTS.Merge(dt);
                }
                if (dtTheTS.Rows.Count > 0)
                {
                    fg_TheTS.SetDataSource(dtTheTS, true);
                    //fg_TheTS.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
                }
            }
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");

            //Lấy danh sách các cột kiểu int hoặc decimal
            List<string> cols = new List<string>();
            for (int i = 0; i < fg_ChiTiet.Cols.Count; i++)
            {
                //bỏ qua cột ẩn
                //if (fg_ChiTiet.Cols[i].Visible == false) continue;
                if (fg_ChiTiet.Cols[i].DataType == typeof(int) ||
                    fg_ChiTiet.Cols[i].DataType == typeof(decimal))
                    cols.Add(fg_ChiTiet.Cols[i].Name);
            }
            //thêm dòng tổng cho tất cả các cột trên
            foreach (string col in cols)
            {
                fg_ChiTiet.Subtotal(AggregateEnum.Sum, 0, -1, fg_ChiTiet.Cols[col].Index, "Tổng:");
            }

            CellStyle cs;
            cs = fg_ChiTiet.Styles[CellStyleEnum.Subtotal0];
            cs.BackColor = Color.Blue;
            cs.ForeColor = Color.White;
            cs.Font = new Font(Font, FontStyle.Bold);

            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fgChiTiet();
            Load_fg_TheTS();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
            Functions.Fg_ClearAll(fg_ChiTiet);
        }
    }
}
