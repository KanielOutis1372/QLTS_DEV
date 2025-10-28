using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmThemTSVaoCLTS_ChiTiet : Form
    {
        DataTable dt = new DataTable();
        public int iID_TaiSan;
        public frmThemTSVaoCLTS_ChiTiet(int _iID_TaiSan)
        {
            InitializeComponent();
            iID_TaiSan = _iID_TaiSan;
            btnLuu.KiemTraChucNang(360);
        }

        private void frmThemTSVaoCLTS_ChiTiet_Load(object sender, EventArgs e)
        {
            var clsTS = new clsTaiSan();
            DataTable dtTS = clsTS.GetAll_v2(iID_TaiSan);


            lblSoThe.Text = dtTS.Rows[0]["SoThe_TaiSan"].ToString();
            lblMaSoKeToan.Text = dtTS.Rows[0]["MaSoKeToan"].ToString();
            lblKyHieu.Text = dtTS.Rows[0]["KyHieu"].ToString();
            lblHangSX.Text = dtTS.Rows[0]["TenHangSX"].ToString();
            lblChiNhanhQL.Text = dtTS.Rows[0]["TenChiNhanh"].ToString();
            lblChiNhanhSD.Text = dtTS.Rows[0]["TenChiNhanhSD"].ToString();
            lblTinhTrang.Text = dtTS.Rows[0]["TenTinhTrang"].ToString();
            lblTrangThai.Text = dtTS.Rows[0]["TenTrangThai"].ToString();
            lblNguonGoc.Text = dtTS.Rows[0]["TenNguonGoc"].ToString();
            txtSoMay.Text = dtTS.Rows[0]["SoMay"].ToString();
            


            var cls = new clsDM_ChungLoaiTS();
            dt = cls.GetAll_WNhomTaiSan();
            cbbChungLoai.Properties.DataSource = dt;

            if (dtTS.Rows[0]["ID_ChungLoaiTS"] != DBNull.Value)
            {
                cbbChungLoai.EditValue = Convert.ToInt32(dtTS.Rows[0]["ID_ChungLoaiTS"]);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cbbChungLoai.Text))
            {
                var cls = new clsTaiSan();
                cls.Update_ChungLoai_MaTS(iID_TaiSan, txtSoMay.Text.Trim(), Convert.ToInt32(cbbChungLoai.EditValue));
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else 
            {
                MessageBox.Show("Hãy chọn chủng loại tài sản trước!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cbbChungLoai_EditValueChanged(object sender, EventArgs e)
        {
            DataRow[] dr = dt.Select("ID_ChungLoaiTS = " + cbbChungLoai.EditValue.ToString());
            lblKyHieu.Text = dr[0]["KyHieu"].ToString();
            lblHangSX.Text = dr[0]["TenHangSX"].ToString();
        }


    }
}
