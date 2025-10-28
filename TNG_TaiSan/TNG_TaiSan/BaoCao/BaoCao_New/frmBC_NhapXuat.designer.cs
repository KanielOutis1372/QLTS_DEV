namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_NhapXuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_NhapXuat));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fg_BC_NX = new VSCM.Base.Controls.ucFlexGrid();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.xtraTabChiTiet = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_BC_CT_PhieuNX = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabDanhSachThe = new DevExpress.XtraTab.XtraTabPage();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fg_BC_TheTS_Nhap = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_BC_TheTS_Xuat = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_NX)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).BeginInit();
            this.xtraTabChiTiet.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_CT_PhieuNX)).BeginInit();
            this.xtraTabDanhSachThe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).BeginInit();
            this.splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_TheTS_Nhap)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_TheTS_Xuat)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_BC_NX);
            this.splitContainerControl1.Panel1.Controls.Add(this.panel1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabChiTiet);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1128, 548);
            this.splitContainerControl1.SplitterPosition = 316;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // fg_BC_NX
            // 
            this.fg_BC_NX.AllowEditing = false;
            this.fg_BC_NX.AllowFiltering = true;
            this.fg_BC_NX.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_BC_NX.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_BC_NX.ColumnInfo = resources.GetString("fg_BC_NX.ColumnInfo");
            this.fg_BC_NX.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_BC_NX.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_BC_NX.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_BC_NX.Location = new System.Drawing.Point(4, 63);
            this.fg_BC_NX.Name = "fg_BC_NX";
            this.fg_BC_NX.Rows.Count = 2;
            this.fg_BC_NX.Rows.DefaultSize = 20;
            this.fg_BC_NX.Rows.Fixed = 2;
            this.fg_BC_NX.Rows.MinSize = 18;
            this.fg_BC_NX.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_BC_NX.Size = new System.Drawing.Size(1119, 240);
            this.fg_BC_NX.StyleInfo = resources.GetString("fg_BC_NX.StyleInfo");
            this.fg_BC_NX.TabIndex = 448;
            this.fg_BC_NX.Click += new System.EventHandler(this.fg_BC_NX_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.btnTaiDuLieu);
            this.panel1.Controls.Add(this.dtpDenNgay);
            this.panel1.Controls.Add(this.dtpTuNgay);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1120, 54);
            this.panel1.TabIndex = 393;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(196, 27);
            this.label14.TabIndex = 387;
            this.label14.Text = "Ngày nhập kho";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleLeft;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(198, 24);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(94, 22);
            this.btnTaiDuLieu.TabIndex = 392;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(98, 28);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(98, 20);
            this.dtpDenNgay.TabIndex = 389;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(0, 28);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(98, 20);
            this.dtpTuNgay.TabIndex = 388;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // xtraTabChiTiet
            // 
            this.xtraTabChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabChiTiet.Location = new System.Drawing.Point(0, 0);
            this.xtraTabChiTiet.Name = "xtraTabChiTiet";
            this.xtraTabChiTiet.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabChiTiet.Size = new System.Drawing.Size(1128, 227);
            this.xtraTabChiTiet.TabIndex = 3;
            this.xtraTabChiTiet.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabDanhSachThe});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fg_BC_CT_PhieuNX);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1122, 199);
            this.xtraTabPage1.Text = "1.Báo cáo chi tiết phiếu nhập xuất";
            // 
            // fg_BC_CT_PhieuNX
            // 
            this.fg_BC_CT_PhieuNX.AllowEditing = false;
            this.fg_BC_CT_PhieuNX.AllowFiltering = true;
            this.fg_BC_CT_PhieuNX.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_BC_CT_PhieuNX.ColumnInfo = resources.GetString("fg_BC_CT_PhieuNX.ColumnInfo");
            this.fg_BC_CT_PhieuNX.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_BC_CT_PhieuNX.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_BC_CT_PhieuNX.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_BC_CT_PhieuNX.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_BC_CT_PhieuNX.Location = new System.Drawing.Point(0, 0);
            this.fg_BC_CT_PhieuNX.Name = "fg_BC_CT_PhieuNX";
            this.fg_BC_CT_PhieuNX.Rows.Count = 2;
            this.fg_BC_CT_PhieuNX.Rows.DefaultSize = 20;
            this.fg_BC_CT_PhieuNX.Rows.Fixed = 2;
            this.fg_BC_CT_PhieuNX.Rows.MinSize = 18;
            this.fg_BC_CT_PhieuNX.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_BC_CT_PhieuNX.Size = new System.Drawing.Size(1122, 199);
            this.fg_BC_CT_PhieuNX.StyleInfo = resources.GetString("fg_BC_CT_PhieuNX.StyleInfo");
            this.fg_BC_CT_PhieuNX.TabIndex = 451;
            // 
            // xtraTabDanhSachThe
            // 
            this.xtraTabDanhSachThe.Controls.Add(this.splitContainerControl2);
            this.xtraTabDanhSachThe.Name = "xtraTabDanhSachThe";
            this.xtraTabDanhSachThe.Size = new System.Drawing.Size(1122, 199);
            this.xtraTabDanhSachThe.Text = "2.Báo cáo thẻ tài sản nhập xuất";
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl2.Name = "splitContainerControl2";
            this.splitContainerControl2.Panel1.Controls.Add(this.fg_BC_TheTS_Nhap);
            this.splitContainerControl2.Panel1.Text = "Panel1";
            this.splitContainerControl2.Panel2.Controls.Add(this.fg_BC_TheTS_Xuat);
            this.splitContainerControl2.Panel2.Text = "Panel2";
            this.splitContainerControl2.Size = new System.Drawing.Size(1122, 199);
            this.splitContainerControl2.SplitterPosition = 884;
            this.splitContainerControl2.TabIndex = 0;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // fg_BC_TheTS_Nhap
            // 
            this.fg_BC_TheTS_Nhap.AllowEditing = false;
            this.fg_BC_TheTS_Nhap.AllowFiltering = true;
            this.fg_BC_TheTS_Nhap.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_BC_TheTS_Nhap.ColumnInfo = resources.GetString("fg_BC_TheTS_Nhap.ColumnInfo");
            this.fg_BC_TheTS_Nhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_BC_TheTS_Nhap.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_BC_TheTS_Nhap.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_BC_TheTS_Nhap.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_BC_TheTS_Nhap.Location = new System.Drawing.Point(0, 0);
            this.fg_BC_TheTS_Nhap.Name = "fg_BC_TheTS_Nhap";
            this.fg_BC_TheTS_Nhap.Rows.Count = 2;
            this.fg_BC_TheTS_Nhap.Rows.DefaultSize = 20;
            this.fg_BC_TheTS_Nhap.Rows.Fixed = 2;
            this.fg_BC_TheTS_Nhap.Rows.MinSize = 18;
            this.fg_BC_TheTS_Nhap.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_BC_TheTS_Nhap.Size = new System.Drawing.Size(884, 199);
            this.fg_BC_TheTS_Nhap.StyleInfo = resources.GetString("fg_BC_TheTS_Nhap.StyleInfo");
            this.fg_BC_TheTS_Nhap.TabIndex = 451;
            // 
            // fg_BC_TheTS_Xuat
            // 
            this.fg_BC_TheTS_Xuat.AllowEditing = false;
            this.fg_BC_TheTS_Xuat.AllowFiltering = true;
            this.fg_BC_TheTS_Xuat.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_BC_TheTS_Xuat.ColumnInfo = resources.GetString("fg_BC_TheTS_Xuat.ColumnInfo");
            this.fg_BC_TheTS_Xuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_BC_TheTS_Xuat.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_BC_TheTS_Xuat.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_BC_TheTS_Xuat.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_BC_TheTS_Xuat.Location = new System.Drawing.Point(0, 0);
            this.fg_BC_TheTS_Xuat.Name = "fg_BC_TheTS_Xuat";
            this.fg_BC_TheTS_Xuat.Rows.Count = 2;
            this.fg_BC_TheTS_Xuat.Rows.DefaultSize = 20;
            this.fg_BC_TheTS_Xuat.Rows.Fixed = 2;
            this.fg_BC_TheTS_Xuat.Rows.MinSize = 18;
            this.fg_BC_TheTS_Xuat.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_BC_TheTS_Xuat.Size = new System.Drawing.Size(233, 199);
            this.fg_BC_TheTS_Xuat.StyleInfo = resources.GetString("fg_BC_TheTS_Xuat.StyleInfo");
            this.fg_BC_TheTS_Xuat.TabIndex = 452;
            // 
            // frmBC_NhapXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1128, 548);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBC_NhapXuat";
            this.Text = "frmBC_NhapXuat";
            this.Load += new System.EventHandler(this.frmBC_NhapXuat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_NX)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).EndInit();
            this.xtraTabChiTiet.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_CT_PhieuNX)).EndInit();
            this.xtraTabDanhSachThe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).EndInit();
            this.splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_TheTS_Nhap)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_BC_TheTS_Xuat)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Panel panel1;
        private DevExpress.XtraTab.XtraTabControl xtraTabChiTiet;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabDanhSachThe;
        private VSCM.Base.Controls.ucFlexGrid fg_BC_NX;
        private VSCM.Base.Controls.ucFlexGrid fg_BC_CT_PhieuNX;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private VSCM.Base.Controls.ucFlexGrid fg_BC_TheTS_Nhap;
        private VSCM.Base.Controls.ucFlexGrid fg_BC_TheTS_Xuat;
    }
}