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

namespace TNG_TaiSan.DonHang.DeNghiTT
{
    public partial class frmDeNghiTT_Them : Form
    {
        public frmDeNghiTT_Them()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmDeNghiTT_Them_Load(object sender, EventArgs e)
        {
            // chi nhanh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;

            //nha cung cap
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            cbbNhaCungCap.Properties.DataSource = ncc.SelectAll();

            //so de nghi
            txtSoDN.Text = new clsHeThong_Append().TaoMaSoMacDinh("DeNghiThanhToan", "");

            dtpNgay.Value = DateTime.Now;
        }

        private void Load_DNTT()
        {
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Mời chọn chi nhánh!!");
                return;
            }
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            DataTable dt = denghi.DanhSachDNTT_TheoNCC(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbNhaCungCap.EditValue));
            fg.SetDataSource(dt, true);
            TinhTong();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbNhaCungCap_EditValueChanged(object sender, EventArgs e)
        {
            Load_DNTT();
            
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }

            if (string.IsNullOrEmpty(cbbNhaCungCap.Text))
            {
                MessageBox.Show("Thiếu thông tin: Nhà cung cấp", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhaCungCap.Focus();
                return;
            }
            
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            denghi.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            denghi.sSoDeNghi = txtSoDN.Text;
            denghi.iIdNhaCungCap = Convert.ToInt32(cbbNhaCungCap.EditValue);
            denghi.daNgayCanThanhToan = dtpNgay.Value;
            denghi.sGhiChu = txtGhiChu.Text;
            denghi.sNhanVienLap = GlobalModuls.Global.glbUName;
            denghi.daThoiGianLap = GlobalModuls.Global.NgayLV();
            denghi.iIddmTrangThai = 178;
            denghi.bTonTai = true;
            denghi.Insert();

            clsDNTT_DeNghiThanhToanCT denghi_ct = new clsDNTT_DeNghiThanhToanCT();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    denghi_ct.iIdDeNghi = denghi.iID;
                    denghi_ct.iIdPhieuNhap = fg.GetIntValue(i, "ID_PhieuNhap");
                    denghi_ct.fGT_CanThanhToan = Convert.ToDouble(fg.GetDataDisplay(i, "GT_CanThanhToan"));
                    denghi_ct.fGT_LuyKeKyTruoc = Convert.ToDouble(fg.GetDataDisplay(i, "GT_LuyKeKyTruoc"));
                    denghi_ct.fGT_KyNay = Convert.ToDouble(fg.GetDataDisplay(i, "GT_KyNay"));
                    denghi_ct.fGT_ConLai = Convert.ToDouble(fg.GetDataDisplay(i, "GT_ConLai"));
                    denghi_ct.Insert();
                }
            }
            new Alert().ShowSuccess("Thêm mới thành công");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            TinhTong();
        }

        private void TinhTong() {
            if (fg.Rows.Count > fg.Rows.Fixed)
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode)
                        continue;
                    fg.SetData(i, "GT_ConLai",
                        Convert.ToDouble(fg.GetDataDisplay(i, "GT_CanThanhToan")) -
                        (Convert.ToDouble(fg.GetDataDisplay(i, "GT_LuyKeKyTruoc")) + Convert.ToDouble(fg.GetDataDisplay(i, "GT_KyNay"))));

                }
            }
        
        }
    }
}
