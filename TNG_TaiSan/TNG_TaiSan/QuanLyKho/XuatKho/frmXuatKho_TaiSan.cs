using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.XuatKho
{
    
    public partial class frmXuatKho_TaiSan : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public int idPhieuxuat;
        public int iDchungloai;
        public int idkho, SLthietbi, SLdaco;
        public int idQuyetDinhDieuChuyen = 0;
        public frmXuatKho_TaiSan()
        {
            InitializeComponent();
            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter2.AddFilterControl(txtTenTS);
            m_oFilter2.AddFilterControl(txtSoMay);
        }

        private void frmXuatKho_TaiSan_Load(object sender, EventArgs e)
        {
            //Load loại phiếu nhập
            clsDanhMucChung clsDanhMuc = new clsDanhMucChung();
            DataTable dtLoaiPN = clsDanhMuc.DanhSachTheoNhom("TaiSan_TrangThai");
            DataRow newRow_LoaiPN = dtLoaiPN.NewRow();
            newRow_LoaiPN[0] = 0;
            newRow_LoaiPN[1] = "Tất cả";
            dtLoaiPN.Rows.InsertAt(newRow_LoaiPN, 0);
            cbbTrangThai.Properties.DataSource = dtLoaiPN;
            cbbTrangThai.EditValue = 0;
            
        }

        private void Load_fg()
        {
            if(idQuyetDinhDieuChuyen > 0)
            {
                DataTable dtChiTiet = new clsKho_QuyetDinhDieuChuyen().ChiTiet(idQuyetDinhDieuChuyen);
                DataTable dtAllThe = new DataTable();
                clsKho_QuyetDinhDieuChuyen_TaiSan taisan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
                if(dtChiTiet.Rows.Count > 0)
                {
                    foreach(DataRow dr in dtChiTiet.Rows)
                    {
                        DataTable dtThe = taisan.DanhSachTheTaiSan(Convert.ToInt32(dr["ID"]));
                        dtAllThe.Merge(dtThe);
                    }

                }

                fg.SetDataSource(dtAllThe, true);
            }
            if (idQuyetDinhDieuChuyen == 0)
            {
                clsKho_PhieuXuat_TaiSan thanhly = new clsKho_PhieuXuat_TaiSan();
                DataTable dt = thanhly.TheTaiSan_CoTheXuat_v2(iDchungloai, idkho, Convert.ToInt32(cbbTrangThai.EditValue));
                fg.SetDataSource(dt, true);
            }
           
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
            clsKho_PhieuXuat_TaiSan taisan = new clsKho_PhieuXuat_TaiSan();
            int SLchon = 0;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode)
                    continue;
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    SLchon++;
                }
            }
            if((SLchon+SLdaco)>SLthietbi)
            {
                MessageBox.Show("Số lượng thẻ đã chọn vượt quá số lượng cho phép. \nHãy kiểm tra lại.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true && !fg.Rows[i].IsNode)
                {
                    taisan.iIdChiTietPhieuXuat = idPhieuxuat;
                    taisan.iIdTheTaiSan = fg.GetIntValue(i, "idTheTaiSan");
                    taisan.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    taisan.ThemMoi();
                }
            }
            this.Close();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            if (btnSelectAll.Text == "&Chọn tất cả")
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (!fg.Rows[i].IsNode)
                        fg[i, "Chon"] = true;
                }
                btnSelectAll.Text = "&Bỏ chọn";
                btnSelectAll.Image = Properties.Resources.ico_Abort;
            }
            else
            {
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (!fg.Rows[i].IsNode)
                        fg[i, "Chon"] = false;
                }
                btnSelectAll.Text = "&Chọn tất cả";
                btnSelectAll.Image = Properties.Resources.ico_Check;
            }
        }

        private void cbbTrangThai_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbLoaiNhapKho_EditValueChanged(object sender, EventArgs e)
        {
            
        }

        private void cbbTrangThai_EditValueChanged_1(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
