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
    public partial class frmBaoCao_LuanChuyenCacChiNhanh : Form
    {
        public string maChiNhanh = "";
        public int idLoaiTS;
        public frmBaoCao_LuanChuyenCacChiNhanh()
        {
            InitializeComponent();
            fgBaoCao.AutoSizeRow(0);
            fgThue.AutoSizeRow(0);
            fgXuat.AutoSizeRow(0);
            fgMuon.AutoSizeRow(0);
        }

        private void frmBaoCao_LuanChuyenCacChiNhanh_Load(object sender, EventArgs e)
        {
            //
              clsHeThong_Append cls = new clsHeThong_Append();
                var chiNhanhXem = cls.Select_WMaChiNhanh(maChiNhanh);
                var tenChiNhanh = chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
                this.Text += chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
               fgBaoCao.Merge(0, 0, "SoLuongChoMuon", "SoLuongChoMuon",tenChiNhanh + " cho mượn");
               fgBaoCao.Merge(0, 0, "SoLuongMuon", "SoLuongMuon", tenChiNhanh + " đã mượn");
               fgBaoCao.Merge(0, 0, "DC_Nhan", "DC_Nhan", tenChiNhanh + " Xuất Điều chuyển QL");
               fgBaoCao.Merge(0, 0, "DC_Xuat", "DC_Xuat", tenChiNhanh + " Nhận Điều chuyển QL");

            //Chi nhánh 
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = maChiNhanh;

            //Loại tài sản
            clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            cbbLoaiTaiSan.Properties.DataSource = loaiTS.SelectAll();
            cbbLoaiTaiSan.Tag = 0;
            cbbLoaiTaiSan.Tag = 1;
            cbbLoaiTaiSan.EditValue = idLoaiTS;

            LoaData();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoaData();
            Load_ThueMuon();
            Load_fgMuonNoiBo();
            Load_fgChoMuonNoiBo();
        }
        private void LoaData()
        {
            if (cbbChiNhanh.EditValue == null)
            {
                new Alert().ShowInfo("Vui lòng chọn chi nhánh");
                return;
            }
            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.BaoCao_LuanChuyenCacChiNhanh_v2(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgBaoCao.SetDataSource(data);
            fgBaoCao.AddSummaryRowAuto();
            fgBaoCao.FlexGrid_RemoveZero("SoLuongChoMuon", "DC_Xuat");
            
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoaData();
            Load_ThueMuon();
            Load_fgMuonNoiBo();
            Load_fgChoMuonNoiBo();
        }

        private void fgBaoCao_DoubleClick(object sender, EventArgs e)
        {
            if (fgBaoCao.Row < 0)
            {
                MessageBox.Show("Hãy chọn chi nhánh cần xem");
                return;
            }
            string maCN_Xem = cbbChiNhanh.EditValue.ToString();
            string maCN_DieuChuyen = fgBaoCao.GetData(fgBaoCao.Row, "MaChiNhanh").ToString();
            frmBaoCao_DanhSachThietBiLuanChuyen frm = new frmBaoCao_DanhSachThietBiLuanChuyen();
            frm.maChiNhanhXem = maCN_Xem;
            frm.maChiNhanhDieuChuyen = maCN_DieuChuyen;
            frm.Show();
        }

        private void Load_ThueMuon() {
            var clsBaoCao = new clsBaoCaoThietBi();
            var data3 = clsBaoCao.ThietBiThueNgoai_v2(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgThue.SetDataSource(data3, true);
            fgThue.AddSummaryRowAuto();

            var data4 = clsBaoCao.ThietBiMuonNgoai_v2(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgMuon.SetDataSource(data4, true);
            fgMuon.AddSummaryRowAuto();

            var data5 = clsBaoCao.ThietBiThueMuon_XuatTra_v2(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fgXuat.SetDataSource(data5, true);
            fgXuat.AddSummaryRowAuto();
        }

        private void Load_fgMuonNoiBo() {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_Muon(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg_Muon.SetDataSource(dt, true);
        
        }

        private void Load_fgChoMuonNoiBo()
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BaoCaoLuanChuyen_ChoMuon(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg_ChoMuon.SetDataSource(dt, true);

        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            LoaData();
            Load_ThueMuon();
            Load_fgMuonNoiBo();
            Load_fgChoMuonNoiBo();
        }
    }
}
