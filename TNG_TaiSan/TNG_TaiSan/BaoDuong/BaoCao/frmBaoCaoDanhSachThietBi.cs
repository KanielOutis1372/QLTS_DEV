using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmBaoCaoDanhSachThietBi : Form
    {
        public int iThang, iNam, iID_NhomTS;
        public string sMaChiNhanh;
        public frmBaoCaoDanhSachThietBi()
        {
            InitializeComponent();
        }

        private void frmBaoCaoDanhSachThietBi_Load(object sender, EventArgs e)
        {
            Load_Filter();
        }
        private void Load_Filter()
        {
            var dtnow = GlobalModuls.Global.NgayLV();
            cbbNam.Tag = 0;
            cbbNam.Items.Add(dtnow.AddYears(1).Year);
            cbbNam.Items.Add(dtnow.Year);
            for (int i = 1; i < 10; i++)
            {
                cbbNam.Items.Add(dtnow.AddYears(-i).Year);
            }
            cbbNam.Tag = 1;
            cbbNam.Text = iNam.ToString();

            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i);
            }
            cboThang.Tag = 0;
            cboThang.Text = iThang.ToString();

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = sMaChiNhanh;

            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            cbbLoaiTaiSan.Properties.DataSource = loaiTS.SelectAll();
            cbbLoaiTaiSan.Tag = 0;
            cbbLoaiTaiSan.Tag = 1;
            cbbLoaiTaiSan.EditValue = 3;

            cbbNhomTS.EditValue = iID_NhomTS;
        }
        private void Load_Data()
        {
            if (cbbNhomTS.EditValue == null) return;
            var clsCT = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dtChiTiet = clsCT.DanhSach_ChiTiet(cbbChiNhanh.EditValue.ToString(), 
                Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cboThang.Text), Convert.ToInt32(cbbNam.Text));
            fg.SetDataSource(dtChiTiet, true);

            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenViTri");
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            var cls = new clsDM_NhomTaiSan();
            DataTable dt = cls.DanhSachTheoLoai(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            cbbNhomTS.Properties.DataSource = dt;
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_Data();
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_Data();
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_Data();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_Data();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_Data();
        }

    }
}
