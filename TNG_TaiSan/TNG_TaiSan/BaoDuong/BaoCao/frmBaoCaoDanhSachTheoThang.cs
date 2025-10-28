using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoDuong.BaoCao
{
    public partial class frmBaoCaoDanhSachTheoThang : Form
    {
        public int iThang, iNam = 0;
        public string sMaChiNhanh = "";
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmBaoCaoDanhSachTheoThang()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtChungLoai);
            m_oFilter.AddFilterControl(cbbNhomTS);
            m_oFilter.AddFilterControl(cbbTrangThai);
            m_oFilter.AddFilterControl(txtSoMay);
        }

        private void frmBaoCaoDanhSachTheoThang_Load(object sender, EventArgs e)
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
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_Data();
        }
        private void Load_Data()
        {
            if (cbbChiNhanh.EditValue == null || cbbNam.Text == "0" || cboThang.Text == "0") return;

            var cls = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = cls.BaoCao_SoLuong_TheoNam_ChiTiet(Convert.ToInt32(cboThang.Text), Convert.ToInt32(cbbNam.Text), cbbChiNhanh.EditValue.ToString());
            
            fg.SetDataSource(dt, true);
            
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            //fg.AddSummaryRowAuto();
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
    }
}
