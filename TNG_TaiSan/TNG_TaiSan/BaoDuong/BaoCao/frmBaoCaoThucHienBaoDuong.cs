using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmBaoCaoThucHienBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public frmBaoCaoThucHienBaoDuong()
        {
            InitializeComponent();
            fg_chitiet.AutoSizeRow(0);
            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_chitiet);
            m_oFilter2.AddFilterControl(txtTenTS);
            m_oFilter2.AddFilterControl(txtSoMay);
        }

        private void frmBaoCaoThucHienBaoDuong_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.Tag = 0;
            // tu ngay den ngay
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;

            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }

        #region danh sach
        private void Load_DanhSach() {
            if (cbbChiNhanh.Tag.ToString() == "1")
            {
                clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
                DataTable dt = baocao.DanhSach(Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value), Convert.ToString(cbbChiNhanh.EditValue), GlobalModuls.Global.glbUName);
                fg_DanhSach.SetDataSource(dt, true);
            }
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void fg_DanhSach_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DanhSach_DoubleClick(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            BaoDuong.BaoCao.frmBaoCaoThucHienBaoDuong_CapNhat frm = new BaoCao.frmBaoCaoThucHienBaoDuong_CapNhat();
            frm.idbaocao = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            frm.ShowDialog();
        }
        #endregion

        #region chi tiet
        private void fg_chitiet_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            //e.Cancel = true;
        }

        private void Load_ChiTiet(){
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = baocao.ChiTiet(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            fg_chitiet.SetDataSource(dt, true);
            fg_chitiet.AddSummaryRowAuto();
        }

        #endregion

        #region button

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
            Functions.Fg_ClearAll(fg_chitiet);
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            BaoDuong.BaoCao.frmBaoCaoThucHienBaoDuong_Them frm = new BaoCao.frmBaoCaoThucHienBaoDuong_Them();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSach();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Hãy chọn báo cáo bạn muốn cập nhật!!!");
                return;
            }
            BaoDuong.BaoCao.frmBaoCaoThucHienBaoDuong_CapNhat frm = new BaoCao.frmBaoCaoThucHienBaoDuong_CapNhat();
            frm.idbaocao = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSach();
            }
        }

        #endregion

        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            Load_ChiTiet();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Hãy chọn báo cáo bạn muốn xoá!!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoa??","Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
                baocao.iID = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
                baocao.Delete();
                Load_DanhSach();
                Functions.Fg_ClearAll(fg_chitiet);
                new Alert().ShowSuccess("Xoá thành công");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < fg_DanhSach.Rows.Fixed || fg_chitiet.Rows.Count <= fg_chitiet.Rows.Fixed)
            {
                MessageBox.Show("Không có dữ liệu cần in.");
                return;
            }
            //else
            //{
            rptBaoDuong_ThucHien rpt = new rptBaoDuong_ThucHien(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            //}
        }

        private void fg_chitiet_ValidateEdit(object sender, C1.Win.C1FlexGrid.ValidateEditEventArgs e)
        {
            clsBD_LichBaoDuong baoduong = new clsBD_LichBaoDuong();
            if (fg_chitiet.Cols[e.Col].Name == "DanhGia")
            {
                //if (fg_chitiet.GetBoolValue(e.Row, "DanhGia") == true)
                //{
                    var id = fg_chitiet.GetIntValue(e.Row, "ID");
                    var danhgia = fg_chitiet.GetBoolValue(e.Row, "DanhGia");
                    baoduong.UpdateDanhGia_v2(id, danhgia);
                    new Alert().ShowSuccess("Đã đánh giá");
                //}
                
            }
        }

        private void btnDanhGia_Click(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong baoduong = new clsBD_LichBaoDuong();
            for (int i = fg_chitiet.Rows.Fixed; i < fg_chitiet.Rows.Count; i++)
            {
                fg_chitiet[i, "DanhGia"] = true;
                if (fg_chitiet.GetBoolValue(i,"DanhGia") == true)
                {
                    var id = fg_chitiet.GetIntValue(i, "ID");
                    var danhgia = fg_chitiet.GetBoolValue(i, "DanhGia");
                    baoduong.UpdateDanhGia_v2(id, danhgia);
                }
            }
            new Alert().ShowSuccess("Đã đánh giá");
        }

        private void fg_chitiet_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            clsBD_LichBaoDuong baoduong = new clsBD_LichBaoDuong();
            if (fg_chitiet.Cols[e.Col].Name == "DanhGia")
            {
                    var id = fg_chitiet.GetIntValue(e.Row, "ID");
                    var danhgia = fg_chitiet.GetBoolValue(e.Row, "DanhGia");
                    baoduong.UpdateDanhGia_v2(id, danhgia);
            }
        }

        
    }
}
