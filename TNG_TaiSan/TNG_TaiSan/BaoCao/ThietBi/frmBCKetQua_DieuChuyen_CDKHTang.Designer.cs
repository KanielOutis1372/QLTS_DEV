namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBCKetQua_DieuChuyen_CDKHTang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCKetQua_DieuChuyen_CDKHTang));
            this.xtraTabDanhSachThe = new DevExpress.XtraTab.XtraTabPage();
            this.fg_TheTS = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabChiTiet = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.xtraTabDanhSachThe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).BeginInit();
            this.xtraTabChiTiet.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabDanhSachThe
            // 
            this.xtraTabDanhSachThe.Controls.Add(this.fg_TheTS);
            this.xtraTabDanhSachThe.Name = "xtraTabDanhSachThe";
            this.xtraTabDanhSachThe.Size = new System.Drawing.Size(1178, 169);
            this.xtraTabDanhSachThe.Text = "2.Danh sách thẻ tài sản";
            // 
            // fg_TheTS
            // 
            this.fg_TheTS.AllowEditing = false;
            this.fg_TheTS.AllowFiltering = true;
            this.fg_TheTS.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TheTS.ColumnInfo = resources.GetString("fg_TheTS.ColumnInfo");
            this.fg_TheTS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_TheTS.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TheTS.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TheTS.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TheTS.Location = new System.Drawing.Point(0, 0);
            this.fg_TheTS.Margin = new System.Windows.Forms.Padding(4);
            this.fg_TheTS.Name = "fg_TheTS";
            this.fg_TheTS.Rows.Count = 1;
            this.fg_TheTS.Rows.DefaultSize = 20;
            this.fg_TheTS.Rows.MinSize = 18;
            this.fg_TheTS.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_TheTS.Size = new System.Drawing.Size(1178, 169);
            this.fg_TheTS.StyleInfo = resources.GetString("fg_TheTS.StyleInfo");
            this.fg_TheTS.TabIndex = 644;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabChiTiet);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1033, 582);
            this.splitContainerControl1.SplitterPosition = 224;
            this.splitContainerControl1.TabIndex = 385;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // fg
            // 
            this.fg.AllowEditing = false;
            this.fg.AllowFiltering = true;
            this.fg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg.ColumnInfo = resources.GetString("fg.ColumnInfo");
            this.fg.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg.Location = new System.Drawing.Point(-2, 45);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1030, 177);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 364;
            this.fg.Click += new System.EventHandler(this.fg_Click);
            // 
            // xtraTabChiTiet
            // 
            this.xtraTabChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.xtraTabChiTiet.Location = new System.Drawing.Point(0, 11);
            this.xtraTabChiTiet.Name = "xtraTabChiTiet";
            this.xtraTabChiTiet.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabChiTiet.Size = new System.Drawing.Size(1033, 342);
            this.xtraTabChiTiet.TabIndex = 0;
            this.xtraTabChiTiet.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabDanhSachThe});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fg_ChiTiet);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1027, 310);
            this.xtraTabPage1.Text = "1.Chi tiết phiếu nhập";
            // 
            // fg_ChiTiet
            // 
            this.fg_ChiTiet.AllowFiltering = true;
            this.fg_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTiet.ColumnInfo = resources.GetString("fg_ChiTiet.ColumnInfo");
            this.fg_ChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTiet.Location = new System.Drawing.Point(0, 0);
            this.fg_ChiTiet.Name = "fg_ChiTiet";
            this.fg_ChiTiet.Rows.Count = 1;
            this.fg_ChiTiet.Rows.DefaultSize = 20;
            this.fg_ChiTiet.Rows.MinSize = 18;
            this.fg_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTiet.Size = new System.Drawing.Size(1027, 310);
            this.fg_ChiTiet.StyleInfo = resources.GetString("fg_ChiTiet.StyleInfo");
            this.fg_ChiTiet.TabIndex = 0;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(12, 11);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(104, 26);
            this.btnTaiDuLieu.TabIndex = 649;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // frmBCKetQua_DieuChuyen_CDKHTang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 582);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBCKetQua_DieuChuyen_CDKHTang";
            this.Text = "Thực hiện theo kế hoạch tăng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmBCKetQua_DieuChuyen_CDKHTang_Load);
            this.xtraTabDanhSachThe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).EndInit();
            this.xtraTabChiTiet.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabPage xtraTabDanhSachThe;
        private VSCM.Base.Controls.ucFlexGrid fg_TheTS;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private DevExpress.XtraTab.XtraTabControl xtraTabChiTiet;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
    }
}