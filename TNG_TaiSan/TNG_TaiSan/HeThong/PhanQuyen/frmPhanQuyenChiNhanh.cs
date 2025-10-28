using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.PhanQuyen
{
    public partial class frmPhanQuyenChiNhanh : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmPhanQuyenChiNhanh()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_nhanvien);
            m_oFilter.AddFilterControl(txtTenDangNhap);
            fg.AutoSizeRow(0);
            //btnLuu.KiemTraChucNang(366);
        }

        private void frmPhanQuyenChiNhanh_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtXuat = cls.DanhSachChiNhanhTheoHeThong();
            DataRow nRow = dtXuat.NewRow();
            nRow[0] = "";
            nRow[1] = "Tất cả";
            dtXuat.Rows.InsertAt(nRow, 0);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            cbbChiNhanh.EditValue = "";
        }

        private void Load_DanhSachNhanVien() {
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            DataTable dt = phanquyen.DanhSachNhanVien(Convert.ToString(cbbChiNhanh.EditValue));
            fg_nhanvien.SetDataSource(dt, true);
            Grouping_fg();
        }

        private void Load_DanhSachChiNhanh() {
            if (fg_nhanvien.Row < 0)
            {
                return;
            }
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            DataTable dt = phanquyen.DanhSachChiNhanhTheoNhanVien(Convert.ToString(fg_nhanvien.GetDataDisplay(fg_nhanvien.Row, "TenDangNhap")));
            fg.SetDataSource(dt, true);
            
        }

        private void fg_nhanvien_Click(object sender, EventArgs e)
        {
            Load_DanhSachChiNhanh();
        }

        private void fg_nhanvien_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            
        }


        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_nhanvien.Tree.Column = fg_nhanvien.Cols["TenDangNhap"].Index;
            fg_nhanvien.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_nhanvien.Tree.Show(1);
            //Cột bị group
            fg_nhanvien.Subtotal(AggregateEnum.Clear);
            fg_nhanvien.Subtotal(AggregateEnum.Count, 2, fg_nhanvien.Cols["TenChiNhanh"].Index, fg_nhanvien.Cols["TenChiNhanh"].Index, 1, "Chi nhánh: {0}");
            //fg_nhanvien.AutoSizeRows();
            fg_nhanvien.AllowMerging = AllowMergingEnum.Nodes;
        }   

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
          
            
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsPhanQuyen_ChiNhanh phanquyen = new clsPhanQuyen_ChiNhanh();
            string tendangnhap = fg_nhanvien.GetDataDisplay(fg_nhanvien.Row, "TenDangNhap");
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "sudung") == true & fg.GetBoolValue(i, "isEdit") == true)
                {
                    continue;
                }
                if (fg.GetBoolValue(i, "sudung") == true)
                {
                    string MaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
                    phanquyen.PhanQuyen_ChiNhanh_Insert(tendangnhap, MaChiNhanh, 1);
                }
                else
                {
                    string MaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
                    phanquyen.PhanQuyen_ChiNhanh_Delete(tendangnhap, MaChiNhanh);
                }
            }
            new Alert().ShowSuccess("Lưu thành công");
            Load_DanhSachChiNhanh();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmPhanQuyenChiNhanh_Them them = new frmPhanQuyenChiNhanh_Them();
            them.ShowDialog();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DanhSachNhanVien();
            Functions.Fg_ClearAll(fg);
        }

        private void btnChonAll_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "sudung"] = true;
            }
            btnBoChon.Enabled = true;
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "sudung"] = false;
            }
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_DanhSachNhanVien();
        }
    }
}
