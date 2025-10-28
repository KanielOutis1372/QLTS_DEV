using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmChonLoaiKim : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<listKim> lstKim = new List<listKim>();
        public frmChonLoaiKim()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenKim);
        }

        private void frmChonLoaiKim_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }

        private void Load_fg() {
            clsDM_LoaiKim kim = new clsDM_LoaiKim();
            DataTable dt = kim.LoadDanhSach(Convert.ToString(cbbChiNhanh.EditValue), GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt, true);
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    listKim chon = new listKim();
                    chon.idLoaiKim = fg.GetIntValue(i, "ID");
                    chon.tenKim = fg.GetDataDisplay(i, "TenKim");
                    chon.kyhieu = fg.GetDataDisplay(i, "KyHieu");
                    chon.kichthuoc = fg.GetDataDisplay(i, "KichThuocKim");
                    chon.hangsx = fg.GetDataDisplay(i, "TenHangSX");
                    lstKim.Add(chon);
                }
            }
            this.Close();
        }
    }
    public class listKim {
        public int idLoaiKim { get; set; }
        public string tenKim { get; set; }
        public string kichthuoc { get; set; }
        public string kyhieu { get; set; }
        public string hangsx { get; set; }
    
    }
}
