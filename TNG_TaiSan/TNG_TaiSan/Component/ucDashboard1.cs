using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using System.Windows.Forms.DataVisualization.Charting;
using TNG_TaiSan.Classes;
using DevExpress.XtraCharts;

namespace TNG_TaiSan.Component
{
    public partial class ucDashboard1 : Form
    {
        public ucDashboard1()
        {
            InitializeComponent();
        }

        private void ucDashboard1_Load(object sender, EventArgs e)
        {
            // loai ts
            clsDM_LoaiTaiSan clsLoaiTS = new clsDM_LoaiTaiSan();
            DataTable dtLoaiTS = clsLoaiTS.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtLoaiTS;
            cbbLoaiTaiSan.EditValue = 3;

            SetLocation();
            TenlblChiNhanh();

        }

        private void TenlblChiNhanh()
        {
            ucDBALL.lblChiNhanh.Text = "TOÀN CÔNG TY";
            ucVD.lblChiNhanh.Text = "VĐ";
            UCVT.lblChiNhanh.Text = "VT";
            UCDT.lblChiNhanh.Text = "ĐT";
            UCSC1.lblChiNhanh.Text = "SC1";
            UCSC2.lblChiNhanh.Text = "SC2";
            UCSC3.lblChiNhanh.Text = "SC3";
            ucSC4.lblChiNhanh.Text = "SC4";
            UCPB1.lblChiNhanh.Text = "PB1";
            UCPB2.lblChiNhanh.Text = "PB2";
            UCPB3.lblChiNhanh.Text = "PB3";
            UCPB4.lblChiNhanh.Text = "PB4";
            UCDH.lblChiNhanh.Text = "ĐH";
            UCVN1.lblChiNhanh.Text = "VN1";
            UCVN2.lblChiNhanh.Text = "VN2";
            UCTNGF.lblChiNhanh.Text = "TNGF";
            UCBONG.lblChiNhanh.Text = "BÔNG";
            UCBAOBI.lblChiNhanh.Text = "BAO BÌ";
            UCVPCT.lblChiNhanh.Text = "VPCT";
            UCTOT.lblChiNhanh.Text = "TOT";
        }

        private void SetLocation() {
            ucVD.Location = new Point(3, 20);
            UCVT.Location = new Point(300, 20);
            UCDT.Location = new Point(600, 20);
            UCSC1.Location = new Point(3, 250);
            UCSC2.Location = new Point(300, 250);
            UCSC3.Location = new Point(600, 250);
            ucSC4.Location = new Point(900, 250);
            UCPB1.Location = new Point(3, 500);
            UCPB2.Location = new Point(300, 500);
            UCPB3.Location = new Point(600, 500);
            UCPB4.Location = new Point(900, 500);
            UCDH.Location = new Point(3, 750);
            UCVN1.Location = new Point(300, 750);
            UCVN2.Location = new Point(600, 750);
            UCTNGF.Location = new Point(900, 750);
            UCBONG.Location = new Point(3, 1000);
            UCBAOBI.Location = new Point(300, 1000);
            UCVPCT.Location = new Point(600, 1000);
            UCTOT.Location = new Point(900, 1000);
        }

