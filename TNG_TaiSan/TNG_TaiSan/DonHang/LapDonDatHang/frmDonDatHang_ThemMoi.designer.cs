namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    partial class frmDonDatHang_ThemMoi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDonDatHang_ThemMoi));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xoa1DongToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem8 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem9 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem11 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem12 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem13 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem14 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cbbLoaiDonHang = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtTenDonHang = new DevExpress.XtraEditors.TextEdit();
            this.cbbNhaCC = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtSoDonHang = new VSCM.Base.Controls.ucTextBox();
            this.dtpNgayDatHang = new System.Windows.Forms.DateTimePicker();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem15 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnChonToTrinh = new VSCM.Base.Controls.ucButton();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhaCC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDonHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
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
            this.fg.ContextMenuStrip = this.contextMenuStrip1;
            this.fg.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg.Location = new System.Drawing.Point(3, 111);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg.Size = new System.Drawing.Size(1157, 374);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 644;
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            this.fg.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_KeyUp);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xoa1DongToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(166, 176);
            // 
            // xoa1DongToolStripMenuItem
            // 
            this.xoa1DongToolStripMenuItem.Name = "xoa1DongToolStripMenuItem";
            this.xoa1DongToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.xoa1DongToolStripMenuItem.Text = "Xoá chủng loại";
            this.xoa1DongToolStripMenuItem.Click += new System.EventHandler(this.xoa1DongToolStripMenuItem_Click);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem4.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem4.Text = "Nhà cung cấp";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem4.TextToControlDistance = 5;
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem7.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem7.Name = "layoutControlItem4";
            this.layoutControlItem7.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem7.Text = "Nhà cung cấp";
            this.layoutControlItem7.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem7.TextToControlDistance = 5;
            // 
            // layoutControlItem8
            // 
            this.layoutControlItem8.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem8.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem8.Name = "layoutControlItem4";
            this.layoutControlItem8.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem8.Text = "Nhà cung cấp";
            this.layoutControlItem8.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem8.TextToControlDistance = 5;
            // 
            // layoutControlItem9
            // 
            this.layoutControlItem9.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem9.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem9.Name = "layoutControlItem4";
            this.layoutControlItem9.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem9.Text = "Nhà cung cấp";
            this.layoutControlItem9.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem9.TextToControlDistance = 5;
            // 
            // layoutControlItem10
            // 
            this.layoutControlItem10.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem10.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem10.Name = "layoutControlItem4";
            this.layoutControlItem10.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem10.Text = "Nhà cung cấp";
            this.layoutControlItem10.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem10.TextToControlDistance = 5;
            // 
            // layoutControlItem11
            // 
            this.layoutControlItem11.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem11.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem11.Name = "layoutControlItem4";
            this.layoutControlItem11.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem11.Text = "Nhà cung cấp";
            this.layoutControlItem11.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem11.TextToControlDistance = 5;
            // 
            // layoutControlItem12
            // 
            this.layoutControlItem12.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem12.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem12.Name = "layoutControlItem4";
            this.layoutControlItem12.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem12.Text = "Nhà cung cấp";
            this.layoutControlItem12.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem12.TextToControlDistance = 5;
            // 
            // layoutControlItem13
            // 
            this.layoutControlItem13.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem13.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem13.Name = "layoutControlItem4";
            this.layoutControlItem13.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem13.Text = "Nhà cung cấp";
            this.layoutControlItem13.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem13.TextToControlDistance = 5;
            // 
            // layoutControlItem14
            // 
            this.layoutControlItem14.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem14.Location = new System.Drawing.Point(534, 26);
            this.layoutControlItem14.Name = "layoutControlItem4";
            this.layoutControlItem14.Size = new System.Drawing.Size(533, 26);
            this.layoutControlItem14.Text = "Nhà cung cấp";
            this.layoutControlItem14.TextSize = new System.Drawing.Size(91, 17);
            this.layoutControlItem14.TextToControlDistance = 5;
            // 
            // layoutControl1
            // 
            this.layoutControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.layoutControl1.AutoScroll = false;
            this.layoutControl1.Controls.Add(this.cbbChiNhanh);
            this.layoutControl1.Controls.Add(this.cbbLoaiDonHang);
            this.layoutControl1.Controls.Add(this.txtTenDonHang);
            this.layoutControl1.Controls.Add(this.cbbNhaCC);
            this.layoutControl1.Controls.Add(this.txtSoDonHang);
            this.layoutControl1.Controls.Add(this.dtpNgayDatHang);
            this.layoutControl1.Location = new System.Drawing.Point(-5, -6);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(2);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(44, 199, 250, 350);
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1175, 91);
            this.layoutControl1.TabIndex = 646;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // cbbLoaiDonHang
            // 
            this.cbbLoaiDonHang.FieldGroup = "";
            this.cbbLoaiDonHang.FieldName = "";
            this.cbbLoaiDonHang.Location = new System.Drawing.Point(95, 60);
            this.cbbLoaiDonHang.Name = "cbbLoaiDonHang";
            this.cbbLoaiDonHang.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiDonHang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiDonHang.Properties.DisplayMember = "TenDanhMuc";
            this.cbbLoaiDonHang.Properties.NullText = "";
            this.cbbLoaiDonHang.Properties.ValueMember = "ID";
            this.cbbLoaiDonHang.Properties.View = this.gridView2;
            this.cbbLoaiDonHang.Size = new System.Drawing.Size(490, 20);
            this.cbbLoaiDonHang.StyleController = this.layoutControl1;
            this.cbbLoaiDonHang.TabIndex = 5;
            this.cbbLoaiDonHang.EditValueChanged += new System.EventHandler(this.cbbLoaiDonHang_EditValueChanged);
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
            this.gridColumn3.Caption = "Loại tờ trình";
            this.gridColumn3.FieldName = "TenDanhMuc";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // txtTenDonHang
            // 
            this.txtTenDonHang.Location = new System.Drawing.Point(672, 12);
            this.txtTenDonHang.Margin = new System.Windows.Forms.Padding(2);
            this.txtTenDonHang.Name = "txtTenDonHang";
            this.txtTenDonHang.Size = new System.Drawing.Size(491, 20);
            this.txtTenDonHang.StyleController = this.layoutControl1;
            this.txtTenDonHang.TabIndex = 1;
            // 
            // cbbNhaCC
            // 
            this.cbbNhaCC.FieldGroup = "";
            this.cbbNhaCC.FieldName = "";
            this.cbbNhaCC.Location = new System.Drawing.Point(672, 60);
            this.cbbNhaCC.Name = "cbbNhaCC";
            this.cbbNhaCC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhaCC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhaCC.Properties.DisplayMember = "TenDayDu";
            this.cbbNhaCC.Properties.NullText = "";
            this.cbbNhaCC.Properties.ValueMember = "ID_NhaCC";
            this.cbbNhaCC.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbNhaCC.Size = new System.Drawing.Size(491, 20);
            this.cbbNhaCC.StyleController = this.layoutControl1;
            this.cbbNhaCC.TabIndex = 4;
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
            this.gridColumn1.Caption = "Nhà cung cấp";
            this.gridColumn1.FieldName = "TenDayDu";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // txtSoDonHang
            // 
            this.txtSoDonHang.EditValue = "[Tự động]";
            this.txtSoDonHang.FieldGroup = "";
            this.txtSoDonHang.FieldName = "";
            this.txtSoDonHang.Location = new System.Drawing.Point(672, 36);
            this.txtSoDonHang.Name = "txtSoDonHang";
            this.txtSoDonHang.Properties.Name = "fProperties";
            this.txtSoDonHang.Properties.ReadOnly = true;
            this.txtSoDonHang.Size = new System.Drawing.Size(491, 20);
            this.txtSoDonHang.StyleController = this.layoutControl1;
            this.txtSoDonHang.TabIndex = 2;
            // 
            // dtpNgayDatHang
            // 
            this.dtpNgayDatHang.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayDatHang.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayDatHang.Location = new System.Drawing.Point(95, 36);
            this.dtpNgayDatHang.Name = "dtpNgayDatHang";
            this.dtpNgayDatHang.Size = new System.Drawing.Size(490, 20);
            this.dtpNgayDatHang.TabIndex = 3;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3,
            this.layoutControlItem6,
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem5,
            this.layoutControlItem15});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1175, 92);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txtSoDonHang;
            this.layoutControlItem1.CustomizationFormText = "Số đơn";
            this.layoutControlItem1.Location = new System.Drawing.Point(577, 24);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(578, 24);
            this.layoutControlItem1.Text = "Số đơn hàng *";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(80, 13);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.dtpNgayDatHang;
            this.layoutControlItem2.CustomizationFormText = "Ngày đặt hàng";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(577, 24);
            this.layoutControlItem2.Text = "Ngày đặt hàng *";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(80, 13);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.txtTenDonHang;
            this.layoutControlItem3.CustomizationFormText = "Tên đơn hàng";
            this.layoutControlItem3.Location = new System.Drawing.Point(577, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(578, 24);
            this.layoutControlItem3.Text = "Tên đơn hàng *";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(80, 13);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.cbbNhaCC;
            this.layoutControlItem5.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem5.Location = new System.Drawing.Point(577, 48);
            this.layoutControlItem5.Name = "layoutControlItem4";
            this.layoutControlItem5.Size = new System.Drawing.Size(578, 24);
            this.layoutControlItem5.Text = "Nhà cung cấp *";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(80, 13);
            // 
            // layoutControlItem15
            // 
            this.layoutControlItem15.Control = this.cbbLoaiDonHang;
            this.layoutControlItem15.CustomizationFormText = "Loại đơn hàng";
            this.layoutControlItem15.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem15.Name = "layoutControlItem6";
            this.layoutControlItem15.Size = new System.Drawing.Size(577, 24);
            this.layoutControlItem15.Text = "Loại đơn hàng *";
            this.layoutControlItem15.TextSize = new System.Drawing.Size(80, 13);
            // 
            // btnChonToTrinh
            // 
            this.btnChonToTrinh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonToTrinh.Appearance.Options.UseFont = true;
            this.btnChonToTrinh.Image = ((System.Drawing.Image)(resources.GetObject("btnChonToTrinh.Image")));
            this.btnChonToTrinh.Location = new System.Drawing.Point(4, 80);
            this.btnChonToTrinh.Name = "btnChonToTrinh";
            this.btnChonToTrinh.Size = new System.Drawing.Size(117, 25);
            this.btnChonToTrinh.TabIndex = 7;
            this.btnChonToTrinh.Text = "&Chọn tờ trình";
            this.btnChonToTrinh.Click += new System.EventHandler(this.btnChonToTrinh_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(82, 491);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 22);
            this.btnHuy.TabIndex = 8;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(4, 491);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 22);
            this.btnLuu.TabIndex = 7;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(95, 12);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(490, 20);
            this.cbbChiNhanh.StyleController = this.layoutControl1;
            this.cbbChiNhanh.TabIndex = 647;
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
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.cbbChiNhanh;
            this.layoutControlItem6.CustomizationFormText = "Chi nhánh lập *";
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(577, 24);
            this.layoutControlItem6.Text = "Chi nhánh lập *";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(80, 13);
            // 
            // frmDonDatHang_ThemMoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 519);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.btnChonToTrinh);
            this.Controls.Add(this.layoutControl1);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Name = "frmDonDatHang_ThemMoi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm mới đơn hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmLapDonDatHang_ThemMoi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiDonHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDonHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhaCC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDonHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xoa1DongToolStripMenuItem;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem8;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem9;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem11;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem12;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem13;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem14;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiDonHang;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.TextEdit txtTenDonHang;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhaCC;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private VSCM.Base.Controls.ucTextBox txtSoDonHang;
        private System.Windows.Forms.DateTimePicker dtpNgayDatHang;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem15;
        private VSCM.Base.Controls.ucButton btnChonToTrinh;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
    }
}