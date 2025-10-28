using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBC_SuDungTBCN_DanhSachTB : Form
    {
        private DataTable dt;
        private string m_MaChiNhanh, m_ID_LoaiMay;
        public bool bHienPhongBan = false, hienViTri = false;
        public string colSoLuong = "";

        public frmBC_SuDungTBCN_DanhSachTB(DataTable dtSource, string MaChiNhanh, string ID_LoaiMay)
        {
            InitializeComponent();
            dt = dtSource;
            m_MaChiNhanh = MaChiNhanh;
            m_ID_LoaiMay = ID_LoaiMay;
        }

        private void frmBC_SuDungTBCN_DanhSachTB_Load(object sender, EventArgs e)
        {
            LoadFg();
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadFg()
        {
            fg.BeginUpdate();

            var dv = new DataView(dt);
            dv.RowFilter = "1=1";
            if (m_MaChiNhanh != "" && m_MaChiNhanh != "0") dv.RowFilter += " AND MaChiNhanh = '" + m_MaChiNhanh + "'";
            if (m_ID_LoaiMay != "" && m_ID_LoaiMay != "0") dv.RowFilter += " AND ID_LoaiMay = " + m_ID_LoaiMay;
            if (colSoLuong == "HienCo") dv.RowFilter += " AND TrangThai_Muon IS NULL";
            else if (colSoLuong == "ThueMuon") dv.RowFilter += " AND TrangThai_Muon IS NOT NULL";
            
            fg.SetDataSource(dv.ToTable());

            //fg.Cols["TenPhongBan"].Visible = bHienPhongBan;

            //if (bHienPhongBan)
            //{
            //    var cs = fg.Styles.Add("csRed");
            //    cs.ForeColor = Color.Red;
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        if (fg.GetBoolValue(i, "IsPACN") == false)
            //        {
            //            fg.Rows[i].Style = cs;
            //            fg[i, "TrangThai_Muon"] = "Không có trên PACN";
            //        }
            //    }

            //}
            fg.Cols["TenChiNhanh"].Visible = !hienViTri;
            if (hienViTri)
            {
                var cs = fg.Styles.Add("csRed");
                cs.ForeColor = Color.Red;
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.GetBoolValue(i, "IsPACN") == false)
                    {
                        fg.Rows[i].Style = cs;
                        fg[i, "TrangThai_Muon"] = "Không có trên PACN";
                    }
                }
            }
            fg.AutoSizeRows();
            fg.EndUpdate();
            if (hienViTri)
            {
                //fg.FlexGrid_AddGroup("Ten_TaiSan", "TenViTri", "{0}");
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            fg.Filter("SoMay", "MaTS_KeToan", txtTimKiem.Text);
        }
    }
}
