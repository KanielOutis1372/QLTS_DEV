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
using VSCM.Base.Utils;
using TNG_TaiSan.BaoCao.ThietBi;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCao_SD_Tbi : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmBaoCao_SD_Tbi()
        {
            InitializeComponent();
            //fg.AutoSizeRow(0);
            fg.AutoSizeRow(1);
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
        }

        private void frmBaoCao_SD_Tbi_Load(object sender, EventArgs e)
        {
            fg.Cols.Frozen = fg.Cols["TenNhomTS"].Index + 1;
            DateTime NgayHT = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            dtpTuNgay.Value = NgayHT;
            dtpDenNgay.Value = NgayHT.AddDays(15);
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;


            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
            XuLyHeader();
            //Load_DL();
        }

        private void Load_DL()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            this.Enabled = false;
            var worker = new BackgroundWorker();

            try
            {
                worker.DoWork += ((sender, e) =>
                {

                });

                worker.RunWorkerCompleted += ((sender, e) =>
                {

                    Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
                    DataTable dt = clsBC.BaoCaoSuDungThietBi_v5(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
                    fg.SetDataSource(dt, true);
                    fg.AddSummaryRowAuto();
                    fg.AutoSizeRows();
                    fg.FlexGrid_RemoveZero("HienCo_02", "SoLuongDu_Tong");

                    CellStyle cs0 = fg.Styles.Add("BOLD");
                    cs0.BackColor = Color.Red;
                    
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        for (int j = fg.Cols["HienCo_02"].Index; j <= fg.Cols["SoLuongDu_Tong"].Index; j++)
                        {
                            var s = fg.GetDataDisplay(i, j);
                            if (s == "") continue;
                            if (Convert.ToDecimal(s) < 0 )
                            {
                                fg.SetCellStyle(i, j, cs0);
                            }
                        }
                    }

                    this.Enabled = true;
                    VSCM.Base.Forms.WaitForm.CloseForm();
                });
                worker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                VSCM.Base.Forms.WaitForm.CloseForm();
                BaseMessages.ShowErrorMessage(ex.Message);
            }
        }

        private void XuLyHeader()
        {
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenNhomTS", "TenNhomTS", "Thiết bị");
            // vd
            fg.Merge(0, 0, "HienCo_02", "SoLuongDu_VĐ", "VĐ");
            fg.Merge(1, 1, "HienCo_02", "HienCo_02", "Hiện có");
            fg.Merge(1, 1, "DangSD_02", "DangSD_02", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_02", "NhuCauCN_02", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_VĐ", "SoLuongDu_VĐ", "Chênh lệch");
            //vt
            fg.Merge(0, 0, "HienCo_03", "SoLuongDu_VT", "VT");
            fg.Merge(1, 1, "HienCo_03", "HienCo_03", "Hiện có");
            fg.Merge(1, 1, "DangSD_03", "DangSD_03", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_03", "NhuCauCN_03", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_VT", "SoLuongDu_VT", "Chênh lệch");
            //SC1
            fg.Merge(0, 0, "HienCo_04", "SoLuongDu_SC1", "SC1");
            fg.Merge(1, 1, "HienCo_04", "HienCo_04", "Hiện có");
            fg.Merge(1, 1, "DangSD_04", "DangSD_04", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_04", "NhuCauCN_04", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_SC1", "SoLuongDu_SC1", "Chênh lệch");
            //SC2
            fg.Merge(0, 0, "HienCo_05", "SoLuongDu_SC2", "SC2");
            fg.Merge(1, 1, "HienCo_05", "HienCo_05", "Hiện có");
            fg.Merge(1, 1, "DangSD_05", "DangSD_05", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_05", "NhuCauCN_05", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_SC2", "SoLuongDu_SC2", "Chênh lệch");
            //SC3
            fg.Merge(0, 0, "HienCo_12", "SoLuongDu_SC3", "SC3");
            fg.Merge(1, 1, "HienCo_12", "HienCo_12", "Hiện có");
            fg.Merge(1, 1, "DangSD_12", "DangSD_12", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_12", "NhuCauCN_12", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_SC3", "SoLuongDu_SC3", "Chênh lệch");
            //SC4
            fg.Merge(0, 0, "HienCo_11", "SoLuongDu_SC4", "SC4");
            fg.Merge(1, 1, "HienCo_11", "HienCo_11", "Hiện có");
            fg.Merge(1, 1, "DangSD_11", "DangSD_11", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_11", "NhuCauCN_11", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_SC4", "SoLuongDu_SC4", "Chênh lệch");
            //PB1
            fg.Merge(0, 0, "HienCo_06", "SoLuongDu_PB1", "PB1");
            fg.Merge(1, 1, "HienCo_06", "HienCo_06", "Hiện có");
            fg.Merge(1, 1, "DangSD_06", "DangSD_06", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_06", "NhuCauCN_06", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_PB1", "SoLuongDu_PB1", "Chênh lệch");
            //PB2
            fg.Merge(0, 0, "HienCo_14", "SoLuongDu_PB2", "PB2");
            fg.Merge(1, 1, "HienCo_14", "HienCo_14", "Hiện có");
            fg.Merge(1, 1, "DangSD_14", "DangSD_14", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_14", "NhuCauCN_14", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_PB2", "SoLuongDu_PB2", "Chênh lệch");
            //PB3
            fg.Merge(0, 0, "HienCo_21", "SoLuongDu_PB3", "PB3");
            fg.Merge(1, 1, "HienCo_21", "HienCo_21", "Hiện có");
            fg.Merge(1, 1, "DangSD_21", "DangSD_21", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_21", "NhuCauCN_21", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_PB3", "SoLuongDu_PB3", "Chênh lệch");
            //PB4
            fg.Merge(0, 0, "HienCo_27", "SoLuongDu_PB4", "PB4");
            fg.Merge(1, 1, "HienCo_27", "HienCo_27", "Hiện có");
            fg.Merge(1, 1, "DangSD_27", "DangSD_27", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_27", "NhuCauCN_27", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_PB4", "SoLuongDu_PB4", "Chênh lệch");
            //VN1
            fg.Merge(0, 0, "HienCo_35", "SoLuongDu_VN1", "VN1");
            fg.Merge(1, 1, "HienCo_35", "HienCo_35", "Hiện có");
            fg.Merge(1, 1, "DangSD_35", "DangSD_35", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_35", "NhuCauCN_35", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_VN1", "SoLuongDu_VN1", "Chênh lệch");
            //VN2
            fg.Merge(0, 0, "HienCo_38", "SoLuongDu_VN2", "VN2");
            fg.Merge(1, 1, "HienCo_38", "HienCo_38", "Hiện có");
            fg.Merge(1, 1, "DangSD_38", "DangSD_38", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_38", "NhuCauCN_38", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_VN2", "SoLuongDu_VN2", "Chênh lệch");
            //TNGF
            fg.Merge(0, 0, "HienCo_19", "SoLuongDu_TNGF", "TNGF");
            fg.Merge(1, 1, "HienCo_19", "HienCo_19", "Hiện có");
            fg.Merge(1, 1, "DangSD_19", "DangSD_19", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_19", "NhuCauCN_19", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_TNGF", "SoLuongDu_TNGF", "Chênh lệch");
            //ĐH
            fg.Merge(0, 0, "HienCo_36", "SoLuongDu_ĐH", "ĐH");
            fg.Merge(1, 1, "HienCo_36", "HienCo_36", "Hiện có");
            fg.Merge(1, 1, "DangSD_36", "DangSD_36", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_36", "NhuCauCN_36", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_ĐH", "SoLuongDu_ĐH", "Chênh lệch");
            //ĐT
            fg.Merge(0, 0, "HienCo_29", "SoLuongDu_ĐT", "ĐT");
            fg.Merge(1, 1, "HienCo_29", "HienCo_29", "Hiện có");
            fg.Merge(1, 1, "DangSD_29", "DangSD_29", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_29", "NhuCauCN_29", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_ĐT", "SoLuongDu_ĐT", "Chênh lệch");

            // Tong
            fg.Merge(0, 0, "HienCo_Tong", "SoLuongDu_Tong", "Tổng");
            fg.Merge(1, 1, "HienCo_Tong", "HienCo_Tong", "Hiện có");
            fg.Merge(1, 1, "Dang_SD_Tong", "Dang_SD_Tong", "Đang sử dụng");
            fg.Merge(1, 1, "NhuCauCN_Tong", "NhuCauCN_Tong", "Nhu cầu PACN");
            fg.Merge(1, 1, "SoLuongDu_Tong", "SoLuongDu_Tong", "Chênh lệch");


        }

        private void cmbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //();
        }

        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            Load_DL();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {

            //Load_DL();
            var maCN = Convert.ToString(cbbChiNhanh.EditValue);
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable chiNhanh = cls.GetDanhSach_ChiNhanh();

            for (int i = 0; i < chiNhanh.Rows.Count; i++)
            {
                try
                {
                    //if (maCN == "" || chiNhanh.Rows[i]["MaChiNhanh"].ToString() == maCN)
                    //{
                    //    var TenChiNhanh = chiNhanh.Rows[i]["TenChiNhanh"].ToString();
                    //    fg.Cols["HienCo_" + maCN].Visible = true;
                    //    fg.Cols["DangSD_" + maCN].Visible = true;
                    //    fg.Cols["NhuCauCN_" + TenChiNhanh].Visible = true;
                    //    fg.Cols["SoLuongDu_" + TenChiNhanh].Visible = true;
                    //    fg.Cols["HienCo_Tong"].Visible = true;
                    //    fg.Cols["Dang_SD_Tong"].Visible = true;
                    //    fg.Cols["NhuCauCN_Tong"].Visible = true;
                    //    fg.Cols["SoLuongDu_Tong"].Visible = true;
                    //}
                    //else
                    //{
                    //    var TenChiNhanh = chiNhanh.Rows[i]["TenChiNhanh"].ToString();
                    //    fg.Cols["HienCo_" + maCN].Visible = false;
                    //    fg.Cols["DangSD_" + maCN].Visible = false;
                    //    fg.Cols["NhuCauCN_" + TenChiNhanh].Visible = false;
                    //    fg.Cols["SoLuongDu_" + TenChiNhanh].Visible = false;
                    //    fg.Cols["HienCo_Tong"].Visible = false;
                    //    fg.Cols["Dang_SD_Tong"].Visible = false;
                    //    fg.Cols["NhuCauCN_Tong"].Visible = false;
                    //    fg.Cols["SoLuongDu_Tong"].Visible = false;
                    //}
                }
                catch
                {

                }

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmBaoCao_SD_Tbi_TheoMaHang frm = new frmBaoCao_SD_Tbi_TheoMaHang();
            frm.ShowDialog();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Cols[fg.Col].Name == "TenNhomTS" )
            {
                return;
            }
            
            string tencot = fg.Cols[fg.Col].Name;
            char[] tach = {'_'};
            string[] tachchinhanh = tencot.Split(tach);
            var machinhanh = tachchinhanh[1];

            if (fg.Cols[fg.Col].Name == "HienCo_" + machinhanh || fg.Cols[fg.Col].Name == "DangSD_" + machinhanh)
            {
                frmBaoCao_SD_Tbi_ChiTiet frm = new frmBaoCao_SD_Tbi_ChiTiet();
                frm.idNhomTS = fg.GetIntValue(fg.Row, "ID_NhomTaiSan");
                frm.machinhanh = machinhanh;
                frm.tungay = Convert.ToDateTime(dtpTuNgay.Value);
                frm.denngay = Convert.ToDateTime(dtpDenNgay.Value);
                frm.ShowDialog();
            }
            else
            {
                frmBaoCao_SD_Tbi_ChiTiet_PACN frm = new frmBaoCao_SD_Tbi_ChiTiet_PACN();
                frm.idNhomTS = fg.GetIntValue(fg.Row, "ID_NhomTaiSan");
                frm.machinhanh = machinhanh;
                frm.tuNgay = Convert.ToDateTime(dtpTuNgay.Value);
                frm.denNgay = Convert.ToDateTime(dtpDenNgay.Value);
                frm.ShowDialog();
            }

            
        }



    }
}
