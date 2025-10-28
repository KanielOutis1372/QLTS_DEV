namespace TNG_TaiSan.BangCanDoi.MaHang
{
    partial class frmMaHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMaHang));
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fgMaHang = new VSCM.Base.Controls.ucFlexGrid();
            this.btnSyncOne = new DevExpress.XtraEditors.SimpleButton();
            this.ucSearchLookupEdit1 = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnCoppy = new DevExpress.XtraEditors.SimpleButton();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.btnTaoMoi = new DevExpress.XtraEditors.SimpleButton();
            this.fg_MaHang = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fgMaHangCT = new VSCM.Base.Controls.ucFlexGrid();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.btnTuanNay = new DevExpress.XtraEditors.SimpleButton();
            this.btnTuanSau = new DevExpress.XtraEditors.SimpleButton();
            this.btnTuanTruoc = new DevExpress.XtraEditors.SimpleButton();
            this.btnImport = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbTrangThaiMH = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaHang = new VSCM.Base.Controls.ucTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSyncAll = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgMaHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_MaHang)).BeginInit();
            this.fg_MaHang.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgMaHangCT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThaiMH.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaHang.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(4, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 22);
            this.label3.TabIndex = 382;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(4, 28);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(102, 25);
            this.cbbChiNhanh.TabIndex = 383;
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
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(239, 33);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(84, 20);
            this.btnTaiDuLieu.TabIndex = 679;
            this.btnTaiDuLieu.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(4, 54);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.fgMaHang);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSyncOne);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucSearchLookupEdit1);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnCoppy);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaoMoi);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.fg_MaHang);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1494, 699);
            this.splitContainerControl1.SplitterPosition = 519;
            this.splitContainerControl1.TabIndex = 680;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // fgMaHang
            // 
            this.fgMaHang.AllowEditing = false;
            this.fgMaHang.AllowFiltering = true;
            this.fgMaHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fgMaHang.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgMaHang.ColumnInfo = resources.GetString("fgMaHang.ColumnInfo");
            this.fgMaHang.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgMaHang.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgMaHang.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgMaHang.Location = new System.Drawing.Point(1, 4);
            this.fgMaHang.Margin = new System.Windows.Forms.Padding(2);
            this.fgMaHang.Name = "fgMaHang";
            this.fgMaHang.Rows.Count = 1;
            this.fgMaHang.Rows.DefaultSize = 20;
            this.fgMaHang.Rows.MinSize = 18;
            this.fgMaHang.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgMaHang.Size = new System.Drawing.Size(1488, 484);
            this.fgMaHang.StyleInfo = resources.GetString("fgMaHang.StyleInfo");
            this.fgMaHang.TabIndex = 365;
            this.fgMaHang.Tag = "MaHang";
            this.fgMaHang.Click += new System.EventHandler(this.fgMaHang_Click);
            // 
            // btnSyncOne
            // 
            this.btnSyncOne.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSyncOne.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnSyncOne.Location = new System.Drawing.Point(414, 492);
            this.btnSyncOne.Margin = new System.Windows.Forms.Padding(2);
            this.btnSyncOne.Name = "btnSyncOne";
            this.btnSyncOne.Size = new System.Drawing.Size(149, 22);
            this.btnSyncOne.TabIndex = 729;
            this.btnSyncOne.Text = "Đồng bộ lại 1 mã từ ERP";
            this.btnSyncOne.Visible = false;
            this.btnSyncOne.Click += new System.EventHandler(this.btnSyncOne_Click);
            // 
            // ucSearchLookupEdit1
            // 
            this.ucSearchLookupEdit1.FieldGroup = "";
            this.ucSearchLookupEdit1.FieldName = "";
            this.ucSearchLookupEdit1.Location = new System.Drawing.Point(49, -49);
            this.ucSearchLookupEdit1.Name = "ucSearchLookupEdit1";
            this.ucSearchLookupEdit1.Properties.AutoHeight = false;
            this.ucSearchLookupEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ucSearchLookupEdit1.Properties.DisplayMember = "TenChiNhanh";
            this.ucSearchLookupEdit1.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.ucSearchLookupEdit1.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ucSearchLookupEdit1.Properties.NullText = "";
            this.ucSearchLookupEdit1.Properties.ValueMember = "MaChiNhanh";
            this.ucSearchLookupEdit1.Properties.View = this.gridView1;
            this.ucSearchLookupEdit1.Size = new System.Drawing.Size(102, 25);
            this.ucSearchLookupEdit1.TabIndex = 725;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Chi nhánh";
            this.gridColumn1.FieldName = "TenChiNhanh";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // btnCoppy
            // 
            this.btnCoppy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCoppy.Image = global::TNG_TaiSan.Properties.Resources.ico_Copy;
            this.btnCoppy.Location = new System.Drawing.Point(140, 492);
            this.btnCoppy.Margin = new System.Windows.Forms.Padding(2);
            this.btnCoppy.Name = "btnCoppy";
            this.btnCoppy.Size = new System.Drawing.Size(110, 22);
            this.btnCoppy.TabIndex = 671;
            this.btnCoppy.Text = "Coppy mã hàng";
            this.btnCoppy.Click += new System.EventHandler(this.btnCoppy_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.Location = new System.Drawing.Point(254, 492);
            this.btnSua.Margin = new System.Windows.Forms.Padding(2);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(78, 22);
            this.btnSua.TabIndex = 670;
            this.btnSua.Text = "&Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(335, 492);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 22);
            this.btnXoa.TabIndex = 399;
            this.btnXoa.Text = "&Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTaoMoi
            // 
            this.btnTaoMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoMoi.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoMoi.Image")));
            this.btnTaoMoi.Location = new System.Drawing.Point(1, 492);
            this.btnTaoMoi.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(135, 22);
            this.btnTaoMoi.TabIndex = 384;
            this.btnTaoMoi.Text = "Thêm mới mã hàng";
            this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
            // 
            // fg_MaHang
            // 
            this.fg_MaHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_MaHang.Location = new System.Drawing.Point(0, 0);
            this.fg_MaHang.Margin = new System.Windows.Forms.Padding(2);
            this.fg_MaHang.Name = "fg_MaHang";
            this.fg_MaHang.SelectedTabPage = this.xtraTabPage2;
            this.fg_MaHang.Size = new System.Drawing.Size(1494, 175);
            this.fg_MaHang.TabIndex = 2;
            this.fg_MaHang.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage2});
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fgMaHangCT);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1488, 147);
            this.xtraTabPage2.Text = "1. Chi tiết mã hàng";
            // 
            // fgMaHangCT
            // 
            this.fgMaHangCT.AllowEditing = false;
            this.fgMaHangCT.AllowFiltering = true;
            this.fgMaHangCT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgMaHangCT.ColumnInfo = resources.GetString("fgMaHangCT.ColumnInfo");
            this.fgMaHangCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgMaHangCT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgMaHangCT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgMaHangCT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgMaHangCT.Location = new System.Drawing.Point(0, 0);
            this.fgMaHangCT.Margin = new System.Windows.Forms.Padding(2);
            this.fgMaHangCT.Name = "fgMaHangCT";
            this.fgMaHangCT.Rows.Count = 1;
            this.fgMaHangCT.Rows.DefaultSize = 20;
            this.fgMaHangCT.Rows.MinSize = 18;
            this.fgMaHangCT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgMaHangCT.Size = new System.Drawing.Size(1488, 147);
            this.fgMaHangCT.StyleInfo = resources.GetString("fgMaHangCT.StyleInfo");
            this.fgMaHangCT.TabIndex = 0;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(769, 30);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(100, 20);
            this.dtpDenNgay.TabIndex = 686;
            this.dtpDenNgay.Visible = false;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(667, 30);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(100, 20);
            this.dtpTuNgay.TabIndex = 685;
            this.dtpTuNgay.Visible = false;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(667, 5);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(202, 22);
            this.label14.TabIndex = 684;
            this.label14.Text = "Ngày bắt đầu -> kết thúc";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label14.Visible = false;
            // 
            // btnTuanNay
            // 
            this.btnTuanNay.Location = new System.Drawing.Point(874, 31);
            this.btnTuanNay.Margin = new System.Windows.Forms.Padding(2);
            this.btnTuanNay.Name = "btnTuanNay";
            this.btnTuanNay.Size = new System.Drawing.Size(86, 22);
            this.btnTuanNay.TabIndex = 720;
            this.btnTuanNay.Text = "Tuần này";
            this.btnTuanNay.Visible = false;
            this.btnTuanNay.Click += new System.EventHandler(this.btnTuanNay_Click);
            // 
            // btnTuanSau
            // 
            this.btnTuanSau.Image = global::TNG_TaiSan.Properties.Resources.ico_Forward;
            this.btnTuanSau.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.btnTuanSau.Location = new System.Drawing.Point(874, 28);
            this.btnTuanSau.Margin = new System.Windows.Forms.Padding(2);
            this.btnTuanSau.Name = "btnTuanSau";
            this.btnTuanSau.Size = new System.Drawing.Size(86, 22);
            this.btnTuanSau.TabIndex = 721;
            this.btnTuanSau.Text = "Tuần sau";
            this.btnTuanSau.Visible = false;
            this.btnTuanSau.Click += new System.EventHandler(this.btnTuanSau_Click);
            // 
            // btnTuanTruoc
            // 
            this.btnTuanTruoc.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnTuanTruoc.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleLeft;
            this.btnTuanTruoc.Location = new System.Drawing.Point(874, 28);
            this.btnTuanTruoc.Margin = new System.Windows.Forms.Padding(2);
            this.btnTuanTruoc.Name = "btnTuanTruoc";
            this.btnTuanTruoc.Size = new System.Drawing.Size(86, 22);
            this.btnTuanTruoc.TabIndex = 722;
            this.btnTuanTruoc.Text = "Tuần trước";
            this.btnTuanTruoc.Visible = false;
            this.btnTuanTruoc.Click += new System.EventHandler(this.btnTuanTruoc_Click);
            // 
            // btnImport
            // 
            this.btnImport.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImport.Appearance.Options.UseFont = true;
            this.btnImport.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnImport.Location = new System.Drawing.Point(874, 5);
            this.btnImport.Margin = new System.Windows.Forms.Padding(2);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(71, 22);
            this.btnImport.TabIndex = 723;
            this.btnImport.Text = "Import";
            this.btnImport.Visible = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(667, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 22);
            this.label1.TabIndex = 724;
            this.label1.Text = "Trạng thái";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Visible = false;
            // 
            // cbbTrangThaiMH
            // 
            this.cbbTrangThaiMH.FieldGroup = "";
            this.cbbTrangThaiMH.FieldName = "";
            this.cbbTrangThaiMH.Location = new System.Drawing.Point(667, 28);
            this.cbbTrangThaiMH.Name = "cbbTrangThaiMH";
            this.cbbTrangThaiMH.Properties.AutoHeight = false;
            this.cbbTrangThaiMH.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThaiMH.Properties.DisplayMember = "TenDanhMuc";
            this.cbbTrangThaiMH.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThaiMH.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThaiMH.Properties.NullText = "";
            this.cbbTrangThaiMH.Properties.ValueMember = "ID";
            this.cbbTrangThaiMH.Properties.View = this.gridView2;
            this.cbbTrangThaiMH.Size = new System.Drawing.Size(102, 25);
            this.cbbTrangThaiMH.TabIndex = 725;
            this.cbbTrangThaiMH.Visible = false;
            this.cbbTrangThaiMH.EditValueChanged += new System.EventHandler(this.cbbTrangThaiMH_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Trạng thái";
            this.gridColumn3.FieldName = "TenDanhMuc";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(966, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(522, 44);
            this.groupBox1.TabIndex = 726;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chú thích: Trạng thái mã hàng";
            // 
            // textBox3
            // 
            this.textBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox3.BackColor = System.Drawing.Color.Silver;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Location = new System.Drawing.Point(353, 18);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(73, 20);
            this.textBox3.TabIndex = 693;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(432, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 15);
            this.label5.TabIndex = 692;
            this.label5.Text = "Kết thúc";
            // 
            // textBox2
            // 
            this.textBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox2.BackColor = System.Drawing.Color.Green;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Location = new System.Drawing.Point(185, 18);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(73, 20);
            this.textBox2.TabIndex = 691;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(264, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 690;
            this.label2.Text = "Đang vào";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox1.BackColor = System.Drawing.Color.Yellow;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Location = new System.Drawing.Point(10, 18);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(73, 20);
            this.textBox1.TabIndex = 689;
            this.textBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(89, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 15);
            this.label4.TabIndex = 688;
            this.label4.Text = "Chưa vào";
            // 
            // txtMaHang
            // 
            this.txtMaHang.FieldGroup = "";
            this.txtMaHang.FieldName = "";
            this.txtMaHang.Location = new System.Drawing.Point(107, 28);
            this.txtMaHang.Name = "txtMaHang";
            this.txtMaHang.Properties.AutoHeight = false;
            this.txtMaHang.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtMaHang.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtMaHang.Properties.Name = "fProperties";
            this.txtMaHang.Size = new System.Drawing.Size(128, 25);
            this.txtMaHang.TabIndex = 728;
            this.txtMaHang.Tag = "MaHang";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(107, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 22);
            this.label6.TabIndex = 727;
            this.label6.Text = "Mã hàng";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSyncAll
            // 
            this.btnSyncAll.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnSyncAll.Location = new System.Drawing.Point(327, 33);
            this.btnSyncAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnSyncAll.Name = "btnSyncAll";
            this.btnSyncAll.Size = new System.Drawing.Size(170, 20);
            this.btnSyncAll.TabIndex = 730;
            this.btnSyncAll.Text = "Đồng bộ lại tất cả mã từ ERP";
            this.btnSyncAll.Visible = false;
            this.btnSyncAll.Click += new System.EventHandler(this.btnSyncAll_Click);
            // 
            // frmMaHang
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.WhiteSpace;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1500, 763);
            this.Controls.Add(this.btnSyncAll);
            this.Controls.Add(this.txtMaHang);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbbTrangThaiMH);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnTuanTruoc);
            this.Controls.Add(this.btnTuanSau);
            this.Controls.Add(this.btnTuanNay);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbChiNhanh);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmMaHang";
            this.ShowIcon = false;
            this.Text = "Khai báo mã hàng";
            this.Load += new System.EventHandler(this.frmMaHangKeHoach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgMaHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_MaHang)).EndInit();
            this.fg_MaHang.ResumeLayout(false);
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgMaHangCT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThaiMH.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaHang.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnXoa;
        private DevExpress.XtraEditors.SimpleButton btnTaoMoi;
        private DevExpress.XtraEditors.SimpleButton btnCoppy;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label14;
        private DevExpress.XtraEditors.SimpleButton btnTuanNay;
        private DevExpress.XtraEditors.SimpleButton btnTuanSau;
        private DevExpress.XtraEditors.SimpleButton btnTuanTruoc;
        private VSCM.Base.Controls.ucFlexGrid fgMaHang;
        private VSCM.Base.Controls.ucButton btnImport;
        private DevExpress.XtraTab.XtraTabControl fg_MaHang;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fgMaHangCT;
        private VSCM.Base.Controls.ucSearchLookupEdit ucSearchLookupEdit1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThaiMH;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucTextBox txtMaHang;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.SimpleButton btnSyncOne;
        private DevExpress.XtraEditors.SimpleButton btnSyncAll;
    }
}