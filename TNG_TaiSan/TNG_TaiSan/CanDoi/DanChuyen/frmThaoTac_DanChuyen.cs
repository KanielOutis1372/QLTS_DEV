using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.CanDoi;
using DevExpress.XtraGrid.Views.Grid;

namespace TNG_TaiSan.CanDoi.DanChuyen
{
    public partial class frmThaoTac_DanChuyen : Form
    {
        public int typeForm = 0;
        public int iIDViTri = 0, iIDMaHang = 0, iID_DanChuyen = 0, temp_NgayKetThuc = 0;
        public string sTenViTri = "", sMaChiNhanh = "";
        public DateTime dNgayBatDau, dNgayKetThuc, currentDate;
        private DataTable dtMaHang;

        public frmThaoTac_DanChuyen()
        {
            InitializeComponent();
        }

        private void frmThaoTac_DanChuyen_Load(object sender, EventArgs e)
        {
            txtViTri.Text = sTenViTri;
            var dt = new clsMaHang().MaHang_DanhSach(sMaChiNhanh);
            cbbMaHang.Properties.DataSource = dt;
            dtMaHang = dt;

            switch(typeForm) {
                case 1: //thêm dàn chuyền
                    dtpNgayBatDau.Value = currentDate.Date;
                    break;
                case 2: //cập nhật dàn chuyền
                    if (iIDMaHang != 0) cbbMaHang.EditValue = iIDMaHang;
                    dtpNgayBatDau.Value = dNgayBatDau;
                    dtpNgayKetThuc.Value = dNgayKetThuc;
                    break;
                default:
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(cbbMaHang.EditValue) == 0)
                {
                    MessageBox.Show("Mã hàng chưa chọn");
                    return;
                }

                if (dtpNgayBatDau.Value.Date >= dtpNgayKetThuc.Value.Date)
                {
                    MessageBox.Show("Ngày vào ra không hợp lệ");
                    return;
                }
                iIDMaHang = Convert.ToInt32(cbbMaHang.EditValue);
                var dNgayBatDau = dtpNgayBatDau.Value;
                var dNgayKetThuc = dtpNgayKetThuc.Value;
                switch (typeForm) { 
                    case 1: // insert dàn chuyền
                        new clsMaHang().DanChuyen_ThemMH_ViTri(iIDMaHang, iIDViTri, dNgayBatDau, dNgayKetThuc);
                        new Alert().ShowSuccess("Thêm chuyền mới thành công!");
                        this.Close();
                        break;
                    case 2: // update dàn chuyền
                        new clsMaHang().DanChuyen_Update(iID_DanChuyen, iIDMaHang, dNgayBatDau, dNgayKetThuc);
                        new Alert().ShowSuccess("Cập nhật dàn chuyền thành công!");
                        this.Close();
                        break;
                    default:
                        break;
                }
            }
            catch 
            {
                new Alert().ShowError("Đã xảy ra lỗi, không thể gán mã hàng vào chuyền!");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbMaHang_EditValueChanged(object sender, EventArgs e)
        {
            int iIDMH = Convert.ToInt32(cbbMaHang.EditValue);
            DataRow[] rowData = dtMaHang.Select("ID = " + iIDMH);
            DateTime ngayBatDau = (DateTime)rowData[0]["NgayKH_BatDau"];
            DateTime ngayKetThuc = (DateTime)rowData[0]["NgayKH_KetThuc"];
            TimeSpan datediff = ngayKetThuc - ngayBatDau;
            temp_NgayKetThuc = datediff.Days;
            DateTime dNgayBD = dtpNgayBatDau.Value.Date;
            dtpNgayKetThuc.Value = dNgayBD.AddDays(temp_NgayKetThuc);
        }

        private void dtpNgayBatDau_ValueChanged(object sender, EventArgs e)
        {
            DateTime dNgayBD = dtpNgayBatDau.Value.Date;
            dtpNgayKetThuc.Value = dNgayBD.AddDays(temp_NgayKetThuc);
        }

        private void dtpNgayKetThuc_ValueChanged(object sender, EventArgs e)
        {
            DateTime dNgayKT = dtpNgayKetThuc.Value.Date;
            dtpNgayBatDau.Value = dNgayKT.AddDays(-temp_NgayKetThuc);
        }
    }
}
