namespace TNG_TaiSan.BaoDuong.BaoCao
{
    partial class frmBaoCaoThoiGian_SD_Tbi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoThoiGian_SD_Tbi));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnLoad = new VSCM.Base.Controls.ucButton();
            this.txtBaoDo = new DevExpress.XtraEditors.TextEdit();
            this.txtBaoXanh = new DevExpress.XtraEditors.TextEdit();
            this.lblDo = new System.Windows.Forms.Label();
            this.lblXanh = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnTaoMoi = new DevExpress.XtraEditors.SimpleButton();
            this.btnXem_Nhom = new DevExpress.XtraEditors.SimpleButton();
            this.fg_nhom = new VSCM.Base.Controls.ucFlexGrid();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoDo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoXanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhom)).BeginInit();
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
            this.fg.Location = new System.Drawing.Point(1, 71);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1210, 542);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.Click += new System.EventHandler(this.fg_Click);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // btnLoad
            // 
            this.btnLoad.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Appearance.Options.UseFont = true;
            this.btnLoad.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnLoad.Location = new System.Drawing.Point(207, 39);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(128, 26);
            this.btnLoad.TabIndex = 677;
            this.btnLoad.Text = "Tải dữ liệu";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // txtBaoDo
            // 
            this.txtBaoDo.EditValue = "";
            this.txtBaoDo.Location = new System.Drawing.Point(1143, 19);
            this.txtBaoDo.Margin = new System.Windows.Forms.Padding(4);
            this.txtBaoDo.Name = "txtBaoDo";
            this.txtBaoDo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaoDo.Properties.Appearance.Options.UseFont = true;
            this.txtBaoDo.Properties.Mask.EditMask = "n0";
            this.txtBaoDo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBaoDo.Size = new System.Drawing.Size(60, 20);
            this.txtBaoDo.TabIndex = 651;
            this.txtBaoDo.EditValueChanged += new System.EventHandler(this.txtBaoDo_EditValueChanged);
            // 
            // txtBaoXanh
            // 
            this.txtBaoXanh.EditValue = "";
            this.txtBaoXanh.Location = new System.Drawing.Point(963, 19);
            this.txtBaoXanh.Margin = new System.Windows.Forms.Padding(4);
            this.txtBaoXanh.Name = "txtBaoXanh";
            this.txtBaoXanh.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaoXanh.Properties.Appearance.Options.UseFont = true;
            this.txtBaoXanh.Properties.Mask.EditMask = "n0";
            this.txtBaoXanh.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBaoXanh.Size = new System.Drawing.Size(60, 20);
            this.txtBaoXanh.TabIndex = 650;
            this.txtBaoXanh.EditValueChanged += new System.EventHandler(this.txtBaoVang_EditValueChanged);
            // 
            // lblDo
            // 
            this.lblDo.AutoSize = true;
            this.lblDo.Location = new System.Drawing.Point(1046, 20);
            this.lblDo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDo.Name = "lblDo";
            this.lblDo.Size = new System.Drawing.Size(89, 17);
            this.lblDo.TabIndex = 1;
            this.lblDo.Text = "Cảnh báo đỏ";
            // 
            // lblXanh
            // 
            this.lblXanh.AutoSize = true;
            this.lblXanh.Location = new System.Drawing.Point(851, 21);
            this.lblXanh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblXanh.Name = "lblXanh";
            this.lblXanh.Size = new System.Drawing.Size(103, 17);
            this.lblXanh.TabIndex = 0;
            this.lblXanh.Text = "Cảnh báo xanh";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(6, 11);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(193, 27);
            this.label7.TabIndex = 680;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(6, 40);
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
            this.cbbLoaiTaiSan.Properties.View = this.gridView2;
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(193, 25);
            this.cbbLoaiTaiSan.TabIndex = 679;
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
            // btnTaoMoi
            // 
            this.btnTaoMoi.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoMoi.Image")));
            this.btnTaoMoi.Location = new System.Drawing.Point(341, 39);
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(168, 26);
            this.btnTaoMoi.TabIndex = 681;
            this.btnTaoMoi.Text = "Xem theo chi nhánh";
            this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
            // 
            // btnXem_Nhom
            // 
            this.btnXem_Nhom.Image = ((System.Drawing.Image)(resources.GetObject("btnXem_Nhom.Image")));
            this.btnXem_Nhom.Location = new System.Drawing.Point(515, 39);
            this.btnXem_Nhom.Name = "btnXem_Nhom";
            this.btnXem_Nhom.Size = new System.Drawing.Size(168, 26);
            this.btnXem_Nhom.TabIndex = 682;
            this.btnXem_Nhom.Text = "Xem theo nhóm TS";
            this.btnXem_Nhom.Click += new System.EventHandler(this.btnXem_Nhom_Click);
            // 
            // fg_nhom
            // 
            this.fg_nhom.AllowFiltering = true;
            this.fg_nhom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_nhom.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_nhom.ColumnInfo = resources.GetString("fg_nhom.ColumnInfo");
            this.fg_nhom.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_nhom.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_nhom.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_nhom.Location = new System.Drawing.Point(1, 71);
            this.fg_nhom.Name = "fg_nhom";
            this.fg_nhom.Rows.Count = 1;
            this.fg_nhom.Rows.DefaultSize = 20;
            this.fg_nhom.Rows.MinSize = 18;
            this.fg_nhom.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_nhom.Size = new System.Drawing.Size(1210, 542);
            this.fg_nhom.StyleInfo = resources.GetString("fg_nhom.StyleInfo");
            this.fg_nhom.TabIndex = 683;
            this.fg_nhom.Visible = false;
            this.fg_nhom.DoubleClick += new System.EventHandler(this.fg_nhom_DoubleClick);
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Loại tài sản";
            this.gridColumn3.FieldName = "TenLoai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // frmBaoCaoThoiGian_SD_Tbi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1210, 614);
            this.Controls.Add(this.btnXem_Nhom);
            this.Controls.Add(this.btnTaoMoi);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Controls.Add(this.txtBaoDo);
            this.Controls.Add(this.txtBaoXanh);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblDo);
            this.Controls.Add(this.lblXanh);
            this.Controls.Add(this.fg_nhom);
            this.Controls.Add(this.fg);
            this.Name = "frmBaoCaoThoiGian_SD_Tbi";
            this.Text = "frmBaoCaoThoiGian_SD_Tbi";
            this.Load += new System.EventHandler(this.frmBaoCaoThoiGian_SD_Tbi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoDo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoXanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnLoad;
        private DevExpress.XtraEditors.TextEdit txtBaoDo;
        private DevExpress.XtraEditors.TextEdit txtBaoXanh;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.Label lblXanh;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.SimpleButton btnTaoMoi;
        private DevExpress.XtraEditors.SimpleButton btnXem_Nhom;
        private VSCM.Base.Controls.ucFlexGrid fg_nhom;
    }
}