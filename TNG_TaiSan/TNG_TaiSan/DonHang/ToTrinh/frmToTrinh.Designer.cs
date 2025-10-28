namespace TNG_TaiSan.DonHang.ToTrinh
{
    partial class frmToTrinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmToTrinh));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fg_ToTrinh = new VSCM.Base.Controls.ucFlexGrid();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.btnThem = new VSCM.Base.Controls.ucButton();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.ucThietBi = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.pnLoc = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnIn = new DevExpress.XtraEditors.SimpleButton();
            this.cbbLoaiDonHang = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtSoToTrinh = new VSCM.Base.Controls.ucTextBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.txtKyHieu = new VSCM.Base.Controls.ucTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTenChungLoai = new VSCM.Base.Controls.ucTextBox();
            this.fg_ChiTiet_TT = new VSCM.Base.Controls.ucFlexGrid();
            this.label6 = new System.Windows.Forms.Label();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_DonDatHang = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ToTrinh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.pnLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoToTrinh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet_TT)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonDatHang)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_ToTrinh);
            this.splitContainerControl1.Panel1.Controls.Add(this.panelControl1);
            this.splitContainerControl1.Panel1.Controls.Add(this.pnLoc);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1261, 531);
            this.splitContainerControl1.SplitterPosition = 526;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // fg_ToTrinh
            // 
            this.fg_ToTrinh.AllowFiltering = true;
            this.fg_ToTrinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ToTrinh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ToTrinh.ColumnInfo = resources.GetString("fg_ToTrinh.ColumnInfo");
            this.fg_ToTrinh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ToTrinh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ToTrinh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ToTrinh.Location = new System.Drawing.Point(4, 58);
            this.fg_ToTrinh.Name = "fg_ToTrinh";
            this.fg_ToTrinh.Rows.Count = 1;
            this.fg_ToTrinh.Rows.DefaultSize = 20;
            this.fg_ToTrinh.Rows.MinSize = 18;
            this.fg_ToTrinh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ToTrinh.Size = new System.Drawing.Size(1257, 424);
            this.fg_ToTrinh.StyleInfo = resources.GetString("fg_ToTrinh.StyleInfo");
            this.fg_ToTrinh.TabIndex = 443;
            this.fg_ToTrinh.Click += new System.EventHandler(this.fg_ToTrinh_Click);
            this.fg_ToTrinh.DoubleClick += new System.EventHandler(this.fg_ToTrinh_DoubleClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.btnThem);
            this.panelControl1.Controls.Add(this.btnSua);
            this.panelControl1.Controls.Add(this.btnXoa);
            this.panelControl1.Controls.Add(this.ucThietBi);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelControl1.Location = new System.Drawing.Point(0, 489);
            this.panelControl1.Margin = new System.Windows.Forms.Padding(2);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1261, 37);
            this.panelControl1.TabIndex = 444;
            // 
            // btnThem
            // 
            this.btnThem.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Appearance.Options.UseFont = true;
            this.btnThem.Image = ((System.Drawing.Image)(resources.GetObject("btnThem.Image")));
            this.btnThem.Location = new System.Drawing.Point(4, 8);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(80, 22);
            this.btnThem.TabIndex = 443;
            this.btnThem.Text = "&Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
            this.btnSua.Location = new System.Drawing.Point(86, 8);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(76, 22);
            this.btnSua.TabIndex = 440;
            this.btnSua.Text = "&Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
            this.btnXoa.Location = new System.Drawing.Point(164, 8);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(67, 22);
            this.btnXoa.TabIndex = 441;
            this.btnXoa.Text = "&Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // ucThietBi
            // 
            this.ucThietBi.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucThietBi.idKho = 0;
            this.ucThietBi.idLoaiPhieuNhap = 0;
            this.ucThietBi.idLoaiPhieuXuat = 0;
            this.ucThietBi.idThongTin = null;
            this.ucThietBi.iID_LoaiToTrinh = 0;
            this.ucThietBi.Location = new System.Drawing.Point(237, 6);
            this.ucThietBi.maChiNhanh = null;
            this.ucThietBi.Margin = new System.Windows.Forms.Padding(2);
            this.ucThietBi.Name = "ucThietBi";
            this.ucThietBi.Size = new System.Drawing.Size(1061, 25);
            this.ucThietBi.TabIndex = 445;
            this.ucThietBi.tenBangThongTin = null;
            this.ucThietBi.PheDuyet_Duyet_Click += new System.EventHandler(this.ucThietBi_PheDuyet_Duyet_Click);
            this.ucThietBi.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucThietBi_PheDuyet_KhongDuyet_Click);
            this.ucThietBi.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucThietBi_PheDuyet_DuyetXong_Click);
            this.ucThietBi.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucThietBi_PheDuyet_HuyDuyet_Click);
            this.ucThietBi.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucThietBi_PheDuyet_TrinhDuyet_Click);
            this.ucThietBi.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucThietBi_PheDuyet_HuyTrinh_Click);
            // 
            // pnLoc
            // 
            this.pnLoc.Controls.Add(this.label7);
            this.pnLoc.Controls.Add(this.cbbTrangThai);
            this.pnLoc.Controls.Add(this.btnIn);
            this.pnLoc.Controls.Add(this.cbbLoaiDonHang);
            this.pnLoc.Controls.Add(this.label3);
            this.pnLoc.Controls.Add(this.btnTaiDuLieu);
            this.pnLoc.Controls.Add(this.label2);
            this.pnLoc.Controls.Add(this.cbbChiNhanh);
            this.pnLoc.Controls.Add(this.txtSoToTrinh);
            this.pnLoc.Controls.Add(this.dtpDenNgay);
            this.pnLoc.Controls.Add(this.dtpTuNgay);
            this.pnLoc.Controls.Add(this.label1);
            this.pnLoc.Controls.Add(this.label14);
            this.pnLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnLoc.Location = new System.Drawing.Point(0, 0);
            this.pnLoc.Name = "pnLoc";
            this.pnLoc.Size = new System.Drawing.Size(1261, 52);
            this.pnLoc.TabIndex = 441;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(445, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 22);
            this.label7.TabIndex = 668;
            this.label7.Text = "Trạng thái";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(445, 25);
            this.cbbTrangThai.Margin = new System.Windows.Forms.Padding(2);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.AutoHeight = false;
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TrangThai";
            this.cbbTrangThai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThai.Properties.NullText = "";
            this.cbbTrangThai.Properties.ValueMember = "iddmTrangThai";
            this.cbbTrangThai.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbTrangThai.Size = new System.Drawing.Size(113, 22);
            this.cbbTrangThai.TabIndex = 667;
            // 
            // ucSearchLookupEdit1View
            // 
            this.ucSearchLookupEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn4});
            this.ucSearchLookupEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ucSearchLookupEdit1View.Name = "ucSearchLookupEdit1View";
            this.ucSearchLookupEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.ucSearchLookupEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Trạng thái";
            this.gridColumn4.FieldName = "TrangThai";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 0;
            // 
            // btnIn
            // 
            this.btnIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print1;
            this.btnIn.Location = new System.Drawing.Point(766, 24);
            this.btnIn.Margin = new System.Windows.Forms.Padding(2);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(76, 22);
            this.btnIn.TabIndex = 664;
            this.btnIn.Text = "Xem/In";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // cbbLoaiDonHang
            // 
            this.cbbLoaiDonHang.FieldGroup = "";
            this.cbbLoaiDonHang.FieldName = "";
            this.cbbLoaiDonHang.Location = new System.Drawing.Point(117, 25);
            this.cbbLoaiDonHang.Name = "cbbLoaiDonHang";
            this.cbbLoaiDonHang.Properties.AutoHeight = false;
            this.cbbLoaiDonHang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiDonHang.Properties.DisplayMember = "TenDanhMuc";
            this.cbbLoaiDonHang.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiDonHang.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiDonHang.Properties.NullText = "";
            this.cbbLoaiDonHang.Properties.ValueMember = "ID";
            this.cbbLoaiDonHang.Properties.View = this.gridView2;
            this.cbbLoaiDonHang.Size = new System.Drawing.Size(164, 22);
            this.cbbLoaiDonHang.TabIndex = 663;
            this.cbbLoaiDonHang.EditValueChanged += new System.EventHandler(this.cbbLoaiDonHang_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Loại đơn hàng";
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
            this.label3.Location = new System.Drawing.Point(117, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 22);
            this.label3.TabIndex = 662;
            this.label3.Text = "Loại đơn hàng";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(688, 24);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(76, 22);
            this.btnTaiDuLieu.TabIndex = 661;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 22);
            this.label2.TabIndex = 606;
            this.label2.Text = "Chi nhánh";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(3, 25);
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
            this.cbbChiNhanh.TabIndex = 605;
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
            // txtSoToTrinh
            // 
            this.txtSoToTrinh.FieldGroup = "";
            this.txtSoToTrinh.FieldName = "";
            this.txtSoToTrinh.Location = new System.Drawing.Point(559, 25);
            this.txtSoToTrinh.Name = "txtSoToTrinh";
            this.txtSoToTrinh.Properties.AutoHeight = false;
            this.txtSoToTrinh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoToTrinh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoToTrinh.Properties.Name = "fProperties";
            this.txtSoToTrinh.Size = new System.Drawing.Size(126, 22);
            this.txtSoToTrinh.TabIndex = 604;
            this.txtSoToTrinh.Tag = "SoToTrinh";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(364, 26);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpDenNgay.TabIndex = 603;
            this.dtpDenNgay.Tag = "0";
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(283, 26);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpTuNgay.TabIndex = 602;
            this.dtpTuNgay.Tag = "0";
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(559, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 22);
            this.label1.TabIndex = 600;
            this.label1.Text = "Số tờ trình";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(282, 2);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(162, 22);
            this.label14.TabIndex = 601;
            this.label14.Text = "Ngày trình";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(0, 0);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.txtKyHieu);
            this.xtraTabPage1.Controls.Add(this.label5);
            this.xtraTabPage1.Controls.Add(this.txtTenChungLoai);
            this.xtraTabPage1.Controls.Add(this.fg_ChiTiet_TT);
            this.xtraTabPage1.Controls.Add(this.label6);
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(0, 0);
            this.xtraTabPage1.Text = "1. Chi tiết tờ trình";
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.FieldGroup = "";
            this.txtKyHieu.FieldName = "";
            this.txtKyHieu.Location = new System.Drawing.Point(130, 25);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Properties.AutoHeight = false;
            this.txtKyHieu.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtKyHieu.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtKyHieu.Properties.Name = "fProperties";
            this.txtKyHieu.Size = new System.Drawing.Size(128, 22);
            this.txtKyHieu.TabIndex = 615;
            this.txtKyHieu.Tag = "KyHieu";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(130, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 22);
            this.label5.TabIndex = 614;
            this.label5.Text = "Ký hiệu";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenChungLoai
            // 
            this.txtTenChungLoai.FieldGroup = "";
            this.txtTenChungLoai.FieldName = "";
            this.txtTenChungLoai.Location = new System.Drawing.Point(1, 25);
            this.txtTenChungLoai.Name = "txtTenChungLoai";
            this.txtTenChungLoai.Properties.AutoHeight = false;
            this.txtTenChungLoai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenChungLoai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenChungLoai.Properties.Name = "fProperties";
            this.txtTenChungLoai.Size = new System.Drawing.Size(128, 22);
            this.txtTenChungLoai.TabIndex = 613;
            this.txtTenChungLoai.Tag = "TenTaiSan";
            // 
            // fg_ChiTiet_TT
            // 
            this.fg_ChiTiet_TT.AllowEditing = false;
            this.fg_ChiTiet_TT.AllowFiltering = true;
            this.fg_ChiTiet_TT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ChiTiet_TT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTiet_TT.ColumnInfo = resources.GetString("fg_ChiTiet_TT.ColumnInfo");
            this.fg_ChiTiet_TT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTiet_TT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTiet_TT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTiet_TT.Location = new System.Drawing.Point(3, 53);
            this.fg_ChiTiet_TT.Name = "fg_ChiTiet_TT";
            this.fg_ChiTiet_TT.Rows.Count = 1;
            this.fg_ChiTiet_TT.Rows.DefaultSize = 20;
            this.fg_ChiTiet_TT.Rows.MinSize = 18;
            this.fg_ChiTiet_TT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTiet_TT.Size = new System.Drawing.Size(1249, 172);
            this.fg_ChiTiet_TT.StyleInfo = resources.GetString("fg_ChiTiet_TT.StyleInfo");
            this.fg_ChiTiet_TT.TabIndex = 444;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(1, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 22);
            this.label6.TabIndex = 612;
            this.label6.Text = "Chủng loại";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fg_DonDatHang);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(0, 0);
            this.xtraTabPage2.Text = "2. Đơn hàng đã đặt";
            // 
            // fg_DonDatHang
            // 
            this.fg_DonDatHang.AllowEditing = false;
            this.fg_DonDatHang.AllowFiltering = true;
            this.fg_DonDatHang.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DonDatHang.ColumnInfo = resources.GetString("fg_DonDatHang.ColumnInfo");
            this.fg_DonDatHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DonDatHang.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DonDatHang.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DonDatHang.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DonDatHang.Location = new System.Drawing.Point(0, 0);
            this.fg_DonDatHang.Name = "fg_DonDatHang";
            this.fg_DonDatHang.Rows.Count = 1;
            this.fg_DonDatHang.Rows.DefaultSize = 20;
            this.fg_DonDatHang.Rows.MinSize = 18;
            this.fg_DonDatHang.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DonDatHang.Size = new System.Drawing.Size(0, 0);
            this.fg_DonDatHang.StyleInfo = resources.GetString("fg_DonDatHang.StyleInfo");
            this.fg_DonDatHang.TabIndex = 0;
            // 
            // frmToTrinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1261, 531);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmToTrinh";
            this.Text = "Tờ trình mua tài sản";
            this.Load += new System.EventHandler(this.frmToTrinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ToTrinh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.pnLoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoToTrinh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet_TT)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonDatHang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.Panel pnLoc;
        private VSCM.Base.Controls.ucTextBox txtSoToTrinh;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label14;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private VSCM.Base.Controls.ucFlexGrid fg_ToTrinh;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet_TT;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private VSCM.Base.Controls.ucButton btnThem;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnXoa;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_DonDatHang;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiDonHang;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.SimpleButton btnIn;
        private VSCM.Base.Controls.ucTextBox txtKyHieu;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucTextBox txtTenChungLoai;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private PheDuyet.ucPheDuyet ucThietBi;
    }
}