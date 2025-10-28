using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using System.Text.RegularExpressions;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmNhaCungCap : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        List<int> lst = new List<int>();

        public frmNhaCungCap()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenDayDu);
            m_oFilter.AddFilterControl(txtTenVietTat);
            fg.AutoSizeRow(0);

            //btnThem.KiemTraChucNang(383);
            //btnCapNhat.KiemTraChucNang(383);
            //btnXoa.KiemTraChucNang(384);
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
       
        private void LoadDanhSach()
        {
            clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
            DataTable dt = cls.DanhSach();
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.FlexGrid_RemoveZero("SoDienThoai", "SoDienThoai");
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Hãy chọn nhà cung cấp muốn cập nhật thông tin!!!");
                return;
            }
            frmDm_NhaCungCap_CapNhat frm = new frmDm_NhaCungCap_CapNhat();
            frm.idnhacc = fg.GetIntValue(fg.Row, "ID_NhaCC");
            frm.ShowDialog();
            LoadDanhSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa nhà cung cấp " + fg.GetDataDisplay(fg.Row, "TenDayDu"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_NhaCungCap cls = new clsDM_NhaCungCap();
                    cls.Xoa(fg.GetIntValue(fg.Row, "ID_NhaCC"));
                    new Alert().ShowWarning("Xóa thành công");
                }
            }
            LoadDanhSach();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmDm_NhaCungCap_ThemMoi frm = new frmDm_NhaCungCap_ThemMoi();
            frm.ShowDialog();
            LoadDanhSach();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            frmDm_NhaCungCap_CapNhat frm = new frmDm_NhaCungCap_CapNhat();
            frm.idnhacc = fg.GetIntValue(fg.Row, "ID_NhaCC");
            frm.ShowDialog();
            LoadDanhSach();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private string ReplaceSpace(string input)
        {
            return Regex.Replace(input.Trim(), @"\s+", " ");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
            string sNguoiTao = GlobalModuls.Global.glbUName;
            foreach (DataRow row in dataExcel.Rows)
            {
                string TenDayDu = ReplaceSpace(row["TenDayDu"].ToString());
                string TenVietTat = ReplaceSpace(row["TenVietTat"].ToString());
                string TenTiengAnh = ReplaceSpace(row["TenTiengAnh"].ToString());
                string MaSo = ReplaceSpace(row["MaSo"].ToString());
                string MaSoThue = ReplaceSpace(row["MaSoThue"].ToString());
                string SoDangKyKinhDoanh = ReplaceSpace(row["SoDangKyKinhDoanh"].ToString());
                string SoDienThoai = ReplaceSpace(row["SoDienThoai"].ToString());
                string DiaChi = ReplaceSpace(row["DiaChi"].ToString());
                string Website = ReplaceSpace(row["Website"].ToString());
                string Email = ReplaceSpace(row["Email"].ToString());
                string NguoiDaiDien = ReplaceSpace(row["NguoiDaiDien"].ToString());
                string SoTaiKhoan = ReplaceSpace(row["SoTaiKhoan"].ToString());
                string NganHang = ReplaceSpace(row["NganHang"].ToString());
                new clsDM_NhaCungCap().DM_NhaCC_Import(TenDayDu, TenVietTat, TenTiengAnh, MaSo, MaSoThue, SoDangKyKinhDoanh, SoDienThoai, Email, DiaChi, Website, NguoiDaiDien, SoTaiKhoan, NganHang, sNguoiTao);
            }
            new Alert().ShowSuccess("Import thành công !!!");
            LoadDanhSach();
        }

        private void btnTaiMau_Click(object sender, EventArgs e)
        {
            DataTable excelTable = new DataTable();
            excelTable.Columns.Add("TenDayDu", typeof(String));
            excelTable.Columns.Add("TenVietTat", typeof(String));
            excelTable.Columns.Add("TenTiengAnh", typeof(String));
            excelTable.Columns.Add("MaSo", typeof(String));
            excelTable.Columns.Add("MaSoThue", typeof(String));
            excelTable.Columns.Add("SoDangKyKinhDoanh", typeof(String));
            excelTable.Columns.Add("SoDienThoai", typeof(int));
            excelTable.Columns.Add("DiaChi", typeof(String));
            excelTable.Columns.Add("Website", typeof(String));
            excelTable.Columns.Add("Email", typeof(String));
            excelTable.Columns.Add("NguoiDaiDien", typeof(String));
            excelTable.Columns.Add("SoTaiKhoan", typeof(String));
            excelTable.Columns.Add("NganHang", typeof(String));

            string[] selectedColumns = new[] { 
                "TenDayDu",
                "TenVietTat",
                "TenTiengAnh", 
                "MaSo",
                "MaSoThue",
                "SoDangKyKinhDoanh",
                "SoDienThoai",
                "DiaChi",
                "Website",
                "Email",
                "NguoiDaiDien",
                "SoTaiKhoan",
                "NganHang",
            };
            DataTable dt = new DataView(excelTable).ToTable(false, selectedColumns);
            new ExcelPlugin().ExportToExcel(dt, "Import_DM_NhaCungCap");
        }
    }
}
