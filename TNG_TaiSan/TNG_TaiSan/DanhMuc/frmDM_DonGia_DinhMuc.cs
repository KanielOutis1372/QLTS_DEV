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
    public partial class frmDM_DonGia_DinhMuc : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDM_DonGia_DinhMuc()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenNhom);
        }

        private void frmDM_DonGia_DinhMuc_Load(object sender, EventArgs e)
        {
            //nam
            var dtnow = GlobalModuls.Global.NgayLV();
            cbbNam.Tag = 0;
            cbbNam.Items.Add(dtnow.AddYears(1).Year);
            cbbNam.Items.Add(dtnow.Year);
            for (int i = 1; i < 10; i++)
            {
                cbbNam.Items.Add(dtnow.AddYears(-i).Year);
            }
            cbbNam.Tag = 1;
            cbbNam.SelectedIndex = 1;

            
        }

        private void Load_fg() {
            Load_DataMap_LoaiDG();
            clsDinhMucTS_DonGia cls = new clsDinhMucTS_DonGia();
            DataTable dt = cls.DanhSachDonGia(Convert.ToInt32(cbbNam.Text));
            fg.SetDataSource(dt, true);
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
        private void Load_DataMap_LoaiDG()
        {
            try
            {
                clsDT_HoSoDuThau hoso = new clsDT_HoSoDuThau();
                DataTable dtLoad = hoso.Select_LoaiDonGia();
                fg.Tag = 0;
                fg.BeginUpdate();
                fg.LoadDataMap("ID_DMLoaiDonGia", dtLoad, "ID_DMLoaiDonGia", "TenLoaiDonGia", true);
                fg.Tag = 1;
                fg.EndUpdate();
            }
            catch
            {

            }

        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Cols[e.Col].Name == "DonGia")
            {
                clsDinhMucTS_DonGia cls = new clsDinhMucTS_DonGia();
                cls.Update_DonGia(Convert.ToDouble(fg.GetData(e.Row, "DonGia")), fg.GetIntValue(e.Row, "ID"));

                new Alert().ShowSuccess("Đã lưu");
            }

            if (fg.Cols[e.Col].Name == "ID_DMLoaiDonGia")
            {
                clsDinhMucTS_DonGia cls = new clsDinhMucTS_DonGia();
                cls.Update_LoaiDonGia(Convert.ToDouble(fg.GetData(e.Row, "ID_DMLoaiDonGia")), fg.GetIntValue(e.Row, "ID"));

                new Alert().ShowSuccess("Đã lưu");
            }
        }
        
    }
}
