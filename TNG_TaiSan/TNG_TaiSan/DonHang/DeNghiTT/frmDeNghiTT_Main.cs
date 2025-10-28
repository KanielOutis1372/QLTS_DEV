using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DonHang.DeNghiTT
{
    public partial class frmDeNghiTT_Main : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDeNghiTT_Main()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_DanhSach);
            m_oFilter.AddFilterControl(cbbTrangThai);
            m_oFilter.AddFilterControl(txtSoDeNghi);
            fg_DanhSach.AutoSizeRow(0);
            fg_chitiet.AutoSizeRow(0);
        }

        private void frmDeNghiTT_Main_Load(object sender, EventArgs e)
        {
            // chi nhanh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";

            //nha cung cap
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            DataTable dtNCC = ncc.DanhSach();
            DataRow newRowNCC = dtNCC.NewRow();
            newRowNCC[0] = 0;
            newRowNCC[1] = "Tất cả";
            dtNCC.Rows.InsertAt(newRowNCC, 0);
            cbbNhaCungCap.Properties.DataSource = dtNCC ;
            cbbNhaCungCap.EditValue = 0;

            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;  
            
        }

        #region Danh Sach
        private void Load_DanhSach() {
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            DataTable dt = denghi.DanhSachDeNghi(Convert.ToString(cbbChiNhanh.EditValue), GlobalModuls.Global.glbUName, Convert.ToInt32(cbbNhaCungCap.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg_DanhSach.SetDataSource(dt, true);
            fg_DanhSach.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_DanhSach.ApplyFilters();
            fg_DanhSach.AddSummaryRowAuto();
            //Load_TrinhDuyet();
        }
        #endregion

        #region chi tiet

        private void Load_ChiTiet() {
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            DataTable dt = denghi.ChiTietDeNghi(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            fg_chitiet.SetDataSource(dt, true);
            fg_chitiet.AddSummaryRowAuto();
        }

        #endregion

        #region button
        private void btnThem_Click(object sender, EventArgs e)
        {
            frmDeNghiTT_Them frm = new frmDeNghiTT_Them();
            frm.ShowDialog();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Mời chọn đề nghị!!!");
                return;
            }
            frmDeNghiTT_Sua frm = new frmDeNghiTT_Sua();
            frm.idDN = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSach();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Mời chọn đề nghị thanh toán cần xoá!!!");
                return;
            }
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DataTable dt = denghi.Update_TonTai(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"), false);
                Load_DanhSach();
                Functions.Fg_ClearAll(fg_chitiet);
                new Alert().ShowSuccess("Xoá thành công");
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
            Functions.Fg_ClearAll(fg_chitiet);
        }
        #endregion

        #region Set up
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void cbbNhaCungCap_EditValueChanged(object sender, EventArgs e)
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

        private void fg_DanhSach_Click(object sender, EventArgs e)
        {
            Load_TrinhDuyet();
            Load_ChiTiet();
        }

        private void fg_DanhSach_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_chitiet_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }


        #endregion

        #region Trinh duyet
        private void Load_TrinhDuyet()
        {
            
            if (fg_DanhSach.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            int idPhieuNhap = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            ucPheDuyet1.tenBangThongTin = "DeNghiThanhToan";
            ucPheDuyet1.idThongTin = idPhieuNhap.ToString();
            ucPheDuyet1.LoadView();
            LoadButton(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "iddmTrangThai"));
        }

        private void LoadButton(int iddmTrangThai)
        {
            int iID_DDH = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            var cls = new clsDNTT_DeNghiThanhToan();
            cls.iID = iID_DDH;
            cls.SelectOne();
            var nguoiTao = cls.sNhanVienLap;
            //nguoi khac hoac da co nguoi duyet
            if (ucPheDuyet1.thuTuDaDuyet > 0
                || GlobalModuls.Global.glbUName != nguoiTao
                || iddmTrangThai > 178 && iddmTrangThai < 181)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va chua trinh duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 178)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va da trinh duyet va chua ai duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 179)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            }
        
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 179);
            LoadButton(179);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 178);
            LoadButton(178);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 180);
                LoadButton(180);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 187);
                LoadButton(187);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(id, 181);
                LoadButton(181);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 178);
            LoadButton(178);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 181);
            LoadButton(181);

        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsDNTT_DeNghiThanhToan cls = new clsDNTT_DeNghiThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 178);
            LoadButton(178);
        }

        #endregion

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Mời chọn đề nghị thanh toán!!!");
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            rptPhuTung_DeNghiThanhToan rpt = new rptPhuTung_DeNghiThanhToan(id);
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }
    }
}
