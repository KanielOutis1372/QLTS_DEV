namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    partial class frmNhapKhoMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhapKhoMain));
            this.txtSoPhieuNhap = new VSCM.Base.Controls.ucTextBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbLoaiNhapKho = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbKho = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView4 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnInChiTiet = new DevExpress.XtraEditors.SimpleButton();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.btnXemIn = new DevExpress.XtraEditors.SimpleButton();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.btnTaoMoi = new DevExpress.XtraEditors.SimpleButton();
            this.xtraTabChiTiet = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabDanhSachThe = new DevExpress.XtraTab.XtraTabPage();
            this.fg_TheTS = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoPhieuNhap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiNhapKho.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbKho.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).BeginInit();
            this.xtraTabChiTiet.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).BeginInit();
            this.xtraTabDanhSachThe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSoPhieuNhap
            // 
            this.txtSoPhieuNhap.FieldGroup = "";
            this.txtSoPhieuNhap.FieldName = "";
            this.txtSoPhieuNhap.Location = new System.Drawing.Point(790, 26);
            this.txtSoPhieuNhap.Name = "txtSoPhieuNhap";
            this.txtSoPhieuNhap.Properties.AutoHeight = false;
            this.txtSoPhieuNhap.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoPhieuNhap.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoPhieuNhap.Properties.Name = "fProperties";
            this.txtSoPhieuNhap.Size = new System.Drawing.Size(122, 22);
            this.txtSoPhieuNhap.TabIndex = 369;
            this.txtSoPhieuNhap.Tag = "SoPhieuNhap";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(560, 26);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(98, 21);
            this.dtpDenNgay.TabIndex = 368;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(461, 26);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(98, 21);
            this.dtpTuNgay.TabIndex = 367;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(790, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 22);
            this.label1.TabIndex = 365;
            this.label1.Text = "Số phiếu nhập";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(461, 3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(197, 22);
            this.label14.TabIndex = 366;
            this.label14.Text = "Ngày nhập kho";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.fg.Location = new System.Drawing.Point(4, 53);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1239, 529);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 364;
            this.fg.Click += new System.EventHandler(this.fg_Click);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(265, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(195, 22);
            this.label2.TabIndex = 365;
            this.label2.Text = "Loại nhập kho";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiNhapKho
            // 
            this.cbbLoaiNhapKho.FieldGroup = "";
            this.cbbLoaiNhapKho.FieldName = "";
            this.cbbLoaiNhapKho.Location = new System.Drawing.Point(265, 26);
            this.cbbLoaiNhapKho.Name = "cbbLoaiNhapKho";
            this.cbbLoaiNhapKho.Properties.AutoHeight = false;
            this.cbbLoaiNhapKho.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiNhapKho.Properties.DisplayMember = "TenDanhMuc";
            this.cbbLoaiNhapKho.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiNhapKho.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiNhapKho.Properties.NullText = "";
            this.cbbLoaiNhapKho.Properties.ValueMember = "ID";
            this.cbbLoaiNhapKho.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbLoaiNhapKho.Size = new System.Drawing.Size(195, 22);
            this.cbbLoaiNhapKho.TabIndex = 372;
            this.cbbLoaiNhapKho.EditValueChanged += new System.EventHandler(this.cbbLoaiNhapKho_EditValueChanged);
            // 
            // ucSearchLookupEdit1View
            // 
            this.ucSearchLookupEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.ucSearchLookupEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ucSearchLookupEdit1View.Name = "ucSearchLookupEdit1View";
            this.ucSearchLookupEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.ucSearchLookupEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Loại phiếu nhập";
            this.gridColumn1.FieldName = "TenDanhMuc";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(113, 22);
            this.label3.TabIndex = 380;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(3, 26);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(113, 22);
            this.cbbChiNhanh.TabIndex = 381;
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
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(117, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 22);
            this.label4.TabIndex = 382;
            this.label4.Text = "Kho";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbKho
            // 
            this.cbbKho.FieldGroup = "";
            this.cbbKho.FieldName = "";
            this.cbbKho.Location = new System.Drawing.Point(117, 26);
            this.cbbKho.Margin = new System.Windows.Forms.Padding(4);
            this.cbbKho.Name = "cbbKho";
            this.cbbKho.Properties.AutoHeight = false;
            this.cbbKho.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbKho.Properties.DisplayMember = "TenKho";
            this.cbbKho.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbKho.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbKho.Properties.NullText = "";
            this.cbbKho.Properties.ValueMember = "ID_DMKhoTS";
            this.cbbKho.Properties.View = this.gridView1;
            this.cbbKho.Size = new System.Drawing.Size(147, 22);
            this.cbbKho.TabIndex = 383;
            this.cbbKho.EditValueChanged += new System.EventHandler(this.cbbKho_EditValueChanged);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Tên kho";
            this.gridColumn3.FieldName = "TenKho";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Controls.Add(this.label7);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbTrangThai);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnInChiTiet);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXemIn);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaoMoi);
            this.splitContainerControl1.Panel1.Controls.Add(this.label4);
            this.splitContainerControl1.Panel1.Controls.Add(this.label14);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbKho);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.label3);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbChiNhanh);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpTuNgay);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbLoaiNhapKho);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpDenNgay);
            this.splitContainerControl1.Panel1.Controls.Add(this.txtSoPhieuNhap);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabChiTiet);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1246, 621);
            this.splitContainerControl1.SplitterPosition = 673;
            this.splitContainerControl1.TabIndex = 384;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(659, 3);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(130, 22);
            this.label7.TabIndex = 677;
            this.label7.Text = "Trạng thái";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(659, 26);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.AutoHeight = false;
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TrangThai";
            this.cbbTrangThai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThai.Properties.NullText = "";
            this.cbbTrangThai.Properties.ValueMember = "iddmTrangThai";
            this.cbbTrangThai.Properties.View = this.gridView4;
            this.cbbTrangThai.Size = new System.Drawing.Size(130, 22);
            this.cbbTrangThai.TabIndex = 676;
            // 
            // gridView4
            // 
            this.gridView4.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn5});
            this.gridView4.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView4.Name = "gridView4";
            this.gridView4.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView4.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Trạng thái";
            this.gridColumn5.FieldName = "TrangThai";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            // 
            // btnInChiTiet
            // 
            this.btnInChiTiet.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnInChiTiet.Location = new System.Drawing.Point(1124, 26);
            this.btnInChiTiet.Name = "btnInChiTiet";
            this.btnInChiTiet.Size = new System.Drawing.Size(92, 23);
            this.btnInChiTiet.TabIndex = 675;
            this.btnInChiTiet.Text = "&Chi Tiết";
            this.btnInChiTiet.Visible = false;
            this.btnInChiTiet.Click += new System.EventHandler(this.btnInChiTiet_Click);
            // 
            // ucPheDuyet1
            // 
            this.ucPheDuyet1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ucPheDuyet1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucPheDuyet1.idKho = 0;
            this.ucPheDuyet1.idLoaiPhieuNhap = 0;
            this.ucPheDuyet1.idLoaiPhieuXuat = 0;
            this.ucPheDuyet1.idThongTin = null;
            this.ucPheDuyet1.iID_LoaiToTrinh = 0;
            this.ucPheDuyet1.Location = new System.Drawing.Point(305, 587);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(1078, 28);
            this.ucPheDuyet1.sMaChiNhanh_Lap = null;
            this.ucPheDuyet1.TabIndex = 672;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_KhongDuyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyetXong_Click);
            // 
            // btnXemIn
            // 
            this.btnXemIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnXemIn.Location = new System.Drawing.Point(1018, 26);
            this.btnXemIn.Name = "btnXemIn";
            this.btnXemIn.Size = new System.Drawing.Size(105, 22);
            this.btnXemIn.TabIndex = 671;
            this.btnXemIn.Text = "&In Phiếu";
            this.btnXemIn.Click += new System.EventHandler(this.btnXemIn_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.Location = new System.Drawing.Point(105, 588);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(93, 22);
            this.btnSua.TabIndex = 670;
            this.btnSua.Text = "&Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(200, 588);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 22);
            this.btnXoa.TabIndex = 399;
            this.btnXoa.Text = "&Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleLeft;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(914, 26);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(103, 22);
            this.btnTaiDuLieu.TabIndex = 385;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // btnTaoMoi
            // 
            this.btnTaoMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoMoi.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoMoi.Image")));
            this.btnTaoMoi.Location = new System.Drawing.Point(3, 588);
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(100, 22);
            this.btnTaoMoi.TabIndex = 384;
            this.btnTaoMoi.Text = "Tạo mới";
            this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
            // 
            // xtraTabChiTiet
            // 
            this.xtraTabChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabChiTiet.Location = new System.Drawing.Point(0, 0);
            this.xtraTabChiTiet.Name = "xtraTabChiTiet";
            this.xtraTabChiTiet.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabChiTiet.Size = new System.Drawing.Size(0, 0);
            this.xtraTabChiTiet.TabIndex = 0;
            this.xtraTabChiTiet.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabDanhSachThe});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fg_ChiTiet);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(0, 0);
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
            this.fg_ChiTiet.Size = new System.Drawing.Size(0, 0);
            this.fg_ChiTiet.StyleInfo = resources.GetString("fg_ChiTiet.StyleInfo");
            this.fg_ChiTiet.TabIndex = 0;
            this.fg_ChiTiet.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_ChiTiet_BeforeEdit);
            this.fg_ChiTiet.DoubleClick += new System.EventHandler(this.fg_ChiTiet_DoubleClick);
            // 
            // xtraTabDanhSachThe
            // 
            this.xtraTabDanhSachThe.Controls.Add(this.fg_TheTS);
            this.xtraTabDanhSachThe.Name = "xtraTabDanhSachThe";
            this.xtraTabDanhSachThe.Size = new System.Drawing.Size(0, 0);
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
            this.fg_TheTS.Size = new System.Drawing.Size(0, 0);
            this.fg_TheTS.StyleInfo = resources.GetString("fg_TheTS.StyleInfo");
            this.fg_TheTS.TabIndex = 644;
            this.fg_TheTS.DoubleClick += new System.EventHandler(this.fg_TheTS_DoubleClick);
            // 
            // frmNhapKhoMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1246, 621);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmNhapKhoMain";
            this.Text = "Danh sách phiếu nhập";
            this.Load += new System.EventHandler(this.frmNhapKhoMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtSoPhieuNhap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiNhapKho.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbKho.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabChiTiet)).EndInit();
            this.xtraTabChiTiet.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).EndInit();
            this.xtraTabDanhSachThe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucTextBox txtSoPhieuNhap;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label14;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiNhapKho;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbKho;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraTab.XtraTabControl xtraTabChiTiet;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraEditors.SimpleButton btnTaoMoi;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet;
        private VSCM.Base.Controls.ucButton btnSua;
        private DevExpress.XtraEditors.SimpleButton btnXemIn;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
        private DevExpress.XtraTab.XtraTabPage xtraTabDanhSachThe;
        private DevExpress.XtraEditors.SimpleButton btnInChiTiet;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private VSCM.Base.Controls.ucFlexGrid fg_TheTS;
    }
}