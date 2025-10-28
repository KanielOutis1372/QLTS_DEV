using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmDanhSachTheTaiSan_DieuChuyen : Form
    {
        public int iddieuchuyen_chitiet, iDchungloai, idkho, iddieuchuyen, SLthietbi;
        clsKho_QuyetDinhDieuChuyen dieuchuyen = new clsKho_QuyetDinhDieuChuyen();
        private int SLdaco;
        public frmDanhSachTheTaiSan_DieuChuyen()
        {
            InitializeComponent();
        } 
        private void frmDanhSachTheTaiSan_DieuChuyen_Load(object sender, EventArgs e)
        { 
            dieuchuyen.iID = iddieuchuyen;
            dieuchuyen.SelectOne();
            if (dieuchuyen.iIddmTrangThai.Value > 49 & dieuchuyen.iIddmTrangThai.Value < 53)
            {
                btnChon.Enabled = btnChonTaiSanSuDung.Enabled = btnXoa.Enabled = false;
            }
            else
            {
                btnChon.Enabled = btnChonTaiSanSuDung.Enabled = btnXoa.Enabled = true;
            }
            Load_fg();
        } 
        private void Load_fg() {
            clsKho_QuyetDinhDieuChuyen_TaiSan taisan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            DataTable dt = taisan.DanhSachTheTaiSan(iddieuchuyen_chitiet);
            fg.SetDataSource(dt, true);
            SLdaco = dt.Rows.Count;
            if (dt.Rows.Count >= SLthietbi)
                btnChon.Enabled = btnChonTaiSanSuDung.Enabled = false;
            else
                btnChon.Enabled = btnChonTaiSanSuDung.Enabled = true;
        } 
        private void btnChon_Click(object sender, EventArgs e)
        {
            frmChonTaiSanTrongKho frm = new frmChonTaiSanTrongKho();
            frm.iddieuchuyen = iddieuchuyen_chitiet;
            frm.idkho = idkho;
            frm.iDchungloai = iDchungloai;
            frm.SLthietbi = SLthietbi;
            frm.SLdaco = SLdaco;
            frm.ShowDialog(); 
            Load_fg();
        }
        private void btnChonTaiSanSuDung_Click(object sender, EventArgs e)
        {
            //var fLuaChonTaiSan = new frmChonTaiSanChiNhanh();
            //var kho = new clsDM_KhoTaiSan();
            //kho.iID_DMKhoTS = dieuchuyen.iID_Kho_Gui.Value;
            //kho.SelectOne(); 
            //fLuaChonTaiSan.maChiNhanhSD = kho.sMaChiNhanh.Value;
            //fLuaChonTaiSan.tenChiNhanh = "";
            //fLuaChonTaiSan.idChungLoai =  iDchungloai;
            //if (fLuaChonTaiSan.ShowDialog() == DialogResult.OK)
            //{
            //    foreach (var item in fLuaChonTaiSan.lstTaiSan)
            //    {
            //        if (item.ID_ChungLoaiTS == iDchungloai)
            //        {
            //            try
            //            {
            //                clsKho_QuyetDinhDieuChuyen_TaiSan taiSan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            //                taiSan.iIdChiTietQuyetDinh = iddieuchuyen_chitiet;
            //                taiSan.iIdTheTaiSan = item.idTaiSan;
            //                taiSan.sGhiChu = "Điều chuyển trực tiếp";
            //                taiSan.Insert();
            //            }
            //            catch { }
            //            // check số lượng
            //            var clsTaiSan =  new clsKho_QuyetDinhDieuChuyen_TaiSan();
            //            var listTaiSan = clsTaiSan.SelectAll();
            //            if (listTaiSan.Rows.Count > SLthietbi)
            //            {
            //                break;
            //            }
            //        }

            //    }  
            //}
            //Load_fg();
        }  
        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            clsKho_QuyetDinhDieuChuyen_TaiSan taisan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            fg.HideSelectedRows();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsDelete") == true)
                {
                    taisan.iIdChiTietQuyetDinh = fg.GetIntValue(i, "idChiTietQuyetDinh");
                    taisan.iIdTheTaiSan = fg.GetIntValue(i, "idTheTaiSan");
                    taisan.Delete();
                }
            }
            Load_fg();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

       
    }
}
