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
    public partial class frmTongHopCongSuatMay_ChiTiet : Form
    {
        public string machinhanh;
        public frmTongHopCongSuatMay_ChiTiet()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmTongHopCongSuatMay_ChiTiet_Load(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
            DataTable dt = cls.BaoCaoTongHopCongSuatMay_ChiTiet(machinhanh);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();

            fg.FlexGrid_RemoveZero("CongSuat_HienCo", "SL_MayNenKhi_TT");
        }


    }
}