        private void Load_Data()
        {
            // VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            #region Tổng công ty
            ucDBALL.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            ucDBALL.sMaChiNhanh = "";
            ucDBALL.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            ucDBALL.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            ucDBALL.LoadData();
            #endregion

            #region VĐ
            ucVD.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            ucVD.sMaChiNhanh = "02";
            ucVD.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            ucVD.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            ucVD.LoadData();
            #endregion

            #region VT
            UCVT.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCVT.sMaChiNhanh = "03";
            UCVT.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCVT.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCVT.LoadData();
            #endregion

            #region ĐT
            UCDT.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCDT.sMaChiNhanh = "29";
            UCDT.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCDT.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCDT.LoadData();
            #endregion

            #region SC1
            UCSC1.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCSC1.sMaChiNhanh = "04";
            UCSC1.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCSC1.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCSC1.LoadData();
            #endregion

            #region SC2
            UCSC2.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCSC2.sMaChiNhanh = "05";
            UCSC2.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCSC2.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCSC2.LoadData();
            #endregion

            #region SC3
            UCSC3.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCSC3.sMaChiNhanh = "12";
            UCSC3.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCSC3.LoadData();
            #endregion

            #region SC4
            ucSC4.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            ucSC4.sMaChiNhanh = "11";
            ucSC4.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            ucSC4.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            ucSC4.LoadData();
            #endregion

            #region PB1
            UCPB1.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCPB1.sMaChiNhanh = "06";
            UCPB1.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCPB1.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCPB1.LoadData();
            #endregion

            #region PB2
            UCPB2.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCPB2.sMaChiNhanh = "06";
            UCPB2.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCPB2.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCPB2.LoadData();
            #endregion

            #region PB3
            UCPB3.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCPB3.sMaChiNhanh = "06";
            UCPB3.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCPB3.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCPB3.LoadData();
            #endregion

            #region PB4
            UCPB4.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCPB4.sMaChiNhanh = "06";
            UCPB4.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCPB4.LoadData();
            #endregion

            #region ĐH
            UCDH.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCDH.sMaChiNhanh = "36";
            UCDH.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCDH.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCDH.LoadData();
            #endregion

            #region VN1
            UCVN1.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCVN1.sMaChiNhanh = "35";
            UCVN1.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCVN1.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCVN1.LoadData();
            #endregion

            #region VN2
            UCVN2.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCVN2.sMaChiNhanh = "38";
            UCVN2.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCVN2.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCVN2.LoadData();
            #endregion

            #region TNGF
            UCTNGF.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCTNGF.sMaChiNhanh = "19";
            UCTNGF.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCTNGF.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCTNGF.LoadData();
            #endregion

            #region Bông
            UCBONG.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCBONG.sMaChiNhanh = "18";
            UCBONG.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCBONG.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCBONG.LoadData();
            #endregion

            #region Bao bì
            UCBAOBI.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCBAOBI.sMaChiNhanh = "08";
            UCBAOBI.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCBAOBI.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCBAOBI.LoadData();
            #endregion

            #region VPCT
            UCVPCT.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCVPCT.sMaChiNhanh = "17";
            UCVPCT.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCVPCT.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCVPCT.LoadData();
            #endregion

            #region TOT
            UCTOT.idChungLoai = Convert.ToInt32(cbbChungLoai.EditValue);
            UCTOT.sMaChiNhanh = "07";
            UCTOT.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            UCTOT.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            UCTOT.LoadData();
            #endregion
            //VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_chartTinhTrang()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable data = cls.BieuDoTinhTrangTaiSan(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            chartTinhTrang.DataSource = data;
            foreach (DataRow row in data.Rows)
            {
                double tyLeTot = Convert.ToDouble(row["TyLe_Tot"]);
                double tyLeHong = Convert.ToDouble(row["TyLe_Hong"]);
                DataPoint daBDDataPoint = new DataPoint();
                daBDDataPoint.SetValueXY("Tốt(%)", tyLeTot);
                chartTinhTrang.Series["Series1"].Points.Add(daBDDataPoint);

                DataPoint quaHanDataPoint = new DataPoint();
                quaHanDataPoint.SetValueXY("Hỏng(%)", tyLeHong);
                chartTinhTrang.Series["Series1"].Points.Add(quaHanDataPoint);

                /// Tắt hiển thị chữ ghi chú trong biểu đồ
                daBDDataPoint.IsValueShownAsLabel = true;
                quaHanDataPoint.IsValueShownAsLabel = true;
            }

           
        }

