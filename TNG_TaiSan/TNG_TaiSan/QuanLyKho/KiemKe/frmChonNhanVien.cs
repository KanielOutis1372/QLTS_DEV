using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    public partial class frmChonNhanVien : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable dtallByUser = new DataTable();
        DataTable dtTreeCat = new DataTable();
        public int idKiemKe = 0;
        public frmChonNhanVien()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_nhanvien);
            m_oFilter.AddFilterControl(txtMaNS);
            m_oFilter.AddFilterControl(txtTenDangNhap);
            m_oFilter.AddFilterControl(txtHoTen);
        }


        private void frmChonNhanVien_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtCn = cls.DanhSach();
            DataTable dt = new DataTable();
            dt.Columns.Add("MaChiNhanh", typeof(string));
            dt.Columns.Add("TenChiNhanh", typeof(string));
            dt.Rows.Add(new Object[] { "", "Tất cả" });
            dt.Merge(dtCn, true);

            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }


        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            string sMaChiNhanh, sMaBoPhan, sMaNhanVien, sHoTen, sTenDangNhap = "";
            clsPQ_PhanQuyen cls = new clsPQ_PhanQuyen();
            if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            {
                sMaChiNhanh = "";
            }
            else
            {
                sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
            }
            if (Convert.ToString(cbbBoPhan.EditValue) == "")
            {
                sMaBoPhan = "";
            }
            else
            {
                sMaBoPhan = cbbBoPhan.EditValue.ToString();
            }
            if (!string.IsNullOrEmpty(txtMaNS.Text))
            {
                sMaNhanVien = txtMaNS.Text.Trim() + "";
            }
            else
            {
                sMaNhanVien = "";
            }
            if (!string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                sTenDangNhap = txtTenDangNhap.Text.Trim() + "";
            }
            else
            {
                sTenDangNhap = "";
            }
            if (!string.IsNullOrEmpty(txtHoTen.Text))
            {
                sHoTen = txtHoTen.Text.Trim() + "";
            }
            else
            {
                sHoTen = "";
            }

            int iIdChucNang = 0;
            DataTable dt = cls.TimKiemNhanVien(sMaChiNhanh, sMaBoPhan, sMaNhanVien, sTenDangNhap, sHoTen, iIdChucNang);
            fg_nhanvien.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_nhanvien.ApplyFilters();
            fg_nhanvien.AutoSizeRows();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dtBp = cls.DanhSachBoPhan_TheoChiNhanh(cbbChiNhanh.EditValue.ToString());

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

        private void btnLuu_Click(object sender, EventArgs e)
        {
            for (int i = fg_nhanvien.Rows.Fixed; i < fg_nhanvien.Rows.Count; i++)
            {
                string maNhanVien = fg_nhanvien.GetDataDisplay(i, "MaNhanVien");
                if (fg_nhanvien.GetBoolValue(i, "Chon") && !string.IsNullOrEmpty(maNhanVien))
                {
                    string hoVaTen = fg_nhanvien.GetDataDisplay(i, "HoTen");
                    string chucVu = fg_nhanvien.GetDataDisplay(i, "TenChucVu");
                    string boPhan = fg_nhanvien.GetDataDisplay(i, "TenBoPhan");
                    new clsKho_KiemKe().HoiDong_ThemMoi(idKiemKe, maNhanVien, hoVaTen, chucVu, boPhan);
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
