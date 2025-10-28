using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.Component
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
        }

        private void frmTest_Load(object sender, EventArgs e)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable DataTable = cls.rptTyLe_MuaThueMuon((int)DateTime.Now.Year);
            List<string> lables = new List<string>();
            List<int> datas = new List<int>();
            for (int i = 0; i < DataTable.Rows.Count; i++)
            {
                if (Convert.ToInt64(DataTable.Rows[i]["SoLuong"].ToString()) > 0)
                {
                    var tenDanhMuc = DataTable.Rows[i]["TenLoai"].ToString();
                    lables.Add(tenDanhMuc);
                    datas.Add(Convert.ToInt32(DataTable.Rows[i]["SoLuong"].ToString()));
                }
            }
            clsChartHelperDev_12.PieChart(chartThueMuaMuon, lables, datas, "Tỷ lệ mua mới, thuê, mượn năm " + DateTime.Now.Year);
        }
    }
}