        private void Load_chartTrangThai() {

            //clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            //DataTable data = cls.BieuDoTrangThaiTaiSan(Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            //chartControl1.DataSource = data;

            //foreach (DataRow row in data.Rows)
            //{
            //double tyLeKhongSD = Convert.ToDouble(row["TyLe_KhongSD"]);
            //double tyLeDangSD = Convert.ToDouble(row["TyLe_DangSD"]);
            //    double tyLeKhongCoNhuCauSD = Convert.ToDouble(row["TyLe_KhongCoNhuCauSD"]);

            //    DataPoint daBDDataPoint = new DataPoint();
            //    daBDDataPoint.SetValueXY("Đang SD(%)", tyLeDangSD);
            //    chartControl1.Series["Series1"].Points.Add(daBDDataPoint);

            //    DataPoint quaHanDataPoint = new DataPoint();
            //    quaHanDataPoint.SetValueXY("Không SD(%)", tyLeKhongSD);
            //    chartTrangThai.Series["Series1"].Points.Add(quaHanDataPoint);

            //    DataPoint KhongCoNhuCauSDDataPoint = new DataPoint();
            //    KhongCoNhuCauSDDataPoint.SetValueXY("Không có nhu cầu SD(%)", tyLeKhongCoNhuCauSD);
            //    chartControl1.Series["Series1"].Points.Add(KhongCoNhuCauSDDataPoint);

            //    // Tắt hiển thị chữ ghi chú trong biểu đồ
            //    daBDDataPoint.IsValueShownAsLabel = true;
            //    quaHanDataPoint.IsValueShownAsLabel = true;
            //    KhongCoNhuCauSDDataPoint.IsValueShownAsLabel = true;
            //}
            //ChartControl chartControl1 = new ChartControl();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series("Series 1", ViewType.Pie);
            series1.Points.Add(new SeriesPoint("Không SD" , 10));
            series1.Points.Add(new SeriesPoint("Đang SD" , 40));
            
            // Thiết lập ghi chú bên trong (SeriesPointLabel)
            //series1.Label.PointOptions.PointView = PointView.ArgumentAndValues;
            //series1.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent;
            // Thêm loạt Series vào Chart Control
            chartControl1.Series.Add(series1);
        }

        private void Load_chartBaoDuong() {
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable data = cls.BieuDoBaoDuongTaiSan(daTuNgay,daDenNgay, Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            chartBaoDuong.DataSource = data;
            foreach (DataRow row in data.Rows)
            {
                double TyLe_DaBD = Convert.ToDouble(row["TyLe_DaBD"]);
                double TyLe_QuaHan = Convert.ToDouble(row["TyLe_QuaHan"]);
                double TyLe_DenHan = Convert.ToDouble(row["TyLe_DenHan"]);
                double TyLe_ConLai = Convert.ToDouble(row["TyLe_ConLai"]);

                // Thêm hai mảnh vào biểu đồ dựa trên tỷ lệ "TyLe_Tot" và "TyLe_Hong"
                DataPoint daBDDataPoint = new DataPoint();
                daBDDataPoint.SetValueXY("Đã BD(%)", TyLe_DaBD);
                chartBaoDuong.Series["Series1"].Points.Add(daBDDataPoint);

                DataPoint quaHanDataPoint = new DataPoint();
                quaHanDataPoint.SetValueXY("Quá hạn(%)", TyLe_QuaHan);
                chartBaoDuong.Series["Series1"].Points.Add(quaHanDataPoint);

                DataPoint denHanDataPoint = new DataPoint();
                denHanDataPoint.SetValueXY("Đến hạn(%)", TyLe_DenHan);
                chartBaoDuong.Series["Series1"].Points.Add(denHanDataPoint);

                DataPoint chuaBDDataPoint = new DataPoint();
                chuaBDDataPoint.SetValueXY("Còn lại(%)", TyLe_ConLai);
                chartBaoDuong.Series["Series1"].Points.Add(chuaBDDataPoint);

                // Tắt hiển thị chữ ghi chú trong biểu đồ
                daBDDataPoint.IsValueShownAsLabel = true;
                quaHanDataPoint.IsValueShownAsLabel = true;
                denHanDataPoint.IsValueShownAsLabel = true;
                chuaBDDataPoint.IsValueShownAsLabel = true;
            }
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow["TenNhomTS"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.Tag = 0;
            cbbNhomTS.Tag = 1;
            cbbNhomTS.EditValue = 0;
            if ((int)cbbLoaiTaiSan.EditValue == 3)
            {
                Load_chartTinhTrang();
                Load_chartTrangThai();
                Load_chartBaoDuong();
            }
            
        }

        private void cbbChungLoai_EditValueChanged(object sender, EventArgs e)
        {
            Load_Data();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
            DataTable dt = cls.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            DataRow newRow_LoaiPN = dt.NewRow();
            newRow_LoaiPN[0] = 0;
            newRow_LoaiPN[1] = "Tất cả";
            dt.Rows.InsertAt(newRow_LoaiPN, 0);
            cbbChungLoai.Properties.DataSource = dt;
            cbbChungLoai.EditValue = 0;

            Load_Data();
        }

    }
}
