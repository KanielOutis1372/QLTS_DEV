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
    public partial class frmTongHopDNTT_Sua : Form
    {
        public int id;
        public frmTongHopDNTT_Sua()
        {
            InitializeComponent();
        }

        private void frmTongHopDNTT_Sua_Load(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            thanhtoan.iID = id;
            thanhtoan.SelectOne();
            dtpTuNgay.Value = thanhtoan.daTuNgay.Value;
            dtpDenNgay.Value = thanhtoan.daDenNgay.Value;
            txtTen.Text = thanhtoan.sTen.Value;

            DataTable dt = thanhtoan.ChiTiet(id);
            fg.SetDataSource(dt, true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDNTT_DotThanhToan thanhtoan = new clsDNTT_DotThanhToan();
            thanhtoan.iID = id;
            DataTable dt = thanhtoan.SelectOne();
            if (dt.Rows.Count > 0)
            {
                thanhtoan.sTen = txtTen.Text;
                thanhtoan.daTuNgay = dtpTuNgay.Value;
                thanhtoan.daDenNgay = dtpDenNgay.Value;
                thanhtoan.Update();
            }


            clsDNTT_DotThanhToanCT thanhtoan_ct = new clsDNTT_DotThanhToanCT();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsDelete") == true)
                {
                    thanhtoan_ct.iID = fg.GetIntValue(i, "ID");
                    thanhtoan_ct.Delete();
                }
            }

            new Alert().ShowSuccess("Cập nhật thành công");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.HideSelectedRows();
            fg.SetSTT();
        }
    }
}
