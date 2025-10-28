using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong.BaoCao
{
    public partial class frmBaoCaoThucHienBaoDuong_Them : Form
    {
        public frmBaoCaoThucHienBaoDuong_Them()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThucHienBaoDuong_Them_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;

            // tu ngay den ngay
            var dtNow = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay.Value = new DateTime(dtNow.Year, dtNow.Month, 1);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(cbbChiNhanh.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanh.Focus();
                    return;
                }
                clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
                baocao.sNhanVienTao = GlobalModuls.Global.glbUName;
                baocao.daThoiGianTao = GlobalModuls.Global.NgayLV();
                baocao.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                baocao.daTuNgay = Convert.ToDateTime(dtpTuNgay.Value);
                baocao.daDenNgay = Convert.ToDateTime(dtpDenNgay.Value);
                baocao.Insert();
                new Alert().ShowSuccess("Lưu thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
