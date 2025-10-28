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
using TNG_TaiSan.DanhMuc;
namespace TNG_TaiSan.DonHang.ToTrinh
{
    public partial class frmLuachonChungLoai : Form
    { 
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<ListPhuTung> lstPhuTung = new List<ListPhuTung>(); 
        public frmLuachonChungLoai()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenPhuTung);
            m_oFilter.AddFilterControl(txtKyHieu);
        }

        private void frmLuachonPhuTung_Load(object sender, EventArgs e)
        {
            Load_ccbLoaiTaiSan(); 
        }

        private void Load_ccbLoaiTaiSan()
        {
            var dt = new clsDM_LoaiTaiSan().DanhSach();
            DataRow row = dt.NewRow();
            row[0] = 0;
            row[1] = "Tất cả";
            dt.Rows.InsertAt(row, 0);
            cbbLoaiTS.Properties.DataSource = dt;
            cbbLoaiTS.EditValue = 0;
        }

        private void Load_cbbNhomTaiSan()
        {
            var dt = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue.ToString()));
            DataRow row = dt.NewRow();
            row[0] = 0;
            row[1] = "Tất cả";
            dt.Rows.InsertAt(row, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.EditValue = 0;
        } 

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_cbbNhomTaiSan();
            Load_fg();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }
       
        private void Load_fg()
        {
            DataTable dtCL;
            int iIDLoaiTaiSan = Convert.ToInt32(cbbLoaiTS.EditValue.ToString());
            int iIDNhomTaiSan = Convert.ToInt32(cbbNhomTS.EditValue.ToString());

            clsDM_ChungLoaiTS chungLoai = new clsDM_ChungLoaiTS();
            dtCL = chungLoai.DanhSachTheoNhom(iIDLoaiTaiSan, iIDNhomTaiSan);
            fg.SetDataSource(dtCL, true);
            m_oFilter.SetDataSource(dtCL);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();

            ////kiểm tra chủng loại nào đã được chọn trước đó
            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.Rows[i].IsNode) continue;
            //    int iID_ChungLoai = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //    foreach (var item in lstPhuTung)
            //    {
            //        if (iID_ChungLoai == item.idChungLoai) fg.SetData(i, "Chon", true);
            //    }
            //} 
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void xuLyChonTS(RowColEventArgs e)
        {
            int idChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
            if (fg.GetBoolValue(e.Row, "Chon"))
            {
                string tenTaiSan = fg.GetDataDisplay(e.Row, "TenTaiSan");
                string kyHieu = fg.GetDataDisplay(e.Row, "KyHieu");
                string dvt = fg.GetDataDisplay(e.Row, "DonViTinh");
                string tenHangSX = fg.GetDataDisplay(e.Row, "TenHangSX");
                int iDonGia = fg.GetIntValue(e.Row, "DonGia");
                lstPhuTung.Add(new ListPhuTung(idChungLoaiTS, tenTaiSan, kyHieu, dvt, tenHangSX, 1, iDonGia, iDonGia * 1));
            }
            else
            {
                lstPhuTung.RemoveAll(item => item.idChungLoai == idChungLoaiTS);
            }
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            xuLyChonTS(e);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmChungLoaiTS_them frmThem = new frmChungLoaiTS_them();
            if (frmThem.ShowDialog() == DialogResult.OK)
            {
                Load_fg();
            }
        }
    }
    public class ListPhuTung
    {
        public int idChungLoai { get; set; }
        public string sTenChungLoai { get; set; }
        public string sKyHieu { get; set; }
        public string sDVT { get; set; }
        public string tenhangSX { get; set; }
        public decimal dDonGia { get; set; }
        public int idNCC { get; set; }
        public string tenNCC { get; set; }
        public decimal iSoLuong { get; set; }
        public DateTime? NgayThueDuKien { get; set; }
        public DateTime? NgayTraDuKien { get; set; }
        public decimal ThoiGianThueMuon { get; set; }
        public decimal ThoiGianThueMuonThucTe { get; set; }
        public decimal ThanhTien { get; set; }
        public string GhiChu { get; set; }


        public ListPhuTung(int _iD_ChungLoaiTS, string _sTenTaiSan, string _sKyHieu, string _sDVT, string _sTenHangSX)
        {
            this.idChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.tenhangSX = _sTenHangSX;
        }

        public ListPhuTung(int _iD_ChungLoaiTS, string _sTenTaiSan, string _sKyHieu, string _sDVT, string _sTenHangSX, decimal _soLuong, decimal _donGia, decimal _thanhTien)
        {
            this.idChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.tenhangSX = _sTenHangSX;
            this.iSoLuong = _soLuong;
            this.dDonGia = _donGia;
            this.ThanhTien = _thanhTien;
        }

        public ListPhuTung(int _iD_ChungLoaiTS, int _SoLuongSD)
        {
            this.idChungLoai = _iD_ChungLoaiTS;
            this.iSoLuong = _SoLuongSD;
        }
        public ListPhuTung(int _iD_ChungLoaiTS, string _sTenTaiSan,
            string _sKyHieu, string _sDVT, string _sTenHangSX, decimal _DonGia,
            int _idNhaCC, string _sTenNCC, decimal _SoLuongSD)
        {
            this.idChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.tenhangSX = _sTenHangSX;
            this.dDonGia = _DonGia;
            this.idNCC = _idNhaCC;
            this.tenNCC = _sTenNCC;
            this.iSoLuong = _SoLuongSD;
        }

        public ListPhuTung(int _iD_ChungLoaiTS, string _sTenTaiSan,
            string _sKyHieu, string _sDVT, string _sTenHangSX, decimal _DonGia,
            int _idNhaCC, string _sTenNCC, decimal _SoLuongSD, DateTime? _NgayThueDuKien, DateTime? _NgayTraDuKien
            , decimal _ThoiGianThueMuon, decimal _ThoiGianThueMuonThucTe, decimal _ThanhTien, string _GhiChu)
        {
            this.idChungLoai = _iD_ChungLoaiTS;
            this.sTenChungLoai = _sTenTaiSan;
            this.sKyHieu = _sKyHieu;
            this.sDVT = _sDVT;
            this.tenhangSX = _sTenHangSX;
            this.dDonGia = _DonGia;
            this.idNCC = _idNhaCC;
            this.tenNCC = _sTenNCC;
            this.iSoLuong = _SoLuongSD;
            this.NgayThueDuKien = _NgayThueDuKien;
            this.NgayTraDuKien = _NgayTraDuKien;
            this.ThoiGianThueMuon = _ThoiGianThueMuon;
            this.ThoiGianThueMuonThucTe = _ThoiGianThueMuonThucTe;
            this.ThanhTien = _ThanhTien;
            this.GhiChu = _GhiChu;
        }
        public ListPhuTung() { }
    }
}
