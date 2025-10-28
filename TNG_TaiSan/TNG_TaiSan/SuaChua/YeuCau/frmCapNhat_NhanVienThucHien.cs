using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.SuaChua.YeuCau
{
    public partial class frmCapNhat_NhanVienThucHien : Form
    {
        public int iID, iID_TaiSan, iD_TrangThai, iID_ViTri;
        public string sMaChiNhanh, sTenViTri, sNhanVienYeuCau, sTenTaiSan, sMoTaLoi, sNhanVienThucHien;
        public DateTime dThoiGianYeuCau, dThoiGianBatDau, dThoiGianHoanThanh;
        public frmCapNhat_NhanVienThucHien()
        {
            InitializeComponent();

        }

        private void frmCapNhat_NhanVienThucHien_Load(object sender, EventArgs e)
        {

            clsSC_YeuCau yeucau = new clsSC_YeuCau();
            DataTable dt = yeucau.SC_YeuCau_SelectOne(iID);
            if (dt.Rows.Count > 0)
            {
                this.Text += "Tài sản : " + sTenTaiSan;
                txtGhiChu.Text = dt.Rows[0]["TH_GhiChu"].ToString();
            }
            if (dThoiGianBatDau < dThoiGianYeuCau)
            {
                dtpNgay_BatDau.Value = DateTime.Now;
            }
            else
            {
                dtpNgay_BatDau.Value = dThoiGianBatDau;
            }
            if (Convert.ToInt32(dt.Rows[0]["iddmTrangThai"]) != 17)
            {
                dtpNgayKetThuc.Value = DateTime.Now;
                cbxHoanThanh.Checked = false;
            }
            if (Convert.ToInt32(dt.Rows[0]["iddmTrangThai"]) == 17)
            {
                dtpNgayKetThuc.Value = dThoiGianHoanThanh;
                cbxHoanThanh.Checked = true;
            }
            //if (dThoiGianHoanThanh < dtpNgay_BatDau.Value)
            //{
            //    dtpNgayKetThuc.Value = dtpNgay_BatDau.Value;
            //    cbxHoanThanh.Checked = false;
            //}
            //else
            //{
            //    dtpNgayKetThuc.Value = dThoiGianHoanThanh;
            //    cbxHoanThanh.Checked = true;
            //}
            Load_fg_NoiDung();
            Load_cbbNhanVienThucHien();
            if (dt.Rows[0]["TH_NhanVien"].ToString() == "")
            {
                return;
            }
            cbbNhanVienThucHien.EditValue = dt.Rows[0]["TH_NhanVien"].ToString();

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Load_cbbNhanVienThucHien()
        {
            clsBD_NhanVienThucHien nhanvien = new clsBD_NhanVienThucHien();
            DataTable dt = nhanvien.NhanVienSua_TheoChiNhanh(sMaChiNhanh);
            if (dt.Rows.Count > 0)
            {
                cbbNhanVienThucHien.Properties.DataSource = dt;
                cbbNhanVienThucHien.EditValue = sNhanVienThucHien;
            }

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbNhanVienThucHien.Text))
            {
                MessageBox.Show("Thiếu thông tin: Nhân viên thực hiện ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhanVienThucHien.Focus();
                return;
            }
            //Kiểm tra tình trạng sửa chữa để tính số phút sửa
            clsSC_YeuCau yeuCau = new clsSC_YeuCau();
            DateTime TGBatDau = Convert.ToDateTime(dtpNgay_BatDau.Value);
            DateTime TGHoanThanh = Convert.ToDateTime(dtpNgayKetThuc.Value);
            if (cbxHoanThanh.Checked && TGBatDau >= TGHoanThanh)
            {
                MessageBox.Show("Thời gian bắt đầu sửa chữa không thể lớn hơn hoặc bằng thời gian hoàn thành sửa chữa.", "Thông báo lỗi"
                    , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int iIddmTrangThai = 0;
            string sTH_NhanVien = Convert.ToString(cbbNhanVienThucHien.EditValue);
            if (cbxHoanThanh.Checked && iD_TrangThai >= 15 && iD_TrangThai <= 16)
            {
                iIddmTrangThai = 17;
            }
            else
            {
                iIddmTrangThai = iD_TrangThai;
            }
            yeuCau.SC_YeuCau_UpdateNgayHoanThanh(iID, TGBatDau, TGHoanThanh, sTH_NhanVien);
            
            //Update thông tin bảng nội dung sửa chữa
            clsSC_NoiDung_SC_Append clsND = new clsSC_NoiDung_SC_Append();
           
            for (int i = fg_NoiDung.Rows.Fixed; i < fg_NoiDung.Rows.Count; i++)
            {
                long lId_NoiDung = Convert.ToInt64(fg_NoiDung.GetIntValue(i, "ID"));
                if (fg_NoiDung.GetBoolValue(i, "ThucHien") == true && fg_NoiDung.GetBoolValue(i, "DaThucHien") == false)
                {
                    clsND.SC_NoiDung_SC_Insert(iID, lId_NoiDung);
                }
                if (fg_NoiDung.GetBoolValue(i, "ThucHien") == false && fg_NoiDung.GetBoolValue(i, "DaThucHien") == true)
                {
                    clsND.NoiDungSC_Delete(iID, lId_NoiDung);
                }
            }
            this.Close();

        }
        private void Load_fg_NoiDung()
        {
            clsSC_DanhMucNoiDung_Append cls = new clsSC_DanhMucNoiDung_Append();
            DataTable dt = cls.GetAll(true);
            fg_NoiDung.SetDataSource(dt, true);

            DataTable dath = cls.DanhSachTheoIDYeuCau(iID);
            foreach (DataRow dr in dath.Rows)
            {
                for (int i = fg_NoiDung.Rows.Fixed; i < fg_NoiDung.Rows.Count; i++)
                {
                    if (Convert.ToInt64(dr["id_NoiDung"]) == fg_NoiDung.GetIntValue(i, "ID"))
                    {
                        fg_NoiDung[i, "ThucHien"] = true;
                        fg_NoiDung[i, "DaThucHien"] = true;
                    }
                }
            }
        }
    }
}
