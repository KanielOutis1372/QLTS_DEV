using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc.TaiKhoan
{
    public partial class frmTaiKhoan_Main : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmTaiKhoan_Main()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenDangNhap);
            m_oFilter.AddFilterControl(txtTenDayDu);
            btnThemMoi.KiemTraChucNang(370);
            btnCapNhat.KiemTraChucNang(370);
            btnXoa.KiemTraChucNang(371);
        }

        private void frmTaiKhoan_Main_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";  
        }

        private void Load_fg() {
            clsTaiKhoan cls = new clsTaiKhoan();
            DataTable dt = cls.DanhSach(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToString(cbbBoPhan.EditValue));
            fg.SetDataSource(dt, true);
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dt = cls.DanhSachBoPhan_TheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[2] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0); 
            cbbBoPhan.Properties.DataSource = dt;
            cbbBoPhan.EditValue = "";

            Load_fg();
        }

        private void cbbBoPhan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmTaiKhoan_Them frm = new frmTaiKhoan_Them();
            frm.MaChiNhanh = cbbChiNhanh.EditValue.ToString();
            frm.MaBoPhan = cbbBoPhan.EditValue.ToString();
            frm.Show();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn tài khoản muốn chỉnh sửa!!!");
                return;
            }
            frmTaiKhoan_Sua frm = new frmTaiKhoan_Sua();
            frm.TenDangNhap = fg.GetDataDisplay(fg.Row, "TenDangNhap");
            frm.ShowDialog();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn tài khoản muốn xóa!!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá tên đăng nhập đã chọn??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsTaiKhoan cls = new clsTaiKhoan();
                cls.Xoa(fg.GetDataDisplay(fg.Row, "TenDangNhap"));
                new Alert().ShowWarning("Xóa thành công!!!");
                Load_fg();
            }
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            frmTaiKhoan_Sua frm = new frmTaiKhoan_Sua();
            frm.TenDangNhap = fg.GetDataDisplay(fg.Row, "TenDangNhap");
            frm.ShowDialog();
        }
    }
}
