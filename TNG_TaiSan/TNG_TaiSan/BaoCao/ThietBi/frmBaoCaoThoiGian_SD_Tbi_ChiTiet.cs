using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;
namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCaoThoiGian_SD_Tbi_ChiTiet : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public string machinhanh;
        public string DanhDau;
        public int idLoaiTS, tunam, dennam, idNhomTS;
        public frmBaoCaoThoiGian_SD_Tbi_ChiTiet()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTheTaiSan);
            m_oFilter.AddFilterControl(txtTenTS);

            fg.AutoSizeRow(0);
        }

        private void frmBaoCaoThoiGian_SD_Tbi_ChiTiet_Load(object sender, EventArgs e)
        {
            if (idNhomTS > 0)
            {
                clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                cls.iID_NhomTaiSan = idNhomTS;
                cls.SelectOne();
                this.Text += "Thời gian sử dụng nhóm máy: " + cls.sTenNhomTS.Value;
            }
            else
            {
                clsHeThong_Append cls = new clsHeThong_Append();
                var chiNhanhXem = cls.Select_WMaChiNhanh(machinhanh);
                this.Text += "Thời gian sử dụng chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString();
            }
            Load_fg();
        }

        private void Load_fg()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            if (idNhomTS > 0)
            {
                DataTable dtNhom = cls.BaoCaoThoiGian_SD_Tbi_ChiTiet_TheoNhom(idLoaiTS, tunam, dennam, DanhDau, idNhomTS);
                fg.SetDataSource(dtNhom, true);
                fg.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "ChiNhanhQL");
                //fg.Tree.Show(3);
            }
            else
            {
                DataTable dt = cls.BaoCaoThoiGian_SD_Tbi_ChiTiet(machinhanh, idLoaiTS, DanhDau, tunam, dennam);
                fg.SetDataSource(dt, true);
                fg.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                //fg.Tree.Show(3);
            }

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetIntValue(i, "iddmTinhTrang") == 158)
                {
                    CellStyle cs3 = fg.Styles.Add("Duyet2");
                    cs3.BackColor = Color.Red;
                    fg.Rows[i].Style = cs3;
                }
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //}
            //if (fg.Cols[fg.Col].Name == "ThanhLy")
            //{
                
            //    clsTL_TaiSanDeNghi cls = new clsTL_TaiSanDeNghi();
            //    cls.ThemMoi(fg.GetIntValue(e.Row, "ID_TaiSan"), 1, fg.GetBoolValue(e.Row, "ThanhLy"));
            //    new Alert().ShowSuccess("Lưu thành công");
            //    fg.SetData(e.Row, "GiuLai", false);
            //    fg.SetData(e.Row, "DieuChuyen", false);
            //}
            //if (fg.Cols[e.Col].Name == "GiuLai")
            //{
            //    clsTL_TaiSanDeNghi cls = new clsTL_TaiSanDeNghi();
            //    cls.ThemMoi(fg.GetIntValue(e.Row, "ID_TaiSan"), 2, fg.GetBoolValue(e.Row, "GiuLai"));
            //    new Alert().ShowSuccess("Lưu thành công");

            //    fg.SetData(e.Row, "ThanhLy", false);
            //    fg.SetData(e.Row, "DieuChuyen", false);
            //}
            //if (fg.Cols[e.Col].Name == "DieuChuyen")
            //{
            //    clsTL_TaiSanDeNghi cls = new clsTL_TaiSanDeNghi();
            //    cls.ThemMoi(fg.GetIntValue(e.Row, "ID_TaiSan"), 3, fg.GetBoolValue(e.Row, "DieuChuyen"));

            //    new Alert().ShowSuccess("Lưu thành công");

            //    fg.SetData(e.Row, "ThanhLy", false);
            //    fg.SetData(e.Row, "GiuLai", false);
            //}
        }
    }
}
