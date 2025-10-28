using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmDanhSachMayChuaBD : Form
    {
        public string machinhanh;
        public int idLoaiTS;
        public frmDanhSachMayChuaBD()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmDanhSachMayChuaBD_Load(object sender, EventArgs e)
        {
            clsBD_LichBaoDuong cls = new clsBD_LichBaoDuong();
            DataTable dt = cls.DanhSachMayChuaCapNhat_BD(machinhanh, idLoaiTS);
            fg.SetDataSource(dt, true);
        }
    }
}
