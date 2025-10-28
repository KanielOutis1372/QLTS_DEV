using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.TroGiup.ThemNhanh
{
    public partial class frmThemNhanhNguoiDungChucNang : Form
    {
        public frmThemNhanhNguoiDungChucNang()
        {
            InitializeComponent();
        }

        private void frmThemNhanhNguoiDungChucNang_Load(object sender, EventArgs e)
        {
            clsPQ_ChucNang cls = new clsPQ_ChucNang();
            cbbChucNang.Properties.DataSource = cls.SelectAll();

            clsHeThong_Append HT = new clsHeThong_Append();
            cbbChucVu.Properties.DataSource = HT.DanhSachChucVu();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsHeThong_Append HT = new clsHeThong_Append();
            HT.ThemNhanVienChoChucNang(Convert.ToInt32(cbbChucNang.EditValue), Convert.ToString(cbbChucVu.EditValue));

            new Alert().ShowSuccess("Thêm thành công");
        }
    }
}
