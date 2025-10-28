using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using VSCM.Base.Utils;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBC_ThietBi : Form
    {
        private DataTable dtChiNhanh;
        private DataTable dtLoaiMay, dtHienCo, dtNhuCau, dtThucDung;
        private DataTable dtDanhSachTB_HienCo, dtDanhSachTB_ThucDung, dtDanhSachTB_NhuCau;

        public frmBC_ThietBi()
        {
            InitializeComponent();
        }

        private void frmBC_SuDungTBCN_Shown(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_cmbChiNhanh();

            DateTime NgayHT = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            dtpTuNgay.Value = NgayHT;
            dtpDenNgay.Value = NgayHT.AddDays(15);

            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;


            //DateTime NgayHT = GlobalModuls.Global.NgayLV().Date;
            //if (NgayHT.Day == 1) NgayHT = NgayHT.AddDays(-1);

            //dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            //if (NgayHT.Day <= 5) dtpTuNgay.Value = new DateTime(NgayHT.Year, NgayHT.Month, 1).AddMonths(-1);
            //else dtpTuNgay.Value = new DateTime(NgayHT.Year, NgayHT.Month, 1);
            //dtpDenNgay.Value = NgayHT;

            //dtpTuNgay.Tag = dtpDenNgay.Tag = 1;
            LoadData();
            Load_FgTBCN();
          
            VSCM.Base.Forms.WaitForm.CloseForm();
        }
  
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTuNgay.Tag.ToString() == "0") return;

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            LoadData();
           
            cmbChiNhanh_EditValueChanged(null, null);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpDenNgay.Tag.ToString() == "0") return;

            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            LoadData();
           
            cmbChiNhanh_EditValueChanged(null, null);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cmbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            var fg = fgTBCN;
            fg.BeginUpdate();

            var lst = cmbChiNhanh.EditValue.ToString().Replace(" ", "").Split(',').ToList();

            for (int j = fg.Cols["TenLoaiMay"].Index + 1; j < fg.Cols.Count; j++)
            {
                string colName = fg.Cols[j].Name.ToString();
                fg.Cols[j].Visible = lst.Contains(colName.Substring(0, colName.IndexOf('_')));
            }

            fg.EndUpdate();           
        }

        private void LoadData()
        {
            var oConn = new SqlConnection();
            oConn.ConnectionString = GlobalModuls.Global.glbConnectToDatabase_TNG_TAISAN;
            oConn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = oConn;
            cmd.CommandTimeout = 300;
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.CommandText = "pr_Report_ThietBi_TongHopThietBi";
            cmd.CommandText = "pr_Report_ThietBi_TongHopThietBi_New_0208";
            cmd.Parameters.AddWithValue("@daTuNgay", dtpTuNgay.Value);
            cmd.Parameters.AddWithValue("@daDenNgay", dtpDenNgay.Value);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            var ds = new DataSet();
            da.Fill(ds);

            oConn.Close();
            oConn.Dispose();

            dtLoaiMay = ds.Tables[0];
            dtDanhSachTB_HienCo = ds.Tables[1];
            dtHienCo = ds.Tables[2];
            dtNhuCau = ds.Tables[3];
            dtThucDung = ds.Tables[4];
            dtDanhSachTB_ThucDung = ds.Tables[5];
            dtDanhSachTB_NhuCau = ds.Tables[6];
        }
      
        //=================== 2. TBCN ==================
        private void Load_cmbChiNhanh()
        {
            var cls = new TNG_SYSDB.clsDM_CHINHANH();
            dtChiNhanh = cls.SelectAll();
            dtChiNhanh.DefaultView.RowFilter = "TinhTrangSuDung = 1 AND TinhTrangTonTai = 1 AND ChiNhanh_May = 1 AND ChiNhanh_Ngoai = 0 AND MaChiNhanh NOT IN ('37')";
            dtChiNhanh.DefaultView.Sort = "STT ASC";
            dtChiNhanh = dtChiNhanh.DefaultView.ToTable();
            var dr = dtChiNhanh.NewRow();
            dr["MaChiNhanh"] = "0";
            dr["TenChiNhanh"] = "Tổng cộng";
            dtChiNhanh.Rows.Add(dr);

            cmbChiNhanh.Properties.DataSource = dtChiNhanh;
            cmbChiNhanh.CheckAll();
            cmbChiNhanh.RefreshEditValue();
        }

        private void Load_FgTBCN()
        {
            var fg = fgTBCN;
            fg.BeginUpdate();

            fg.Rows.Count = 2;
            fg.Rows.Fixed = 2;
            fg.AllowMerging = C1.Win.C1FlexGrid.AllowMergingEnum.FixedOnly;
            fg.Rows[0].AllowMerging = true;

            for (int i = 0; i < fg.Cols.Count; i++)
            {
                fg.Cols[i].AllowMerging = true;
                fg[1, i] = fg[0, i];
            }

            fg.SetDataSource(dtLoaiMay);

            fg.Cols.Count = fg.Cols["TenLoaiMay"].Index + 1;

            var csHienCo = fg.Styles.Add("csHienCo");
            csHienCo.BackColor = Color.Honeydew;
            csHienCo.DataType = typeof(int);
            csHienCo.Format = "#,###";
            csHienCo.TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;

            foreach (DataRow dr in dtChiNhanh.Rows)
            {                
                var cl = fg.Cols.Add();
                cl.Name = dr["MaChiNhanh"] + "_" + "HienCo";
                fg[0, cl.Index] = dr["TenChiNhanh"].ToString();
                fg[1, cl.Index] = "Hiện có";
                cl.DataType = typeof(int);
                cl.Format = "#,###";
                cl.TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.TextAlignFixed = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.Width = 55;
                cl.Style = csHienCo;
               
                cl = fg.Cols.Add();
                cl.Name = dr["MaChiNhanh"] + "_" + "NhuCau";
                fg[0, cl.Index] = dr["TenChiNhanh"].ToString();
                fg[1, cl.Index] = "Nhu cầu PACN";
                cl.DataType = typeof(int);
                cl.Format = "#,###";
                cl.TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.TextAlignFixed = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.Width = 55;

                cl = fg.Cols.Add();
                cl.Name = dr["MaChiNhanh"] + "_" + "ThucDung";
                fg[0, cl.Index] = dr["TenChiNhanh"].ToString();
                fg[1, cl.Index] = "Thực tế SD";
                cl.DataType = typeof(int);
                cl.Format = "#,###";
                cl.TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.TextAlignFixed = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.Width = 55;

                cl = fg.Cols.Add();
                cl.Name = dr["MaChiNhanh"] + "_" + "ChenhLech";
                fg[0, cl.Index] = dr["TenChiNhanh"].ToString();
                fg[1, cl.Index] = "+/-";
                cl.DataType = typeof(int);
                cl.Format = "#,###";
                cl.TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.TextAlignFixed = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter;
                cl.Width = 55;
            }

            var csRed = fg.Styles.Add("csRed");
            csRed.BackColor = Color.Red;
            csRed.ForeColor = Color.White;

            var csYellow = fg.Styles.Add("csYellow");
            csYellow.BackColor = Color.Yellow;
            csYellow.ForeColor = Color.Black;

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                int TongHienCo = 0;             
                foreach (DataRow dr in dtHienCo.Select("ID_LoaiMay = " + fg[i, "ID_LoaiMay"].ToString()))
                {
                    if (fg.Cols.Contains(dr["MaChiNhanh"] + "_" + "HienCo"))
                    {
                        fg[i, dr["MaChiNhanh"] + "_" + "HienCo"] = dr["HienCo"];
                        TongHienCo += dr["HienCo"].ConvertToInt();
                    }             
                }

                fg[i, "0_HienCo"] = TongHienCo;

                int TongThucDung = 0;
                foreach (DataRow dr in dtThucDung.Select("ID_LoaiMay = " + fg[i, "ID_LoaiMay"].ToString()))
                {
                    if (fg.Cols.Contains(dr["MaChiNhanh"] + "_" + "ThucDung"))
                    {
                        fg[i, dr["MaChiNhanh"] + "_" + "ThucDung"] = dr["ThucDung"];
                        TongThucDung += dr["ThucDung"].ConvertToInt();
                    }
                }
                fg[i, "0_ThucDung"] = TongThucDung;

                int TongNhuCau = 0;
                foreach (DataRow dr in dtNhuCau.Select("ID_LoaiMay = " + fg[i, "ID_LoaiMay"].ToString()))
                {
                    if (fg.Cols.Contains(dr["MaChiNhanh"] + "_" + "NhuCau"))
                    {
                        fg[i, dr["MaChiNhanh"] + "_" + "NhuCau"] = dr["NhuCau"];
                        TongNhuCau += dr["NhuCau"].ConvertToInt();
                    }
                }
                fg[i, "0_NhuCau"] = TongNhuCau;
            
                Decimal Tong_ChenhLech = 0;
                foreach (DataRow drCN in dtChiNhanh.Select("MaChiNhanh <> '0'"))
                {
                    int HienCo = fg.GetIntValue(i, drCN["MaChiNhanh"] + "_" + "HienCo");
                    int NhuCau = fg.GetIntValue(i, drCN["MaChiNhanh"] + "_" + "NhuCau");
                    int ThucDung = fg.GetIntValue(i, drCN["MaChiNhanh"] + "_" + "ThucDung");

                    fg[i, drCN["MaChiNhanh"] + "_" + "ChenhLech"] = HienCo - NhuCau;    

                    //if (NhuCau < ThucDung) fg[i, drCN["MaChiNhanh"] + "_" + "ChenhLech"] = HienCo - ThucDung;
                    //else fg[i, drCN["MaChiNhanh"] + "_" + "ChenhLech"] = HienCo - NhuCau;                  
                    
                    Tong_ChenhLech += fg.GetDecimalValue(i, drCN["MaChiNhanh"] + "_" + "ChenhLech");
                }                
                fg[i, "0_ChenhLech"] = Tong_ChenhLech;

                foreach (DataRow drCN in dtChiNhanh.Rows)
                {
                    var colCL = drCN["MaChiNhanh"] + "_" + "ChenhLech";

                    if (fg.GetDecimalValue(i, colCL) > 0) fg.SetCellStyle(i, fg.Cols[colCL].Index, csRed);
                    else if (fg.GetDecimalValue(i, colCL) < 0) fg.SetCellStyle(i, fg.Cols[colCL].Index, csYellow);
                }
            }

            fg.AddSummaryRowAuto(VSCM.Base.Controls.ucFlexGrid.FgRowSummaryPosition.Bottom);
            fg.Cols.Frozen = fg.Cols["TenLoaiMay"].Index + 1;
            fg.ClearZeroValue();

            fg.AutoSizeRows();
            fg.EndUpdate();
        }

        private void fgTBCN_DoubleClick(object sender, EventArgs e)
        {
            var fg = fgTBCN;
            if (fg.Cols[fg.Col].Name.Contains("_HienCo"))
            {
                var frm = new frmBC_SuDungTBCN_DanhSachTB(dtDanhSachTB_HienCo, fg.Cols[fg.Col].Name.Replace("_HienCo", ""), fg.GetDataDisplay(fg.Row, "ID_LoaiMay"));
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            else if (fg.Cols[fg.Col].Name.Contains("_ThucDung"))
            {
                var frm = new frmBC_SuDungTBCN_DanhSachTB(dtDanhSachTB_ThucDung, fg.Cols[fg.Col].Name.Replace("_ThucDung", ""), fg.GetDataDisplay(fg.Row, "ID_LoaiMay"));
                frm.bHienPhongBan = true;
                frm.hienViTri = true;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            else if (fg.Cols[fg.Col].Name.Contains("_NhuCau"))
            {
                var frm = new frmBC_ThietBi_DanhSachTBNhuCau(dtDanhSachTB_NhuCau, fg.Cols[fg.Col].Name.Replace("_NhuCau", ""), fg.GetDataDisplay(fg.Row, "ID_LoaiMay"));
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            else if (fg.Cols[fg.Col].Name.Contains("_ChenhLech"))
            {
                if (fg.GetIntValue(fg.Row, fg.Col) > 0)
                {
                    string MaChiNhanh = fg.Cols[fg.Col].Name.Replace("_ChenhLech", "");
                    var dt = dtDanhSachTB_HienCo.Clone();
                    if (MaChiNhanh != "0")
                    {
                        foreach (DataRow dr in dtDanhSachTB_HienCo.Select("MaChiNhanh = '" + MaChiNhanh + "'"))
                        {
                            if (dtDanhSachTB_ThucDung.Select("SoThe_TaiSan = '" + dr["SoThe_TaiSan"].ToString() + "'").Length > 0) continue;
                            dt.ImportRow(dr);
                        }
                    }
                    else
                    {
                        foreach (DataRow dr in dtDanhSachTB_HienCo.Rows)
                        {
                            if (dtDanhSachTB_ThucDung.Select("SoThe_TaiSan = '" + dr["SoThe_TaiSan"].ToString() + "'").Length > 0) continue;
                            dt.ImportRow(dr);
                        }
                    }
                    var frm = new frmBC_SuDungTBCN_DanhSachTB(dt, fg.Cols[fg.Col].Name.Replace("_ChenhLech", ""), fg.GetDataDisplay(fg.Row, "ID_LoaiMay"));
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
            }
        }
    
        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            LoadData();           
            Load_FgTBCN();         
            cmbChiNhanh_EditValueChanged(null, null);
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void fgTBCN_Click(object sender, EventArgs e)
        {

        }

        private void frmBC_ThietBi_Load(object sender, EventArgs e)
        {

        }
    }
}
