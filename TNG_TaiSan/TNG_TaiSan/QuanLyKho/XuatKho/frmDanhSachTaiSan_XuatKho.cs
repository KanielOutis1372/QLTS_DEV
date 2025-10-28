using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    public partial class frmDanhSachTaiSan_XuatKho : Form
    {
        public int idphieuxuat_chitiet, idkho, iDchungloai, idphieuxuat, SLthietbi, SLdaco;
        public int idQuyetDinhDieuChuyen = 0;
        public clsKho_PhieuXuat_ChiTiet phieuXuatCT = new clsKho_PhieuXuat_ChiTiet();
        public frmDanhSachTaiSan_XuatKho()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);
        }

        private void frmDanhSachTaiSan_XuatKho_Load(object sender, EventArgs e)
        {
            clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
            phieuxuat.iID_PhieuXuat = idphieuxuat;
            phieuxuat.SelectOne();

            phieuXuatCT.iID = idphieuxuat_chitiet;
            phieuXuatCT.SelectOne();
            Load_fg();
            if (GlobalModuls.Global.glbUName == "haipm")
            {
                return;
            }
            if (phieuxuat.iIddmTrangThai.Value > 62 && phieuxuat.iIddmTrangThai.Value < 67)
            {
                btnChon.Enabled = btnXoa.Enabled = false;
            }
            else
            {
                btnChon.Enabled = btnXoa.Enabled = true;
            }
            
        }

        private void Load_fg()
        {

            clsKho_PhieuXuat phieuxuat = new clsKho_PhieuXuat();
            DataTable dt = phieuxuat.DanhSachTheTaiSan(idphieuxuat_chitiet);
            SLdaco = dt.Rows.Count;
            fg.SetDataSource(dt, true);
            Grouping_fg();
            if (dt.Rows.Count >= phieuXuatCT.fSoLuong.Value)
            {
                btnChon.Enabled = false;
            }
            else
            {
                btnChon.Enabled = true;
            }
            QuantityCheck();
        }

        private void QuantityCheck()
        {

            if (SLdaco >= SLthietbi)
            {
                btnChon.Enabled = false;
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            frmXuatKho_TaiSan frm = new frmXuatKho_TaiSan();
            frm.idPhieuxuat = idphieuxuat_chitiet;
            frm.idkho = idkho;
            frm.iDchungloai = iDchungloai;
            frm.idQuyetDinhDieuChuyen = idQuyetDinhDieuChuyen;
            frm.SLthietbi = SLthietbi;
            frm.SLdaco = SLdaco;
            frm.ShowDialog();
            Load_fg();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["SoThe_TaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            clsKho_PhieuXuat_TaiSan taisan = new clsKho_PhieuXuat_TaiSan();
            fg.HideSelectedRows();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsDelete") == true)
                {
                    taisan.iIdChiTietPhieuXuat = fg.GetIntValue(i, "idChiTietPhieuXuat");
                    taisan.iIdTheTaiSan = fg.GetIntValue(i, "idTheTaiSan");
                    taisan.Delete();
                }
            }
            Load_fg();
        }

        private void frmDanhSachTaiSan_XuatKho_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void frmDanhSachTaiSan_XuatKho_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }
    }
}
