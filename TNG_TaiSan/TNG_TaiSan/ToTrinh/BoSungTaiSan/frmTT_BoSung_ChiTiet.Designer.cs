namespace TNG_TaiSan.ToTrinh.BoSungTaiSan
{
    partial class frmTT_BoSung_ChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTT_BoSung_ChiTiet));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.pnChiTiet = new System.Windows.Forms.Panel();
            this.btnXoaFile = new VSCM.Base.Controls.ucButton();
            this.btnChonFile = new VSCM.Base.Controls.ucButton();
            this.txtSoToTrinh = new System.Windows.Forms.TextBox();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.cbbDonViDen = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbDonViDi = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbChiNhanhDen = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbChiNhanhDi = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnBoSung = new VSCM.Base.Controls.ucButton();
            this.ucLabel5 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel3 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel9 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel6 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel4 = new VSCM.Base.Controls.ucLabel();
            this.cbbLoai = new System.Windows.Forms.ComboBox();
            this.ucLabel2 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel8 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel7 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.txtFileDanhGia = new VSCM.Base.Controls.ucTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.pnChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViDen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViDi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhDen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhDi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFileDanhGia.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // fg
            // 
            this.fg.AllowFiltering = true;
            this.fg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg.ColumnInfo = resources.GetString("fg.ColumnInfo");
            this.fg.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg.Location = new System.Drawing.Point(2, 60);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1179, 241);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_KeyUp);
            // 
            // pnChiTiet
            // 
            this.pnChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnChiTiet.Controls.Add(this.btnXoaFile);
            this.pnChiTiet.Controls.Add(this.btnChonFile);
            this.pnChiTiet.Controls.Add(this.txtSoToTrinh);
            this.pnChiTiet.Controls.Add(this.dtpNgay);
            this.pnChiTiet.Controls.Add(this.txtNoiDung);
            this.pnChiTiet.Controls.Add(this.cbbDonViDen);
            this.pnChiTiet.Controls.Add(this.cbbDonViDi);
            this.pnChiTiet.Controls.Add(this.cbbChiNhanhDen);
            this.pnChiTiet.Controls.Add(this.cbbChiNhanhDi);
            this.pnChiTiet.Controls.Add(this.btnBoSung);
            this.pnChiTiet.Controls.Add(this.ucLabel5);
            this.pnChiTiet.Controls.Add(this.ucLabel3);
            this.pnChiTiet.Controls.Add(this.ucLabel9);
            this.pnChiTiet.Controls.Add(this.ucLabel6);
            this.pnChiTiet.Controls.Add(this.ucLabel4);
            this.pnChiTiet.Controls.Add(this.cbbLoai);
            this.pnChiTiet.Controls.Add(this.ucLabel2);
            this.pnChiTiet.Controls.Add(this.ucLabel8);
            this.pnChiTiet.Controls.Add(this.ucLabel7);
            this.pnChiTiet.Controls.Add(this.ucLabel1);
            this.pnChiTiet.Location = new System.Drawing.Point(2, 1);
            this.pnChiTiet.Name = "pnChiTiet";
            this.pnChiTiet.Size = new System.Drawing.Size(1179, 55);
            this.pnChiTiet.TabIndex = 430;
            // 
            // btnXoaFile
            // 
            this.btnXoaFile.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaFile.Appearance.Options.UseFont = true;
            this.btnXoaFile.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoaFile.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btnXoaFile.Location = new System.Drawing.Point(1137, 27);
            this.btnXoaFile.Name = "btnXoaFile";
            this.btnXoaFile.Size = new System.Drawing.Size(31, 25);
            this.btnXoaFile.TabIndex = 449;
            this.btnXoaFile.Click += new System.EventHandler(this.btnXoaFile_Click);
            // 
            // btnChonFile
            // 
            this.btnChonFile.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonFile.Appearance.Options.UseFont = true;
            this.btnChonFile.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnChonFile.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btnChonFile.Location = new System.Drawing.Point(1101, 27);
            this.btnChonFile.Name = "btnChonFile";
            this.btnChonFile.Size = new System.Drawing.Size(31, 25);
            this.btnChonFile.TabIndex = 449;
            this.btnChonFile.Click += new System.EventHandler(this.btnChonFile_Click);
            // 
            // txtSoToTrinh
            // 
            this.txtSoToTrinh.Location = new System.Drawing.Point(258, 31);
            this.txtSoToTrinh.Name = "txtSoToTrinh";
            this.txtSoToTrinh.Size = new System.Drawing.Size(117, 20);
            this.txtSoToTrinh.TabIndex = 447;
            // 
            // dtpNgay
            // 
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.Location = new System.Drawing.Point(259, 5);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(116, 20);
            this.dtpNgay.TabIndex = 446;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNoiDung.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoiDung.Location = new System.Drawing.Point(851, 6);
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(323, 19);
            this.txtNoiDung.TabIndex = 445;
            // 
            // cbbDonViDen
            // 
            this.cbbDonViDen.FieldGroup = "";
            this.cbbDonViDen.FieldName = "";
            this.cbbDonViDen.Location = new System.Drawing.Point(643, 30);
            this.cbbDonViDen.Name = "cbbDonViDen";
            this.cbbDonViDen.Properties.AutoHeight = false;
            this.cbbDonViDen.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbDonViDen.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbDonViDen.Properties.DisplayMember = "Ten_DonViNgoai";
            this.cbbDonViDen.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbDonViDen.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbDonViDen.Properties.NullText = "";
            this.cbbDonViDen.Properties.ValueMember = "ID_DonViNgoai";
            this.cbbDonViDen.Properties.View = this.gridView3;
            this.cbbDonViDen.Size = new System.Drawing.Size(142, 21);
            this.cbbDonViDen.TabIndex = 441;
            this.cbbDonViDen.Tag = "0";
            this.cbbDonViDen.EditValueChanged += new System.EventHandler(this.cbbDonViDen_EditValueChanged);
            // 
            // gridView3
            // 
            this.gridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn5,
            this.gridColumn6});
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Đơn vị đến";
            this.gridColumn5.FieldName = "Ten_DonViNgoai";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Địa chỉ";
            this.gridColumn6.FieldName = "DiaChi";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 1;
            // 
            // cbbDonViDi
            // 
            this.cbbDonViDi.FieldGroup = "";
            this.cbbDonViDi.FieldName = "";
            this.cbbDonViDi.Location = new System.Drawing.Point(644, 3);
            this.cbbDonViDi.Name = "cbbDonViDi";
            this.cbbDonViDi.Properties.AutoHeight = false;
            this.cbbDonViDi.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbDonViDi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbDonViDi.Properties.DisplayMember = "Ten_DonViNgoai";
            this.cbbDonViDi.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbDonViDi.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbDonViDi.Properties.NullText = "";
            this.cbbDonViDi.Properties.ValueMember = "ID_DonViNgoai";
            this.cbbDonViDi.Properties.View = this.gridView2;
            this.cbbDonViDi.Size = new System.Drawing.Size(142, 21);
            this.cbbDonViDi.TabIndex = 442;
            this.cbbDonViDi.Tag = "0";
            this.cbbDonViDi.EditValueChanged += new System.EventHandler(this.cbbDonViDi_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3,
            this.gridColumn4});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Đơn vị đi";
            this.gridColumn3.FieldName = "Ten_DonViNgoai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Địa chỉ";
            this.gridColumn4.FieldName = "DiaChi";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 1;
            // 
            // cbbChiNhanhDen
            // 
            this.cbbChiNhanhDen.FieldGroup = "";
            this.cbbChiNhanhDen.FieldName = "";
            this.cbbChiNhanhDen.Location = new System.Drawing.Point(465, 30);
            this.cbbChiNhanhDen.Name = "cbbChiNhanhDen";
            this.cbbChiNhanhDen.Properties.AutoHeight = false;
            this.cbbChiNhanhDen.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbChiNhanhDen.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanhDen.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanhDen.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanhDen.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanhDen.Properties.NullText = "";
            this.cbbChiNhanhDen.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanhDen.Properties.View = this.gridView1;
            this.cbbChiNhanhDen.Size = new System.Drawing.Size(96, 21);
            this.cbbChiNhanhDen.TabIndex = 443;
            this.cbbChiNhanhDen.Tag = "0";
            this.cbbChiNhanhDen.EditValueChanged += new System.EventHandler(this.cbbChiNhanhDen_EditValueChanged);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh đến";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // cbbChiNhanhDi
            // 
            this.cbbChiNhanhDi.FieldGroup = "";
            this.cbbChiNhanhDi.FieldName = "";
            this.cbbChiNhanhDi.Location = new System.Drawing.Point(465, 3);
            this.cbbChiNhanhDi.Name = "cbbChiNhanhDi";
            this.cbbChiNhanhDi.Properties.AutoHeight = false;
            this.cbbChiNhanhDi.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbChiNhanhDi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanhDi.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanhDi.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanhDi.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanhDi.Properties.NullText = "";
            this.cbbChiNhanhDi.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanhDi.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbChiNhanhDi.Size = new System.Drawing.Size(96, 21);
            this.cbbChiNhanhDi.TabIndex = 444;
            this.cbbChiNhanhDi.Tag = "0";
            this.cbbChiNhanhDi.EditValueChanged += new System.EventHandler(this.cbbChiNhanhDi_EditValueChanged);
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
            this.gridColumn1.Caption = "Chi nhánh đi";
            this.gridColumn1.FieldName = "TenChiNhanh";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // btnBoSung
            // 
            this.btnBoSung.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoSung.Appearance.Options.UseFont = true;
            this.btnBoSung.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnBoSung.Location = new System.Drawing.Point(5, 28);
            this.btnBoSung.Name = "btnBoSung";
            this.btnBoSung.Size = new System.Drawing.Size(191, 25);
            this.btnBoSung.TabIndex = 440;
            this.btnBoSung.Text = "&Lựa chọn chủng loại tài sản";
            this.btnBoSung.Click += new System.EventHandler(this.btnBoSung_Click);
            // 
            // ucLabel5
            // 
            this.ucLabel5.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel5.FieldGroup = "";
            this.ucLabel5.FieldName = "";
            this.ucLabel5.Location = new System.Drawing.Point(585, 35);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(52, 13);
            this.ucLabel5.TabIndex = 433;
            this.ucLabel5.Text = "Đơn vị đến";
            // 
            // ucLabel3
            // 
            this.ucLabel3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel3.FieldGroup = "";
            this.ucLabel3.FieldName = "";
            this.ucLabel3.Location = new System.Drawing.Point(392, 34);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(69, 13);
            this.ucLabel3.TabIndex = 434;
            this.ucLabel3.Text = "Chi nhánh đến";
            // 
            // ucLabel9
            // 
            this.ucLabel9.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel9.FieldGroup = "";
            this.ucLabel9.FieldName = "";
            this.ucLabel9.Location = new System.Drawing.Point(803, 35);
            this.ucLabel9.Name = "ucLabel9";
            this.ucLabel9.Size = new System.Drawing.Size(60, 13);
            this.ucLabel9.TabIndex = 435;
            this.ucLabel9.Text = "File đánh giá";
            // 
            // ucLabel6
            // 
            this.ucLabel6.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel6.FieldGroup = "";
            this.ucLabel6.FieldName = "";
            this.ucLabel6.Location = new System.Drawing.Point(803, 6);
            this.ucLabel6.Name = "ucLabel6";
            this.ucLabel6.Size = new System.Drawing.Size(42, 13);
            this.ucLabel6.TabIndex = 435;
            this.ucLabel6.Text = "Nội dung";
            // 
            // ucLabel4
            // 
            this.ucLabel4.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel4.FieldGroup = "";
            this.ucLabel4.FieldName = "";
            this.ucLabel4.Location = new System.Drawing.Point(585, 8);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(42, 13);
            this.ucLabel4.TabIndex = 436;
            this.ucLabel4.Text = "Đơn vị đi";
            // 
            // cbbLoai
            // 
            this.cbbLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLoai.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbLoai.FormattingEnabled = true;
            this.cbbLoai.Items.AddRange(new object[] {
            "Bổ sung tài sản",
            "Mượn tài sản",
            "Thuê tài sản",
            "Trả tài sản",
            "Thanh lý tài sản"});
            this.cbbLoai.Location = new System.Drawing.Point(68, 4);
            this.cbbLoai.Name = "cbbLoai";
            this.cbbLoai.Size = new System.Drawing.Size(128, 21);
            this.cbbLoai.TabIndex = 439;
            this.cbbLoai.SelectedIndexChanged += new System.EventHandler(this.cbbLoai_SelectedIndexChanged);
            // 
            // ucLabel2
            // 
            this.ucLabel2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel2.FieldGroup = "";
            this.ucLabel2.FieldName = "";
            this.ucLabel2.Location = new System.Drawing.Point(392, 7);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(59, 13);
            this.ucLabel2.TabIndex = 437;
            this.ucLabel2.Text = "Chi nhánh đi";
            // 
            // ucLabel8
            // 
            this.ucLabel8.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel8.FieldGroup = "";
            this.ucLabel8.FieldName = "";
            this.ucLabel8.Location = new System.Drawing.Point(202, 34);
            this.ucLabel8.Name = "ucLabel8";
            this.ucLabel8.Size = new System.Drawing.Size(50, 13);
            this.ucLabel8.TabIndex = 438;
            this.ucLabel8.Text = "Số tờ trình";
            // 
            // ucLabel7
            // 
            this.ucLabel7.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel7.FieldGroup = "";
            this.ucLabel7.FieldName = "";
            this.ucLabel7.Location = new System.Drawing.Point(202, 9);
            this.ucLabel7.Name = "ucLabel7";
            this.ucLabel7.Size = new System.Drawing.Size(50, 13);
            this.ucLabel7.TabIndex = 438;
            this.ucLabel7.Text = "Ngày trình";
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(5, 6);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(57, 13);
            this.ucLabel1.TabIndex = 438;
            this.ucLabel1.Text = "Loại tờ trình";
            // 
            // txtFileDanhGia
            // 
            this.txtFileDanhGia.FieldGroup = "";
            this.txtFileDanhGia.FieldName = "";
            this.txtFileDanhGia.Location = new System.Drawing.Point(871, 31);
            this.txtFileDanhGia.Name = "txtFileDanhGia";
            this.txtFileDanhGia.Properties.AutoHeight = false;
            this.txtFileDanhGia.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtFileDanhGia.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtFileDanhGia.Properties.Name = "fProperties";
            this.txtFileDanhGia.Properties.ReadOnly = true;
            this.txtFileDanhGia.Size = new System.Drawing.Size(230, 21);
            this.txtFileDanhGia.TabIndex = 449;
            this.txtFileDanhGia.Click += new System.EventHandler(this.txtFileDanhGia_Click);
            // 
            // frmTT_BoSung_ChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 304);
            this.Controls.Add(this.txtFileDanhGia);
            this.Controls.Add(this.pnChiTiet);
            this.Controls.Add(this.fg);
            this.Name = "frmTT_BoSung_ChiTiet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết tờ trình";
            this.Load += new System.EventHandler(this.frmTT_BoSung_ChiTiet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.pnChiTiet.ResumeLayout(false);
            this.pnChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViDen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViDi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhDen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhDi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFileDanhGia.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.Panel pnChiTiet;
        private System.Windows.Forms.TextBox txtNoiDung;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbDonViDen;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbDonViDi;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanhDen;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanhDi;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private VSCM.Base.Controls.ucButton btnBoSung;
        private VSCM.Base.Controls.ucLabel ucLabel5;
        private VSCM.Base.Controls.ucLabel ucLabel3;
        private VSCM.Base.Controls.ucLabel ucLabel6;
        private VSCM.Base.Controls.ucLabel ucLabel4;
        private System.Windows.Forms.ComboBox cbbLoai;
        private VSCM.Base.Controls.ucLabel ucLabel2;
        private VSCM.Base.Controls.ucLabel ucLabel1;
        private System.Windows.Forms.TextBox txtSoToTrinh;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private VSCM.Base.Controls.ucLabel ucLabel8;
        private VSCM.Base.Controls.ucLabel ucLabel7;
        private VSCM.Base.Controls.ucButton btnXoaFile;
        private VSCM.Base.Controls.ucButton btnChonFile;
        private VSCM.Base.Controls.ucLabel ucLabel9;
        private VSCM.Base.Controls.ucTextBox txtFileDanhGia;
    }
}