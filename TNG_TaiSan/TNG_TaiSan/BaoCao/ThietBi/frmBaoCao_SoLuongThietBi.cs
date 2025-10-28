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

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_SoLuongThietBi : Form
    {
        public frmBaoCao_SoLuongThietBi()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
              
        }

        private void frmBaoCao_SoLuongThietBi_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 0;

        }

        private void XuLyHienThi() {
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            ////ts mua moi
            fg.Merge(0, 0, "SL_MuaMoi", "SL_ConLai", "Tài sản mua mới");
            fg.Merge(1, 1, "SL_MuaMoi", "SL_MuaMoi", "SL Mua mới");
            fg.Merge(1, 1, "SL_ChoMuonNoiBo", "SL_ChoMuonNoiBo", "SL Cho mượn nội bộ");
            fg.Merge(1, 1, "SL_ChoMuonNgoai", "SL_ChoMuonNgoai", "SL Cho mượn ngoài");
            fg.Merge(1, 1, "SL_ConLai", "SL_ConLai", "Còn lại");

            //tai san muon
            fg.Merge(0, 0, "SL_MuonNoiBo", "Tong_Muon", "Tài sản mượn");
            fg.Merge(1, 1, "SL_MuonNoiBo", "SL_MuonNoiBo", "SL Mượn nội bộ");
            fg.Merge(1, 1, "SL_MuonNgoai", "SL_MuonNgoai", "SL Thuê/Mượn ngoài");
            fg.Merge(1, 1, "Tong_Muon", "Tong_Muon", "Tổng");

            // thực tế
            fg.Merge(0, 1, "ThucTe", "ThucTe", "Thực tế");


            fg_nhom.AutoSizeRow(0);
            fg_nhom.Merge(0, 1, "STT", "STT", "STT");
            fg_nhom.Merge(0, 1, "TenNhomTS", "TenNhomTS", "Nhóm tài sản");
            fg_nhom.Merge(0, 1, "SL_QuanLy", "SL_QuanLy", "Số lượng quản lý");

            fg_nhom.Merge(0, 0, "SL_TrongKho", "SL_DaThanhLy", "Tình trạng sử dụng");
            fg_nhom.Merge(1, 1, "SL_TrongKho", "SL_TrongKho", "Trong Kho");
            fg_nhom.Merge(1, 1, "SL_TrenTruyen", "SL_TrenTruyen", "Trên chuyền");
            fg_nhom.Merge(1, 1, "SL_DangDieuChuyen", "SL_DangDieuChuyen", "Đang điều chuyển");
            fg_nhom.Merge(1, 1, "SL_DaThanhLy", "SL_DaThanhLy", "Đã thanh lý");
            fg_nhom.Merge(1, 1, "SL_Mat", "SL_Mat", "Đã mất");

            fg_nhom.Merge(0, 0, "SL_BinhThuong", "SL_Hong", "Tình trạng chất lượng");
            fg_nhom.Merge(1, 1, "SL_BinhThuong", "SL_BinhThuong", "Tốt");
            fg_nhom.Merge(1, 1, "SL_DangSuaChua", "SL_DangSuaChua", "Kém");
            fg_nhom.Merge(1, 1, "SL_Hong", "SL_Hong", "Hỏng");
        
        }

        private void fgBaoCao_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Hãy chọn chi nhánh cần xem");
                return;
            }
            string maCN = fg.GetData(fg.Row, "MaChiNhanh").ToString();
            frmBaoCao_SoLuongThietBiTheoNhom frm = new frmBaoCao_SoLuongThietBiTheoNhom();
            frm.maChiNhanh = maCN;
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            if (fg.Cols[fg.Col].Name == "STT" || fg.Cols[fg.Col].Name == "TenChiNhanh")
            {
                return;
            }
            if (fg.Cols[fg.Col].Name == "SL_QL")
            {
                frm.DanhDau = "QuanLy";
            }
            if (fg.Cols[fg.Col].Name == "SL_Xuat")
            {
                frm.DanhDau = "Xuat";
            }
            if (fg.Cols[fg.Col].Name == "SL_Nhap")
            {
                frm.DanhDau = "Nhap";
            }
            if (fg.Cols[fg.Col].Name == "ThucTe")
            {
                frm.DanhDau = "ThucTe";
            }
            frm.Show();
        }

        private void fgBaoCao_Click(object sender, EventArgs e)
        {

        }

        private void Load_fg() {
            var clsBaoCao = new clsBaoCaoThietBi();
            fg.SetDataSource(clsBaoCao.BaoCao_SoLuongThietBi_v4(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue)));
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("SL_QL", "ThucTe");
            
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            Load_fg_nhom();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
            {
                clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
                DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
                DataRow newRow = dt.NewRow();
                newRow[0] = 0;
                newRow["TenNhomTS"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);
                cbbNhomTS.Properties.DataSource = dt;
                cbbNhomTS.Tag = 0;
                cbbNhomTS.Tag = 1;
                cbbNhomTS.EditValue = 0;
            }
            Load_fg();
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            fg.Visible = true;
            fg_nhom.Visible = false;
        }

        private void btnXem_Nhom_Click(object sender, EventArgs e)
        {
            fg.Visible = false;
            fg_nhom.Visible = true;
            Load_fg_nhom();
        }

        private void Load_fg_nhom()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCao_SoLuongThietBi_TheoNhomTS(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg_nhom.SetDataSource(dt, true);
            fg_nhom.AutoSizeRows();
            fg_nhom.AddSummaryRowAuto();

            fg_nhom.FlexGrid_RemoveZero("SL_QuanLy", "SL_Hong");
        }

        private void fg_nhom_DoubleClick(object sender, EventArgs e)
        {
            if (fg_nhom.Row < 0)
            {
                MessageBox.Show("Hãy chọn nhóm tài sản cần xem");
                return;
            }
            string maCN = "";
            frmBaoCao_SoLuongThietBiTheoNhom frm = new frmBaoCao_SoLuongThietBiTheoNhom();
            frm.maChiNhanh = maCN;
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.idNhomTS = fg_nhom.GetIntValue(fg_nhom.Row, "ID_NhomTaiSan");
            if (fg_nhom.Cols[fg_nhom.Col].Name == "STT" || fg_nhom.Cols[fg_nhom.Col].Name == "TenNhomTS" || fg_nhom.Cols[fg_nhom.Col].Name == "ThucTe")
            {
                return;
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_QuanLy")
            {
                frm.DanhDau = "Tong";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_TrongKho")
            {
                frm.DanhDau = "TrongKho";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_TrenTruyen")
            {
                frm.DanhDau = "TrenChuyen";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_DangDieuChuyen")
            {
                frm.DanhDau = "DieuChuyen";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_Mat")
            {
                frm.DanhDau = "Mat";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_DaThanhLy")
            {
                frm.DanhDau = "ThanhLy";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_BinhThuong")
            {
                frm.DanhDau = "Tot";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_DangSuaChua")
            {
                frm.DanhDau = "Kem";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "SL_Hong")
            {
                frm.DanhDau = "Hong";
            }
            frm.ShowDialog();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
      
    }
}
