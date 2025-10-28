using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class frmLapKeHoach_InQRCodeCapNhat : Form
    {
        public int idLanIn = 0;
        public frmLapKeHoach_InQRCodeCapNhat()
        {
            InitializeComponent();
        }

        private void frmLapKeHoach_InQRCodeCapNhat_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            cbbCNQuanLy.Properties.DataSource = dt;

            Load_ThongTin();
        }

        private void Load_ThongTin() {
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.LanInQR_SelectOne(idLanIn);
            if (dt.Rows.Count > 0)
            {
                cbbCNQuanLy.EditValue = dt.Rows[0]["MaChiNhanh"].ToString();
                txtNguoiLayMa.Text = dt.Rows[0]["NguoiLayMa"].ToString();
                dtpNgayIn.Value = Convert.ToDateTime( dt.Rows[0]["NgayLayMa"]);
                txtGhiChu.Text = dt.Rows[0]["GhiChu"].ToString();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsTaiSan cls = new clsTaiSan();
            try
            {
                string maChiNhanh_In = Convert.ToString(cbbCNQuanLy.EditValue);
                DateTime NgayLayMa = dtpNgayIn.Value;
                string NguoiLayMa = txtNguoiLayMa.Text;
                string GhiChu = txtGhiChu.Text;
                cls.LanInQR_CapNhat(maChiNhanh_In, NgayLayMa, NguoiLayMa,  GhiChu, idLanIn);
                new Alert().ShowSuccess("Lưu thành công!!!");
            }
            catch
            {
                new Alert().ShowWarning("Lưu thất bại!!!");
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
