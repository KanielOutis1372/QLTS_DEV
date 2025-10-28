namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    partial class frmDonDatHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDonDatHang));
            this.dtpDenNgay1 = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.fgDonDatHang = new VSCM.Base.Controls.ucFlexGrid();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTimKiemSoDon = new VSCM.Base.Controls.ucTextBox();
            this.fgChiTietDat = new VSCM.Base.Controls.ucFlexGrid();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xoá1DòngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbLoaiDonHang = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnTaoDon = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnIn = new VSCM.Base.Controls.ucButton();
            this.btnRefresh = new VSCM.Base.Controls.ucButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.fgDonDatHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimKiemSoDon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgChiTietDat)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpDenNgay1
            // 
            this.dtpDenNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay1.Location = new System.Drawing.Point(101, 25);
            this.dtpDenNgay1.Name = "dtpDenNgay1";
            this.dtpDenNgay1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpDenNgay1.Size = new System.Drawing.Size(97, 20);
            this.dtpDenNgay1.TabIndex = 603;
            this.dtpDenNgay1.ValueChanged += new System.EventHandler(this.dtpDenNgay1_ValueChanged);
            // 
            // dtpTuNgay1
            // 
            this.dtpTuNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay1.Location = new System.Drawing.Point(5, 25);
            this.dtpTuNgay1.Name = "dtpTuNgay1";
            this.dtpTuNgay1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpTuNgay1.Size = new System.Drawing.Size(95, 20);
            this.dtpTuNgay1.TabIndex = 595;
            this.dtpTuNgay1.ValueChanged += new System.EventHandler(this.dtpTuNgay1_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(5, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 22);
            this.label1.TabIndex = 582;
            this.label1.Text = "Ngày đặt hàng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fgDonDatHang
            // 
            this.fgDonDatHang.AllowFiltering = true;
            this.fgDonDatHang.AllowMergingFixed = C1.Win.C1FlexGrid.AllowMergingEnum.Custom;
            this.fgDonDatHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fgDonDatHang.AutoResize = true;
            this.fgDonDatHang.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgDonDatHang.ColumnInfo = resources.GetString("fgDonDatHang.ColumnInfo");
            this.fgDonDatHang.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgDonDatHang.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgDonDatHang.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgDonDatHang.Location = new System.Drawing.Point(2, 3);
            this.fgDonDatHang.Name = "fgDonDatHang";
            this.fgDonDatHang.Rows.Count = 1;
            this.fgDonDatHang.Rows.DefaultSize = 20;
            this.fgDonDatHang.Rows.MinSize = 18;
            this.fgDonDatHang.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgDonDatHang.Size = new System.Drawing.Size(1218, 444);
            this.fgDonDatHang.StyleInfo = resources.GetString("fgDonDatHang.StyleInfo");
            this.fgDonDatHang.TabIndex = 576;
            this.fgDonDatHang.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgDonDatHang_BeforeEdit);
            this.fgDonDatHang.Click += new System.EventHandler(this.fgDonDatHang_Click);
            this.fgDonDatHang.DoubleClick += new System.EventHandler(this.fgDonDatHang_DoubleClick);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(612, 2);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 22);
            this.label9.TabIndex = 610;
            this.label9.Text = "Số đơn";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTimKiemSoDon
            // 
            this.txtTimKiemSoDon.FieldGroup = "";
            this.txtTimKiemSoDon.FieldName = "";
            this.txtTimKiemSoDon.Location = new System.Drawing.Point(612, 25);
            this.txtTimKiemSoDon.Name = "txtTimKiemSoDon";
            this.txtTimKiemSoDon.Properties.AutoHeight = false;
            this.txtTimKiemSoDon.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTimKiemSoDon.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTimKiemSoDon.Properties.Name = "fProperties";
            this.txtTimKiemSoDon.Size = new System.Drawing.Size(116, 22);
            this.txtTimKiemSoDon.TabIndex = 609;
            this.txtTimKiemSoDon.Tag = "So_DonDatHang";
            // 
            // fgChiTietDat
            // 
            this.fgChiTietDat.AllowFiltering = true;
            this.fgChiTietDat.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgChiTietDat.ColumnInfo = resources.GetString("fgChiTietDat.ColumnInfo");
            this.fgChiTietDat.ContextMenuStrip = this.contextMenuStrip1;
            this.fgChiTietDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgChiTietDat.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgChiTietDat.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgChiTietDat.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgChiTietDat.Location = new System.Drawing.Point(3, 16);
            this.fgChiTietDat.Name = "fgChiTietDat";
            this.fgChiTietDat.Rows.Count = 1;
            this.fgChiTietDat.Rows.DefaultSize = 20;
            this.fgChiTietDat.Rows.MinSize = 18;
            this.fgChiTietDat.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgChiTietDat.Size = new System.Drawing.Size(0, 0);
            this.fgChiTietDat.StyleInfo = resources.GetString("fgChiTietDat.StyleInfo");
            this.fgChiTietDat.TabIndex = 630;
            this.fgChiTietDat.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgChiTietDat_BeforeEdit);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xoá1DòngToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(166, 176);
            // 
            // xoá1DòngToolStripMenuItem
            // 
            this.xoá1DòngToolStripMenuItem.Name = "xoá1DòngToolStripMenuItem";
            this.xoá1DòngToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.xoá1DòngToolStripMenuItem.Text = "Xoá 1 dòng";
            this.xoá1DòngToolStripMenuItem.Click += new System.EventHandler(this.xoá1DòngToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(347, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 22);
            this.label2.TabIndex = 633;
            this.label2.Text = "Loại đơn hàng";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiDonHang
            // 
            this.cbbLoaiDonHang.FieldGroup = "";
            this.cbbLoaiDonHang.FieldName = "";
            this.cbbLoaiDonHang.Location = new System.Drawing.Point(347, 25);
            this.cbbLoaiDonHang.Name = "cbbLoaiDonHang";
            this.cbbLoaiDonHang.Properties.AutoHeight = false;
            this.cbbLoaiDonHang.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiDonHang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiDonHang.Properties.DisplayMember = "TenDanhMuc";
            this.cbbLoaiDonHang.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiDonHang.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiDonHang.Properties.NullText = "";
            this.cbbLoaiDonHang.Properties.ValueMember = "ID";
            this.cbbLoaiDonHang.Properties.View = this.gridView2;
            this.cbbLoaiDonHang.Size = new System.Drawing.Size(150, 22);
            this.cbbLoaiDonHang.TabIndex = 640;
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
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(498, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 22);
            this.label7.TabIndex = 670;
            this.label7.Text = "Trạng thái";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(498, 25);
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
            this.cbbTrangThai.TabIndex = 669;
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
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(2, 51);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.fgDonDatHang);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1218, 483);
            this.splitContainerControl1.SplitterPosition = 478;
            this.splitContainerControl1.TabIndex = 671;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = ((System.Drawing.Image)(resources.GetObject("btnSua.Image")));
            this.btnSua.Location = new System.Drawing.Point(100, 452);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(71, 22);
            this.btnSua.TabIndex = 617;
            this.btnSua.Text = "&Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoDon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDon.Appearance.Options.UseFont = true;
            this.btnTaoDon.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoDon.Image")));
            this.btnTaoDon.Location = new System.Drawing.Point(2, 452);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(96, 22);
            this.btnTaoDon.TabIndex = 616;
            this.btnTaoDon.Text = "&Tạo đơn hàng";
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click_1);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
            this.btnXoa.Location = new System.Drawing.Point(173, 452);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(74, 22);
            this.btnXoa.TabIndex = 618;
            this.btnXoa.Text = "&Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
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
            this.ucPheDuyet1.Location = new System.Drawing.Point(251, 451);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(935, 27);
            this.ucPheDuyet1.sMaChiNhanh_Lap = null;
            this.ucPheDuyet1.TabIndex = 641;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_KhongDuyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.fgChiTietDat);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(0, 0);
            this.groupBox1.TabIndex = 642;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đơn hàng chi tiết";
            // 
            // btnIn
            // 
            this.btnIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Appearance.Options.UseFont = true;
            this.btnIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnIn.Location = new System.Drawing.Point(814, 25);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(77, 22);
            this.btnIn.TabIndex = 642;
            this.btnIn.Text = "Xem/In";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Appearance.Options.UseFont = true;
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.Location = new System.Drawing.Point(730, 25);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(82, 22);
            this.btnRefresh.TabIndex = 632;
            this.btnRefresh.Text = "&Tải dữ liệu";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(199, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(147, 22);
            this.label3.TabIndex = 673;
            this.label3.Text = "Chi nhánh lập";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(199, 25);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(147, 22);
            this.cbbChiNhanh.TabIndex = 672;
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
            // frmDonDatHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1225, 536);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbbTrangThai);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.cbbLoaiDonHang);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtTimKiemSoDon);
            this.Controls.Add(this.dtpDenNgay1);
            this.Controls.Add(this.dtpTuNgay1);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.Name = "frmDonDatHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đơn đặt hàng";
            this.Load += new System.EventHandler(this.frmLapDonDatHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fgDonDatHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimKiemSoDon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgChiTietDat)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDenNgay1;
        private System.Windows.Forms.DateTimePicker dtpTuNgay1;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucFlexGrid fgDonDatHang;
        private System.Windows.Forms.Label label9;
        private VSCM.Base.Controls.ucTextBox txtTimKiemSoDon;
        private VSCM.Base.Controls.ucButton btnTaoDon;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucFlexGrid fgChiTietDat;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xoá1DòngToolStripMenuItem;
        private VSCM.Base.Controls.ucButton btnRefresh;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiDonHang;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
        private VSCM.Base.Controls.ucButton btnIn;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;

    }
}