namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    partial class frmSC_CapPhuTung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSC_CapPhuTung));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbTrangThai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnReloadList = new VSCM.Base.Controls.ucButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.txtNhanVienThucHien = new VSCM.Base.Controls.ucTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTenTaiSan = new VSCM.Base.Controls.ucTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.fg_ThucHien = new VSCM.Base.Controls.ucFlexGrid();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCapNhatNhanh = new VSCM.Base.Controls.ucButton();
            this.btnCapKim = new VSCM.Base.Controls.ucButton();
            this.btnThemMoi_PhuTung = new VSCM.Base.Controls.ucButton();
            this.btnThongKeSL = new VSCM.Base.Controls.ucButton();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.fg_PhuTung = new VSCM.Base.Controls.ucFlexGrid();
            this.btnCapNhat = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNhanVienThucHien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThucHien)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).BeginInit();
            this.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(1233, 555);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 693;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpDenNgay);
            this.groupBox2.Controls.Add(this.dtpTuNgay);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cbbTrangThai);
            this.groupBox2.Controls.Add(this.btnReloadList);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cbbChiNhanh);
            this.groupBox2.Controls.Add(this.txtNhanVienThucHien);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtSoMay);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.txtTenTaiSan);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.fg_ThucHien);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1233, 300);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách yêu cầu sửa chữa";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(333, 40);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpDenNgay.Size = new System.Drawing.Size(97, 20);
            this.dtpDenNgay.TabIndex = 710;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(238, 40);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpTuNgay.Size = new System.Drawing.Size(95, 20);
            this.dtpTuNgay.TabIndex = 709;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(237, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 22);
            this.label3.TabIndex = 708;
            this.label3.Text = "Ngày yêu cầu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.FieldGroup = "";
            this.cbbTrangThai.FieldName = "";
            this.cbbTrangThai.Location = new System.Drawing.Point(94, 39);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.AutoHeight = false;
            this.cbbTrangThai.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TenDanhMuc";
            this.cbbTrangThai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbTrangThai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbTrangThai.Properties.NullText = "";
            this.cbbTrangThai.Properties.ValueMember = "ID";
            this.cbbTrangThai.Properties.View = this.gridView1;
            this.cbbTrangThai.Size = new System.Drawing.Size(142, 25);
            this.cbbTrangThai.TabIndex = 707;
            this.cbbTrangThai.EditValueChanged += new System.EventHandler(this.cbbTrangThai_EditValueChanged);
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
            // btnReloadList
            // 
            this.btnReloadList.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReloadList.Appearance.Options.UseFont = true;
            this.btnReloadList.Image = ((System.Drawing.Image)(resources.GetObject("btnReloadList.Image")));
            this.btnReloadList.Location = new System.Drawing.Point(847, 38);
            this.btnReloadList.Name = "btnReloadList";
            this.btnReloadList.Size = new System.Drawing.Size(88, 20);
            this.btnReloadList.TabIndex = 705;
            this.btnReloadList.Text = "&Tải dữ liệu";
            this.btnReloadList.Click += new System.EventHandler(this.btnReloadList_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(3, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 22);
            this.label5.TabIndex = 703;
            this.label5.Text = "Chi nhánh";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(94, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(142, 22);
            this.label6.TabIndex = 706;
            this.label6.Text = "Trạng thái";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(3, 39);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(89, 25);
            this.cbbChiNhanh.TabIndex = 704;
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
            // txtNhanVienThucHien
            // 
            this.txtNhanVienThucHien.FieldGroup = "";
            this.txtNhanVienThucHien.FieldName = "";
            this.txtNhanVienThucHien.Location = new System.Drawing.Point(703, 39);
            this.txtNhanVienThucHien.Name = "txtNhanVienThucHien";
            this.txtNhanVienThucHien.Properties.AutoHeight = false;
            this.txtNhanVienThucHien.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtNhanVienThucHien.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtNhanVienThucHien.Properties.Name = "fProperties";
            this.txtNhanVienThucHien.Size = new System.Drawing.Size(142, 25);
            this.txtNhanVienThucHien.TabIndex = 700;
            this.txtNhanVienThucHien.Tag = "HoTenTH_NhanVien";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(703, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 22);
            this.label2.TabIndex = 699;
            this.label2.Text = "Nhân viên thực hiện";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(565, 39);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(137, 25);
            this.txtSoMay.TabIndex = 698;
            this.txtSoMay.Tag = "SoMay";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(565, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 22);
            this.label1.TabIndex = 697;
            this.label1.Text = "Số máy";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTaiSan
            // 
            this.txtTenTaiSan.FieldGroup = "";
            this.txtTenTaiSan.FieldName = "";
            this.txtTenTaiSan.Location = new System.Drawing.Point(430, 39);
            this.txtTenTaiSan.Name = "txtTenTaiSan";
            this.txtTenTaiSan.Properties.AutoHeight = false;
            this.txtTenTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTaiSan.Properties.Name = "fProperties";
            this.txtTenTaiSan.Size = new System.Drawing.Size(134, 25);
            this.txtTenTaiSan.TabIndex = 696;
            this.txtTenTaiSan.Tag = "TenTaiSan";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(430, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 22);
            this.label4.TabIndex = 695;
            this.label4.Text = "Tên tài sản";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fg_ThucHien
            // 
            this.fg_ThucHien.AllowFiltering = true;
            this.fg_ThucHien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ThucHien.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ThucHien.ColumnInfo = resources.GetString("fg_ThucHien.ColumnInfo");
            this.fg_ThucHien.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ThucHien.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ThucHien.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ThucHien.Location = new System.Drawing.Point(3, 70);
            this.fg_ThucHien.Name = "fg_ThucHien";
            this.fg_ThucHien.Rows.Count = 1;
            this.fg_ThucHien.Rows.DefaultSize = 20;
            this.fg_ThucHien.Rows.MinSize = 18;
            this.fg_ThucHien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ThucHien.Size = new System.Drawing.Size(1227, 223);
            this.fg_ThucHien.StyleInfo = resources.GetString("fg_ThucHien.StyleInfo");
            this.fg_ThucHien.TabIndex = 694;
            this.fg_ThucHien.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_ThucHien_BeforeEdit);
            this.fg_ThucHien.Click += new System.EventHandler(this.fg_ThucHien_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCapNhatNhanh);
            this.groupBox1.Controls.Add(this.btnCapKim);
            this.groupBox1.Controls.Add(this.btnThemMoi_PhuTung);
            this.groupBox1.Controls.Add(this.btnThongKeSL);
            this.groupBox1.Controls.Add(this.btnHuy);
            this.groupBox1.Controls.Add(this.fg_PhuTung);
            this.groupBox1.Controls.Add(this.btnCapNhat);
            this.groupBox1.Controls.Add(this.btnLuu);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1233, 251);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách phụ tùng cần cấp phát";
            // 
            // btnCapNhatNhanh
            // 
            this.btnCapNhatNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCapNhatNhanh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatNhanh.Appearance.Options.UseFont = true;
            this.btnCapNhatNhanh.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhatNhanh.Location = new System.Drawing.Point(925, 223);
            this.btnCapNhatNhanh.Name = "btnCapNhatNhanh";
            this.btnCapNhatNhanh.Size = new System.Drawing.Size(151, 25);
            this.btnCapNhatNhanh.TabIndex = 671;
            this.btnCapNhatNhanh.Text = "Cấp phát nhanh";
            this.btnCapNhatNhanh.Click += new System.EventHandler(this.btnCapNhatNhanh_Click);
            // 
            // btnCapKim
            // 
            this.btnCapKim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCapKim.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapKim.Appearance.Options.UseFont = true;
            this.btnCapKim.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapKim.Location = new System.Drawing.Point(519, 220);
            this.btnCapKim.Name = "btnCapKim";
            this.btnCapKim.Size = new System.Drawing.Size(151, 25);
            this.btnCapKim.TabIndex = 670;
            this.btnCapKim.Text = "Cập nhật phát kim";
            this.btnCapKim.Visible = false;
            this.btnCapKim.Click += new System.EventHandler(this.btnCapKim_Click);
            // 
            // btnThemMoi_PhuTung
            // 
            this.btnThemMoi_PhuTung.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemMoi_PhuTung.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMoi_PhuTung.Appearance.Options.UseFont = true;
            this.btnThemMoi_PhuTung.Image = ((System.Drawing.Image)(resources.GetObject("btnThemMoi_PhuTung.Image")));
            this.btnThemMoi_PhuTung.Location = new System.Drawing.Point(87, 220);
            this.btnThemMoi_PhuTung.Name = "btnThemMoi_PhuTung";
            this.btnThemMoi_PhuTung.Size = new System.Drawing.Size(100, 25);
            this.btnThemMoi_PhuTung.TabIndex = 669;
            this.btnThemMoi_PhuTung.Text = "&Chọn phụ tùng";
            this.btnThemMoi_PhuTung.Click += new System.EventHandler(this.btnThemMoi_PhuTung_Click);
            // 
            // btnThongKeSL
            // 
            this.btnThongKeSL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKeSL.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKeSL.Appearance.Options.UseFont = true;
            this.btnThongKeSL.Image = global::TNG_TaiSan.Properties.Resources.hand_icon;
            this.btnThongKeSL.Location = new System.Drawing.Point(1079, 223);
            this.btnThongKeSL.Name = "btnThongKeSL";
            this.btnThongKeSL.Size = new System.Drawing.Size(151, 25);
            this.btnThongKeSL.TabIndex = 668;
            this.btnThongKeSL.Text = "&Thống kê SL phụ tùng";
            this.btnThongKeSL.Click += new System.EventHandler(this.btnThongKeSL_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnHuy.Location = new System.Drawing.Point(87, 220);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(80, 25);
            this.btnHuy.TabIndex = 667;
            this.btnHuy.Text = "&Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // fg_PhuTung
            // 
            this.fg_PhuTung.AllowFiltering = true;
            this.fg_PhuTung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_PhuTung.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_PhuTung.ColumnInfo = resources.GetString("fg_PhuTung.ColumnInfo");
            this.fg_PhuTung.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_PhuTung.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_PhuTung.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_PhuTung.Location = new System.Drawing.Point(3, 19);
            this.fg_PhuTung.Name = "fg_PhuTung";
            this.fg_PhuTung.Rows.Count = 1;
            this.fg_PhuTung.Rows.DefaultSize = 20;
            this.fg_PhuTung.Rows.MinSize = 18;
            this.fg_PhuTung.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_PhuTung.Size = new System.Drawing.Size(1227, 195);
            this.fg_PhuTung.StyleInfo = resources.GetString("fg_PhuTung.StyleInfo");
            this.fg_PhuTung.TabIndex = 665;
            this.fg_PhuTung.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_PhuTung_AfterEdit);
            this.fg_PhuTung.DoubleClick += new System.EventHandler(this.fg_PhuTung_DoubleClick);
            this.fg_PhuTung.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_PhuTung_KeyUp);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Appearance.Options.UseFont = true;
            this.btnCapNhat.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhat.Location = new System.Drawing.Point(3, 220);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(80, 25);
            this.btnCapNhat.TabIndex = 664;
            this.btnCapNhat.Text = "&Cập nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(3, 220);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(80, 25);
            this.btnLuu.TabIndex = 666;
            this.btnLuu.Text = "&Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Trạng thái";
            this.gridColumn3.FieldName = "TenDanhMuc";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // frmSC_CapPhuTung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 555);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmSC_CapPhuTung";
            this.Text = "Cấp phụ tùng sửa chữa";
            this.Load += new System.EventHandler(this.frmSC_CapPhuTung_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNhanVienThucHien.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThucHien)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox2;
        private VSCM.Base.Controls.ucFlexGrid fg_ThucHien;
        private VSCM.Base.Controls.ucTextBox txtNhanVienThucHien;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucTextBox txtSoMay;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucTextBox txtTenTaiSan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucButton btnReloadList;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private VSCM.Base.Controls.ucButton btnThongKeSL;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private VSCM.Base.Controls.ucFlexGrid fg_PhuTung;
        private VSCM.Base.Controls.ucButton btnCapNhat;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucButton btnThemMoi_PhuTung;
        private VSCM.Base.Controls.ucButton btnCapKim;
        private VSCM.Base.Controls.ucButton btnCapNhatNhanh;

    }
}