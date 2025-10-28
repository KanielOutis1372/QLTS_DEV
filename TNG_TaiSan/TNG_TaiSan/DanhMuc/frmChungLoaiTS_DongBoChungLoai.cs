using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmChungLoaiTS_DongBoChungLoai : Form
    {
        public int idLoaiTS, idNhomTS, idChungLoai;
        public frmChungLoaiTS_DongBoChungLoai()
        {
            InitializeComponent();
        }

        private void frmChungLoaiTS_DongBoChungLoai_Load(object sender, EventArgs e)
        {
            clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
            DataTable dt = cls.DBDanhSachChungLoai(idLoaiTS, idNhomTS);
            cbbChungLoai.Properties.DataSource = dt;

            Load_fg();
        }

        private void Load_fg() {
            clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
            DataTable dt = cls.DBDanhSachTaiSan(idChungLoai);
            fg.SetDataSource(dt, true);
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cbbChungLoai.EditValue) == 0)
            {
                MessageBox.Show("Mời chọn chủng loại cần đồng bộ");
                return;
            }
            clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                cls.CapNhatIDChungLoai(fg.GetIntValue(i, "ID_TaiSan"), Convert.ToInt32(cbbChungLoai.EditValue));
            }

            new Alert().ShowSuccess("Đồng bộ thành công");
        }
    }
}
