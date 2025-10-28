using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDongBoNhomMay_CN : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDongBoNhomMay_CN()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenNhom);
        }

        private void frmDongBoNhomMay_CN_Load(object sender, EventArgs e)
        {
            Load_DataMap();
            Load_fg();
            
        }

        private void Load_fg() {
            clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
            DataTable dt = nhom.DM_LoaiMayCN_DongBo();
            fg.SetDataSource(dt, true);
        }

        private void Load_DataMap() {
            clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
            DataTable dt = nhom.SelectAll();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_NhomTaiSan", dt, "ID_NhomTaiSan", "TenNhomTS", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void fg_ValidateEdit(object sender, C1.Win.C1FlexGrid.ValidateEditEventArgs e)
        {
           
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Cols[e.Col].Name == "ID_NhomTaiSan")
            {
                if (fg.Row < 0)
                {
                    return;
                }
                clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
                int ID_LoaiMay = fg.GetIntValue(e.Row, "ID_LoaiMay");
                int ID_NhomTaiSan = fg.GetIntValue(e.Row, "ID_NhomTaiSan");
                nhom.DM_LoaiMayCN_CapNhat(ID_LoaiMay, ID_NhomTaiSan);
                new Alert().ShowSuccess("Cập nhật thành công");
            }
        } 
    }
}
