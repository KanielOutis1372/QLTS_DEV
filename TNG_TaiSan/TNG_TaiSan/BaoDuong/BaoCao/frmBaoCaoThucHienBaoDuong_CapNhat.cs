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
    public partial class frmBaoCaoThucHienBaoDuong_CapNhat : Form
    {
        public int idbaocao;
        public frmBaoCaoThucHienBaoDuong_CapNhat()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThucHienBaoDuong_CapNhat_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtCN = cls.GetDanhSach_ChiNhanh();
            cbbChiNhanh.Properties.DataSource = dtCN;

            clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
            baocao.iID = idbaocao;
            DataTable dt = baocao.SelectOne();
            if (dt.Rows.Count > 0)
            {
                cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"];
                dtpTuNgay.Value = Convert.ToDateTime(dt.Rows[0]["TuNgay"]);
                dtpDenNgay.Value = Convert.ToDateTime(dt.Rows[0]["DenNgay"]);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                clsBD_BaoCaoThucHienBaoDuong baocao = new clsBD_BaoCaoThucHienBaoDuong();
                baocao.iID = idbaocao;
                DataTable dt = baocao.SelectOne();
                if (dt.Rows.Count > 0)
                {
                    baocao.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                    baocao.daTuNgay = Convert.ToDateTime(dtpTuNgay.Value);
                    baocao.daDenNgay = Convert.ToDateTime(dtpDenNgay.Value);
                    baocao.Update();
                    new Alert().ShowSuccess("Lưu thành công");
                    this.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
