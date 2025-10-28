using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmDanhSachTheTaiSan_NhapKho : Form
    {
        public Int64 idPhieuNhap_chitiet, idkho, iDchungloai, idphieunhap, SLthietbi, idLoaiNhapKho = 0, idNhaCC, iDonGia, iThanhTien;
        public string sTenTaiSan;
        public clsKho_PhieuNhap_ChiTiet phieuNhapCT = new clsKho_PhieuNhap_ChiTiet();

        public frmDanhSachTheTaiSan_NhapKho()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
            this.Text = this.Text + sTenTaiSan;
            fg.Cols.Frozen = fg.Cols["DonViTinh"].Index + 1;
        }

        private void frmDanhSachTheTaiSan_NhapKho_Load(object sender, EventArgs e)
        {
            //LockButton();
            Load_fg();
        }

        private void Load_fg()
        {
            clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            DataTable dt = taisan.DanhSachTheTaiSan(idPhieuNhap_chitiet);
            fg.SetDataSource(dt, true);

            clsKho_PhieuNhap phieunhap = new clsKho_PhieuNhap();
            DataTable dtPN = phieunhap.PhieuNhap_Select_One(idphieunhap);
            if (dtPN.Rows.Count > 0 & dt.Rows.Count > 0)
            {
                var SLThe = dt.Rows.Count;
                int iIddmTrangThai = Convert.ToInt32(dtPN.Rows[0]["iddmTrangThai"]);
                string NguoiTao = dtPN.Rows[0]["NguoiTao"].ToString();
                if (iIddmTrangThai > 55 || NguoiTao != GlobalModuls.Global.glbUName || SLThe >= SLthietbi)
                {
                    btnChon.Enabled = false;
                    btnThemTheMoi.Enabled = false;
                    btnXoa.Enabled = false;
                }
                else
                {
                    btnChon.Enabled = true;
                    btnThemTheMoi.Enabled = true;
                    btnXoa.Enabled = true;
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            fg.HideSelectedRows();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsDelete") == true)
                {
                    int iIdChiTietPhieuNhap = fg.GetIntValue(i, "idChiTietPhieuNhap");
                    int iIdTheTaiSan = fg.GetIntValue(i, "idTheTaiSan");
                    taisan.Xoa(iIdChiTietPhieuNhap, iIdTheTaiSan);
                    fg.Rows[i].Visible = false;
                }
            }
            new Alert().ShowWarning("Xóa thành công!!!");
        }

        private void btnThemTheMoi_Click(object sender, EventArgs e)
        {
            frmThemTheTaiSan frm = new frmThemTheTaiSan();
            frm.idchungloai = iDchungloai;
            frm.idkho = idkho;
            frm.idphieunhap_chitiet = idPhieuNhap_chitiet;
            frm.idLoaiPhieuNhapKho = idLoaiNhapKho;
            frm.idDonVi = idNhaCC;
            frm.SL_ThietBi = SLthietbi;
            frm.iNguyenGia = iDonGia;
            frm.sTenMay = sTenTaiSan;
            frm.ShowDialog();
            Load_fg();
        }

        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void frmDanhSachTheTaiSan_NhapKho_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
