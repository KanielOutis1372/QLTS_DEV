namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    partial class frmListHangVe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListHangVe));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.label14 = new System.Windows.Forms.Label();
            this.dtpTuNgay1 = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSoDon = new VSCM.Base.Controls.ucTextBox();
            this.btnGiamDinh = new VSCM.Base.Controls.ucButton();
            this.btnThemTheoDonHang = new VSCM.Base.Controls.ucButton();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGĐ = new VSCM.Base.Controls.ucButton();
            this.btnXemIn = new VSCM.Base.Controls.ucButton();
            this.btnCapNhat = new VSCM.Base.Controls.ucButton();
            this.btnLoadDL = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.tabChiTiet = new DevExpress.XtraTab.XtraTabPage();
            this.fg_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_GiamDinh = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.tabChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_GiamDinh)).BeginInit();
            this.SuspendLayout();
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
            this.fg.Location = new System.Drawing.Point(0, 60);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1184, 204);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_BeforeEdit);
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            this.fg.Click += new System.EventHandler(this.fg_Click);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(7, 7);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(196, 22);
            this.label14.TabIndex = 360;
            this.label14.Text = "Ngày nhập";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTuNgay1
            // 
            this.dtpTuNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay1.Location = new System.Drawing.Point(7, 32);
            this.dtpTuNgay1.Name = "dtpTuNgay1";
            this.dtpTuNgay1.Size = new System.Drawing.Size(98, 24);
            this.dtpTuNgay1.TabIndex = 361;
            this.dtpTuNgay1.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // dtpDenNgay1
            // 
            this.dtpDenNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay1.Location = new System.Drawing.Point(105, 32);
            this.dtpDenNgay1.Name = "dtpDenNgay1";
            this.dtpDenNgay1.Size = new System.Drawing.Size(98, 24);
            this.dtpDenNgay1.TabIndex = 361;
            this.dtpDenNgay1.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(336, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 22);
            this.label1.TabIndex = 360;
            this.label1.Text = "Số List Nhập";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoDon
            // 
            this.txtSoDon.FieldGroup = "";
            this.txtSoDon.FieldName = "";
            this.txtSoDon.Location = new System.Drawing.Point(336, 30);
            this.txtSoDon.Name = "txtSoDon";
            this.txtSoDon.Properties.AutoHeight = false;
            this.txtSoDon.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoDon.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoDon.Properties.Name = "fProperties";
            this.txtSoDon.Size = new System.Drawing.Size(245, 25);
            this.txtSoDon.TabIndex = 362;
            this.txtSoDon.Tag = "So_ListNhap";
            // 
            // btnGiamDinh
            // 
            this.btnGiamDinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGiamDinh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGiamDinh.Appearance.Options.UseFont = true;
            this.btnGiamDinh.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnGiamDinh.Location = new System.Drawing.Point(3, 293);
            this.btnGiamDinh.Name = "btnGiamDinh";
            this.btnGiamDinh.Size = new System.Drawing.Size(145, 25);
            this.btnGiamDinh.TabIndex = 363;
            this.btnGiamDinh.Text = "Giám định tài sản";
            this.btnGiamDinh.Click += new System.EventHandler(this.btnGiamDinh_Click);
            // 
            // btnThemTheoDonHang
            // 
            this.btnThemTheoDonHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemTheoDonHang.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemTheoDonHang.Appearance.Options.UseFont = true;
            this.btnThemTheoDonHang.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemTheoDonHang.Location = new System.Drawing.Point(4, 275);
            this.btnThemTheoDonHang.Name = "btnThemTheoDonHang";
            this.btnThemTheoDonHang.Size = new System.Drawing.Size(98, 25);
            this.btnThemTheoDonHang.TabIndex = 363;
            this.btnThemTheoDonHang.Text = "Thêm mới";
            this.btnThemTheoDonHang.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(2, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnGĐ);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXemIn);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnCapNhat);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnLoadDL);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnThemTheoDonHang);
            this.splitContainerControl1.Panel1.Controls.Add(this.label3);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbChiNhanh);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Controls.Add(this.label14);
            this.splitContainerControl1.Panel1.Controls.Add(this.txtSoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpTuNgay1);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpDenNgay1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1184, 666);
            this.splitContainerControl1.SplitterPosition = 308;
            this.splitContainerControl1.TabIndex = 364;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // ucPheDuyet1
            // 
            this.ucPheDuyet1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ucPheDuyet1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucPheDuyet1.idKho = 0;
            this.ucPheDuyet1.idLoaiPhieuNhap = 0;
            this.ucPheDuyet1.idLoaiPhieuXuat = 0;
            this.ucPheDuyet1.idThongTin = null;
            this.ucPheDuyet1.Location = new System.Drawing.Point(294, 271);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(1006, 29);
            this.ucPheDuyet1.TabIndex = 673;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(672, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(434, 17);
            this.label2.TabIndex = 672;
            this.label2.Text = "Bấm nút GIÁM ĐỊNH TÀI SẢN để tự động tạo BBGĐ cho List Nhập này";
            this.label2.Visible = false;
            // 
            // btnGĐ
            // 
            this.btnGĐ.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGĐ.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGĐ.Appearance.Options.UseFont = true;
            this.btnGĐ.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnGĐ.Location = new System.Drawing.Point(808, 12);
            this.btnGĐ.Name = "btnGĐ";
            this.btnGĐ.Size = new System.Drawing.Size(145, 26);
            this.btnGĐ.TabIndex = 671;
            this.btnGĐ.Text = "Giám định tài sản";
            this.btnGĐ.Visible = false;
            this.btnGĐ.Click += new System.EventHandler(this.btnGĐ_Click);
            // 
            // btnXemIn
            // 
            this.btnXemIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemIn.Appearance.Options.UseFont = true;
            this.btnXemIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnXemIn.Location = new System.Drawing.Point(696, 30);
            this.btnXemIn.Name = "btnXemIn";
            this.btnXemIn.Size = new System.Drawing.Size(83, 25);
            this.btnXemIn.TabIndex = 670;
            this.btnXemIn.Text = "&Xem In";
            this.btnXemIn.Click += new System.EventHandler(this.btnXemIn_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Appearance.Options.UseFont = true;
            this.btnCapNhat.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhat.Location = new System.Drawing.Point(107, 275);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(97, 25);
            this.btnCapNhat.TabIndex = 669;
            this.btnCapNhat.Text = "&Cập nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnLoadDL
            // 
            this.btnLoadDL.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadDL.Appearance.Options.UseFont = true;
            this.btnLoadDL.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnLoadDL.Location = new System.Drawing.Point(585, 30);
            this.btnLoadDL.Name = "btnLoadDL";
            this.btnLoadDL.Size = new System.Drawing.Size(107, 25);
            this.btnLoadDL.TabIndex = 667;
            this.btnLoadDL.Text = "&Tải dữ liệu";
            this.btnLoadDL.Click += new System.EventHandler(this.btnLoadDL_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(209, 275);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(80, 25);
            this.btnXoa.TabIndex = 666;
            this.btnXoa.Text = "&Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(205, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 22);
            this.label3.TabIndex = 660;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(205, 30);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(129, 25);
            this.cbbChiNhanh.TabIndex = 661;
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
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.tabChiTiet;
            this.xtraTabControl1.Size = new System.Drawing.Size(1184, 353);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabChiTiet,
            this.xtraTabPage2});
            // 
            // tabChiTiet
            // 
            this.tabChiTiet.Controls.Add(this.fg_ChiTiet);
            this.tabChiTiet.Name = "tabChiTiet";
            this.tabChiTiet.Size = new System.Drawing.Size(1178, 321);
            this.tabChiTiet.Text = "1. Chi tiết";
            // 
            // fg_ChiTiet
            // 
            this.fg_ChiTiet.AllowEditing = false;
            this.fg_ChiTiet.AllowFiltering = true;
            this.fg_ChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTiet.ColumnInfo = resources.GetString("fg_ChiTiet.ColumnInfo");
            this.fg_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTiet.Location = new System.Drawing.Point(2, 3);
            this.fg_ChiTiet.Name = "fg_ChiTiet";
            this.fg_ChiTiet.Rows.Count = 1;
            this.fg_ChiTiet.Rows.DefaultSize = 20;
            this.fg_ChiTiet.Rows.MinSize = 18;
            this.fg_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTiet.Size = new System.Drawing.Size(1181, 323);
            this.fg_ChiTiet.StyleInfo = resources.GetString("fg_ChiTiet.StyleInfo");
            this.fg_ChiTiet.TabIndex = 370;
            this.fg_ChiTiet.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_ChiTiet_BeforeEdit);
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fg_GiamDinh);
            this.xtraTabPage2.Controls.Add(this.btnGiamDinh);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1178, 321);
            this.xtraTabPage2.Text = "2. Thực hiện giám định";
            // 
            // fg_GiamDinh
            // 
            this.fg_GiamDinh.AllowEditing = false;
            this.fg_GiamDinh.AllowFiltering = true;
            this.fg_GiamDinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_GiamDinh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_GiamDinh.ColumnInfo = resources.GetString("fg_GiamDinh.ColumnInfo");
            this.fg_GiamDinh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_GiamDinh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_GiamDinh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_GiamDinh.Location = new System.Drawing.Point(-1, 0);
            this.fg_GiamDinh.Name = "fg_GiamDinh";
            this.fg_GiamDinh.Rows.Count = 1;
            this.fg_GiamDinh.Rows.DefaultSize = 20;
            this.fg_GiamDinh.Rows.MinSize = 18;
            this.fg_GiamDinh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_GiamDinh.Size = new System.Drawing.Size(1181, 290);
            this.fg_GiamDinh.StyleInfo = resources.GetString("fg_GiamDinh.StyleInfo");
            this.fg_GiamDinh.TabIndex = 369;
            this.fg_GiamDinh.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_GiamDinh_BeforeEdit);
            this.fg_GiamDinh.DoubleClick += new System.EventHandler(this.fg_GiamDinh_DoubleClick);
            // 
            // frmListHangVe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmListHangVe";
            this.Text = "Danh mục hàng về";
            this.Load += new System.EventHandler(this.frmListHangVe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.tabChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_GiamDinh)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpTuNgay1;
        private System.Windows.Forms.DateTimePicker dtpDenNgay1;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucTextBox txtSoDon;
        private VSCM.Base.Controls.ucButton btnThemTheoDonHang;
        private VSCM.Base.Controls.ucButton btnGiamDinh;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage tabChiTiet;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet;
        private VSCM.Base.Controls.ucFlexGrid fg_GiamDinh;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucButton btnLoadDL;
        private VSCM.Base.Controls.ucButton btnCapNhat;
        private VSCM.Base.Controls.ucButton btnXemIn;
        private VSCM.Base.Controls.ucButton btnGĐ;
        private System.Windows.Forms.Label label2;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
    }
}