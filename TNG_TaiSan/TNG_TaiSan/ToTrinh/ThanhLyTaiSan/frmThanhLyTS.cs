using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.ThanhLyTaiSan
{
    public partial class frmThanhLyTS : Form
    {
        public frmThanhLyTS()
        {
            InitializeComponent();
        }

        private void frmThanhLyTS_Load(object sender, EventArgs e)
        {
            Load_fgDS();
        }
        private void Load_fgTS() {
            DataTable dt = new DataTable();
            dt.Columns.Add("chon", typeof(Boolean));
            dt.Columns.Add("sothe",typeof(string));
            dt.Columns.Add("tents",typeof(string));
            dt.Columns.Add("kyhieu",typeof(string));
            dt.Columns.Add("hangsx", typeof(string));
            dt.Columns.Add("somay", typeof(string));
            dt.Columns.Add("dvt", typeof(string));
            dt.Columns.Add("soluong",typeof(string));
            dt.Columns.Add("giatl", typeof(string));
            dt.Columns.Add("ghichu", typeof(string));

            dt.Rows.Add(new object[]{true, "ST001","Máy 1 kim", "KT22839","KIMTIN","38273472384","Chiếc","123","12.000.000",""});
            dt.Rows.Add(new object[] { true, "ST002", "Máy 2 kim", "KT22839", "KIMTIN", "38273472384", "Chiếc", "123", "13.000.000", "" });
            fgTS.SetDataSource(dt, true);
        }
        private void Load_fgDS() {
            DataTable dt = new DataTable();
            dt.Columns.Add("sototrinh", typeof(string));
            dt.Columns.Add("ngaytrinh", typeof(string));
            dt.Columns.Add("nguoitao", typeof(string));
            dt.Columns.Add("noidung", typeof(string));
            dt.Columns.Add("chinhanh", typeof(string));
            dt.Columns.Add("trangthai", typeof(string));

            dt.Rows.Add(new object[] { "TT0001","20/09/2020","Tran van C","Thanh lý máy không sử dụng 2019","SC1","TP.Cơ điện chi nhánh PD" });
            dt.Rows.Add(new object[] { "TT0002", "20/09/2020", "Tran van D", "Thanh lý máy không sử dụng 2020", "SC1", "P.TGD ky thuat PD" });

            fgDS.SetDataSource(dt, true);
        }
        private void Load_fgTS_BoSung() {
            DataTable dt = new DataTable();
            dt.Columns.Add("chon", typeof(Boolean));
            dt.Columns.Add("sothe", typeof(string));
            dt.Columns.Add("tents", typeof(string));
            dt.Columns.Add("kyhieu", typeof(string));
            dt.Columns.Add("hangsx", typeof(string));
            dt.Columns.Add("somay", typeof(string));
            dt.Columns.Add("dvt", typeof(string));
            dt.Columns.Add("soluong", typeof(string));
            dt.Columns.Add("giatl", typeof(string));
            dt.Columns.Add("ghichu", typeof(string));

            dt.Rows.Add(new object[] { false, "ST001", "Máy 1 kim", "KT22839", "KIMTIN", "38273472384", "Chiếc", "", "", "" });
            dt.Rows.Add(new object[] { false, "ST002", "Máy 2 kim", "KT22839", "KIMTIN", "38273472384", "Chiếc", "", "", "" });
            fgTS.SetDataSource(dt, true);
        }
        private void fgDS_Click(object sender, EventArgs e)
        {
            Load_fgTS();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnInDon.Enabled = true;
            btnTrinhDuyet.Enabled = true;
            btnPheDuyet1.Enabled = true;
            btnPD2.Enabled = true;
            btnPD3.Enabled = true;
            btnPD4.Enabled = true;
        }
        private void LookEdit(bool isLock)
        {
            btnGhi.Visible = !isLock;
            btnHuy.Visible = !isLock;
            btnInDon.Visible = isLock;
            btnTaoDon.Visible = isLock;
            btnXoa.Visible = isLock;
            btnSua.Visible = isLock;
            
            btnTrinhDuyet.Visible = isLock;
            btnHuyTrinhDuyet.Visible = isLock;
            btnPheDuyet1.Visible = isLock;
            btnHuyPheDuyet1.Visible = isLock;
            btnPD2.Visible = isLock;
            btnHuyPD2.Visible = isLock;
            btnPD3.Visible = isLock;
            btnHuyPD3.Visible = isLock;
            btnPD4.Visible = isLock;
            btnHuyPD4.Visible = isLock;
        }

        private void btnTaoDon_Click(object sender, EventArgs e)
        {
            LookEdit(false);
            Load_fgTS_BoSung();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            LookEdit(false);
        }

        private void btnTrinhDuyet_Click(object sender, EventArgs e)
        {
            btnTrinhDuyet.Visible = false;
            btnHuyTrinhDuyet.Visible = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnPheDuyet1_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnPheDuyet1.Visible = false;
            btnHuyPheDuyet1.Visible = true;
        }

        private void btnPD2_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnPD2.Visible = false;
            btnHuyPD2.Visible = true;

        }

        private void btnPD3_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnPD3.Visible = false;
            btnHuyPD3.Visible = true;
        }

        private void btnPD4_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnPD4.Visible = false;
            btnHuyPD4.Visible = true;
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ghi thành công!!!");
            LookEdit(true);
            Load_fgTS();
        }

        private void btnHuyTrinhDuyet_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnTrinhDuyet.Visible = true;
            btnHuyTrinhDuyet.Visible = false;
        }

        private void btnHuyPheDuyet1_Click(object sender, EventArgs e)
        {
            
            btnPheDuyet1.Visible = true;
            btnHuyPheDuyet1.Visible = false;
        }

        private void btnHuyPD2_Click(object sender, EventArgs e)
        {
            btnPD2.Visible = true;
            btnHuyPD2.Visible = false;
        }

        private void btnHuyPD3_Click(object sender, EventArgs e)
        {
            btnPD3.Visible = true;
            btnHuyPD3.Visible = false;
        }

        private void btnHuyPD4_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnPD4.Visible = true;
            btnHuyPD4.Visible = false;
        }
    }
}
