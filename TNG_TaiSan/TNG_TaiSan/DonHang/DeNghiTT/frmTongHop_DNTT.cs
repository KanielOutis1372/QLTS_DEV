using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.DonHang.DeNghiTT
{
    public partial class frmTongHop_DNTT : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmTongHop_DNTT()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_DanhSach);
            m_oFilter.AddFilterControl(cbbTrangThai);
            m_oFilter.AddFilterControl(txtTen);

            fg_chitiet.AutoSizeRow(0);
        }

        private void frmTongHop_DNTT_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;  
            
        }

        #region Load_DL
        private void Load_DanhSach() {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            DataTable dt = thanhtoan.DanhSachDotThanhToan(Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg_DanhSach.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_DanhSach.ApplyFilters();
            fg_DanhSach.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
        }

        private void Load_ChiTiet() {
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            DataTable dt = thanhtoan.ChiTiet(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"));
            fg_chitiet.SetDataSource(dt, true);
        }
        #endregion

        #region setup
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
            Load_ChiTiet();
            Load_TrinhDuyet();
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

        #region button

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmTongHop_DNTT_Them frm = new frmTongHop_DNTT_Them();
            frm.ShowDialog();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_DanhSach.Row < 0)
            {
                MessageBox.Show("Chọn đề nghị muốn cập nhật");
                return;
            }
            frmTongHopDNTT_Sua frm = new frmTongHopDNTT_Sua();
            frm.id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSach();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                thanhtoan.UpdateTonTai(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID"), false);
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
            ucPheDuyet1.tenBangThongTin = "TongHop_DNTT";
            ucPheDuyet1.idThongTin = idPhieuNhap.ToString();
            ucPheDuyet1.LoadView();
            LoadButton(fg_DanhSach.GetIntValue(fg_DanhSach.Row, "iddmTrangThai"));
        }

        private void LoadButton(int iddmTrangThai)
        {
            int iID_DDH = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            var cls = new clsDNTT_DotThanhToan();
            cls.iID = iID_DDH;
            cls.SelectOne();
            var nguoiTao = cls.sNhanVienLap;
            //nguoi khac hoac da co nguoi duyet
            if (ucPheDuyet1.thuTuDaDuyet > 0
                || GlobalModuls.Global.glbUName != nguoiTao
                || iddmTrangThai > 182 && iddmTrangThai < 185)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va chua trinh duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 182)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            }
            //nguoi tao va da trinh duyet va chua ai duyet
            if (GlobalModuls.Global.glbUName == nguoiTao
                && ucPheDuyet1.thuTuDaDuyet <= 0
                && iddmTrangThai == 183)
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            }
        
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 183);
            LoadButton(183);
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 182);
            LoadButton(182);
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(id, 184);
                LoadButton(184);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(id, 185);
                LoadButton(185);
            }
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 182);
            LoadButton(182);
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 185);
            LoadButton(185);

        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan cls = new clsDNTT_DotThanhToan();
            if (fg_DanhSach.Row < 0)
            {
                return;
            }
            int id = fg_DanhSach.GetIntValue(fg_DanhSach.Row, "ID");
            cls.CapNhatTrangThai(id, 182);
            LoadButton(182);
        }

        #endregion
    }
}
