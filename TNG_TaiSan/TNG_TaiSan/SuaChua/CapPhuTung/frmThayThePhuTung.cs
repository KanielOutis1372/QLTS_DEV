using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmThayThePhuTung : Form
    {
        public string sMaChiNhanh = "";
        public int iId_CapPhuTung;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmThayThePhuTung()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
        }


        private void Load_fg()
        {
            clsSC_YeuCau yeucau = new clsSC_YeuCau();
            DataTable dt = yeucau.DanhSachPhuTung(sMaChiNhanh, 9, DateTime.Now.Month);
            fg.SetDataSource(dt, true);
        }

        public void Load_cbbNhomTaiSan()
        {
            clsSC_YeuCau yeucau = new clsSC_YeuCau();
            DataTable dt = yeucau.DanhSachNhomPhuTung();
            cbbNhomTaiSan.Properties.DataSource = dt;
            cbbNhomTaiSan.EditValue = Convert.ToInt32(dt.Rows[0]["ID_NhomTaiSan"]);
        }
        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn phụ tùng thay thế.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UpdatePhuTung();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn phụ tùng thay thế.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            UpdatePhuTung();
        }
        private void UpdatePhuTung()
        {
            try
            {
                clsSC_CapPhuTung phutung = new clsSC_CapPhuTung();

                phutung.ThayThe_CLTS(iId_CapPhuTung, fg.GetIntValue(fg.Row, "ID_ChungLoaiTS"), fg.GetDataDisplay(fg.Row, "DonViTinh"));
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch 
            {
                return;
            }
        }

        private void frmThayThePhuTung_Load(object sender, EventArgs e)
        {
            Load_cbbNhomTaiSan();
        }

        private void cbbNhomTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
