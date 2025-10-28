namespace TNG_TaiSan.ThanhLyTaiSan
{
    partial class frmToTrinhThanhLy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmToTrinhThanhLy));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnXemIn = new DevExpress.XtraEditors.SimpleButton();
            this.ucPheDuyet1 = new TNG_TaiSan.PheDuyet.ucPheDuyet();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.btnThem = new VSCM.Base.Controls.ucButton();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnLoadDL = new VSCM.Base.Controls.ucButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtSoDon = new VSCM.Base.Controls.ucTextBox();
            this.dtpTuNgay1 = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay1 = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.fg_TheTS = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXemIn);
            this.splitContainerControl1.Panel1.Controls.Add(this.ucPheDuyet1);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnThem);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnLoadDL);
            this.splitContainerControl1.Panel1.Controls.Add(this.label3);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbChiNhanh);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.label14);
            this.splitContainerControl1.Panel1.Controls.Add(this.txtSoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpTuNgay1);
            this.splitContainerControl1.Panel1.Controls.Add(this.dtpDenNgay1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1340, 623);
            this.splitContainerControl1.SplitterPosition = 471;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // btnXemIn
            // 
            this.btnXemIn.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnXemIn.Location = new System.Drawing.Point(543, 28);
            this.btnXemIn.Name = "btnXemIn";
            this.btnXemIn.Size = new System.Drawing.Size(79, 20);
            this.btnXemIn.TabIndex = 683;
            this.btnXemIn.Text = "Xem In";
            this.btnXemIn.Visible = false;
            this.btnXemIn.Click += new System.EventHandler(this.btnXemIn_Click);
            // 
            // ucPheDuyet1
            // 
            this.ucPheDuyet1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucPheDuyet1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ucPheDuyet1.idKho = 0;
            this.ucPheDuyet1.idLoaiPhieuNhap = 0;
            this.ucPheDuyet1.idLoaiPhieuXuat = 0;
            this.ucPheDuyet1.idThongTin = null;
            this.ucPheDuyet1.Location = new System.Drawing.Point(268, 434);
            this.ucPheDuyet1.maChiNhanh = null;
            this.ucPheDuyet1.Margin = new System.Windows.Forms.Padding(2);
            this.ucPheDuyet1.Name = "ucPheDuyet1";
            this.ucPheDuyet1.Size = new System.Drawing.Size(1068, 27);
            this.ucPheDuyet1.TabIndex = 682;
            this.ucPheDuyet1.tenBangThongTin = null;
            this.ucPheDuyet1.PheDuyet_Duyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_Duyet_Click);
            this.ucPheDuyet1.PheDuyet_KhongDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_KhongDuyet_Click);
            this.ucPheDuyet1.PheDuyet_DuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_DuyetXong_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyet_Click);
            this.ucPheDuyet1.PheDuyet_TrinhDuyet_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_TrinhDuyet_Click);
            this.ucPheDuyet1.PheDuyet_HuyTrinh_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyTrinh_Click);
            this.ucPheDuyet1.PheDuyet_HuyDuyetXong_Click += new System.EventHandler(this.ucPheDuyet1_PheDuyet_HuyDuyetXong_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.Location = new System.Drawing.Point(88, 436);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(93, 22);
            this.btnSua.TabIndex = 681;
            this.btnSua.Text = "&Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(183, 436);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(80, 22);
            this.btnXoa.TabIndex = 680;
            this.btnXoa.Text = "&Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Appearance.Options.UseFont = true;
            this.btnThem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThem.Location = new System.Drawing.Point(2, 436);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(85, 22);
            this.btnThem.TabIndex = 679;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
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
            this.fg.Location = new System.Drawing.Point(0, 54);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1340, 375);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 678;
            this.fg.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_BeforeEdit);
            this.fg.Click += new System.EventHandler(this.fg_Click);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // btnLoadDL
            // 
            this.btnLoadDL.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadDL.Appearance.Options.UseFont = true;
            this.btnLoadDL.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnLoadDL.Location = new System.Drawing.Point(462, 28);
            this.btnLoadDL.Name = "btnLoadDL";
            this.btnLoadDL.Size = new System.Drawing.Size(79, 20);
            this.btnLoadDL.TabIndex = 675;
            this.btnLoadDL.Text = "&Tải dữ liệu";
            this.btnLoadDL.Click += new System.EventHandler(this.btnLoadDL_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(200, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 22);
            this.label3.TabIndex = 673;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(200, 28);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(128, 22);
            this.cbbChiNhanh.TabIndex = 674;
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
            this.label1.Location = new System.Drawing.Point(329, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 22);
            this.label1.TabIndex = 669;
            this.label1.Text = "Số tờ trình";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(3, 5);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(196, 22);
            this.label14.TabIndex = 668;
            this.label14.Text = "Ngày trình";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoDon
            // 
            this.txtSoDon.FieldGroup = "";
            this.txtSoDon.FieldName = "";
            this.txtSoDon.Location = new System.Drawing.Point(329, 28);
            this.txtSoDon.Name = "txtSoDon";
            this.txtSoDon.Properties.AutoHeight = false;
            this.txtSoDon.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoDon.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoDon.Properties.Name = "fProperties";
            this.txtSoDon.Size = new System.Drawing.Size(130, 22);
            this.txtSoDon.TabIndex = 672;
            this.txtSoDon.Tag = "SoToTrinh";
            // 
            // dtpTuNgay1
            // 
            this.dtpTuNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay1.Location = new System.Drawing.Point(3, 28);
            this.dtpTuNgay1.Name = "dtpTuNgay1";
            this.dtpTuNgay1.Size = new System.Drawing.Size(98, 20);
            this.dtpTuNgay1.TabIndex = 670;
            this.dtpTuNgay1.ValueChanged += new System.EventHandler(this.dtpTuNgay1_ValueChanged);
            // 
            // dtpDenNgay1
            // 
            this.dtpDenNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay1.Location = new System.Drawing.Point(101, 28);
            this.dtpDenNgay1.Name = "dtpDenNgay1";
            this.dtpDenNgay1.Size = new System.Drawing.Size(98, 20);
            this.dtpDenNgay1.TabIndex = 671;
            this.dtpDenNgay1.ValueChanged += new System.EventHandler(this.dtpDenNgay1_ValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.fg_TheTS);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1340, 147);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách thanh lý";
            // 
            // fg_TheTS
            // 
            this.fg_TheTS.AllowEditing = false;
            this.fg_TheTS.AllowFiltering = true;
            this.fg_TheTS.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TheTS.ColumnInfo = resources.GetString("fg_TheTS.ColumnInfo");
            this.fg_TheTS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_TheTS.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TheTS.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TheTS.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TheTS.Location = new System.Drawing.Point(3, 16);
            this.fg_TheTS.Margin = new System.Windows.Forms.Padding(2);
            this.fg_TheTS.Name = "fg_TheTS";
            this.fg_TheTS.Rows.Count = 1;
            this.fg_TheTS.Rows.DefaultSize = 20;
            this.fg_TheTS.Rows.MinSize = 18;
            this.fg_TheTS.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg_TheTS.Size = new System.Drawing.Size(1334, 128);
            this.fg_TheTS.StyleInfo = resources.GetString("fg_TheTS.StyleInfo");
            this.fg_TheTS.TabIndex = 685;
            // 
            // frmToTrinhThanhLy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 623);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmToTrinhThanhLy";
            this.Text = "Thanh lý tài sản";
            this.Load += new System.EventHandler(this.frmToTrinhThanhLy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoDon.Properties)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TheTS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucButton btnLoadDL;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label14;
        private VSCM.Base.Controls.ucTextBox txtSoDon;
        private System.Windows.Forms.DateTimePicker dtpTuNgay1;
        private System.Windows.Forms.DateTimePicker dtpDenNgay1;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnXoa;
        private VSCM.Base.Controls.ucButton btnThem;
        private PheDuyet.ucPheDuyet ucPheDuyet1;
        private DevExpress.XtraEditors.SimpleButton btnXemIn;
        private VSCM.Base.Controls.ucFlexGrid fg_TheTS;
        private System.Windows.Forms.GroupBox groupBox1;

    }
}