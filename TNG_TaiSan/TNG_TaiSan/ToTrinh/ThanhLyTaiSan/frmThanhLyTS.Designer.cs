namespace TNG_TaiSan.ThanhLyTaiSan
{
    partial class frmThanhLyTS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThanhLyTS));
            this.label6 = new System.Windows.Forms.Label();
            this.cbTK_CN = new VSCM.Base.Controls.ucComboBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbNguoiTao = new VSCM.Base.Controls.ucComboBox();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.cboTrangThai = new VSCM.Base.Controls.ucComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.fgDS = new VSCM.Base.Controls.ucFlexGrid();
            this.btnPheDuyet1 = new System.Windows.Forms.Button();
            this.btnTrinhDuyet = new System.Windows.Forms.Button();
            this.btnHuyPheDuyet1 = new System.Windows.Forms.Button();
            this.btnHuyTrinhDuyet = new System.Windows.Forms.Button();
            this.btnInDon = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnTaoDon = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnPD2 = new System.Windows.Forms.Button();
            this.btnHuyPD2 = new System.Windows.Forms.Button();
            this.btnPD3 = new System.Windows.Forms.Button();
            this.btnHuyPD3 = new System.Windows.Forms.Button();
            this.btnPD4 = new System.Windows.Forms.Button();
            this.btnHuyPD4 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.fgTS = new VSCM.Base.Controls.ucFlexGrid();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSo_TT = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtND = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbbTenTS = new VSCM.Base.Controls.ucComboBox();
            this.txtKyHieu = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cbTK_CN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbNguoiTao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTrangThai)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgDS)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgTS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTenTS)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(304, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 22);
            this.label6.TabIndex = 578;
            this.label6.Text = "Chi nhánh";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbTK_CN
            // 
            this.cbTK_CN.AddItemSeparator = ';';
            this.cbTK_CN.AutoSize = false;
            this.cbTK_CN.Caption = "";
            this.cbTK_CN.CaptionHeight = 0;
            this.cbTK_CN.CaptionVisible = false;
            this.cbTK_CN.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbTK_CN.ColumnCaptionHeight = 17;
            this.cbTK_CN.ColumnFooterHeight = 17;
            this.cbTK_CN.ColumnHeaders = false;
            this.cbTK_CN.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cbTK_CN.ContentHeight = 14;
            this.cbTK_CN.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cbTK_CN.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cbTK_CN.EditorBackColor = System.Drawing.SystemColors.Window;
            this.cbTK_CN.EditorFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTK_CN.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cbTK_CN.EditorHeight = 14;
            this.cbTK_CN.ExtendRightColumn = true;
            this.cbTK_CN.FieldGroup = "";
            this.cbTK_CN.FieldName = "";
            this.cbTK_CN.Images.Add(((System.Drawing.Image)(resources.GetObject("cbTK_CN.Images"))));
            this.cbTK_CN.ItemHeight = 15;
            this.cbTK_CN.Location = new System.Drawing.Point(304, 25);
            this.cbTK_CN.MatchEntryTimeout = ((long)(2000));
            this.cbTK_CN.MaxDropDownItems = ((short)(15));
            this.cbTK_CN.MaxLength = 32767;
            this.cbTK_CN.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cbTK_CN.Name = "cbTK_CN";
            this.cbTK_CN.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cbTK_CN.Size = new System.Drawing.Size(115, 20);
            this.cbTK_CN.TabIndex = 577;
            this.cbTK_CN.Text = " ";
            this.cbTK_CN.PropBag = resources.GetString("cbTK_CN.PropBag");
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(100, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpDenNgay.Size = new System.Drawing.Size(97, 20);
            this.dtpDenNgay.TabIndex = 576;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(420, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 22);
            this.label5.TabIndex = 575;
            this.label5.Text = "Người tạo";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(2, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 22);
            this.label1.TabIndex = 574;
            this.label1.Text = "Ngày trình";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbNguoiTao
            // 
            this.cbNguoiTao.AddItemSeparator = ';';
            this.cbNguoiTao.AutoSize = false;
            this.cbNguoiTao.Caption = "";
            this.cbNguoiTao.CaptionHeight = 0;
            this.cbNguoiTao.CaptionVisible = false;
            this.cbNguoiTao.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbNguoiTao.ColumnCaptionHeight = 17;
            this.cbNguoiTao.ColumnFooterHeight = 17;
            this.cbNguoiTao.ColumnHeaders = false;
            this.cbNguoiTao.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cbNguoiTao.ContentHeight = 14;
            this.cbNguoiTao.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cbNguoiTao.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cbNguoiTao.EditorBackColor = System.Drawing.SystemColors.Window;
            this.cbNguoiTao.EditorFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbNguoiTao.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cbNguoiTao.EditorHeight = 14;
            this.cbNguoiTao.ExtendRightColumn = true;
            this.cbNguoiTao.FieldGroup = "";
            this.cbNguoiTao.FieldName = "";
            this.cbNguoiTao.Images.Add(((System.Drawing.Image)(resources.GetObject("cbNguoiTao.Images"))));
            this.cbNguoiTao.ItemHeight = 15;
            this.cbNguoiTao.Location = new System.Drawing.Point(420, 25);
            this.cbNguoiTao.MatchEntryTimeout = ((long)(2000));
            this.cbNguoiTao.MaxDropDownItems = ((short)(15));
            this.cbNguoiTao.MaxLength = 32767;
            this.cbNguoiTao.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cbNguoiTao.Name = "cbNguoiTao";
            this.cbNguoiTao.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cbNguoiTao.Size = new System.Drawing.Size(115, 20);
            this.cbNguoiTao.TabIndex = 573;
            this.cbNguoiTao.Text = " ";
            this.cbNguoiTao.PropBag = resources.GetString("cbNguoiTao.PropBag");
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(2, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpTuNgay.Size = new System.Drawing.Size(97, 20);
            this.dtpTuNgay.TabIndex = 579;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(536, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 22);
            this.label2.TabIndex = 581;
            this.label2.Text = "Trạng thái";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.AddItemSeparator = ';';
            this.cboTrangThai.AutoSize = false;
            this.cboTrangThai.Caption = "";
            this.cboTrangThai.CaptionHeight = 0;
            this.cboTrangThai.CaptionVisible = false;
            this.cboTrangThai.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cboTrangThai.ColumnCaptionHeight = 17;
            this.cboTrangThai.ColumnFooterHeight = 17;
            this.cboTrangThai.ColumnHeaders = false;
            this.cboTrangThai.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cboTrangThai.ContentHeight = 14;
            this.cboTrangThai.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cboTrangThai.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cboTrangThai.EditorBackColor = System.Drawing.SystemColors.Window;
            this.cboTrangThai.EditorFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTrangThai.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cboTrangThai.EditorHeight = 14;
            this.cboTrangThai.ExtendRightColumn = true;
            this.cboTrangThai.FieldGroup = "";
            this.cboTrangThai.FieldName = "";
            this.cboTrangThai.Images.Add(((System.Drawing.Image)(resources.GetObject("cboTrangThai.Images"))));
            this.cboTrangThai.ItemHeight = 15;
            this.cboTrangThai.Location = new System.Drawing.Point(536, 25);
            this.cboTrangThai.MatchEntryTimeout = ((long)(2000));
            this.cboTrangThai.MaxDropDownItems = ((short)(15));
            this.cboTrangThai.MaxLength = 32767;
            this.cboTrangThai.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cboTrangThai.Size = new System.Drawing.Size(115, 20);
            this.cboTrangThai.TabIndex = 580;
            this.cboTrangThai.Text = " ";
            this.cboTrangThai.PropBag = resources.GetString("cboTrangThai.PropBag");
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.fgDS);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(2, 46);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1179, 215);
            this.groupBox1.TabIndex = 582;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách tờ trình";
            // 
            // fgDS
            // 
            this.fgDS.AllowFiltering = true;
            this.fgDS.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fgDS.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgDS.ColumnInfo = resources.GetString("fgDS.ColumnInfo");
            this.fgDS.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgDS.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgDS.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgDS.Location = new System.Drawing.Point(0, 15);
            this.fgDS.Name = "fgDS";
            this.fgDS.Rows.Count = 1;
            this.fgDS.Rows.DefaultSize = 20;
            this.fgDS.Rows.MinSize = 18;
            this.fgDS.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgDS.Size = new System.Drawing.Size(1179, 200);
            this.fgDS.StyleInfo = resources.GetString("fgDS.StyleInfo");
            this.fgDS.TabIndex = 0;
            this.fgDS.Click += new System.EventHandler(this.fgDS_Click);
            // 
            // btnPheDuyet1
            // 
            this.btnPheDuyet1.Enabled = false;
            this.btnPheDuyet1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPheDuyet1.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnPheDuyet1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPheDuyet1.Location = new System.Drawing.Point(351, 262);
            this.btnPheDuyet1.Name = "btnPheDuyet1";
            this.btnPheDuyet1.Size = new System.Drawing.Size(107, 30);
            this.btnPheDuyet1.TabIndex = 592;
            this.btnPheDuyet1.Text = "      &TP Cơ điện CN ";
            this.btnPheDuyet1.UseVisualStyleBackColor = true;
            this.btnPheDuyet1.Click += new System.EventHandler(this.btnPheDuyet1_Click);
            // 
            // btnTrinhDuyet
            // 
            this.btnTrinhDuyet.Enabled = false;
            this.btnTrinhDuyet.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrinhDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Forward;
            this.btnTrinhDuyet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrinhDuyet.Location = new System.Drawing.Point(241, 262);
            this.btnTrinhDuyet.Name = "btnTrinhDuyet";
            this.btnTrinhDuyet.Size = new System.Drawing.Size(111, 30);
            this.btnTrinhDuyet.TabIndex = 591;
            this.btnTrinhDuyet.Text = "     &Trình duyệt";
            this.btnTrinhDuyet.UseVisualStyleBackColor = true;
            this.btnTrinhDuyet.Click += new System.EventHandler(this.btnTrinhDuyet_Click);
            // 
            // btnHuyPheDuyet1
            // 
            this.btnHuyPheDuyet1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyPheDuyet1.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuyPheDuyet1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyPheDuyet1.Location = new System.Drawing.Point(351, 262);
            this.btnHuyPheDuyet1.Name = "btnHuyPheDuyet1";
            this.btnHuyPheDuyet1.Size = new System.Drawing.Size(105, 30);
            this.btnHuyPheDuyet1.TabIndex = 590;
            this.btnHuyPheDuyet1.Text = "      &Huỷ PD 1";
            this.btnHuyPheDuyet1.UseVisualStyleBackColor = true;
            this.btnHuyPheDuyet1.Click += new System.EventHandler(this.btnHuyPheDuyet1_Click);
            // 
            // btnHuyTrinhDuyet
            // 
            this.btnHuyTrinhDuyet.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyTrinhDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuyTrinhDuyet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyTrinhDuyet.Location = new System.Drawing.Point(242, 262);
            this.btnHuyTrinhDuyet.Name = "btnHuyTrinhDuyet";
            this.btnHuyTrinhDuyet.Size = new System.Drawing.Size(111, 30);
            this.btnHuyTrinhDuyet.TabIndex = 589;
            this.btnHuyTrinhDuyet.Text = "     &Huỷ trình duyệt ";
            this.btnHuyTrinhDuyet.UseVisualStyleBackColor = true;
            this.btnHuyTrinhDuyet.Click += new System.EventHandler(this.btnHuyTrinhDuyet_Click);
            // 
            // btnInDon
            // 
            this.btnInDon.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnInDon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInDon.Location = new System.Drawing.Point(775, 262);
            this.btnInDon.Name = "btnInDon";
            this.btnInDon.Size = new System.Drawing.Size(76, 30);
            this.btnInDon.TabIndex = 588;
            this.btnInDon.Text = "In";
            this.btnInDon.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            this.btnXoa.Enabled = false;
            this.btnXoa.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoa.Location = new System.Drawing.Point(161, 262);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(80, 30);
            this.btnXoa.TabIndex = 587;
            this.btnXoa.TabStop = false;
            this.btnXoa.Text = "      &Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            this.btnSua.Enabled = false;
            this.btnSua.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSua.Location = new System.Drawing.Point(81, 262);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(80, 30);
            this.btnSua.TabIndex = 586;
            this.btnSua.TabStop = false;
            this.btnSua.Text = "      &Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDon.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnTaoDon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTaoDon.Location = new System.Drawing.Point(1, 262);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(80, 30);
            this.btnTaoDon.TabIndex = 585;
            this.btnTaoDon.TabStop = false;
            this.btnTaoDon.Text = "      &Tạo TT";
            this.btnTaoDon.UseVisualStyleBackColor = true;
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuy.Location = new System.Drawing.Point(82, 262);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(80, 30);
            this.btnHuy.TabIndex = 583;
            this.btnHuy.TabStop = false;
            this.btnHuy.Text = "      &Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnGhi
            // 
            this.btnGhi.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGhi.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnGhi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGhi.Location = new System.Drawing.Point(1, 262);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(80, 30);
            this.btnGhi.TabIndex = 584;
            this.btnGhi.TabStop = false;
            this.btnGhi.Text = "       &Ghi";
            this.btnGhi.UseVisualStyleBackColor = true;
            this.btnGhi.Click += new System.EventHandler(this.btnGhi_Click);
            // 
            // btnPD2
            // 
            this.btnPD2.Enabled = false;
            this.btnPD2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPD2.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnPD2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPD2.Location = new System.Drawing.Point(457, 262);
            this.btnPD2.Name = "btnPD2";
            this.btnPD2.Size = new System.Drawing.Size(107, 30);
            this.btnPD2.TabIndex = 594;
            this.btnPD2.Text = "      &TP Cơ điện CN ";
            this.btnPD2.UseVisualStyleBackColor = true;
            this.btnPD2.Click += new System.EventHandler(this.btnPD2_Click);
            // 
            // btnHuyPD2
            // 
            this.btnHuyPD2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyPD2.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuyPD2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyPD2.Location = new System.Drawing.Point(457, 262);
            this.btnHuyPD2.Name = "btnHuyPD2";
            this.btnHuyPD2.Size = new System.Drawing.Size(105, 30);
            this.btnHuyPD2.TabIndex = 593;
            this.btnHuyPD2.Text = "      &Huỷ PD 2";
            this.btnHuyPD2.UseVisualStyleBackColor = true;
            this.btnHuyPD2.Click += new System.EventHandler(this.btnHuyPD2_Click);
            // 
            // btnPD3
            // 
            this.btnPD3.Enabled = false;
            this.btnPD3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPD3.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnPD3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPD3.Location = new System.Drawing.Point(564, 262);
            this.btnPD3.Name = "btnPD3";
            this.btnPD3.Size = new System.Drawing.Size(105, 30);
            this.btnPD3.TabIndex = 596;
            this.btnPD3.Text = "      &TP QLTB";
            this.btnPD3.UseVisualStyleBackColor = true;
            this.btnPD3.Click += new System.EventHandler(this.btnPD3_Click);
            // 
            // btnHuyPD3
            // 
            this.btnHuyPD3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyPD3.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuyPD3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyPD3.Location = new System.Drawing.Point(563, 262);
            this.btnHuyPD3.Name = "btnHuyPD3";
            this.btnHuyPD3.Size = new System.Drawing.Size(103, 30);
            this.btnHuyPD3.TabIndex = 595;
            this.btnHuyPD3.Text = "      &Huỷ PD 3";
            this.btnHuyPD3.UseVisualStyleBackColor = true;
            this.btnHuyPD3.Click += new System.EventHandler(this.btnHuyPD3_Click);
            // 
            // btnPD4
            // 
            this.btnPD4.Enabled = false;
            this.btnPD4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPD4.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnPD4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPD4.Location = new System.Drawing.Point(669, 262);
            this.btnPD4.Name = "btnPD4";
            this.btnPD4.Size = new System.Drawing.Size(107, 30);
            this.btnPD4.TabIndex = 598;
            this.btnPD4.Text = "      &P.TGD Kỹ thuật";
            this.btnPD4.UseVisualStyleBackColor = true;
            this.btnPD4.Click += new System.EventHandler(this.btnPD4_Click);
            // 
            // btnHuyPD4
            // 
            this.btnHuyPD4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyPD4.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuyPD4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHuyPD4.Location = new System.Drawing.Point(669, 262);
            this.btnHuyPD4.Name = "btnHuyPD4";
            this.btnHuyPD4.Size = new System.Drawing.Size(105, 30);
            this.btnHuyPD4.TabIndex = 597;
            this.btnHuyPD4.Text = "      &Huỷ PD 4";
            this.btnHuyPD4.UseVisualStyleBackColor = true;
            this.btnHuyPD4.Click += new System.EventHandler(this.btnHuyPD4_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.fgTS);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(2, 337);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1185, 323);
            this.groupBox2.TabIndex = 599;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách tài sản thanh lý";
            // 
            // fgTS
            // 
            this.fgTS.AllowFiltering = true;
            this.fgTS.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fgTS.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgTS.ColumnInfo = resources.GetString("fgTS.ColumnInfo");
            this.fgTS.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgTS.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgTS.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgTS.Location = new System.Drawing.Point(-1, 15);
            this.fgTS.Name = "fgTS";
            this.fgTS.Rows.Count = 1;
            this.fgTS.Rows.DefaultSize = 20;
            this.fgTS.Rows.MinSize = 18;
            this.fgTS.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgTS.Size = new System.Drawing.Size(1180, 308);
            this.fgTS.StyleInfo = resources.GetString("fgTS.StyleInfo");
            this.fgTS.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(1, 292);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 22);
            this.label3.TabIndex = 600;
            this.label3.Text = "Ngày trình";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpNgay
            // 
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.Location = new System.Drawing.Point(1, 315);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpNgay.Size = new System.Drawing.Size(105, 20);
            this.dtpNgay.TabIndex = 601;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(107, 292);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 22);
            this.label4.TabIndex = 602;
            this.label4.Text = "Số tờ trình";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSo_TT
            // 
            this.txtSo_TT.Location = new System.Drawing.Point(107, 315);
            this.txtSo_TT.Name = "txtSo_TT";
            this.txtSo_TT.Size = new System.Drawing.Size(105, 20);
            this.txtSo_TT.TabIndex = 603;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(213, 292);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 22);
            this.label7.TabIndex = 605;
            this.label7.Text = "Chi nhánh";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.AddItemSeparator = ';';
            this.cbbChiNhanh.AutoSize = false;
            this.cbbChiNhanh.Caption = "";
            this.cbbChiNhanh.CaptionHeight = 0;
            this.cbbChiNhanh.CaptionVisible = false;
            this.cbbChiNhanh.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbbChiNhanh.ColumnCaptionHeight = 17;
            this.cbbChiNhanh.ColumnFooterHeight = 17;
            this.cbbChiNhanh.ColumnHeaders = false;
            this.cbbChiNhanh.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cbbChiNhanh.ContentHeight = 14;
            this.cbbChiNhanh.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cbbChiNhanh.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cbbChiNhanh.EditorBackColor = System.Drawing.SystemColors.Window;
            this.cbbChiNhanh.EditorFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbChiNhanh.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cbbChiNhanh.EditorHeight = 14;
            this.cbbChiNhanh.ExtendRightColumn = true;
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Images.Add(((System.Drawing.Image)(resources.GetObject("cbbChiNhanh.Images"))));
            this.cbbChiNhanh.ItemHeight = 15;
            this.cbbChiNhanh.Location = new System.Drawing.Point(213, 315);
            this.cbbChiNhanh.MatchEntryTimeout = ((long)(2000));
            this.cbbChiNhanh.MaxDropDownItems = ((short)(15));
            this.cbbChiNhanh.MaxLength = 32767;
            this.cbbChiNhanh.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cbbChiNhanh.Size = new System.Drawing.Size(115, 20);
            this.cbbChiNhanh.TabIndex = 604;
            this.cbbChiNhanh.Text = " ";
            this.cbbChiNhanh.PropBag = resources.GetString("cbbChiNhanh.PropBag");
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(329, 292);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(235, 22);
            this.label8.TabIndex = 606;
            this.label8.Text = "Nội dung";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtND
            // 
            this.txtND.Location = new System.Drawing.Point(329, 315);
            this.txtND.Name = "txtND";
            this.txtND.Size = new System.Drawing.Size(235, 20);
            this.txtND.TabIndex = 607;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(565, 292);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(115, 22);
            this.label9.TabIndex = 609;
            this.label9.Text = "Chủng loại TS";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTenTS
            // 
            this.cbbTenTS.AddItemSeparator = ';';
            this.cbbTenTS.AutoSize = false;
            this.cbbTenTS.Caption = "";
            this.cbbTenTS.CaptionHeight = 0;
            this.cbbTenTS.CaptionVisible = false;
            this.cbbTenTS.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbbTenTS.ColumnCaptionHeight = 17;
            this.cbbTenTS.ColumnFooterHeight = 17;
            this.cbbTenTS.ColumnHeaders = false;
            this.cbbTenTS.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cbbTenTS.ContentHeight = 14;
            this.cbbTenTS.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cbbTenTS.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cbbTenTS.EditorBackColor = System.Drawing.SystemColors.Window;
            this.cbbTenTS.EditorFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbTenTS.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cbbTenTS.EditorHeight = 14;
            this.cbbTenTS.ExtendRightColumn = true;
            this.cbbTenTS.FieldGroup = "";
            this.cbbTenTS.FieldName = "";
            this.cbbTenTS.Images.Add(((System.Drawing.Image)(resources.GetObject("cbbTenTS.Images"))));
            this.cbbTenTS.ItemHeight = 15;
            this.cbbTenTS.Location = new System.Drawing.Point(565, 315);
            this.cbbTenTS.MatchEntryTimeout = ((long)(2000));
            this.cbbTenTS.MaxDropDownItems = ((short)(15));
            this.cbbTenTS.MaxLength = 32767;
            this.cbbTenTS.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cbbTenTS.Name = "cbbTenTS";
            this.cbbTenTS.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cbbTenTS.Size = new System.Drawing.Size(115, 20);
            this.cbbTenTS.TabIndex = 608;
            this.cbbTenTS.Text = " ";
            this.cbbTenTS.PropBag = resources.GetString("cbbTenTS.PropBag");
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.Location = new System.Drawing.Point(681, 315);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Size = new System.Drawing.Size(105, 20);
            this.txtKyHieu.TabIndex = 611;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(681, 292);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(105, 22);
            this.label10.TabIndex = 610;
            this.label10.Text = "Ký hiệu ";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(198, 25);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(105, 20);
            this.textBox1.TabIndex = 613;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(198, 2);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(105, 22);
            this.label11.TabIndex = 612;
            this.label11.Text = "Số tờ trình";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmThanhLyTS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 661);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtKyHieu);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbbTenTS);
            this.Controls.Add(this.txtND);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.txtSo_TT);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpNgay);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnPD4);
            this.Controls.Add(this.btnHuyPD4);
            this.Controls.Add(this.btnPD3);
            this.Controls.Add(this.btnHuyPD3);
            this.Controls.Add(this.btnPD2);
            this.Controls.Add(this.btnHuyPD2);
            this.Controls.Add(this.btnPheDuyet1);
            this.Controls.Add(this.btnTrinhDuyet);
            this.Controls.Add(this.btnHuyPheDuyet1);
            this.Controls.Add(this.btnHuyTrinhDuyet);
            this.Controls.Add(this.btnInDon);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnTaoDon);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnGhi);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboTrangThai);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbTK_CN);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbNguoiTao);
            this.Name = "frmThanhLyTS";
            this.Text = "Thanh lý tài sản";
            this.Load += new System.EventHandler(this.frmThanhLyTS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbTK_CN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbNguoiTao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboTrangThai)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgDS)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgTS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTenTS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private VSCM.Base.Controls.ucComboBox cbTK_CN;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucComboBox cbNguoiTao;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucComboBox cboTrangThai;
        private System.Windows.Forms.GroupBox groupBox1;
        private VSCM.Base.Controls.ucFlexGrid fgDS;
        private System.Windows.Forms.Button btnPheDuyet1;
        private System.Windows.Forms.Button btnTrinhDuyet;
        private System.Windows.Forms.Button btnHuyPheDuyet1;
        private System.Windows.Forms.Button btnHuyTrinhDuyet;
        private System.Windows.Forms.Button btnInDon;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnTaoDon;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnPD2;
        private System.Windows.Forms.Button btnHuyPD2;
        private System.Windows.Forms.Button btnPD3;
        private System.Windows.Forms.Button btnHuyPD3;
        private System.Windows.Forms.Button btnPD4;
        private System.Windows.Forms.Button btnHuyPD4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSo_TT;
        private VSCM.Base.Controls.ucFlexGrid fgTS;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucComboBox cbbChiNhanh;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtND;
        private System.Windows.Forms.Label label9;
        private VSCM.Base.Controls.ucComboBox cbbTenTS;
        private System.Windows.Forms.TextBox txtKyHieu;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label11;
    }
}