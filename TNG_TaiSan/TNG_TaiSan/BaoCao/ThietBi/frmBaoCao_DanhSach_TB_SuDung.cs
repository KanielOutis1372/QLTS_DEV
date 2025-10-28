using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_DanhSach_TB_SuDung : Form
    {
        public frmBaoCao_DanhSach_TB_SuDung()
        {
            InitializeComponent();
            fgBaoCao.AutoSizeRow(0);
            fgBaoCao.Merge(0, 1, "STT", "STT", "STT");
            fgBaoCao.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");
            fgBaoCao.Merge(0, 1, "SL_QuanLy", "SL_QuanLy", "Số lượng sử dụng");

            fgBaoCao.Merge(0, 0, "SL_Khac", "SL_Mat", "Vị trí sử dụng");
            fgBaoCao.Merge(1, 1, "SL_Khac", "SL_Khac", "Khác");
            fgBaoCao.Merge(1, 1, "SL_ThucDung", "SL_ThucDung", "Trên truyền");
            fgBaoCao.Merge(1, 1, "SL_DangDieuChuyen", "SL_DangDieuChuyen", "Đang điều chuyển");
            fgBaoCao.Merge(1, 1, "SL_DaThanhLy", "SL_DaThanhLy", "Đã thanh lý");
            fgBaoCao.Merge(1, 1, "SL_Mat", "SL_Mat", "Đã mất");
            

            fgBaoCao.Merge(0, 0, "SL_BinhThuong", "SL_DuPhong", "Tình trạng");
            fgBaoCao.Merge(1, 1, "SL_BinhThuong", "SL_BinhThuong", "Bình thường");
            fgBaoCao.Merge(1, 1, "SL_DangBaoDuong", "SL_DangBaoDuong", "Bảo Dưỡng");
            fgBaoCao.Merge(1, 1, "SL_DangSuaChua", "SL_DangSuaChua", "Đang sửa chữa");
            fgBaoCao.Merge(1, 1, "SL_Hong", "SL_Hong", "Hỏng");
            fgBaoCao.Merge(1, 1, "SL_DuPhong", "SL_DuPhong", "Dự phòng"); 
        }
        public void frmBaoCao_DanhSach_TB_SuDung_Load(Object sender, EventArgs e)
        {
            var clsBaoCao = new clsBaoCaoThietBi();
            fgBaoCao.SetDataSource(clsBaoCao.spBaoCao_SoLuongThietBi_SD());
            fgBaoCao.AddSummaryRowAuto();
        }

        private void fgBaoCao_Click(object sender, EventArgs e)
        {

        }

        private void fgBaoCao_DoubleClick(object sender, EventArgs e)
        {
            if (fgBaoCao.Row < 0)
            {
                MessageBox.Show("Hãy chọn chi nhánh cần xem");
                return;
            }
            string maCN = fgBaoCao.GetData(fgBaoCao.Row, "MaChiNhanh").ToString();
            string TenCN = fgBaoCao.GetData(fgBaoCao.Row, "TenChiNhanh").ToString(); ;
            frmBaoCao_DanhSach_TB_SuDung_ChiTiet frm = new frmBaoCao_DanhSach_TB_SuDung_ChiTiet();
            frm.maChiNhanh = maCN;
            frm.Text = "Danh sách thiết bị: " + TenCN;
            frm.ShowDialog();
        }



    }
}
