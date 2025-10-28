namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_ThueMuonTheoChiNhanh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_ThueMuonTheoChiNhanh));
            this.fgBaoCaoThue = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fgBaoCaoMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCaoThue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCaoMuon)).BeginInit();
            this.xtraTabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fgBaoCaoThue
            // 
            this.fgBaoCaoThue.AllowEditing = false;
            this.fgBaoCaoThue.AllowFiltering = true;
            this.fgBaoCaoThue.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgBaoCaoThue.ColumnInfo = resources.GetString("fgBaoCaoThue.ColumnInfo");
            this.fgBaoCaoThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgBaoCaoThue.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgBaoCaoThue.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgBaoCaoThue.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgBaoCaoThue.Location = new System.Drawing.Point(0, 0);
            this.fgBaoCaoThue.Margin = new System.Windows.Forms.Padding(4);
            this.fgBaoCaoThue.Name = "fgBaoCaoThue";
            this.fgBaoCaoThue.Rows.Count = 1;
            this.fgBaoCaoThue.Rows.DefaultSize = 20;
            this.fgBaoCaoThue.Rows.MinSize = 18;
            this.fgBaoCaoThue.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgBaoCaoThue.Size = new System.Drawing.Size(983, 459);
            this.fgBaoCaoThue.StyleInfo = resources.GetString("fgBaoCaoThue.StyleInfo");
            this.fgBaoCaoThue.TabIndex = 647;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(234, 35);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(105, 25);
            this.btnTaiDuLieu.TabIndex = 646;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(6, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 27);
            this.label1.TabIndex = 644;
            this.label1.Text = "Chi nhánh";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(7, 35);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(219, 25);
            this.cbbChiNhanh.TabIndex = 645;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
            // 
            // gridView3
            // 
            this.gridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2});
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.xtraTabControl1.Location = new System.Drawing.Point(6, 67);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage2;
            this.xtraTabControl1.Size = new System.Drawing.Size(989, 491);
            this.xtraTabControl1.TabIndex = 648;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fgBaoCaoMuon);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(983, 459);
            this.xtraTabPage2.Text = "2. Số lượng mượn";
            // 
            // fgBaoCaoMuon
            // 
            this.fgBaoCaoMuon.AllowEditing = false;
            this.fgBaoCaoMuon.AllowFiltering = true;
            this.fgBaoCaoMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgBaoCaoMuon.ColumnInfo = resources.GetString("fgBaoCaoMuon.ColumnInfo");
            this.fgBaoCaoMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgBaoCaoMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgBaoCaoMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgBaoCaoMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgBaoCaoMuon.Location = new System.Drawing.Point(0, 0);
            this.fgBaoCaoMuon.Margin = new System.Windows.Forms.Padding(4);
            this.fgBaoCaoMuon.Name = "fgBaoCaoMuon";
            this.fgBaoCaoMuon.Rows.Count = 1;
            this.fgBaoCaoMuon.Rows.DefaultSize = 20;
            this.fgBaoCaoMuon.Rows.MinSize = 18;
            this.fgBaoCaoMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgBaoCaoMuon.Size = new System.Drawing.Size(983, 459);
            this.fgBaoCaoMuon.StyleInfo = resources.GetString("fgBaoCaoMuon.StyleInfo");
            this.fgBaoCaoMuon.TabIndex = 648;
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fgBaoCaoThue);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(983, 459);
            this.xtraTabPage1.Text = "1. Số lượng thuê";
            // 
            // frmBaoCao_ThueMuonTheoChiNhanh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1001, 570);
            this.Controls.Add(this.xtraTabControl1);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbChiNhanh);
            this.Name = "frmBaoCao_ThueMuonTheoChiNhanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thuê mượn thiết bị theo chi nhánh";
            this.Load += new System.EventHandler(this.frmBaoCao_ThueMuonTheoChiNhanh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCaoThue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCaoMuon)).EndInit();
            this.xtraTabPage1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fgBaoCaoThue;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fgBaoCaoMuon;
    }
}