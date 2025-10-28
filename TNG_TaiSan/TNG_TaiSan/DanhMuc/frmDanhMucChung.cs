using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TNG_TaiSan.Classes;
using System.Data.SqlClient;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucChung : DevExpress.XtraEditors.XtraForm
    {
        public frmDanhMucChung()
        {
            InitializeComponent();
            //btnThemMoi.KiemTraChucNang(201);
            //btnCapNhat.KiemTraChucNang(202);
            //btnXoa.KiemTraChucNang(203);
            //if (GlobalModuls.Global.glbUName == "Admin")
            //{
            //    btnThemMoi.Enabled = true;
            //    btnCapNhat.Enabled = true;
            //    btnXoa.Enabled = true;
            //}
            //else
            //{
            //    btnThemMoi.Enabled = false;
            //    btnCapNhat.Enabled = false;
            //    btnXoa.Enabled = false;
            //}
        }

        private void frmDanhMucChung_Load(object sender, EventArgs e)
        {
            LoadDanhSachMa();
        }
        private void LoadDanhSachMa()
        {
            DataTable dt = new clsDM_Append().DM_Chung_Nhom();
            gcMaDanhMuc.DataSource = dt;
        }
        private void LoadDanhMuc()
        {
            try
            {
                var maDanhMuc = grvMaDanhMuc.GetFocusedRowCellValue("MaDanhMuc").ToString();
                DataTable dt = new clsDM_Append().DM_Chung_DanhSach(maDanhMuc);
                gcDanhMuc.DataSource = dt;
            }
            catch
            {
                gcDanhMuc.DataSource = null;
            }
        }
        private void grvMaDanhMuc_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            LoadDanhMuc();
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhMuc();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            string maDM = grvMaDanhMuc.GetFocusedRowCellValue("MaDanhMuc").ToString();
            frmDanhMucChung_ThemMoi frmThemMoi = new frmDanhMucChung_ThemMoi(maDM); 
            if (frmThemMoi.ShowDialog() == DialogResult.OK)
            {
                //LoadDanhSachMa();
                LoadDanhMuc();
            }
            
        } 
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (grvDanhMuc.GetFocusedRowCellValue("ID") == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật");
                return;
            } 
            int id = (int)grvDanhMuc.GetFocusedRowCellValue("ID");
            frmDanhMucChung_CapNhat frmCapNhat = new frmDanhMucChung_CapNhat();
            frmCapNhat.ID = id;
            if (frmCapNhat.ShowDialog() == DialogResult.OK)
            { 
                LoadDanhMuc();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            var listDanhMuc = grvDanhMuc.GetSelectedRows();
            if (listDanhMuc.Length <= 0)
            {
                MessageBox.Show("Hãy chọn dòng cần xóa");
                return;
            }
            if (MessageBox.Show("Xóa danh mục đã chọn?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                foreach (var index in listDanhMuc)
                {
                    int id = (int)grvDanhMuc.GetRowCellValue(index, "ID");
                    var danhMuc = new clsDanhMucChung();
                    danhMuc.DanhMucChung_Delete(id);
                }
                LoadDanhMuc();
            }
        }
        private void grvDanhMuc_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnXoa.PerformClick(); 
            }  
        }
    }
}