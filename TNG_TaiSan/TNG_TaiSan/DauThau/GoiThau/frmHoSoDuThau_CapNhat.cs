using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmHoSoDuThau_CapNhat : Form
    {
        public int idGoiThau = 0;
        public int iDHoSo = 0;
        public frmHoSoDuThau_CapNhat()
        {
            InitializeComponent();
        }

        private void frmHoSoDuThau_CapNhat_Load(object sender, EventArgs e)
        {
            dtpThoiGianNop.Value = GlobalModuls.Global.NgayLV();
            clsDT_GoiThau goiThau = new clsDT_GoiThau();
            goiThau.iID = idGoiThau;
            DataTable dt = goiThau.SelectOne();
            this.Text += "Thêm mới hồ sơ dự thầu:  " + dt.Rows[0]["TenGoiThau"].ToString();
            Load_cbbNhaCC();

            clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
            hoSo.iID = iDHoSo;
            DataTable dtHoSo = hoSo.SelectOne();
            if (dtHoSo.Rows.Count > 0)
            {
                cbbNhaCC.EditValue = dtHoSo.Rows[0]["idNhaCungCap"];
                dtpThoiGianNop.Value = Convert.ToDateTime(dtHoSo.Rows[0]["ThoiGianNop"]);
                txtThongTin.Text = dtHoSo.Rows[0]["ThongTin"].ToString();
            }
        }

        private void Load_cbbNhaCC()
        {
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
            DataTable dtNcc = cls.SelectAll();
            cbbNhaCC.Tag = 0;
            cbbNhaCC.Properties.DataSource = dtNcc;
            cbbNhaCC.Tag = 1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();
                hoSo.iID = iDHoSo;
                DataTable dtHoSo = hoSo.SelectOne();
                if (dtHoSo.Rows.Count > 0)
                {

                    hoSo.iIdGoiThau = idGoiThau;
                    hoSo.iIdNhaCungCap = Convert.ToInt32(cbbNhaCC.EditValue);
                    hoSo.daThoiGianNop = Convert.ToDateTime(dtpThoiGianNop.Text);
                    hoSo.sThongTin = txtThongTin.Text;
                    hoSo.Update();
                    this.Close();
                }
            }
            catch { }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
