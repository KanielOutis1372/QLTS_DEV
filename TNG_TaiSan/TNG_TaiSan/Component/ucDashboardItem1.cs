using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.Component
{
    public partial class ucDashboardItem1 : UserControl
    {
        public int idChungLoai { set; get; }
        public string sMaChiNhanh { set; get; }
        public int idLoaiTS { set; get; }
        public int idNhomTS { set; get; }
        public ucDashboardItem1()
        {
            InitializeComponent();
        }

        private void ucDashboardItem1_Load(object sender, EventArgs e)
        {
            lblChiNhanh.Location = new Point(14, 14);
        }
        public void LoadData()
        {
            clsTongQuan_Append cls = new clsTongQuan_Append();
            DataTable dt = cls.TongQuanMMTB(idChungLoai, sMaChiNhanh, idLoaiTS, idNhomTS);
            if (dt.Rows.Count > 0)
            {
                lblSL_Tong.Text = dt.Rows[0]["TongSL"].ToString();
                lblSL_QuanLy.Text = dt.Rows[0]["SL_QLy"].ToString();
                lblSL_TrongKho.Text = dt.Rows[0]["SL_TrongKho"].ToString();
                lblSL_ChoMuon.Text = dt.Rows[0]["SL_ChoMuon"].ToString();
                lblSL_Muon.Text = dt.Rows[0]["SL_Muon"].ToString();
                lblSL_Thue.Text = dt.Rows[0]["SL_Thue"].ToString();
                lblSL_KhongSD.Text = dt.Rows[0]["SL_KhongSD"].ToString();
            }
        }
    }
}
