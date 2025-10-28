namespace TNG_TaiSan.QuanLyKho.QR
{
    partial class frmTaiSanInQRCode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTaiSanInQRCode));
            this.cbbCNQuanLy = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.btnPrint = new VSCM.Base.Controls.ucButton();
            this.label8 = new System.Windows.Forms.Label();
            this.btnBoChon = new VSCM.Base.Controls.ucButton();
            this.btnChonALL = new VSCM.Base.Controls.ucButton();
            this.cbbViTri = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTenChungLoai = new VSCM.Base.Controls.ucTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnIn = new VSCM.Base.Controls.ucButton();
            this.btnInQR85x40 = new VSCM.Base.Controls.ucButton();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            this.txtSoThe = new VSCM.Base.Controls.ucTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbViTri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoThe.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbCNQuanLy
            // 
            this.cbbCNQuanLy.FieldGroup = "";
            this.cbbCNQuanLy.FieldName = "";
            this.cbbCNQuanLy.Location = new System.Drawing.Point(124, 27);
            this.cbbCNQuanLy.Name = "cbbCNQuanLy";
            this.cbbCNQuanLy.Properties.AutoHeight = false;
            this.cbbCNQuanLy.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbCNQuanLy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbCNQuanLy.Properties.DisplayMember = "TenChiNhanh";
            this.cbbCNQuanLy.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbCNQuanLy.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbCNQuanLy.Properties.NullText = "";
            this.cbbCNQuanLy.Properties.ValueMember = "MaChiNhanh";
            this.cbbCNQuanLy.Properties.View = this.gridView1;
            this.cbbCNQuanLy.Size = new System.Drawing.Size(90, 25);
            this.cbbCNQuanLy.TabIndex = 647;
            this.cbbCNQuanLy.EditValueChanged += new System.EventHandler(this.cbbCNQuanLy_EditValueChanged);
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
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 4);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 22);
            this.label7.TabIndex = 644;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(124, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 22);
            this.label3.TabIndex = 646;
            this.label3.Text = "CN Quản Lý";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(3, 27);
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
            this.cbbLoaiTaiSan.Properties.View = this.gridView2;
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(120, 25);
            this.cbbLoaiTaiSan.TabIndex = 645;
            this.cbbLoaiTaiSan.Tag = "0";
            this.cbbLoaiTaiSan.EditValueChanged += new System.EventHandler(this.cbbLoaiTaiSan_EditValueChanged);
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
            this.fg.Location = new System.Drawing.Point(3, 54);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1469, 431);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 648;
            this.fg.ValidateEdit += new C1.Win.C1FlexGrid.ValidateEditEventHandler(this.fg_ValidateEdit);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(729, 28);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(83, 20);
            this.btnTaiDuLieu.TabIndex = 655;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrint.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Appearance.Options.UseFont = true;
            this.btnPrint.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnPrint.Location = new System.Drawing.Point(3, 492);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(161, 20);
            this.btnPrint.TabIndex = 656;
            this.btnPrint.Text = "In QR Code (khổ 10x15)";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(459, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 22);
            this.label8.TabIndex = 657;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBoChon
            // 
            this.btnBoChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoChon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoChon.Appearance.Options.UseFont = true;
            this.btnBoChon.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnBoChon.Location = new System.Drawing.Point(422, 492);
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new System.Drawing.Size(83, 20);
            this.btnBoChon.TabIndex = 659;
            this.btnBoChon.Text = "Bỏ chọn";
            this.btnBoChon.Visible = false;
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);
            // 
            // btnChonALL
            // 
            this.btnChonALL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnChonALL.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonALL.Appearance.Options.UseFont = true;
            this.btnChonALL.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnChonALL.Location = new System.Drawing.Point(337, 492);
            this.btnChonALL.Name = "btnChonALL";
            this.btnChonALL.Size = new System.Drawing.Size(83, 20);
            this.btnChonALL.TabIndex = 669;
            this.btnChonALL.Text = "Chọn tất cả";
            this.btnChonALL.Visible = false;
            this.btnChonALL.Click += new System.EventHandler(this.btnChonALL_Click);
            // 
            // cbbViTri
            // 
            this.cbbViTri.FieldGroup = "";
            this.cbbViTri.FieldName = "";
            this.cbbViTri.Location = new System.Drawing.Point(215, 27);
            this.cbbViTri.Margin = new System.Windows.Forms.Padding(2);
            this.cbbViTri.Name = "cbbViTri";
            this.cbbViTri.Properties.AutoHeight = false;
            this.cbbViTri.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbViTri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbViTri.Properties.DisplayMember = "TenViTri";
            this.cbbViTri.Properties.NullText = "";
            this.cbbViTri.Properties.ValueMember = "ID";
            this.cbbViTri.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbViTri.Size = new System.Drawing.Size(113, 25);
            this.cbbViTri.TabIndex = 670;
            this.cbbViTri.EditValueChanged += new System.EventHandler(this.cbbViTri_EditValueChanged);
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
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(215, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 22);
            this.label1.TabIndex = 671;
            this.label1.Text = "Vị trí";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenChungLoai
            // 
            this.txtTenChungLoai.FieldGroup = "";
            this.txtTenChungLoai.FieldName = "";
            this.txtTenChungLoai.Location = new System.Drawing.Point(330, 27);
            this.txtTenChungLoai.Name = "txtTenChungLoai";
            this.txtTenChungLoai.Properties.AutoHeight = false;
            this.txtTenChungLoai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenChungLoai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenChungLoai.Properties.Name = "fProperties";
            this.txtTenChungLoai.Size = new System.Drawing.Size(128, 25);
            this.txtTenChungLoai.TabIndex = 673;
            this.txtTenChungLoai.Tag = "TenMay";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(330, 4);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(128, 22);
            this.label6.TabIndex = 672;
            this.label6.Text = "Tên máy";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnIn
            // 
            this.btnIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnIn.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Appearance.Options.UseFont = true;
            this.btnIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnIn.Location = new System.Drawing.Point(818, 28);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(116, 20);
            this.btnIn.TabIndex = 674;
            this.btnIn.Text = "In QR Code (Cũ)";
            this.btnIn.Visible = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnInQR85x40
            // 
            this.btnInQR85x40.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnInQR85x40.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInQR85x40.Appearance.Options.UseFont = true;
            this.btnInQR85x40.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnInQR85x40.Location = new System.Drawing.Point(170, 492);
            this.btnInQR85x40.Name = "btnInQR85x40";
            this.btnInQR85x40.Size = new System.Drawing.Size(161, 20);
            this.btnInQR85x40.TabIndex = 675;
            this.btnInQR85x40.Text = "In QR Code (khổ 8,5x4)";
            this.btnInQR85x40.Click += new System.EventHandler(this.btnInQR85x40_Click);
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(459, 27);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(134, 25);
            this.txtSoMay.TabIndex = 676;
            this.txtSoMay.Tag = "SoMay";
            // 
            // txtSoThe
            // 
            this.txtSoThe.FieldGroup = "";
            this.txtSoThe.FieldName = "";
            this.txtSoThe.Location = new System.Drawing.Point(594, 27);
            this.txtSoThe.Name = "txtSoThe";
            this.txtSoThe.Properties.AutoHeight = false;
            this.txtSoThe.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoThe.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoThe.Properties.Name = "fProperties";
            this.txtSoThe.Size = new System.Drawing.Size(131, 25);
            this.txtSoThe.TabIndex = 678;
            this.txtSoThe.Tag = "SoThe_TaiSan";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(594, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 22);
            this.label2.TabIndex = 677;
            this.label2.Text = "Số thẻ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Tên vị trí";
            this.gridColumn1.FieldName = "TenViTri";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Loại tài sản";
            this.gridColumn3.FieldName = "TenLoai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // frmTaiSanInQRCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1473, 515);
            this.Controls.Add(this.txtSoThe);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.btnInQR85x40);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.txtTenChungLoai);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbViTri);
            this.Controls.Add(this.btnChonALL);
            this.Controls.Add(this.btnBoChon);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.cbbCNQuanLy);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmTaiSanInQRCode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dán QR code";
            this.Load += new System.EventHandler(this.frmTaiSanInQRCode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbViTri.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoThe.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucSearchLookupEdit cbbCNQuanLy;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucButton btnPrint;
        private System.Windows.Forms.Label label8;
        private VSCM.Base.Controls.ucButton btnBoChon;
        private VSCM.Base.Controls.ucButton btnChonALL;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbViTri;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucTextBox txtTenChungLoai;
        private System.Windows.Forms.Label label6;
        private VSCM.Base.Controls.ucButton btnIn;
        private VSCM.Base.Controls.ucButton btnInQR85x40;
        private VSCM.Base.Controls.ucTextBox txtSoMay;
        private VSCM.Base.Controls.ucTextBox txtSoThe;
        private System.Windows.Forms.Label label2;
    }
}