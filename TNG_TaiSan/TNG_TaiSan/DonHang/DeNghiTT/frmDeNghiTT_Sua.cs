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
    public partial class frmDeNghiTT_Sua : Form
    {
        public int idDN;
        public frmDeNghiTT_Sua()
        {
            InitializeComponent();
        }

        private void frmDeNghiTT_Sua_Load(object sender, EventArgs e)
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

            Load_DeNghi();
        }

        private void Load_DeNghi() {
            clsDNTT_DeNghiThanhToan denghi = new clsDNTT_DeNghiThanhToan();
            denghi.iID = idDN;
            denghi.SelectOne();
            cbbChiNhanh.EditValue = denghi.sMaChiNhanh.Value;
            cbbNhaCungCap.EditValue = denghi.iIdNhaCungCap.Value;
            txtSoDN.Text = denghi.sSoDeNghi.Value;
            dtpNgay.Value = denghi.daNgayCanThanhToan.Value;
            txtGhiChu.Text = denghi.sGhiChu.Value;

            DataTable dt = denghi.ChiTietDeNghi(idDN);
            fg.SetDataSource(dt, true);
            TinhTong();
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
            denghi.iID = idDN;
            DataTable dt = denghi.SelectOne();
            if (dt.Rows.Count > 0)
            {
                denghi.daNgayCanThanhToan = dtpNgay.Value;
                denghi.sGhiChu = txtGhiChu.Text;
                denghi.sNhanVienCapNhat = GlobalModuls.Global.glbUName;
                denghi.daThoiGianCapNhat = GlobalModuls.Global.NgayLV();
                denghi.Update();
            }
            

            clsDNTT_DeNghiThanhToanCT denghi_ct = new clsDNTT_DeNghiThanhToanCT();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    denghi_ct.iID = fg.GetIntValue(i, "ID");
                    denghi_ct.iIdDeNghi = denghi.iID;
                    denghi_ct.iIdPhieuNhap = fg.GetIntValue(i, "idPhieuNhap");
                    denghi_ct.fGT_CanThanhToan = Convert.ToDouble(fg.GetDataDisplay(i, "GT_CanThanhToan"));
                    denghi_ct.fGT_LuyKeKyTruoc = Convert.ToDouble(fg.GetDataDisplay(i, "GT_LuyKeKyTruoc"));
                    denghi_ct.fGT_KyNay = Convert.ToDouble(fg.GetDataDisplay(i, "GT_KyNay"));
                    denghi_ct.fGT_ConLai = Convert.ToDouble(fg.GetDataDisplay(i, "GT_ConLai"));
                    denghi_ct.Update();
                }
            }
            new Alert().ShowSuccess("Cập nhật thành công");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TinhTong()
        {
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

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            TinhTong();
        }
    }
}
