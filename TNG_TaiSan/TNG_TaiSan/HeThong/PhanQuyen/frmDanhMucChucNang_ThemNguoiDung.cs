using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes; 

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDanhMucChucNang_ThemNguoiDung : Form
    {
        public List<TNG_TaiSan.DanhMuc.frmDanhMucChucNang.tempUser> lstND = new List<TNG_TaiSan.DanhMuc.frmDanhMucChucNang.tempUser>();
        public string tenChucNang;
        public int iIDChucNang;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDanhMucChucNang_ThemNguoiDung()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_nhanvien);
            m_oFilter.AddFilterControl(txtTenDangNhap);
            m_oFilter.AddFilterControl(txtMaNS);
            m_oFilter.AddFilterControl(txtHoTen); 
        }

        private void frmDanhMucChucNang_ThemNguoiDung_Load(object sender, EventArgs e)
        {
            this.Text = "" + tenChucNang + " - Thêm Người Dùng";
            var cls = new clsHeThong_Append();
            DataTable dtCn = cls.GetDanhSach_ChiNhanh();

            DataTable dt = new DataTable();
            dt.Columns.Add("MaChiNhanh", typeof(string));
            dt.Columns.Add("TenChiNhanh", typeof(string));
            dt.Rows.Add(new Object[] { "", "Tất cả" });
            dt.Merge(dtCn, true);

            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
            //cbbChiNhanh.EditValue = "";
            cbbChiNhanh.EditValue = GlobalModuls.Global.glbMaChiNhanh;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            var cls = new clsHeThong_Append();
            DataTable dtBp = cls.GetBoPhan_wChiNhanh(cbbChiNhanh.EditValue.ToString());

            DataTable dt2 = new DataTable();
            dt2.Columns.Add("MaBoPhan", typeof(string));
            dt2.Columns.Add("TenBoPhan", typeof(string));
            dt2.Rows.Add(new Object[] { "", "Tất cả" });
            dt2.Merge(dtBp, true);

            cbbBoPhan.Tag = 0;
            cbbBoPhan.Properties.DataSource = dt2;
            cbbBoPhan.Tag = 1;
            cbbBoPhan.EditValue = "";
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }
        private void TimKiem() 
        {
            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
            DataTable dt = cls.TimKiemNhanVien(cbbChiNhanh.EditValue.ToString(), cbbBoPhan.EditValue.ToString(), txtMaNS.Text.Trim(), txtTenDangNhap.Text.Trim(), txtHoTen.Text, iIDChucNang);
            fg_nhanvien.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_nhanvien.ApplyFilters();
            fg_nhanvien.AutoSizeRows();
            fg_nhanvien.AllowEditing = false;
            fg_nhanvien.Cols["CapQuyen"].AllowEditing = true;
        }
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            int dem = 0;
            for (int i = fg_nhanvien.Rows.Fixed; i < fg_nhanvien.Rows.Count; i++)
            {
                if (fg_nhanvien.GetBoolValue(i, "CapQuyen") == true)
                {
                    var chon = new TNG_TaiSan.DanhMuc.frmDanhMucChucNang.tempUser();
                    chon.temp_maNhanVien = fg_nhanvien.GetDataDisplay(i, "TenDangNhap");
                    lstND.Add(chon);
                    dem++;
                }
            }
            if (dem > 0)
            {
                new Alert().ShowSuccess("Đã thêm mới thành công");
                //this.DialogResult = DialogResult.OK;
            }
            //this.Close();
        }

        private void fg_nhanvien_Click(object sender, EventArgs e)
        {
            if (fg_nhanvien.Row < fg_nhanvien.Rows.Fixed) return;
            fg_nhanvien[fg_nhanvien.Row, "CapQuyen"] = !fg_nhanvien.GetBoolValue(fg_nhanvien.Row, "CapQuyen");
        }
    }
}
