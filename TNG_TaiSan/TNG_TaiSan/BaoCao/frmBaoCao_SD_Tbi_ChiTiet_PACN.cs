using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.BaoCao
{
    public partial class frmBaoCao_SD_Tbi_ChiTiet_PACN : Form
    {
        public DateTime tuNgay, denNgay;
        public int idNhomTS;
        public string machinhanh;
        public frmBaoCao_SD_Tbi_ChiTiet_PACN()
        {
            InitializeComponent();
        }

        private void frmBaoCao_SD_Tbi_ChiTiet_PACN_Load(object sender, EventArgs e)
        {
            XuLyHienThi();
            Load_fg();
        }

        private void XuLyHienThi() {
            Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
            //var rangeDay = denNgay - tuNgay;
            //for (int i = 0; i <= rangeDay.TotalDays; i++)
            //{
            //    int vitri = fg.Cols["TenBoPhan"].Index + 1;
            //    fg.Cols.Insert(vitri + i);
            //    DataTable dtBC = clsBC.DanhSachNgay_v2(tuNgay, denNgay, i);
            //    fg[0, vitri + i] =string.Format("{0:dd/MM}", dtBC.Rows[0]["ngay"].ToString());
            //}
            //int vitri = fg.Cols["TenBoPhan"].Index + 1;
            //for (DateTime ngay = tuNgay; ngay <= denNgay; ngay.AddDays(1))
            //{
            //    vitri++;
            //    fg.Cols.Insert(vitri); 
            //    fg[0, vitri] = string.Format("{0:dd/MM}", ngay);
            //}




            //foreach (DataRow drr in dtBC.Rows)
            //{
            //    //fg.Cols.Insert(vitri);
            //    //fg.Cols[vitri].DataType = typeof(decimal);
            //    //fg.Cols[vitri].Format = "#,##0.00";
            //    //fg.Cols[vitri + co].Width = 80;
            //    //fg.Cols[vitri + co].Format = "N0";
            //    fg.Cols[vitri].Name = drr["ID_ChungLoaiSanPham"].ToString();
            //    fg[0, vitri] = drr["Ten_ChungLoaiSanPham"].ToString();

            //}
        
        }

        private void Load_fg() {
            Classes.BaoCao.clsBaoCaoThietBi clsBC = new Classes.BaoCao.clsBaoCaoThietBi();
            DataTable dt = clsBC.NhuCauMayCongNghe(machinhanh, idNhomTS, tuNgay, denNgay);
            fg.SetDataSource(dt, true);

            fg.AddSummaryRowAuto();
        
        }
    }
}
