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
    public partial class frmCapNhatMaSoKeToan : Form
    {
        public string machinhanh;
        public int idLoaiTS;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmCapNhatMaSoKeToan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTenChungLoai);
        }

        private void frmCapNhatMaSoKeToan_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = idLoaiTS;
        }

        private void Load_fg() {
            clsTaiSan cls = new clsTaiSan();
            DataTable dt = cls.CapNhatTinhTrangTBi_MaSoKT(Convert.ToInt32(cbbLoaiTaiSan.EditValue),machinhanh);
            fg.SetDataSource(dt, true);
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Cols[fg.Col].Name == "MaSoKeToan")
            {
                clsTaiSan cls = new clsTaiSan();
                cls.UpdateMasoKeToan(fg.GetIntValue(e.Row, "ID_TaiSan"), fg.GetDataDisplay(e.Row, "MaSoKeToan"));

                new Alert().ShowSuccess("Cập nhật thành công");
            }
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
