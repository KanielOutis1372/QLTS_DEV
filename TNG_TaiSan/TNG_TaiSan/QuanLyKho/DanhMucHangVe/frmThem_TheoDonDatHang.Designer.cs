namespace TNG_TaiSan.QuanLyKho.DanhMucHangVe
{
    partial class frmThem_TheoDonDatHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThem_TheoDonDatHang));
            this.txtSoList = new System.Windows.Forms.TextBox();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xoá1DòngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.cbbDonDatHang = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.dtpNgayNhap = new System.Windows.Forms.DateTimePicker();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.btnThemTheoTT = new VSCM.Base.Controls.ucButton();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.txtKyHieu = new VSCM.Base.Controls.ucTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTenChungLoai = new VSCM.Base.Controls.ucTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonDatHang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSoList
            // 
            this.txtSoList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoList.Location = new System.Drawing.Point(90, 12);
            this.txtSoList.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoList.Multiline = true;
            this.txtSoList.Name = "txtSoList";
            this.txtSoList.ReadOnly = true;
            this.txtSoList.Size = new System.Drawing.Size(478, 22);
            this.txtSoList.TabIndex = 659;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Số đơn đặt hàng";
            this.gridColumn2.FieldName = "So_DonDatHang";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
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
            this.fg.Location = new System.Drawing.Point(0, 68);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg.Size = new System.Drawing.Size(1139, 353);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 651;
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            this.fg.ValidateEdit += new C1.Win.C1FlexGrid.ValidateEditEventHandler(this.fg_ValidateEdit);
            this.fg.KeyPressEdit += new C1.Win.C1FlexGrid.KeyPressEditEventHandler(this.fg_KeyPressEdit);
            this.fg.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_KeyUp);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xoá1DòngToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(178, 28);
            // 
            // xoá1DòngToolStripMenuItem
            // 
            this.xoá1DòngToolStripMenuItem.Name = "xoá1DòngToolStripMenuItem";
            this.xoá1DòngToolStripMenuItem.Size = new System.Drawing.Size(177, 24);
            this.xoá1DòngToolStripMenuItem.Text = "Xoá chủng loại";
            this.xoá1DòngToolStripMenuItem.Click += new System.EventHandler(this.xoá1DòngToolStripMenuItem_Click);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Số đơn đặt hàng";
            this.gridColumn1.FieldName = "So_DonDatHang";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNoiDung.Location = new System.Drawing.Point(90, 64);
            this.txtNoiDung.Margin = new System.Windows.Forms.Padding(4);
            this.txtNoiDung.Multiline = true;
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(1041, 81);
            this.txtNoiDung.TabIndex = 646;
            // 
            // cbbDonDatHang
            // 
            this.cbbDonDatHang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbDonDatHang.FieldGroup = "";
            this.cbbDonDatHang.FieldName = "";
            this.cbbDonDatHang.Location = new System.Drawing.Point(90, 38);
            this.cbbDonDatHang.Margin = new System.Windows.Forms.Padding(4);
            this.cbbDonDatHang.Name = "cbbDonDatHang";
            this.cbbDonDatHang.Properties.AutoHeight = false;
            this.cbbDonDatHang.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbDonDatHang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbDonDatHang.Properties.DisplayMember = "So_DonDatHang";
            this.cbbDonDatHang.Properties.NullText = "";
            this.cbbDonDatHang.Properties.ValueMember = "ID_DonDatHang";
            this.cbbDonDatHang.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbDonDatHang.Size = new System.Drawing.Size(478, 22);
            this.cbbDonDatHang.StyleController = this.layoutControl1;
            this.cbbDonDatHang.TabIndex = 645;
            this.cbbDonDatHang.EditValueChanged += new System.EventHandler(this.cbbDonDatHang_EditValueChanged);
            // 
            // ucSearchLookupEdit1View
            // 
            this.ucSearchLookupEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10});
            this.ucSearchLookupEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ucSearchLookupEdit1View.Name = "ucSearchLookupEdit1View";
            this.ucSearchLookupEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.ucSearchLookupEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.txtSoList);
            this.layoutControl1.Controls.Add(this.cbbChiNhanh);
            this.layoutControl1.Controls.Add(this.cbbDonDatHang);
            this.layoutControl1.Controls.Add(this.txtNoiDung);
            this.layoutControl1.Controls.Add(this.dtpNgayNhap);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1143, 157);
            this.layoutControl1.TabIndex = 664;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(650, 12);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(481, 22);
            this.cbbChiNhanh.StyleController = this.layoutControl1;
            this.cbbChiNhanh.TabIndex = 663;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
            // 
            // gridView3
            // 
            this.gridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn7});
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // dtpNgayNhap
            // 
            this.dtpNgayNhap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayNhap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhap.Location = new System.Drawing.Point(650, 38);
            this.dtpNgayNhap.Margin = new System.Windows.Forms.Padding(4);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new System.Drawing.Size(481, 22);
            this.dtpNgayNhap.TabIndex = 644;
            this.dtpNgayNhap.Value = new System.DateTime(2022, 6, 6, 0, 0, 0, 0);
            this.dtpNgayNhap.ValueChanged += new System.EventHandler(this.dtpNgayNhap_ValueChanged);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem5});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1143, 157);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txtSoList;
            this.layoutControlItem1.CustomizationFormText = "Số list nhập:";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(560, 26);
            this.layoutControlItem1.Text = "Số list nhập:";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(75, 17);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.cbbDonDatHang;
            this.layoutControlItem2.CustomizationFormText = "Đơn hàng:";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 26);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(560, 26);
            this.layoutControlItem2.Text = "Đơn hàng:";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(75, 16);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.cbbChiNhanh;
            this.layoutControlItem3.CustomizationFormText = "Chi nhánh:";
            this.layoutControlItem3.Location = new System.Drawing.Point(560, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(563, 26);
            this.layoutControlItem3.Text = "Chi nhánh:";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(75, 16);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.dtpNgayNhap;
            this.layoutControlItem4.CustomizationFormText = "Ngày nhập:";
            this.layoutControlItem4.Location = new System.Drawing.Point(560, 26);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(563, 26);
            this.layoutControlItem4.Text = "Ngày nhập:";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(75, 17);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.txtNoiDung;
            this.layoutControlItem5.CustomizationFormText = "Nội dung:";
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 52);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(1123, 85);
            this.layoutControlItem5.Text = "Nội dung:";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(75, 17);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(117, 429);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(104, 31);
            this.btnHuy.TabIndex = 657;
            this.btnHuy.Text = "&Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(2, 429);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(111, 31);
            this.btnLuu.TabIndex = 647;
            this.btnLuu.Text = "&Lưu lại";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThemTheoTT
            // 
            this.btnThemTheoTT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemTheoTT.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemTheoTT.Appearance.Options.UseFont = true;
            this.btnThemTheoTT.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemTheoTT.Location = new System.Drawing.Point(225, 429);
            this.btnThemTheoTT.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemTheoTT.Name = "btnThemTheoTT";
            this.btnThemTheoTT.Size = new System.Drawing.Size(221, 31);
            this.btnThemTheoTT.TabIndex = 660;
            this.btnThemTheoTT.Text = "List nhập theo tờ trình";
            this.btnThemTheoTT.Visible = false;
            this.btnThemTheoTT.Click += new System.EventHandler(this.btnThemTheoTT_Click);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(4, 12);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.layoutControl1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.txtKyHieu);
            this.splitContainerControl1.Panel2.Controls.Add(this.label5);
            this.splitContainerControl1.Panel2.Controls.Add(this.txtTenChungLoai);
            this.splitContainerControl1.Panel2.Controls.Add(this.label6);
            this.splitContainerControl1.Panel2.Controls.Add(this.btnHuy);
            this.splitContainerControl1.Panel2.Controls.Add(this.btnLuu);
            this.splitContainerControl1.Panel2.Controls.Add(this.btnThemTheoTT);
            this.splitContainerControl1.Panel2.Controls.Add(this.fg);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1143, 626);
            this.splitContainerControl1.SplitterPosition = 157;
            this.splitContainerControl1.TabIndex = 666;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.FieldGroup = "";
            this.txtKyHieu.FieldName = "";
            this.txtKyHieu.Location = new System.Drawing.Point(176, 35);
            this.txtKyHieu.Margin = new System.Windows.Forms.Padding(4);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Properties.AutoHeight = false;
            this.txtKyHieu.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtKyHieu.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtKyHieu.Properties.Name = "fProperties";
            this.txtKyHieu.Size = new System.Drawing.Size(171, 25);
            this.txtKyHieu.TabIndex = 664;
            this.txtKyHieu.Tag = "KyHieu";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(176, 6);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(170, 27);
            this.label5.TabIndex = 663;
            this.label5.Text = "Ký hiệu";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenChungLoai
            // 
            this.txtTenChungLoai.FieldGroup = "";
            this.txtTenChungLoai.FieldName = "";
            this.txtTenChungLoai.Location = new System.Drawing.Point(4, 35);
            this.txtTenChungLoai.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenChungLoai.Name = "txtTenChungLoai";
            this.txtTenChungLoai.Properties.AutoHeight = false;
            this.txtTenChungLoai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenChungLoai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenChungLoai.Properties.Name = "fProperties";
            this.txtTenChungLoai.Size = new System.Drawing.Size(171, 25);
            this.txtTenChungLoai.TabIndex = 662;
            this.txtTenChungLoai.Tag = "TenTaiSan";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(4, 6);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 27);
            this.label6.TabIndex = 661;
            this.label6.Text = "Chủng loại";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Chi nhánh";
            this.gridColumn7.FieldName = "TenChiNhanh";
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 0;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Số đơn đặt hàng";
            this.gridColumn3.FieldName = "So_DonDatHang";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Ngày đặt hàng";
            this.gridColumn4.FieldName = "NgayDatHang";
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 1;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Nhà cung cấp";
            this.gridColumn5.FieldName = "TenNCC";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 2;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Loại đơn hàng";
            this.gridColumn6.FieldName = "TenDanhMuc";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 3;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Loại tài sản";
            this.gridColumn8.FieldName = "TenLoai";
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 4;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Chi nhánh";
            this.gridColumn9.FieldName = "chinhanh";
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 5;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Tên đơn hàng";
            this.gridColumn10.FieldName = "TenDonHang";
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 6;
            // 
            // frmThem_TheoDonDatHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 639);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmThem_TheoDonDatHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm List nhập theo đơn đặt hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmThem_TheoDonDatHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonDatHang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtSoList;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnHuy;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.TextBox txtNoiDung;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbDonDatHang;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.DateTimePicker dtpNgayNhap;
        private VSCM.Base.Controls.ucButton btnLuu;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private VSCM.Base.Controls.ucButton btnThemTheoTT;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xoá1DòngToolStripMenuItem;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucTextBox txtKyHieu;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucTextBox txtTenChungLoai;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
    }
}