using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.PhanQuyen
{
    public partial class frm_PhanQuyenKho : Form
    {
        DataTable dtNVKho = new DataTable();
        public frm_PhanQuyenKho()
        {
            InitializeComponent();
        }

        private void frm_PhanQuyenKho_Load(object sender, EventArgs e)
        {
            Load_ccbChiNhanh();
        }

        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dtXuat = cls.GetDanhSach_ChiNhanh();
            DataRow nRow = dtXuat.NewRow();
            nRow[0] = "";
            nRow[1] = "Tất cả";
            dtXuat.Rows.InsertAt(nRow, 0);
            cbbChiNhanh.Properties.DataSource = dtXuat;
            cbbChiNhanh.EditValue = "";
        }
        private void Load_fg()
        {

            clsDM_KhoTaiSan kho = new clsDM_KhoTaiSan();
            DataTable dt = kho.DanhSachKhoTaiSan(Convert.ToString(cbbChiNhanh.EditValue));
            fg.SetDataSource(dt, true);
            Grouping_fg();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenKho"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenChiNhanh"].Index, fg.Cols["TenChiNhanh"].Index, 1, "Chi nhánh: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_cbbNhanVien();
        }

        #region NHÂN VIÊN DUYỆT
        private void Load_cbbNhanVien()
        {
            clsDanhMucChung chung = new clsDanhMucChung();
            DataTable dtChung = chung.DanhSachNhanVien_TheoMaChiNhanh("");
            cbbNhanVien.Properties.DataSource = dtChung;
            cbbNhanVien.EditValue = null;
        }
        private void Load_fg_nhanvien()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsPQ_QuanLyKho_Append cls = new clsPQ_QuanLyKho_Append();
            int a = fg.GetIntValue(fg.Row, "ID_DMKhoTS");
            dtNVKho = cls.PQKho_GetAll(fg.GetIntValue(fg.Row, "ID_DMKhoTS"), "");
            fg_nhanvien.SetDataSource(dtNVKho, true);
        }
        private void btnThemNhanVienDuyet_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            DataRow[] dtr = dtNVKho.Select("MaNhanVien = '" + cbbNhanVien.EditValue.ToString()+"'");
            if (cbbNhanVien.EditValue == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần thêm!", "Thông báo");
                return;
            }
            else
            {
                if (dtr.Count() == 0)
                {
                    clsPQ_QuanLyKho cls = new clsPQ_QuanLyKho();
                    cls.iIdKho = fg.GetIntValue(fg.Row, "ID_DMKhoTS");
                    cls.sMaNhanVien = cbbNhanVien.EditValue.ToString();
                    cls.Insert();
                    Load_fg_nhanvien();
                }
                else
                {
                    MessageBox.Show("Nhân viên đã được cấp quyền, không thể thêm", "Thông báo");
                }
            }
        }
        private void fg_nhanvien_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Tab)
            //{
            //    clsPQ_QuanLyKho cls = new clsPQ_QuanLyKho();
            //    cls.iIdKho = fg.GetIntValue(fg.Row, "idKho");

            //    for (int i = fg_nhanvien.Rows.Fixed; i < fg_nhanvien.Rows.Count; i++)
            //    {
            //        if (fg_nhanvien.GetBoolValue(i, "IsEdit") == true)
            //        {
            //            cls.iIdKho = fg.GetIntValue(fg.Row, "idKho");
            //            cls.sMaNhanVien = Convert.ToString(fg_nhanvien.GetData(i, "MaNhanVien"));
            //            if (cls.iIdKho == 0)
            //            {
            //                quyen.Insert();
            //            }
            //            else
            //            {
            //                quyen.Update();
            //            }
            //        }
            //    }
            //}

            if (e.KeyCode == Keys.Delete)
            {
                clsPQ_QuanLyKho cls = new clsPQ_QuanLyKho();
                cls.iIdKho = fg.GetIntValue(fg.Row, "ID_DMKhoTS");
                cls.sMaNhanVien = Convert.ToString(fg_nhanvien.GetData(fg_nhanvien.Row, "TenDangNhap"));
                if (MessageBox.Show("Bạn chắc chắn hủy quyền của nhân viên này", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cls.Delete();
                    Load_fg_nhanvien();
                }
                else
                {
                    return;
                }
            }
        }
        #endregion

        private void fg_Click(object sender, EventArgs e)
        {
            Load_fg_nhanvien();
        }
    }
}
