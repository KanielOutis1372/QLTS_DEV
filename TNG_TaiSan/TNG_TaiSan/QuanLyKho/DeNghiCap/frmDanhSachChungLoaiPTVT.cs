using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.DeNghiCap
{
    public partial class frmDanhSachChungLoaiPTVT : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        public List<DeNghiCap_CT> lst = new List<DeNghiCap_CT>();
        
        public frmDanhSachChungLoaiPTVT()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oLocList.AddFilterControl(txtChungLoai);
            m_oLocList.AddFilterControl(txtMVT);
        }

        private void frmDanhSachChungLoaiPTVT_Load(object sender, EventArgs e)
        {
            Load_cbbNhomTS();
        }

        private void Load_cbbNhomTS()
        {
            DataTable dt = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(9);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.EditValue = 0;
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            int iID_ChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
            bool daTonTai = lst.Any(x => x.iID_ChungLoaiTS == iID_ChungLoaiTS);
            if (fg.GetBoolValue(e.Row, "IsChon") && !daTonTai)
            {
                string sTenTaiSan = fg.GetDataDisplay(e.Row, "TenTaiSan");
                string sKyHieu = fg.GetDataDisplay(e.Row, "KyHieu");
                string sHangSX = fg.GetDataDisplay(e.Row, "TenHangSX");
                string sDVT = fg.GetDataDisplay(e.Row, "DonViTinh");
                lst.Add(new DeNghiCap_CT(iID_ChungLoaiTS, sTenTaiSan, sKyHieu, sHangSX, sDVT));
            }
            else if (!fg.GetBoolValue(e.Row, "IsChon"))
            {
                lst.RemoveAll(item => item.iID_ChungLoaiTS == iID_ChungLoaiTS);
            }
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg()
        {
            var dt = new clsDM_ChungLoaiTS().DanhSachTheoNhom(9, Convert.ToInt32(cbbNhomTS.EditValue.ToString()));
            fg.SetDataSource(dt, true);
            fg.FlexGrid_AddGroup("TenTaiSan", "TenNhomTS", "Nhóm: {0}", 1, 3);
        }

    }

    public class DeNghiCap_CT
    {
        public int iID_ChungLoaiTS { set; get; }
        public string sTenTaiSan { set; get; }
        public string sKyHieu { set; get; }
        public string sHangSX { set; get; }
        public string sDVT { set; get; }
        public DeNghiCap_CT(int _iID_ChungLoaiTS, string _sTenTaiSan, string _sKyHieu, string _sHangSX, string _sDVT)
        {
            this.iID_ChungLoaiTS = _iID_ChungLoaiTS;
            this.sTenTaiSan = _sTenTaiSan;
            this.sKyHieu = _sKyHieu;
            this.sHangSX = _sHangSX;
            this.sDVT = _sDVT;
        }
    }
}
