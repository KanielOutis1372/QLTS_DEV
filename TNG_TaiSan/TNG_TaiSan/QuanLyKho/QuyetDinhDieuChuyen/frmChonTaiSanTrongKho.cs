using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmChonTaiSanTrongKho : Form
    {
        public int iddieuchuyen;
        public int iDchungloai;
        public int idkho, SLthietbi, SLdaco;
        public frmChonTaiSanTrongKho()
        {
            InitializeComponent();
        }

        private void frmChonTaiSanCu_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg()
        {
            clsKho_TaiSan thanhly = new clsKho_TaiSan();
            DataTable dt = thanhly.TheTaiSanTrongKho(idkho, iDchungloai);
            fg.SetDataSource(dt, true);
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            int SL = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i,"Chon") == true)
                {
                    SL++;
                }
            }
            if (SLthietbi < (SL + SLdaco))
            {
                MessageBox.Show("Số lượng thẻ tài sản đã chọn lớn hơn số lượng yêu cầu. \nHãy kiểm tra lại.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    clsKho_QuyetDinhDieuChuyen_TaiSan taisan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
                    taisan.iIdChiTietQuyetDinh = iddieuchuyen;
                    taisan.iIdTheTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                    taisan.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    taisan.ThemMoi();
                }
            }
            this.Close();
        }
    }
}
