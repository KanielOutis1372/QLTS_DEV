using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.TroGiup.HuongDan_SuDung
{
    public partial class frmSua_ChucNangCon : Form
    {
        public int idchucnang;
        public frmSua_ChucNangCon()
        {
            InitializeComponent();
        }

        private void frmSua_ChucNangCon_Load(object sender, EventArgs e)
        {
            clsHD_SuDung huongdan = new clsHD_SuDung();
            DataTable dt = huongdan.SelectAll();
            cbbChucNangCha.Properties.DataSource = dt;

            clsHD_SuDung_ChiTiet huongdan_ct = new clsHD_SuDung_ChiTiet();
            huongdan_ct.iID = idchucnang;
            huongdan_ct.SelectOne();
            cbbChucNangCha.EditValue = huongdan_ct.iID_ChucNang.Value;
            txtTenCN.Text = huongdan_ct.sTenChucNang_Con.Value;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChucNangCha.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chức năng cha", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChucNangCha.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTenCN.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên chức năng cong", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCN.Focus();
                return;
            }
            clsHD_SuDung_ChiTiet huongdan = new clsHD_SuDung_ChiTiet();
            huongdan.iID = idchucnang;
            DataTable dt = huongdan.SelectOne();
            if (dt.Rows.Count > 0)
            {
                huongdan.iID_ChucNang = Convert.ToInt32(cbbChucNangCha.EditValue);
                huongdan.sTenChucNang_Con = txtTenCN.Text;
                huongdan.Update();
            }
           

            new Alert().ShowSuccess("Cập nhật thành công");

            this.Close();
        }
    }
}
