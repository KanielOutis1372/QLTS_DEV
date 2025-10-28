using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_ThueMuonTheoChiNhanh : Form
    {
        public string maChiNhanh = "";
        public frmBaoCao_ThueMuonTheoChiNhanh()
        {
            InitializeComponent();
        }

        private void frmBaoCao_ThueMuonTheoChiNhanh_Load(object sender, EventArgs e)
        {
            //
            clsHeThong_Append cls = new clsHeThong_Append();
            var chiNhanhXem = cls.Select_WMaChiNhanh(maChiNhanh); 
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = maChiNhanh;

            LoaData();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoaData();
        }
        private void LoaData()
        {
            if (cbbChiNhanh.EditValue == null)
            {
                new Alert().ShowInfo("Vui lòng chọn chi nhánh");
                return;
            }
            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.BaoCao_ThueThietBi_ChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            fgBaoCaoThue.SetDataSource(data);
            fgBaoCaoThue.GroupData("TenDayDu", "TenTaiSan", "Nhà cung cấp: ");
            //fgBaoCaoThue.AddSummaryRowAuto();

            var data2 = clsBaoCao.BaoCao_MuonThietBi_ChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            fgBaoCaoMuon.SetDataSource(data2);
            fgBaoCaoMuon.GroupData("TenDayDu", "TenTaiSan", "Nhà cung cấp: ");
            //fgBaoCaoMuon.AddSummaryRowAuto();

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoaData();
        }
         
    }
}
