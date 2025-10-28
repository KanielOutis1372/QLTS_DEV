namespace TNG_TaiSan.SuaChua.BaoCao
{
    partial class frmSC_BaoCao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSC_BaoCao));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fg_thuchien = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fg_ViTri = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnXemChiTiet = new VSCM.Base.Controls.ucButton();
            this.btnXemInBC = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.fg_PhuTung = new VSCM.Base.Controls.ucFlexGrid();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_thuchien)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ViTri)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).BeginInit();
            this.SuspendLayout();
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
            this.fg.Location = new System.Drawing.Point(5, 6);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(939, 379);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 642;
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(87, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 22);
            this.label3.TabIndex = 657;
            this.label3.Text = "Đến ngày";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(3, 1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 22);
            this.label9.TabIndex = 654;
            this.label9.Text = "Từ ngày";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(3, 47);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(952, 446);
            this.tabControl1.TabIndex = 659;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_thuchien);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(944, 420);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1. BC Thực hiện sửa chữa";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fg_thuchien
            // 
            this.fg_thuchien.AllowFiltering = true;
            this.fg_thuchien.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_thuchien.ColumnInfo = resources.GetString("fg_thuchien.ColumnInfo");
            this.fg_thuchien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_thuchien.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_thuchien.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_thuchien.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_thuchien.Location = new System.Drawing.Point(2, 2);
            this.fg_thuchien.Margin = new System.Windows.Forms.Padding(2);
            this.fg_thuchien.Name = "fg_thuchien";
            this.fg_thuchien.Rows.Count = 1;
            this.fg_thuchien.Rows.DefaultSize = 20;
            this.fg_thuchien.Rows.MinSize = 18;
            this.fg_thuchien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_thuchien.Size = new System.Drawing.Size(940, 416);
            this.fg_thuchien.StyleInfo = resources.GetString("fg_thuchien.StyleInfo");
            this.fg_thuchien.TabIndex = 0;
            this.fg_thuchien.DoubleClick += new System.EventHandler(this.fg_thuchien_DoubleClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fg_ViTri);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(944, 420);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. BC Chi tiết theo tổ may";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fg_ViTri
            // 
            this.fg_ViTri.AllowFiltering = true;
            this.fg_ViTri.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ViTri.ColumnInfo = resources.GetString("fg_ViTri.ColumnInfo");
            this.fg_ViTri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ViTri.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ViTri.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ViTri.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ViTri.Location = new System.Drawing.Point(2, 2);
            this.fg_ViTri.Margin = new System.Windows.Forms.Padding(2);
            this.fg_ViTri.Name = "fg_ViTri";
            this.fg_ViTri.Rows.Count = 1;
            this.fg_ViTri.Rows.DefaultSize = 20;
            this.fg_ViTri.Rows.MinSize = 18;
            this.fg_ViTri.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ViTri.Size = new System.Drawing.Size(940, 416);
            this.fg_ViTri.StyleInfo = resources.GetString("fg_ViTri.StyleInfo");
            this.fg_ViTri.TabIndex = 2;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.fg);
            this.tabPage3.Controls.Add(this.btnXemChiTiet);
            this.tabPage3.Controls.Add(this.btnXemInBC);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(944, 420);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "3. BC Số lượng theo tháng";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnXemChiTiet
            // 
            this.btnXemChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXemChiTiet.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemChiTiet.Appearance.Options.UseFont = true;
            this.btnXemChiTiet.Image = global::TNG_TaiSan.Properties.Resources.ico_Task;
            this.btnXemChiTiet.Location = new System.Drawing.Point(5, 391);
            this.btnXemChiTiet.Name = "btnXemChiTiet";
            this.btnXemChiTiet.Size = new System.Drawing.Size(99, 25);
            this.btnXemChiTiet.TabIndex = 646;
            this.btnXemChiTiet.Text = "&Xem Chi Tiết";
            this.btnXemChiTiet.Visible = false;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);
            // 
            // btnXemInBC
            // 
            this.btnXemInBC.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXemInBC.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemInBC.Appearance.Options.UseFont = true;
            this.btnXemInBC.Image = global::TNG_TaiSan.Properties.Resources.ico_Print;
            this.btnXemInBC.Location = new System.Drawing.Point(110, 391);
            this.btnXemInBC.Name = "btnXemInBC";
            this.btnXemInBC.Size = new System.Drawing.Size(115, 25);
            this.btnXemInBC.TabIndex = 645;
            this.btnXemInBC.Text = "&Xem In Báo Cáo";
            this.btnXemInBC.Visible = false;
            this.btnXemInBC.Click += new System.EventHandler(this.btnXemInBC_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(168, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 22);
            this.label1.TabIndex = 660;
            this.label1.Text = "Chi nhánh";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(168, 24);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(104, 20);
            this.cbbChiNhanh.TabIndex = 661;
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
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(87, 24);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpDenNgay.TabIndex = 702;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(3, 24);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(83, 20);
            this.dtpTuNgay.TabIndex = 701;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(275, 22);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(79, 20);
            this.btnTaiDuLieu.TabIndex = 655;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.fg_PhuTung);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(944, 420);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "4. BC Phụ tùng sửa chữa";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // fg_PhuTung
            // 
            this.fg_PhuTung.AllowFiltering = true;
            this.fg_PhuTung.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_PhuTung.ColumnInfo = resources.GetString("fg_PhuTung.ColumnInfo");
            this.fg_PhuTung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_PhuTung.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_PhuTung.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_PhuTung.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_PhuTung.Location = new System.Drawing.Point(0, 0);
            this.fg_PhuTung.Margin = new System.Windows.Forms.Padding(2);
            this.fg_PhuTung.Name = "fg_PhuTung";
            this.fg_PhuTung.Rows.Count = 1;
            this.fg_PhuTung.Rows.DefaultSize = 20;
            this.fg_PhuTung.Rows.MinSize = 18;
            this.fg_PhuTung.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_PhuTung.Size = new System.Drawing.Size(944, 420);
            this.fg_PhuTung.StyleInfo = resources.GetString("fg_PhuTung.StyleInfo");
            this.fg_PhuTung.TabIndex = 1;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // frmSC_BaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(958, 494);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label9);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmSC_BaoCao";
            this.Text = "frmSC_BaoCao";
            this.Load += new System.EventHandler(this.frmSC_BaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_thuchien)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ViTri)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnXemInBC;
        private VSCM.Base.Controls.ucButton btnXemChiTiet;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucFlexGrid fg_thuchien;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private VSCM.Base.Controls.ucFlexGrid fg_ViTri;
        private System.Windows.Forms.TabPage tabPage4;
        private VSCM.Base.Controls.ucFlexGrid fg_PhuTung;

    }
}