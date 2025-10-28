namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_ThueMuonThietBi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_ThueMuonThietBi));
            this.fgTheoChiNhanh = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fgNhaCungCap = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fgTheoChiNhanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgNhaCungCap)).BeginInit();
            this.SuspendLayout();
            // 
            // fgTheoChiNhanh
            // 
            this.fgTheoChiNhanh.AllowFiltering = true;
            this.fgTheoChiNhanh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgTheoChiNhanh.ColumnInfo = resources.GetString("fgTheoChiNhanh.ColumnInfo");
            this.fgTheoChiNhanh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgTheoChiNhanh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgTheoChiNhanh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgTheoChiNhanh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgTheoChiNhanh.Location = new System.Drawing.Point(0, 0);
            this.fgTheoChiNhanh.Name = "fgTheoChiNhanh";
            this.fgTheoChiNhanh.Rows.Count = 1;
            this.fgTheoChiNhanh.Rows.DefaultSize = 20;
            this.fgTheoChiNhanh.Rows.MinSize = 18;
            this.fgTheoChiNhanh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgTheoChiNhanh.Size = new System.Drawing.Size(1023, 550);
            this.fgTheoChiNhanh.StyleInfo = resources.GetString("fgTheoChiNhanh.StyleInfo");
            this.fgTheoChiNhanh.TabIndex = 1;
            this.fgTheoChiNhanh.DoubleClick += new System.EventHandler(this.fgTheoChiNhanh_DoubleClick);
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1029, 582);
            this.xtraTabControl1.TabIndex = 2;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fgTheoChiNhanh);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1023, 550);
            this.xtraTabPage1.Text = "1. Theo chi nhánh";
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fgNhaCungCap);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1023, 550);
            this.xtraTabPage2.Text = "2. Theo nhà cung cấp";
            // 
            // fgNhaCungCap
            // 
            this.fgNhaCungCap.AllowFiltering = true;
            this.fgNhaCungCap.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgNhaCungCap.ColumnInfo = resources.GetString("fgNhaCungCap.ColumnInfo");
            this.fgNhaCungCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgNhaCungCap.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgNhaCungCap.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgNhaCungCap.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgNhaCungCap.Location = new System.Drawing.Point(0, 0);
            this.fgNhaCungCap.Name = "fgNhaCungCap";
            this.fgNhaCungCap.Rows.Count = 1;
            this.fgNhaCungCap.Rows.DefaultSize = 20;
            this.fgNhaCungCap.Rows.MinSize = 18;
            this.fgNhaCungCap.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgNhaCungCap.Size = new System.Drawing.Size(1023, 550);
            this.fgNhaCungCap.StyleInfo = resources.GetString("fgNhaCungCap.StyleInfo");
            this.fgNhaCungCap.TabIndex = 2;
            // 
            // frmBaoCao_ThueMuonThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 582);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "frmBaoCao_ThueMuonThietBi";
            this.Text = "frmBaoCao_ThueMuonThietBi";
            this.Load += new System.EventHandler(this.frmBaoCao_ThueMuonThietBi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fgTheoChiNhanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgNhaCungCap)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fgTheoChiNhanh;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fgNhaCungCap;
    }
}