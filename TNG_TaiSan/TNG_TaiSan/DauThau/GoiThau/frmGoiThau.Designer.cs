namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    partial class frmGoiThau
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGoiThau));
            this.cbbNam = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.cbbLoaiTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.label4 = new System.Windows.Forms.Label();
            this.fg_GoiThau = new VSCM.Base.Controls.ucFlexGrid();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnTaoDon = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_TienLuong = new VSCM.Base.Controls.ucFlexGrid();
            this.btnThemTienLuong = new VSCM.Base.Controls.ucButton();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_HoSo = new VSCM.Base.Controls.ucFlexGrid();
            this.btnBaoGia = new VSCM.Base.Controls.ucButton();
            this.btnXoaHoSo = new VSCM.Base.Controls.ucButton();
            this.btnSuaHoSo = new VSCM.Base.Controls.ucButton();
            this.btnThemMoiHoSo = new VSCM.Base.Controls.ucButton();
            this.xtraTabPage3 = new DevExpress.XtraTab.XtraTabPage();
            this.btnLuaChon = new VSCM.Base.Controls.ucButton();
            this.fg_KetQua = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_GoiThau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TienLuong)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_HoSo)).BeginInit();
            this.xtraTabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_KetQua)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbNam
            // 
            this.cbbNam.BackColor = System.Drawing.SystemColors.Window;
            this.cbbNam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbNam.FormattingEnabled = true;
            this.cbbNam.Location = new System.Drawing.Point(3, 31);
            this.cbbNam.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbbNam.Name = "cbbNam";
            this.cbbNam.Size = new System.Drawing.Size(199, 24);
            this.cbbNam.TabIndex = 367;
            this.cbbNam.SelectedIndexChanged += new System.EventHandler(this.cbbNam_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(199, 28);
            this.label2.TabIndex = 366;
            this.label2.Text = "Năm";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbLoaiTS);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Controls.Add(this.label4);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_GoiThau);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbNam);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1160, 648);
            this.splitContainerControl1.SplitterPosition = 312;
            this.splitContainerControl1.TabIndex = 368;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // cbbLoaiTS
            // 
            this.cbbLoaiTS.FieldGroup = "";
            this.cbbLoaiTS.FieldName = "";
            this.cbbLoaiTS.Location = new System.Drawing.Point(205, 31);
            this.cbbLoaiTS.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cbbLoaiTS.Name = "cbbLoaiTS";
            this.cbbLoaiTS.Properties.AutoHeight = false;
            this.cbbLoaiTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiTS.Properties.DisplayMember = "TenLoai";
            this.cbbLoaiTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiTS.Properties.NullText = "";
            this.cbbLoaiTS.Properties.ValueMember = "ID_LoaiTaiSan";
            this.cbbLoaiTS.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbLoaiTS.Size = new System.Drawing.Size(216, 21);
            this.cbbLoaiTS.TabIndex = 642;
            this.cbbLoaiTS.EditValueChanged += new System.EventHandler(this.cbbLoaiTS_EditValueChanged);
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
            this.gridColumn1.Caption = "Loại tài sản";
            this.gridColumn1.FieldName = "TenLoai";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(425, 31);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(108, 26);
            this.btnTaiDuLieu.TabIndex = 641;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // ucPheDuyet1
            // 
            this.ucPheDuyet1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ucPheDuyet1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucPheDuyet1.idKho = 0;
            this.ucPheDuyet1.idLoaiPhieuNhap = 0;
            this.ucPheDuyet1.idLoaiPhieuXuat = 0;
            this.ucPheDuyet1.idThongTin = null;
            this.ucPheDuyet1.Location = new System.Drawing.Point(296, 280);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(862, 33);
            this.ucPheDuyet1.TabIndex = 640;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_KhongDuyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyetXong_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(205, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(215, 27);
            this.label4.TabIndex = 638;
            this.label4.Text = "Loại tài sản";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fg_GoiThau
            // 
            this.fg_GoiThau.AllowFiltering = true;
            this.fg_GoiThau.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_GoiThau.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_GoiThau.ColumnInfo = resources.GetString("fg_GoiThau.ColumnInfo");
            this.fg_GoiThau.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_GoiThau.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_GoiThau.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_GoiThau.Location = new System.Drawing.Point(3, 63);
            this.fg_GoiThau.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fg_GoiThau.Name = "fg_GoiThau";
            this.fg_GoiThau.Rows.Count = 1;
            this.fg_GoiThau.Rows.DefaultSize = 20;
            this.fg_GoiThau.Rows.MinSize = 18;
            this.fg_GoiThau.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_GoiThau.Size = new System.Drawing.Size(1152, 211);
            this.fg_GoiThau.StyleInfo = resources.GetString("fg_GoiThau.StyleInfo");
            this.fg_GoiThau.TabIndex = 627;
            this.fg_GoiThau.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_GoiThau_BeforeEdit);
            this.fg_GoiThau.Click += new System.EventHandler(this.fg_GoiThau_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.Location = new System.Drawing.Point(115, 283);
            this.btnSua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(87, 25);
            this.btnSua.TabIndex = 625;
            this.btnSua.Text = "&Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoDon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDon.Appearance.Options.UseFont = true;
            this.btnTaoDon.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnTaoDon.Location = new System.Drawing.Point(6, 283);
            this.btnTaoDon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(103, 25);
            this.btnTaoDon.TabIndex = 624;
            this.btnTaoDon.Text = "&Thêm mới";
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(205, 283);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(86, 25);
            this.btnXoa.TabIndex = 626;
            this.btnXoa.Text = "&Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1160, 331);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage3});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fg_TienLuong);
            this.xtraTabPage1.Controls.Add(this.btnThemTienLuong);
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1154, 299);
            this.xtraTabPage1.Text = "1.Tiên lượng chào giá";
            // 
            // fg_TienLuong
            // 
            this.fg_TienLuong.AllowFiltering = true;
            this.fg_TienLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_TienLuong.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TienLuong.ColumnInfo = resources.GetString("fg_TienLuong.ColumnInfo");
            this.fg_TienLuong.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TienLuong.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TienLuong.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TienLuong.Location = new System.Drawing.Point(-1, 1);
            this.fg_TienLuong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fg_TienLuong.Name = "fg_TienLuong";
            this.fg_TienLuong.Rows.Count = 1;
            this.fg_TienLuong.Rows.DefaultSize = 20;
            this.fg_TienLuong.Rows.MinSize = 18;
            this.fg_TienLuong.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg_TienLuong.Size = new System.Drawing.Size(1152, 256);
            this.fg_TienLuong.StyleInfo = resources.GetString("fg_TienLuong.StyleInfo");
            this.fg_TienLuong.TabIndex = 629;
            this.fg_TienLuong.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_TienLuong_BeforeEdit);
            this.fg_TienLuong.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_TienLuong_KeyUp);
            // 
            // btnThemTienLuong
            // 
            this.btnThemTienLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemTienLuong.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemTienLuong.Appearance.Options.UseFont = true;
            this.btnThemTienLuong.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemTienLuong.Location = new System.Drawing.Point(3, 264);
            this.btnThemTienLuong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemTienLuong.Name = "btnThemTienLuong";
            this.btnThemTienLuong.Size = new System.Drawing.Size(134, 31);
            this.btnThemTienLuong.TabIndex = 627;
            this.btnThemTienLuong.Text = "&Thêm tiên lượng";
            this.btnThemTienLuong.Click += new System.EventHandler(this.btnThemTienLuong_Click);
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fg_HoSo);
            this.xtraTabPage2.Controls.Add(this.btnBaoGia);
            this.xtraTabPage2.Controls.Add(this.btnXoaHoSo);
            this.xtraTabPage2.Controls.Add(this.btnSuaHoSo);
            this.xtraTabPage2.Controls.Add(this.btnThemMoiHoSo);
            this.xtraTabPage2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1154, 299);
            this.xtraTabPage2.Text = "2. Hồ sơ dự thầu";
            // 
            // fg_HoSo
            // 
            this.fg_HoSo.AllowFiltering = true;
            this.fg_HoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_HoSo.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_HoSo.ColumnInfo = resources.GetString("fg_HoSo.ColumnInfo");
            this.fg_HoSo.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_HoSo.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_HoSo.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_HoSo.Location = new System.Drawing.Point(-1, 0);
            this.fg_HoSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fg_HoSo.Name = "fg_HoSo";
            this.fg_HoSo.Rows.Count = 1;
            this.fg_HoSo.Rows.DefaultSize = 20;
            this.fg_HoSo.Rows.MinSize = 18;
            this.fg_HoSo.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_HoSo.Size = new System.Drawing.Size(1153, 252);
            this.fg_HoSo.StyleInfo = resources.GetString("fg_HoSo.StyleInfo");
            this.fg_HoSo.TabIndex = 633;
            this.fg_HoSo.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_HoSo_BeforeEdit);
            this.fg_HoSo.DoubleClick += new System.EventHandler(this.fg_HoSo_DoubleClick);
            // 
            // btnBaoGia
            // 
            this.btnBaoGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBaoGia.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoGia.Appearance.Options.UseFont = true;
            this.btnBaoGia.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnBaoGia.Location = new System.Drawing.Point(295, 260);
            this.btnBaoGia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnBaoGia.Name = "btnBaoGia";
            this.btnBaoGia.Size = new System.Drawing.Size(83, 31);
            this.btnBaoGia.TabIndex = 632;
            this.btnBaoGia.Text = "&Báo giá";
            this.btnBaoGia.Click += new System.EventHandler(this.btnBaoGia_Click);
            // 
            // btnXoaHoSo
            // 
            this.btnXoaHoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoaHoSo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaHoSo.Appearance.Options.UseFont = true;
            this.btnXoaHoSo.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoaHoSo.Location = new System.Drawing.Point(211, 260);
            this.btnXoaHoSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnXoaHoSo.Name = "btnXoaHoSo";
            this.btnXoaHoSo.Size = new System.Drawing.Size(77, 31);
            this.btnXoaHoSo.TabIndex = 631;
            this.btnXoaHoSo.Text = "&Xoá";
            this.btnXoaHoSo.Click += new System.EventHandler(this.btnXoaHoSo_Click);
            // 
            // btnSuaHoSo
            // 
            this.btnSuaHoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSuaHoSo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaHoSo.Appearance.Options.UseFont = true;
            this.btnSuaHoSo.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSuaHoSo.Location = new System.Drawing.Point(142, 260);
            this.btnSuaHoSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSuaHoSo.Name = "btnSuaHoSo";
            this.btnSuaHoSo.Size = new System.Drawing.Size(63, 31);
            this.btnSuaHoSo.TabIndex = 630;
            this.btnSuaHoSo.Text = "&Sửa";
            this.btnSuaHoSo.Click += new System.EventHandler(this.btnSuaHoSo_Click);
            // 
            // btnThemMoiHoSo
            // 
            this.btnThemMoiHoSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemMoiHoSo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMoiHoSo.Appearance.Options.UseFont = true;
            this.btnThemMoiHoSo.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemMoiHoSo.Location = new System.Drawing.Point(3, 260);
            this.btnThemMoiHoSo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnThemMoiHoSo.Name = "btnThemMoiHoSo";
            this.btnThemMoiHoSo.Size = new System.Drawing.Size(134, 31);
            this.btnThemMoiHoSo.TabIndex = 629;
            this.btnThemMoiHoSo.Text = "&Thêm hồ sơ";
            this.btnThemMoiHoSo.Click += new System.EventHandler(this.btnThemMoiHoSo_Click);
            // 
            // xtraTabPage3
            // 
            this.xtraTabPage3.Controls.Add(this.btnLuaChon);
            this.xtraTabPage3.Controls.Add(this.fg_KetQua);
            this.xtraTabPage3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.xtraTabPage3.Name = "xtraTabPage3";
            this.xtraTabPage3.Size = new System.Drawing.Size(1154, 299);
            this.xtraTabPage3.Text = "3. Kết quả lựa chọn chào giá";
            // 
            // btnLuaChon
            // 
            this.btnLuaChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuaChon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuaChon.Appearance.Options.UseFont = true;
            this.btnLuaChon.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnLuaChon.Location = new System.Drawing.Point(0, 260);
            this.btnLuaChon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLuaChon.Name = "btnLuaChon";
            this.btnLuaChon.Size = new System.Drawing.Size(140, 31);
            this.btnLuaChon.TabIndex = 633;
            this.btnLuaChon.Text = "&Lựa chọn chào giá";
            this.btnLuaChon.Click += new System.EventHandler(this.btnLuaChon_Click);
            // 
            // fg_KetQua
            // 
            this.fg_KetQua.AllowFiltering = true;
            this.fg_KetQua.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_KetQua.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_KetQua.ColumnInfo = resources.GetString("fg_KetQua.ColumnInfo");
            this.fg_KetQua.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_KetQua.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_KetQua.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_KetQua.Location = new System.Drawing.Point(0, 0);
            this.fg_KetQua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fg_KetQua.Name = "fg_KetQua";
            this.fg_KetQua.Rows.Count = 1;
            this.fg_KetQua.Rows.DefaultSize = 20;
            this.fg_KetQua.Rows.MinSize = 18;
            this.fg_KetQua.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_KetQua.Size = new System.Drawing.Size(1152, 252);
            this.fg_KetQua.StyleInfo = resources.GetString("fg_KetQua.StyleInfo");
            this.fg_KetQua.TabIndex = 0;
            this.fg_KetQua.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_KetQua_BeforeEdit);
            // 
            // frmGoiThau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 648);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmGoiThau";
            this.Text = "Danh sách gói thầu";
            this.Load += new System.EventHandler(this.frmGoiThau_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_GoiThau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TienLuong)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_HoSo)).EndInit();
            this.xtraTabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_KetQua)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbNam;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage3;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnTaoDon;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucButton btnThemTienLuong;
        private VSCM.Base.Controls.ucButton btnBaoGia;
        private VSCM.Base.Controls.ucButton btnXoaHoSo;
        private VSCM.Base.Controls.ucButton btnSuaHoSo;
        private VSCM.Base.Controls.ucButton btnThemMoiHoSo;
        private VSCM.Base.Controls.ucFlexGrid fg_GoiThau;
        private VSCM.Base.Controls.ucFlexGrid fg_TienLuong;
        private VSCM.Base.Controls.ucFlexGrid fg_HoSo;
        private VSCM.Base.Controls.ucButton btnLuaChon;
        private VSCM.Base.Controls.ucFlexGrid fg_KetQua;
        private System.Windows.Forms.Label label4;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTS;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
    }
}