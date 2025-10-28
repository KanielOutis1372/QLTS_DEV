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
    public partial class frmTongHop_DNTT_Them : Form
    {
        public frmTongHop_DNTT_Them()
        {
            InitializeComponent();
        }

        private void frmTongHop_DNTT_Them_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = DateTime.Now;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            //nha cung cap
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            cbbNhaCungCap.Properties.DataSource = ncc.SelectAll();
        }

        private void Load_fg() {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            DataTable dt = thanhtoan.DNTT_TuNgayDenNgay(Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value), Convert.ToInt32(cbbNhaCungCap.EditValue));
            fg.SetDataSource(dt, true);
        
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            thanhtoan.sTen = txtTen.Text;
            thanhtoan.daTuNgay = dtpTuNgay.Value;
            thanhtoan.daDenNgay = dtpDenNgay.Value;
            thanhtoan.sNhanVienLap = GlobalModuls.Global.glbUName;
            thanhtoan.daThoiGianLap = GlobalModuls.Global.NgayLV();
            thanhtoan.iIddmTrangThai = 182;
            thanhtoan.bTonTai = true;
            thanhtoan.iID_NhaCC = Convert.ToInt32(cbbNhaCungCap.EditValue);
            thanhtoan.Insert();

            clsDNTT_DotThanhToanCT thanhtoan_ct = new clsDNTT_DotThanhToanCT();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"Chon") == true)
                {
                    thanhtoan_ct.iIdDotThanhToan = thanhtoan.iID;
                    thanhtoan_ct.iIdDeNghiThanhToan = fg.GetIntValue(i, "ID");
                    thanhtoan_ct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    thanhtoan_ct.Insert();
                }
            }

            new Alert().ShowSuccess("Thêm mới thành công");
            this.DialogResult = DialogResult.OK;
            this.Close();
            
        }

        private void cbbNhaCungCap_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnChonALL_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "Chon"] = true;
            }
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    fg[i, "Chon"] = false;
                }

            }
        }
    }
}
