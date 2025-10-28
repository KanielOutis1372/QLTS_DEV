using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmNoiDungBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmNoiDungBaoDuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenCV_f);
            //btnThemMoi.KiemTraChucNang(387);
            //btnCapNhat.KiemTraChucNang(387);
            //btnXoa.KiemTraChucNang(388);
        }

        private void frmNoiDungBaoDuong_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg()
        {
            clsBD_NoiDungBaoDuong noidung = new clsBD_NoiDungBaoDuong();
            DataTable dt = noidung.SelectAll();
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
        }
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTen_CongViec.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Tên công việc", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTen_CongViec.Focus();
                    return;
                }

                clsBD_NoiDungBaoDuong noidung = new clsBD_NoiDungBaoDuong();
                string sTenCongViec = txtTen_CongViec.Text;
                string sMoTa = txtMoTa.Text;
                noidung.Insert(sTenCongViec, sMoTa);

                new Alert().ShowSuccess("Thêm thành công");
                Load_fg();
            }
            catch
            {
                new Alert().ShowWarning("Thêm thất bại");
            }
        }

        private void btnCapNhat_Click_1(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(txtTen_CongViec.Text) & string.IsNullOrEmpty(txtMoTa.Text))
                {
                    MessageBox.Show("Chọn tên công việc muốn cập nhật!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (fg.Row < 0)
                {
                    return;
                }
                clsBD_NoiDungBaoDuong noidung = new clsBD_NoiDungBaoDuong();
                int id = fg.GetIntValue(fg.Row, "ID");
                DataTable dt = noidung.SelectOne(id);
                if (dt.Rows.Count > 0)
                {
                    String sTenCongViec = txtTen_CongViec.Text;
                    String sMoTa = txtMoTa.Text;
                    noidung.Update(id,sTenCongViec, sMoTa);
                }
                new Alert().ShowSuccess("Cập nhật thành công");
                Load_fg();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (fg.Row < 0)
                {
                    MessageBox.Show("Chọn tên công việc muốn xoá!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                clsBD_NoiDungBaoDuong noidung = new clsBD_NoiDungBaoDuong();
                noidung.Delete(fg.GetIntValue(fg.Row, "ID"));
                new Alert().ShowSuccess("Xoá thành công");
                txtTen_CongViec.Text = "";
                txtMoTa.Text = "";
                Load_fg();
            }
            catch 
            {
                new Alert().ShowWarning("Xoá thất bại");
            }
        }

        private void fg_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            txtTen_CongViec.Text = fg.GetDataDisplay(fg.Row, "TenCongViec");
            txtMoTa.Text = fg.GetDataDisplay(fg.Row, "MoTa");
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
            txtTen_CongViec.Text = "";
            txtMoTa.Text = "";
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
