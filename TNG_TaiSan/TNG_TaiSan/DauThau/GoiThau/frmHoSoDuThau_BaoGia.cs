using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using System.Runtime.InteropServices;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmHoSoDuThau_BaoGia : Form
    {
        public int idGoiThau = 0;
        public int iDHoSo = 0;
        public string TenNCC = "";
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        public frmHoSoDuThau_BaoGia()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
        }

        private void frmHoSoDuThau_BaoGia_Load(object sender, EventArgs e)
        {
            clsDT_GoiThau goiThau = new clsDT_GoiThau();
            goiThau.iID = idGoiThau;
            goiThau.SelectOne();

            clsDT_HoSoDuThau hoSo = new clsDT_HoSoDuThau();

            this.Text += "Báo giá:  " + goiThau.sTenGoiThau.Value + " - " + TenNCC;
            Load_DataMap_LoaiDG();
            Load_fg();
            Lock_Edit();
        }

        private void Lock_Edit()
        {
            clsDT_GoiThau goithau = new clsDT_GoiThau();
            goithau.iID = idGoiThau;
            goithau.SelectOne();
            if (goithau.iIddmTrangThai.Value == 94 || goithau.iIddmTrangThai.Value == 95 || goithau.iIddmTrangThai.Value == 96 || goithau.iIddmTrangThai.Value == 97)
            {
                btnLuu.Enabled = false;
            }
            else { btnLuu.Enabled = btnHuy.Enabled = true; }
        }

        private void Load_fg()
        {
            clsDT_HoSoDuThau hoso = new clsDT_HoSoDuThau();
            DataTable dtHoSo = hoso.DT_BaoGia(iDHoSo);
            fg.SetDataSource(dtHoSo, true);
            fg.AutoSizeRows();

            CellStyle cs0 = fg.Styles.Add("Check");
            cs0.BackColor = Color.Yellow;
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                float iRow = Convert.ToInt64(fg.GetData(i, "DonGia"));
                if (iRow == 0)
                {
                    fg.Rows[i].Style = cs0;
                }
            }
            Grouping_fg();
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

        private void Load_DataMap_LoaiDG()
        {
            try
            {
                clsDT_HoSoDuThau hoso = new clsDT_HoSoDuThau();
                DataTable dtLoad = hoso.Select_LoaiDonGia();
                fg.Tag = 0;
                fg.BeginUpdate();
                fg.LoadDataMap("ID_DMLoaiDonGia", dtLoad, "ID_DMLoaiDonGia", "TenLoaiDonGia", true);
                fg.Tag = 1;
                fg.EndUpdate();
            }
            catch
            {

            }

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                clsDT_ChaoGia chaoGia = new clsDT_ChaoGia();
                chaoGia.iIdHoSo = iDHoSo;
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    chaoGia.lIdTienLuong = fg.GetIntValue(i, "idTienLuong");
                    chaoGia.sThongTin = fg.GetDataDisplay(i, "ThongTin");
                    chaoGia.fDonGia = Convert.ToDouble(fg.GetData(i, "DonGia"));
                    chaoGia.siID_DMLoaiDonGia = Convert.ToInt16(fg.GetData(i, "ID_DMLoaiDonGia"));
                    chaoGia.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    chaoGia.lID = fg.GetIntValue(i, "idChaoGia");
                    if (chaoGia.lID > 0)
                    {
                        chaoGia.Update();

                    }
                    else
                    {
                        chaoGia.Insert();

                    }
                }
                new Alert().ShowSuccess("Cập nhật thành công");
                Load_fg();
            }
            catch { }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #region
        private void btnTaiMau_Click(object sender, EventArgs e)
        {
            clsDT_HoSoDuThau hoso = new clsDT_HoSoDuThau();
            DataTable dtHoSo = hoso.DT_BaoGia(iDHoSo);
            string[] selectedColumns = new[] {
                "idTienLuong", 
                "TenTaiSan" ,
                "KyHieu",
                "DonViTinh",
                "DonGia", 
                "ID_DMLoaiDonGia",
                "ThongTin",
                "GhiChu",
            };
            DataTable dt = new DataView(dtHoSo).ToTable(false, selectedColumns);
            new ExcelPlugin().ExportToExcel(dt, "Import_BaoGia_" + TenNCC);
        }
        private void btnImPort_Click(object sender, EventArgs e)
        {
            DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
            foreach (DataRow row in dataExcel.Rows)
            {
                long idTienLuong = Convert.ToInt64(row["idTienLuong"].ToString());
                string ThongTin = row["ThongTin"].ToString();
                double DonGia = Convert.ToDouble(row["DonGia"].ToString());
                Int16 ID_DMLoaiDonGia = Convert.ToInt16(row["ID_DMLoaiDonGia"].ToString());
                string GhiChu = row["GhiChu"].ToString();
                new clsDT_ChaoGia().pr_DT_ChaoGia_Import(iDHoSo, idTienLuong, ThongTin, DonGia, ID_DMLoaiDonGia, GhiChu);
            }
            Load_fg();
        }
        #endregion
    }
}