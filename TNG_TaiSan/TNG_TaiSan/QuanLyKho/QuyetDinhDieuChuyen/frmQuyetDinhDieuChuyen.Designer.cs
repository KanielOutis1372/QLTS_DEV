namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    partial class frmQuyetDinhDieuChuyen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuyetDinhDieuChuyen));
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanhGui = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSoDon = new VSCM.Base.Controls.ucTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbLoai = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnXemIn = new DevExpress.XtraEditors.SimpleButton();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnThemMoi = new VSCM.Base.Controls.ucButton();
            this.fg_DanhSach = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fg_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fgTheTaiSan = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhGui.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSach)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgTheTaiSan)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 4);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 27);
            this.label3.TabIndex = 382;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanhGui
            // 
            this.cbbChiNhanhGui.FieldGroup = "";
            this.cbbChiNhanhGui.FieldName = "";
            this.cbbChiNhanhGui.Location = new System.Drawing.Point(3, 32);
            this.cbbChiNhanhGui.Margin = new System.Windows.Forms.Padding(4);
            this.cbbChiNhanhGui.Name = "cbbChiNhanhGui";
            this.cbbChiNhanhGui.Properties.AutoHeight = false;
            this.cbbChiNhanhGui.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanhGui.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanhGui.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanhGui.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanhGui.Properties.NullText = "";
            this.cbbChiNhanhGui.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanhGui.Properties.View = this.gridView3;
            this.cbbChiNhanhGui.Size = new System.Drawing.Size(171, 24);
            this.cbbChiNhanhGui.TabIndex = 383;
            this.cbbChiNhanhGui.EditValueChanged += new System.EventHandler(this.cbbChiNhanhGui_EditValueChanged);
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
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.label4);
            this.splitContainerControl1.Panel1.Controls.Add(this.txtSoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbTrangThai);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbLoai);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXemIn);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnThemMoi);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_DanhSach);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbChiNhanhGui);
            this.splitContainerControl1.Panel1.Controls.Add(this.label3);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1211, 640);
            this.splitContainerControl1.SplitterPosition = 371;
            this.splitContainerControl1.TabIndex = 387;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(499, 4);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 27);
            this.label4.TabIndex = 439;
            this.label4.Text = "Số quyết định";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoDon
            // 
            this.txtSoDon.FieldGroup = "";
            this.txtSoDon.FieldName = "";
            this.txtSoDon.Location = new System.Drawing.Point(499, 32);
            this.txtSoDon.Name = "txtSoDon";
            this.txtSoDon.Properties.AutoHeight = false;
            this.txtSoDon.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoDon.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoDon.Properties.Name = "fProperties";
            this.txtSoDon.Size = new System.Drawing.Size(150, 24);
            this.txtSoDon.TabIndex = 440;
            this.txtSoDon.Tag = "SoQuyetDinh";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(347, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 27);
            this.label1.TabIndex = 438;
            this.label1.Text = "Trạng thái";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(347, 32);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.AutoHeight = false;
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TenDanhMuc";
            this.cbbTrangThai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThai.Properties.NullText = "";
            this.cbbTrangThai.Properties.ValueMember = "ID";
            this.cbbTrangThai.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbTrangThai.Size = new System.Drawing.Size(150, 24);
            this.cbbTrangThai.TabIndex = 437;
            this.cbbTrangThai.EditValueChanged += new System.EventHandler(this.cbbTrangThai_EditValueChanged);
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
            this.gridColumn1.Caption = "Trạng thái";
            this.gridColumn1.FieldName = "TenDanhMuc";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // cbbLoai
            // 
            this.cbbLoai.BackColor = System.Drawing.SystemColors.Window;
            this.cbbLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLoai.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbbLoai.Items.AddRange(new object[] {
            "Gửi",
            "Nhận"});
            this.cbbLoai.Location = new System.Drawing.Point(175, 32);
            this.cbbLoai.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbbLoai.Name = "cbbLoai";
            this.cbbLoai.Size = new System.Drawing.Size(169, 24);
            this.cbbLoai.TabIndex = 436;
            this.cbbLoai.SelectedIndexChanged += new System.EventHandler(this.cbbLoai_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(175, 4);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 27);
            this.label2.TabIndex = 434;
            this.label2.Text = "Loại phiếu";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnXemIn
            // 
            this.btnXemIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnXemIn.Location = new System.Drawing.Point(761, 25);
            this.btnXemIn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXemIn.Name = "btnXemIn";
            this.btnXemIn.Size = new System.Drawing.Size(109, 31);
            this.btnXemIn.TabIndex = 433;
            this.btnXemIn.Text = "Xem In";
            this.btnXemIn.Click += new System.EventHandler(this.btnXemIn_Click);
            // 
            // ucPheDuyet1
            // 
            this.ucPheDuyet1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ucPheDuyet1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucPheDuyet1.idKho = 0;
            this.ucPheDuyet1.idLoaiPhieuNhap = 0;
            this.ucPheDuyet1.idLoaiPhieuXuat = 0;
            this.ucPheDuyet1.idThongTin = null;
            this.ucPheDuyet1.Location = new System.Drawing.Point(334, 325);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(1031, 38);
            this.ucPheDuyet1.TabIndex = 432;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_KhongDuyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(227, 325);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 31);
            this.btnXoa.TabIndex = 431;
            this.btnXoa.Text = "&Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit1;
            this.btnSua.Location = new System.Drawing.Point(123, 325);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 31);
            this.btnSua.TabIndex = 430;
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemMoi.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMoi.Appearance.Options.UseFont = true;
            this.btnThemMoi.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemMoi.Location = new System.Drawing.Point(3, 325);
            this.btnThemMoi.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(116, 31);
            this.btnThemMoi.TabIndex = 429;
            this.btnThemMoi.Text = "&Thêm mới";
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // fg_DanhSach
            // 
            this.fg_DanhSach.AllowEditing = false;
            this.fg_DanhSach.AllowFiltering = true;
            this.fg_DanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_DanhSach.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DanhSach.ColumnInfo = resources.GetString("fg_DanhSach.ColumnInfo");
            this.fg_DanhSach.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DanhSach.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DanhSach.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DanhSach.Location = new System.Drawing.Point(3, 63);
            this.fg_DanhSach.Margin = new System.Windows.Forms.Padding(4);
            this.fg_DanhSach.Name = "fg_DanhSach";
            this.fg_DanhSach.Rows.Count = 1;
            this.fg_DanhSach.Rows.DefaultSize = 20;
            this.fg_DanhSach.Rows.MinSize = 18;
            this.fg_DanhSach.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DanhSach.Size = new System.Drawing.Size(1203, 256);
            this.fg_DanhSach.StyleInfo = resources.GetString("fg_DanhSach.StyleInfo");
            this.fg_DanhSach.TabIndex = 387;
            this.fg_DanhSach.Click += new System.EventHandler(this.fg_DanhSach_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(652, 25);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(107, 31);
            this.btnTaiDuLieu.TabIndex = 386;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1211, 264);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_ChiTiet);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(1203, 235);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1.Tài sản điều chuyển";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fg_ChiTiet
            // 
            this.fg_ChiTiet.AllowEditing = false;
            this.fg_ChiTiet.AllowFiltering = true;
            this.fg_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTiet.ColumnInfo = resources.GetString("fg_ChiTiet.ColumnInfo");
            this.fg_ChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTiet.Location = new System.Drawing.Point(4, 4);
            this.fg_ChiTiet.Margin = new System.Windows.Forms.Padding(4);
            this.fg_ChiTiet.Name = "fg_ChiTiet";
            this.fg_ChiTiet.Rows.Count = 1;
            this.fg_ChiTiet.Rows.DefaultSize = 20;
            this.fg_ChiTiet.Rows.MinSize = 18;
            this.fg_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTiet.Size = new System.Drawing.Size(1195, 227);
            this.fg_ChiTiet.StyleInfo = resources.GetString("fg_ChiTiet.StyleInfo");
            this.fg_ChiTiet.TabIndex = 403;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fgTheTaiSan);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage2.Size = new System.Drawing.Size(1203, 235);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. Danh sách thẻ tái sản";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fgTheTaiSan
            // 
            this.fgTheTaiSan.AllowEditing = false;
            this.fgTheTaiSan.AllowFiltering = true;
            this.fgTheTaiSan.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgTheTaiSan.ColumnInfo = resources.GetString("fgTheTaiSan.ColumnInfo");
            this.fgTheTaiSan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgTheTaiSan.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgTheTaiSan.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgTheTaiSan.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgTheTaiSan.Location = new System.Drawing.Point(3, 2);
            this.fgTheTaiSan.Margin = new System.Windows.Forms.Padding(4);
            this.fgTheTaiSan.Name = "fgTheTaiSan";
            this.fgTheTaiSan.Rows.Count = 1;
            this.fgTheTaiSan.Rows.DefaultSize = 20;
            this.fgTheTaiSan.Rows.MinSize = 18;
            this.fgTheTaiSan.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgTheTaiSan.Size = new System.Drawing.Size(1197, 231);
            this.fgTheTaiSan.StyleInfo = resources.GetString("fgTheTaiSan.StyleInfo");
            this.fgTheTaiSan.TabIndex = 642;
            this.fgTheTaiSan.DoubleClick += new System.EventHandler(this.fgTheTaiSan_DoubleClick);
            // 
            // frmQuyetDinhDieuChuyen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1211, 640);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmQuyetDinhDieuChuyen";
            this.Text = "frmQuyetDinhDieuChuyen";
            this.Load += new System.EventHandler(this.frmQuyetDinhDieuChuyen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanhGui.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSach)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgTheTaiSan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanhGui;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucFlexGrid fg_DanhSach;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnThemMoi;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
        private DevExpress.XtraEditors.SimpleButton btnXemIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbLoai;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fgTheTaiSan;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucTextBox txtSoDon;
    }
}