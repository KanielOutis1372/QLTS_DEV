namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_TheoDoiKhauHao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_TheoDoiKhauHao));
            this.cbbNamKhauHaoChiNhanh = new System.Windows.Forms.ComboBox();
            this.fg_TheoDoiKhauHaoChiNhanh = new VSCM.Base.Controls.ucFlexGrid();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNgayXet = new System.Windows.Forms.Label();
            this.cbbNgayChot = new System.Windows.Forms.DateTimePicker();
            this.cbbNhomTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView6 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.fg_TheoDoiKhauHaoTaiSan = new VSCM.Base.Controls.ucFlexGrid();
            this.label7 = new System.Windows.Forms.Label();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_ChotKhauHao = new DevExpress.XtraEditors.SimpleButton();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheoDoiKhauHaoChiNhanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheoDoiKhauHaoTaiSan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbNamKhauHaoChiNhanh
            // 
            this.cbbNamKhauHaoChiNhanh.FormattingEnabled = true;
            this.cbbNamKhauHaoChiNhanh.Location = new System.Drawing.Point(2, 32);
            this.cbbNamKhauHaoChiNhanh.Name = "cbbNamKhauHaoChiNhanh";
            this.cbbNamKhauHaoChiNhanh.Size = new System.Drawing.Size(116, 21);
            this.cbbNamKhauHaoChiNhanh.TabIndex = 725;
            this.cbbNamKhauHaoChiNhanh.SelectedIndexChanged += new System.EventHandler(this.cbbNamKhauHaoChiNhanh_SelectedIndexChanged);
            // 
            // fg_TheoDoiKhauHaoChiNhanh
            // 
            this.fg_TheoDoiKhauHaoChiNhanh.AllowFiltering = true;
            this.fg_TheoDoiKhauHaoChiNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_TheoDoiKhauHaoChiNhanh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TheoDoiKhauHaoChiNhanh.ColumnInfo = resources.GetString("fg_TheoDoiKhauHaoChiNhanh.ColumnInfo");
            this.fg_TheoDoiKhauHaoChiNhanh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TheoDoiKhauHaoChiNhanh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TheoDoiKhauHaoChiNhanh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TheoDoiKhauHaoChiNhanh.Location = new System.Drawing.Point(2, 55);
            this.fg_TheoDoiKhauHaoChiNhanh.Margin = new System.Windows.Forms.Padding(2);
            this.fg_TheoDoiKhauHaoChiNhanh.Name = "fg_TheoDoiKhauHaoChiNhanh";
            this.fg_TheoDoiKhauHaoChiNhanh.Rows.Count = 2;
            this.fg_TheoDoiKhauHaoChiNhanh.Rows.DefaultSize = 20;
            this.fg_TheoDoiKhauHaoChiNhanh.Rows.Fixed = 2;
            this.fg_TheoDoiKhauHaoChiNhanh.Rows.MinSize = 18;
            this.fg_TheoDoiKhauHaoChiNhanh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_TheoDoiKhauHaoChiNhanh.Size = new System.Drawing.Size(1394, 120);
            this.fg_TheoDoiKhauHaoChiNhanh.StyleInfo = resources.GetString("fg_TheoDoiKhauHaoChiNhanh.StyleInfo");
            this.fg_TheoDoiKhauHaoChiNhanh.TabIndex = 718;
            this.fg_TheoDoiKhauHaoChiNhanh.Click += new System.EventHandler(this.fg_TheoDoiKhauHaoChiNhanh_Click);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.simpleButton1.Location = new System.Drawing.Point(123, 32);
            this.simpleButton1.Margin = new System.Windows.Forms.Padding(2);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(91, 21);
            this.simpleButton1.TabIndex = 713;
            this.simpleButton1.Text = "Tải Dữ Liệu";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(2, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 22);
            this.label3.TabIndex = 711;
            this.label3.Text = "Năm";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNgayXet
            // 
            this.lblNgayXet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.lblNgayXet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblNgayXet.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayXet.ForeColor = System.Drawing.Color.White;
            this.lblNgayXet.Location = new System.Drawing.Point(127, 10);
            this.lblNgayXet.Name = "lblNgayXet";
            this.lblNgayXet.Size = new System.Drawing.Size(132, 22);
            this.lblNgayXet.TabIndex = 727;
            this.lblNgayXet.Text = "Ngày xem khấu hao";
            this.lblNgayXet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbNgayChot
            // 
            this.cbbNgayChot.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbNgayChot.CustomFormat = "dd/MM/yyyy";
            this.cbbNgayChot.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cbbNgayChot.Location = new System.Drawing.Point(127, 34);
            this.cbbNgayChot.Name = "cbbNgayChot";
            this.cbbNgayChot.Size = new System.Drawing.Size(132, 20);
            this.cbbNgayChot.TabIndex = 726;
            this.cbbNgayChot.Tag = "0";
            this.cbbNgayChot.ValueChanged += new System.EventHandler(this.cbbNgayChot_ValueChanged);
            // 
            // cbbNhomTS
            // 
            this.cbbNhomTS.FieldGroup = "";
            this.cbbNhomTS.FieldName = "";
            this.cbbNhomTS.Location = new System.Drawing.Point(409, 33);
            this.cbbNhomTS.Name = "cbbNhomTS";
            this.cbbNhomTS.Properties.AutoHeight = false;
            this.cbbNhomTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTS.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTS.Properties.NullText = "";
            this.cbbNhomTS.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTS.Properties.View = this.gridView3;
            this.cbbNhomTS.Size = new System.Drawing.Size(104, 22);
            this.cbbNhomTS.TabIndex = 723;
            this.cbbNhomTS.EditValueChanged += new System.EventHandler(this.cbbNhomTS_EditValueChanged);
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
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(409, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 22);
            this.label2.TabIndex = 722;
            this.label2.Text = "Nhóm tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(261, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 22);
            this.label5.TabIndex = 720;
            this.label5.Text = "Loại tài sản";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(261, 33);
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
            this.cbbLoaiTaiSan.Properties.View = this.gridView6;
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(146, 22);
            this.cbbLoaiTaiSan.TabIndex = 721;
            this.cbbLoaiTaiSan.Tag = "0";
            this.cbbLoaiTaiSan.EditValueChanged += new System.EventHandler(this.cbbLoaiTaiSan_EditValueChanged);
            // 
            // gridView6
            // 
            this.gridView6.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn6});
            this.gridView6.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView6.Name = "gridView6";
            this.gridView6.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView6.OptionsView.ShowGroupPanel = false;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(2, 34);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(2);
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
            this.cbbChiNhanh.Properties.View = this.gridView2;
            this.cbbChiNhanh.Size = new System.Drawing.Size(123, 21);
            this.cbbChiNhanh.TabIndex = 719;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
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
            // fg_TheoDoiKhauHaoTaiSan
            // 
            this.fg_TheoDoiKhauHaoTaiSan.AllowFiltering = true;
            this.fg_TheoDoiKhauHaoTaiSan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_TheoDoiKhauHaoTaiSan.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TheoDoiKhauHaoTaiSan.ColumnInfo = resources.GetString("fg_TheoDoiKhauHaoTaiSan.ColumnInfo");
            this.fg_TheoDoiKhauHaoTaiSan.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TheoDoiKhauHaoTaiSan.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TheoDoiKhauHaoTaiSan.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TheoDoiKhauHaoTaiSan.Location = new System.Drawing.Point(2, 60);
            this.fg_TheoDoiKhauHaoTaiSan.Margin = new System.Windows.Forms.Padding(2);
            this.fg_TheoDoiKhauHaoTaiSan.Name = "fg_TheoDoiKhauHaoTaiSan";
            this.fg_TheoDoiKhauHaoTaiSan.Rows.Count = 1;
            this.fg_TheoDoiKhauHaoTaiSan.Rows.DefaultSize = 20;
            this.fg_TheoDoiKhauHaoTaiSan.Rows.MinSize = 18;
            this.fg_TheoDoiKhauHaoTaiSan.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_TheoDoiKhauHaoTaiSan.Size = new System.Drawing.Size(1394, 450);
            this.fg_TheoDoiKhauHaoTaiSan.StyleInfo = resources.GetString("fg_TheoDoiKhauHaoTaiSan.StyleInfo");
            this.fg_TheoDoiKhauHaoTaiSan.TabIndex = 717;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(2, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(123, 22);
            this.label7.TabIndex = 709;
            this.label7.Text = "Chi nhánh";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(516, 32);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(92, 22);
            this.btnTaiDuLieu.TabIndex = 708;
            this.btnTaiDuLieu.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.fg_TheoDoiKhauHaoChiNhanh);
            this.splitContainer1.Panel1.Controls.Add(this.cbbNamKhauHaoChiNhanh);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.simpleButton1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_ChotKhauHao);
            this.splitContainer1.Panel2.Controls.Add(this.fg_TheoDoiKhauHaoTaiSan);
            this.splitContainer1.Panel2.Controls.Add(this.lblNgayXet);
            this.splitContainer1.Panel2.Controls.Add(this.cbbNgayChot);
            this.splitContainer1.Panel2.Controls.Add(this.btnTaiDuLieu);
            this.splitContainer1.Panel2.Controls.Add(this.label7);
            this.splitContainer1.Panel2.Controls.Add(this.cbbChiNhanh);
            this.splitContainer1.Panel2.Controls.Add(this.cbbNhomTS);
            this.splitContainer1.Panel2.Controls.Add(this.cbbLoaiTaiSan);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Size = new System.Drawing.Size(1398, 702);
            this.splitContainer1.SplitterDistance = 177;
            this.splitContainer1.TabIndex = 705;
            // 
            // btn_ChotKhauHao
            // 
            this.btn_ChotKhauHao.Image = global::TNG_TaiSan.Properties.Resources.ico_Download1;
            this.btn_ChotKhauHao.Location = new System.Drawing.Point(612, 32);
            this.btn_ChotKhauHao.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ChotKhauHao.Name = "btn_ChotKhauHao";
            this.btn_ChotKhauHao.Size = new System.Drawing.Size(128, 22);
            this.btn_ChotKhauHao.TabIndex = 728;
            this.btn_ChotKhauHao.Text = "Chốt khấu hao";
            this.btn_ChotKhauHao.Click += new System.EventHandler(this.btn_ChotKhauHao_Click_1);
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Chi nhánh";
            this.gridColumn3.FieldName = "TenChiNhanh";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Nhóm tài sản";
            this.gridColumn2.FieldName = "TenNhomTS";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Loại tài sản";
            this.gridColumn6.FieldName = "TenLoai";
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 0;
            // 
            // frmBC_TheoDoiKhauHao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1398, 702);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmBC_TheoDoiKhauHao";
            this.Text = "Báo cáo khấu hao";
            this.Load += new System.EventHandler(this.frmBC_TheoDoiKhauHao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheoDoiKhauHaoChiNhanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheoDoiKhauHaoTaiSan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label7;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucFlexGrid fg_TheoDoiKhauHaoTaiSan;
        private VSCM.Base.Controls.ucFlexGrid fg_TheoDoiKhauHaoChiNhanh;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTS;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private System.Windows.Forms.ComboBox cbbNamKhauHaoChiNhanh;
        private System.Windows.Forms.Label lblNgayXet;
        private System.Windows.Forms.DateTimePicker cbbNgayChot;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private DevExpress.XtraEditors.SimpleButton btn_ChotKhauHao;
    }
}