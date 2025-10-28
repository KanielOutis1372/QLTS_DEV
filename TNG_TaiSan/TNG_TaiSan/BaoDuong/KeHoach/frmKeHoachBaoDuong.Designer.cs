namespace TNG_TaiSan.BaoDuong.KeHoach
{
    partial class frmKeHoachBaoDuong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKeHoachBaoDuong));
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.label2 = new System.Windows.Forms.Label();
            this.fg_KeHoach = new VSCM.Base.Controls.ucFlexGrid();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnMay = new VSCM.Base.Controls.ucButton();
            this.btnTaoLich = new VSCM.Base.Controls.ucButton();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_KeHoach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            this.SuspendLayout();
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
            this.gridColumn1.Caption = "Tên loại";
            this.gridColumn1.FieldName = "TenLoai";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(2, 26);
            this.cbbLoaiTaiSan.Name = "cbbLoaiTaiSan";
            this.cbbLoaiTaiSan.Properties.AutoHeight = false;
            this.cbbLoaiTaiSan.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiTaiSan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiTaiSan.Properties.DisplayMember = "TenLoai";
            this.cbbLoaiTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiTaiSan.Properties.NullText = "";
            this.cbbLoaiTaiSan.Properties.ValueMember = "ID_LoaiTaiSan";
            this.cbbLoaiTaiSan.Properties.View = this.gridView1;
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(108, 22);
            this.cbbLoaiTaiSan.TabIndex = 650;
            this.cbbLoaiTaiSan.EditValueChanged += new System.EventHandler(this.cbbLoaiTaiSan_EditValueChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(2, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 22);
            this.label2.TabIndex = 649;
            this.label2.Text = "Loại tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fg_KeHoach
            // 
            this.fg_KeHoach.AllowFiltering = true;
            this.fg_KeHoach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_KeHoach.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_KeHoach.ColumnInfo = resources.GetString("fg_KeHoach.ColumnInfo");
            this.fg_KeHoach.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_KeHoach.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_KeHoach.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_KeHoach.Location = new System.Drawing.Point(2, 51);
            this.fg_KeHoach.Name = "fg_KeHoach";
            this.fg_KeHoach.Rows.Count = 1;
            this.fg_KeHoach.Rows.DefaultSize = 20;
            this.fg_KeHoach.Rows.MinSize = 18;
            this.fg_KeHoach.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_KeHoach.Size = new System.Drawing.Size(1236, 314);
            this.fg_KeHoach.StyleInfo = resources.GetString("fg_KeHoach.StyleInfo");
            this.fg_KeHoach.TabIndex = 376;
            this.fg_KeHoach.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_KeHoach_BeforeEdit);
            this.fg_KeHoach.DoubleClick += new System.EventHandler(this.fg_KeHoach_DoubleClick);
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(111, 26);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(104, 22);
            this.cbbChiNhanh.TabIndex = 375;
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
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(111, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 22);
            this.label1.TabIndex = 374;
            this.label1.Text = "Chi nhánh";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(548, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 22);
            this.label3.TabIndex = 669;
            this.label3.Text = "Tên tài sản";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(548, 26);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(158, 22);
            this.txtTenTS.TabIndex = 670;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(707, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 22);
            this.label8.TabIndex = 667;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(216, 3);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(194, 22);
            this.label14.TabIndex = 671;
            this.label14.Text = "Ngày kế hoạch";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(216, 26);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(2);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(97, 20);
            this.dtpTuNgay.TabIndex = 672;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(315, 26);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(2);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(95, 20);
            this.dtpDenNgay.TabIndex = 673;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // btnMay
            // 
            this.btnMay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMay.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMay.Appearance.Options.UseFont = true;
            this.btnMay.Image = global::TNG_TaiSan.Properties.Resources.ico_Help;
            this.btnMay.Location = new System.Drawing.Point(114, 369);
            this.btnMay.Name = "btnMay";
            this.btnMay.Size = new System.Drawing.Size(253, 25);
            this.btnMay.TabIndex = 674;
            this.btnMay.Text = "&DS Máy chưa cập nhật ngày BD gần nhất\r\n";
            this.btnMay.Click += new System.EventHandler(this.btnMay_Click);
            // 
            // btnTaoLich
            // 
            this.btnTaoLich.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoLich.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoLich.Appearance.Options.UseFont = true;
            this.btnTaoLich.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoLich.Image")));
            this.btnTaoLich.Location = new System.Drawing.Point(4, 369);
            this.btnTaoLich.Name = "btnTaoLich";
            this.btnTaoLich.Size = new System.Drawing.Size(106, 25);
            this.btnTaoLich.TabIndex = 639;
            this.btnTaoLich.Text = "&Tạo kế hoạch";
            this.btnTaoLich.Click += new System.EventHandler(this.btnTaoLich_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(816, 25);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(79, 22);
            this.btnTaiDuLieu.TabIndex = 638;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(588, 378);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(310, 13);
            this.label4.TabIndex = 675;
            this.label4.Text = "Danh sách trên là những máy đã được tạo kế hoạch bảo dưỡng";
            this.label4.Visible = false;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(411, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 22);
            this.label5.TabIndex = 676;
            this.label5.Text = "Trạng thái";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(411, 26);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.AutoHeight = false;
            this.cbbTrangThai.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TrangThai";
            this.cbbTrangThai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThai.Properties.NullText = "";
            this.cbbTrangThai.Properties.ValueMember = "ID_TrangThai";
            this.cbbTrangThai.Properties.View = this.gridView2;
            this.cbbTrangThai.Size = new System.Drawing.Size(136, 22);
            this.cbbTrangThai.TabIndex = 677;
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
            this.gridColumn3.FieldName = "TrangThai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(707, 26);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(105, 22);
            this.txtSoMay.TabIndex = 678;
            this.txtSoMay.Tag = "SoMay";
            // 
            // frmKeHoachBaoDuong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 400);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbbTrangThai);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnMay);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTenTS);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnTaoLich);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.fg_KeHoach);
            this.Name = "frmKeHoachBaoDuong";
            this.Text = "Kế hoạch bảo dưỡng định kỳ";
            this.Load += new System.EventHandler(this.frmKeHoachBaoDuong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_KeHoach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucButton btnTaoLich;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg_KeHoach;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private VSCM.Base.Controls.ucButton btnMay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucTextBox txtSoMay;


    }
}