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
    public partial class frmThem_MoTa : Form
    {
        public int idchucnang_con = 0;
        public frmThem_MoTa()
        {
            InitializeComponent();
        }

        private void frmThem_MoTa_Load(object sender, EventArgs e)
        {
            clsHD_SuDung_ChiTiet huongdan = new clsHD_SuDung_ChiTiet();
            huongdan.iID = idchucnang_con;
            huongdan.SelectOne();

            this.Text = "Thêm mô tả cho chức năng: " + huongdan.sTenChucNang_Con.Value;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsHD_SuDung_ChiTiet huongdan = new clsHD_SuDung_ChiTiet();
            huongdan.iID = idchucnang_con;
            DataTable dt = huongdan.SelectOne();
            if (dt.Rows.Count > 0)
            {
                huongdan.sMoTa = txtMota.Text;
                huongdan.Update();
            }
            new Alert().ShowSuccess("Thêm thành công");

           
        }

        
    }
}
