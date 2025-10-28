using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmCapNhatViTri_TaiSan : Form
    {
        public int idTaiSan = 0;
        public int idvitri = 0;
        public string machinhanh;
        public frmCapNhatViTri_TaiSan()
        {
            InitializeComponent();
        }

        private void frmCapNhatViTri_TaiSan_Load(object sender, EventArgs e)
        {
            // chi nhanh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.EditValue = machinhanh;

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbViTri.Text))
            {
                MessageBox.Show("Thiếu thông tin: vị trí", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbViTri.Focus();
                return;
            }
            clsViTri_TaiSan_HienTai vitri = new clsViTri_TaiSan_HienTai();
            vitri.iID_TaiSan = idTaiSan;
            vitri.iID_ViTri = Convert.ToInt32(cbbViTri.EditValue);
            vitri.daNgay_CapNhat = GlobalModuls.Global.NgayLV();
            vitri.sNhanSu_CapNhat = GlobalModuls.Global.glbUName;
            vitri.Insert();
            new Alert().ShowSuccess("Thêm vị trí thành công");
            this.Close();
        }

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh(Convert.ToString(cbbCNQuanLy.EditValue));
            cbbViTri.Properties.DataSource = dtViTri;
            if (idvitri == null)
            {
                return;
            }
            cbbViTri.EditValue = idvitri;
        }
    }
}
