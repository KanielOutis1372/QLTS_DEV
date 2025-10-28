namespace TNG_TaiSan.QuanLyKho.QR
{
    /// <summary>
    /// Summary description for rptMaVach_TheTaiSan.
    /// </summary>
    partial class rptQRcode_TheTaiSanThueMuon
    {
        private DataDynamics.ActiveReports.PageHeader pageHeader;
        private DataDynamics.ActiveReports.Detail detail;
        private DataDynamics.ActiveReports.PageFooter pageFooter;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region ActiveReport Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptQRcode_TheTaiSanThueMuon));
            this.pageHeader = new DataDynamics.ActiveReports.PageHeader();
            this.detail = new DataDynamics.ActiveReports.Detail();
            this.shape3 = new DataDynamics.ActiveReports.Shape();
            this.imgThietBi = new DataDynamics.ActiveReports.Picture();
            this.picLogo = new DataDynamics.ActiveReports.Picture();
            this.txtTenThietBi = new DataDynamics.ActiveReports.Label();
            this.txtSoMay = new DataDynamics.ActiveReports.Label();
            this.lblDVN = new DataDynamics.ActiveReports.Label();
            this.lblNgay = new DataDynamics.ActiveReports.Label();
            this.pageFooter = new DataDynamics.ActiveReports.PageFooter();
            this.reportHeader1 = new DataDynamics.ActiveReports.ReportHeader();
            this.reportFooter1 = new DataDynamics.ActiveReports.ReportFooter();
            ((System.ComponentModel.ISupportInitialize)(this.imgThietBi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenThietBi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDVN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // pageHeader
            // 
            this.pageHeader.Height = 0F;
            this.pageHeader.Name = "pageHeader";
            // 
            // detail
            // 
            this.detail.ColumnSpacing = 0F;
            this.detail.Controls.AddRange(new DataDynamics.ActiveReports.ARControl[] {
            this.shape3,
            this.imgThietBi,
            this.picLogo,
            this.txtTenThietBi,
            this.txtSoMay,
            this.lblDVN,
            this.lblNgay});
            this.detail.Height = 1.036333F;
            this.detail.Name = "detail";
            // 
            // shape3
            // 
            this.shape3.Height = 0.9860001F;
            this.shape3.Left = 0.048F;
            this.shape3.LineWeight = 3F;
            this.shape3.Name = "shape3";
            this.shape3.RoundingRadius = 9.999999F;
            this.shape3.Top = 0.009000001F;
            this.shape3.Width = 1.65F;
            // 
            // imgThietBi
            // 
            this.imgThietBi.Height = 0.6799999F;
            this.imgThietBi.ImageData = null;
            this.imgThietBi.Left = 0.07999986F;
            this.imgThietBi.LineWeight = 0F;
            this.imgThietBi.Name = "imgThietBi";
            this.imgThietBi.SizeMode = DataDynamics.ActiveReports.SizeModes.Stretch;
            this.imgThietBi.Top = 0.283F;
            this.imgThietBi.Width = 0.736F;
            // 
            // picLogo
            // 
            this.picLogo.Height = 0.238F;
            this.picLogo.ImageData = ((System.IO.Stream)(resources.GetObject("picLogo.ImageData")));
            this.picLogo.Left = 0.07999986F;
            this.picLogo.LineWeight = 0F;
            this.picLogo.Name = "picLogo";
            this.picLogo.SizeMode = DataDynamics.ActiveReports.SizeModes.Stretch;
            this.picLogo.Top = 0.041F;
            this.picLogo.Width = 0.358F;
            // 
            // txtTenThietBi
            // 
            this.txtTenThietBi.DataField = "Ten_TaiSan";
            this.txtTenThietBi.Height = 0.246F;
            this.txtTenThietBi.HyperLink = null;
            this.txtTenThietBi.Left = 0.816F;
            this.txtTenThietBi.Name = "txtTenThietBi";
            this.txtTenThietBi.Style = "text-align: center; font-weight: bold; font-size: 7.8pt; font-family: Times New R" +
                "oman; ddo-char-set: 0; vertical-align: middle";
            this.txtTenThietBi.Text = "";
            this.txtTenThietBi.Top = 0.504F;
            this.txtTenThietBi.Width = 0.8550004F;
            // 
            // txtSoMay
            // 
            this.txtSoMay.DataField = "SoMay";
            this.txtSoMay.Height = 0.2120001F;
            this.txtSoMay.HyperLink = null;
            this.txtSoMay.Left = 0.816F;
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Style = "text-align: center; font-weight: bold; font-size: 7.8pt; font-family: Times New R" +
                "oman; ddo-char-set: 0; vertical-align: middle";
            this.txtSoMay.Text = "";
            this.txtSoMay.Top = 0.762F;
            this.txtSoMay.Width = 0.8560004F;
            // 
            // lblDVN
            // 
            this.lblDVN.DataField = "SoMay";
            this.lblDVN.Height = 0.245F;
            this.lblDVN.HyperLink = null;
            this.lblDVN.Left = 0.438F;
            this.lblDVN.Name = "lblDVN";
            this.lblDVN.Style = "text-align: left; font-weight: bold; font-size: 7.8pt; font-family: Times New Rom" +
                "an; ddo-char-set: 0; vertical-align: middle";
            this.lblDVN.Text = "";
            this.lblDVN.Top = 0.033F;
            this.lblDVN.Width = 1.232999F;
            // 
            // lblNgay
            // 
            this.lblNgay.DataField = "Ten_TaiSan";
            this.lblNgay.Height = 0.2209999F;
            this.lblNgay.HyperLink = null;
            this.lblNgay.Left = 0.827F;
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Style = "text-align: left; font-weight: bold; font-size: 7.8pt; font-family: Times New Rom" +
                "an; ddo-char-set: 0; vertical-align: middle";
            this.lblNgay.Text = "";
            this.lblNgay.Top = 0.283F;
            this.lblNgay.Width = 0.8440001F;
            // 
            // pageFooter
            // 
            this.pageFooter.Height = 0F;
            this.pageFooter.Name = "pageFooter";
            this.pageFooter.Format += new System.EventHandler(this.pageFooter_Format);
            // 
            // reportHeader1
            // 
            this.reportHeader1.Height = 0F;
            this.reportHeader1.Name = "reportHeader1";
            // 
            // reportFooter1
            // 
            this.reportFooter1.Height = 0F;
            this.reportFooter1.Name = "reportFooter1";
            // 
            // rptQRcode_TheTaiSanThueMuon
            // 
            this.PageSettings.Orientation = DataDynamics.ActiveReports.Document.PageOrientation.Portrait;
            this.PageSettings.PaperHeight = 11F;
            this.PageSettings.PaperWidth = 8.5F;
            this.PrintWidth = 1.723667F;
            this.Sections.Add(this.reportHeader1);
            this.Sections.Add(this.pageHeader);
            this.Sections.Add(this.detail);
            this.Sections.Add(this.pageFooter);
            this.Sections.Add(this.reportFooter1);
            this.StyleSheet.Add(new DDCssLib.StyleSheetRule("font-family: Arial; font-style: normal; text-decoration: none; font-weight: norma" +
                        "l; font-size: 10pt; color: Black", "Normal"));
            this.StyleSheet.Add(new DDCssLib.StyleSheetRule("font-size: 16pt; font-weight: bold", "Heading1", "Normal"));
            this.StyleSheet.Add(new DDCssLib.StyleSheetRule("font-family: Times New Roman; font-size: 14pt; font-weight: bold; font-style: ita" +
                        "lic", "Heading2", "Normal"));
            this.StyleSheet.Add(new DDCssLib.StyleSheetRule("font-size: 13pt; font-weight: bold", "Heading3", "Normal"));
            this.ReportStart += new System.EventHandler(this.rptMaVach_TheTaiSan_ReportStart);
            this.DataInitialize += new System.EventHandler(this.rptQRcode_TheTaiSan_DataInitialize);
            ((System.ComponentModel.ISupportInitialize)(this.imgThietBi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenThietBi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblDVN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }
        #endregion

        private DataDynamics.ActiveReports.ReportHeader reportHeader1;
        private DataDynamics.ActiveReports.Picture imgThietBi;
        private DataDynamics.ActiveReports.ReportFooter reportFooter1;
        private DataDynamics.ActiveReports.Picture picLogo;
        private DataDynamics.ActiveReports.Shape shape3;
        private DataDynamics.ActiveReports.Label txtTenThietBi;
        private DataDynamics.ActiveReports.Label txtSoMay;
        private DataDynamics.ActiveReports.Label lblDVN;
        private DataDynamics.ActiveReports.Label lblNgay;

    }
}
