namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    partial class frmChonTaiSanChiNhanh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChonTaiSanChiNhanh));
            this.cbbNhomTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnChon = new VSCM.Base.Controls.ucButton();
            this.cbbChiNhanhQL = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView4 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbChiNhanhSD = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSelectAll = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhQL.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhSD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbNhomTaiSan
            // 
            this.cbbNhomTaiSan.FieldGroup = "";
            this.cbbNhomTaiSan.FieldName = "";
            this.cbbNhomTaiSan.Location = new System.Drawing.Point(512, 32);
            this.cbbNhomTaiSan.Margin = new System.Windows.Forms.Padding(4);
            this.cbbNhomTaiSan.Name = "cbbNhomTaiSan";
            this.cbbNhomTaiSan.Properties.AutoHeight = false;
            this.cbbNhomTaiSan.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTaiSan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTaiSan.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTaiSan.Properties.NullText = "";
            this.cbbNhomTaiSan.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTaiSan.Properties.View = this.gridView2;
            this.cbbNhomTaiSan.Size = new System.Drawing.Size(176, 22);
            this.cbbNhomTaiSan.TabIndex = 4;
            this.cbbNhomTaiSan.EditValueChanged += new System.EventHandler(this.cbbNhomTaiSan_EditValueChanged);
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
            this.gridColumn1.Caption = "Tên loại";
            this.gridColumn1.FieldName = "TenNhomTS";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(512, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 27);
            this.label2.TabIndex = 661;
            this.label2.Text = "Nhóm tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(333, 32);
            this.cbbLoaiTaiSan.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(175, 22);
            this.cbbLoaiTaiSan.TabIndex = 3;
            this.cbbLoaiTaiSan.EditValueChanged += new System.EventHandler(this.cbbLoaiTaiSan_EditValueChanged);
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
            this.gridColumn3.Caption = "Tên nhóm";
            this.gridColumn3.FieldName = "TenLoai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(333, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 27);
            this.label3.TabIndex = 659;
            this.label3.Text = "Loại tài sản";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(692, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 27);
            this.label1.TabIndex = 665;
            this.label1.Text = "Tên tài sản";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(692, 33);
            this.txtTenTS.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(168, 22);
            this.txtTenTS.TabIndex = 5;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(867, 29);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(111, 25);
            this.btnTaiDuLieu.TabIndex = 6;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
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
            this.fg.Location = new System.Drawing.Point(0, 65);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1231, 545);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 668;
            // 
            // btnChon
            // 
            this.btnChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnChon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChon.Appearance.Options.UseFont = true;
            this.btnChon.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnChon.Location = new System.Drawing.Point(7, 613);
            this.btnChon.Margin = new System.Windows.Forms.Padding(4);
            this.btnChon.Name = "btnChon";
            this.btnChon.Size = new System.Drawing.Size(136, 31);
            this.btnChon.TabIndex = 9;
            this.btnChon.Text = "&Chọn";
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
            // 
            // cbbChiNhanhQL
            // 
            this.cbbChiNhanhQL.FieldGroup = "";
            this.cbbChiNhanhQL.FieldName = "";
            this.cbbChiNhanhQL.Location = new System.Drawing.Point(7, 32);
            this.cbbChiNhanhQL.Margin = new System.Windows.Forms.Padding(5);
            this.cbbChiNhanhQL.Name = "cbbChiNhanhQL";
            this.cbbChiNhanhQL.Properties.Appearance.Options.UseTextOptions = true;
            this.cbbChiNhanhQL.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.cbbChiNhanhQL.Properties.AutoHeight = false;
            this.cbbChiNhanhQL.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanhQL.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanhQL.Properties.NullText = "";
            this.cbbChiNhanhQL.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.cbbChiNhanhQL.Properties.ShowClearButton = false;
            this.cbbChiNhanhQL.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanhQL.Properties.View = this.gridView4;
            this.cbbChiNhanhQL.Size = new System.Drawing.Size(159, 24);
            this.cbbChiNhanhQL.TabIndex = 1;
            this.cbbChiNhanhQL.EditValueChanged += new System.EventHandler(this.cbbChiNhanhQL_EditValueChanged);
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
            this.gridColumn5.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn5.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridColumn5.Caption = "Chi nhánh";
            this.gridColumn5.FieldName = "TenChiNhanh";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            // 
            // cbbChiNhanhSD
            // 
            this.cbbChiNhanhSD.FieldGroup = "";
            this.cbbChiNhanhSD.FieldName = "";
            this.cbbChiNhanhSD.Location = new System.Drawing.Point(170, 32);
            this.cbbChiNhanhSD.Margin = new System.Windows.Forms.Padding(5);
            this.cbbChiNhanhSD.Name = "cbbChiNhanhSD";
            this.cbbChiNhanhSD.Properties.Appearance.Options.UseTextOptions = true;
            this.cbbChiNhanhSD.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.cbbChiNhanhSD.Properties.AutoHeight = false;
            this.cbbChiNhanhSD.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanhSD.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanhSD.Properties.NullText = "";
            this.cbbChiNhanhSD.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.cbbChiNhanhSD.Properties.ShowClearButton = false;
            this.cbbChiNhanhSD.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanhSD.Properties.View = this.gridView3;
            this.cbbChiNhanhSD.Size = new System.Drawing.Size(159, 24);
            this.cbbChiNhanhSD.TabIndex = 2;
            this.cbbChiNhanhSD.EditValueChanged += new System.EventHandler(this.cbbChiNhanhSD_EditValueChanged);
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
            this.gridColumn2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridColumn2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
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
            this.label4.Location = new System.Drawing.Point(7, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 27);
            this.label4.TabIndex = 705;
            this.label4.Text = "CN quản lý";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(170, 3);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 27);
            this.label5.TabIndex = 706;
            this.label5.Text = "CN sử dụng";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSelectAll.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.Appearance.Options.UseFont = true;
            this.btnSelectAll.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnSelectAll.Location = new System.Drawing.Point(151, 613);
            this.btnSelectAll.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(136, 31);
            this.btnSelectAll.TabIndex = 10;
            this.btnSelectAll.Text = "&Chọn tất cả";
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // frmChonTaiSanChiNhanh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 649);
            this.Controls.Add(this.btnSelectAll);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbbChiNhanhSD);
            this.Controls.Add(this.cbbChiNhanhQL);
            this.Controls.Add(this.btnChon);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTenTS);
            this.Controls.Add(this.cbbNhomTaiSan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmChonTaiSanChiNhanh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn tài sản: ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmChonTaiSanChiNhanh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhQL.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhSD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnChon;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanhQL;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanhSD;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucButton btnSelectAll;
    }
}