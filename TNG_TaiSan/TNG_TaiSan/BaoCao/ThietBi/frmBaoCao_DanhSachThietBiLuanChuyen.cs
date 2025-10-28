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
    public partial class frmBaoCao_DanhSachThietBiLuanChuyen : Form
    {
        public string maChiNhanhXem { set; get; }
        public string maChiNhanhDieuChuyen { set; get; }
        public frmBaoCao_DanhSachThietBiLuanChuyen()
        {
            InitializeComponent();
        }

        private void frmBaoCao_DanhSachThietBiLuanChuyen_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            var chiNhanhXem = cls.Select_WMaChiNhanh(maChiNhanhXem);
            this.Text += chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();

            var chiNhanhDieuChuyen = cls.Select_WMaChiNhanh(maChiNhanhDieuChuyen);
            tabChoMuon.Text = "1. " + chiNhanhDieuChuyen.Rows[0]["TenChiNhanh"].ToString() + " mượn " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
            tabDaMuon.Text = "2. " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " mượn " + chiNhanhDieuChuyen.Rows[0]["TenChiNhanh"].ToString();
            tabXuat.Text = "3. " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " xuất điều chuyển " + chiNhanhDieuChuyen.Rows[0]["TenChiNhanh"].ToString();
            tabNhan.Text = "4. " + chiNhanhDieuChuyen.Rows[0]["TenChiNhanh"].ToString() + " nhận điều chuyển " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();

            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.spThietBiChoMuon(maChiNhanhXem, maChiNhanhDieuChuyen);
            fgChoMuon.SetDataSource(data);

            var data2 = clsBaoCao.spThietBiChoMuon(maChiNhanhDieuChuyen, maChiNhanhXem);
            fgDaMuon.SetDataSource(data2);

            var data3 = clsBaoCao.ThietBiDieuChuyen_DonVi_QL(maChiNhanhXem, maChiNhanhDieuChuyen);
            fg_Xuat.SetDataSource(data3);

            var data4 = clsBaoCao.ThietBiDieuChuyen_DonVi_QL(maChiNhanhDieuChuyen,maChiNhanhXem);
            fg_nhan.SetDataSource(data4);
        }

        private void xtraTabControl1_Click(object sender, EventArgs e)
        {

        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            var data = clsBaoCao.spThietBiChoMuon(maChiNhanhXem, maChiNhanhDieuChuyen);
            fgChoMuon.SetDataSource(data);

            var data2 = clsBaoCao.spThietBiChoMuon(maChiNhanhDieuChuyen, maChiNhanhXem);
            fgDaMuon.SetDataSource(data2);
        }
 

    }
}
