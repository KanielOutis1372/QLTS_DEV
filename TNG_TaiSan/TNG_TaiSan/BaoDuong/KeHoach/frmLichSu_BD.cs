using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoDuong.KeHoach
{
    public partial class frmLichSu_BD : Form
    {
        public int idLoaiTS;
        public frmLichSu_BD()
        {
            InitializeComponent();
        }

        private void frmLichSu_BD_Load(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            DataTable dt = cls.LichSuBD(idLoaiTS);
            fg.SetDataSource(dt, true);
        }
    }
}
