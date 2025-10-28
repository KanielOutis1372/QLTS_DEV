namespace TNG_TaiSan.KeToan.KeToanTaiSan
{
    partial class frmKeToanTaiSan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKeToanTaiSan));
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLoaiTaiSan = new VSCM.Base.Controls.ucTextBox();
            this.txtTheTaiSan = new VSCM.Base.Controls.ucTextBox();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            this.pnFilter = new DevExpress.XtraEditors.PanelControl();
            this.checkAll = new DevExpress.XtraEditors.CheckEdit();
            this.label4 = new System.Windows.Forms.Label();
            this.fgFilter = new VSCM.Base.Controls.ucFlexGrid();
            this.button1 = new System.Windows.Forms.Button();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTheTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnFilter)).BeginInit();
            this.pnFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkAll.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgFilter)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(626, 28);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(83, 21);
            this.btnTaiDuLieu.TabIndex = 668;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(6, 4);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 22);
            this.label3.TabIndex = 666;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(6, 27);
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
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(124, 22);
            this.cbbChiNhanh.TabIndex = 667;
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
            this.fg.Location = new System.Drawing.Point(6, 54);
            this.fg.Margin = new System.Windows.Forms.Padding(2);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1419, 582);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 669;
            this.fg.Click += new System.EventHandler(this.fg_Click);
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(259, 4);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(125, 22);
            this.label10.TabIndex = 674;
            this.label10.Text = "Thẻ tài sản";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(385, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 22);
            this.label2.TabIndex = 672;
            this.label2.Text = "Tên tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(385, 27);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(127, 22);
            this.txtTenTS.TabIndex = 673;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(513, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 22);
            this.label8.TabIndex = 670;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(131, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 22);
            this.label1.TabIndex = 676;
            this.label1.Text = "Loại tài sản";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtLoaiTaiSan
            // 
            this.txtLoaiTaiSan.FieldGroup = "";
            this.txtLoaiTaiSan.FieldName = "";
            this.txtLoaiTaiSan.Location = new System.Drawing.Point(131, 27);
            this.txtLoaiTaiSan.Name = "txtLoaiTaiSan";
            this.txtLoaiTaiSan.Properties.AutoHeight = false;
            this.txtLoaiTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtLoaiTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtLoaiTaiSan.Properties.Name = "fProperties";
            this.txtLoaiTaiSan.Size = new System.Drawing.Size(127, 22);
            this.txtLoaiTaiSan.TabIndex = 678;
            this.txtLoaiTaiSan.Click += new System.EventHandler(this.txtLoaiTaiSan_Click);
            // 
            // txtTheTaiSan
            // 
            this.txtTheTaiSan.FieldGroup = "";
            this.txtTheTaiSan.FieldName = "";
            this.txtTheTaiSan.Location = new System.Drawing.Point(259, 27);
            this.txtTheTaiSan.Name = "txtTheTaiSan";
            this.txtTheTaiSan.Properties.AutoHeight = false;
            this.txtTheTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTheTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTheTaiSan.Properties.Name = "fProperties";
            this.txtTheTaiSan.Size = new System.Drawing.Size(125, 22);
            this.txtTheTaiSan.TabIndex = 679;
            this.txtTheTaiSan.Tag = "SoThe_TaiSan";
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(513, 27);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(109, 22);
            this.txtSoMay.TabIndex = 680;
            this.txtSoMay.Tag = "SoMay";
            // 
            // pnFilter
            // 
            this.pnFilter.Controls.Add(this.button1);
            this.pnFilter.Controls.Add(this.checkAll);
            this.pnFilter.Controls.Add(this.label4);
            this.pnFilter.Controls.Add(this.fgFilter);
            this.pnFilter.Location = new System.Drawing.Point(131, 49);
            this.pnFilter.Name = "pnFilter";
            this.pnFilter.Size = new System.Drawing.Size(127, 220);
            this.pnFilter.TabIndex = 681;
            // 
            // checkAll
            // 
            this.checkAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkAll.Location = new System.Drawing.Point(2, 199);
            this.checkAll.Name = "checkAll";
            this.checkAll.Properties.Caption = "Chọn tất cả";
            this.checkAll.Size = new System.Drawing.Size(99, 19);
            this.checkAll.TabIndex = 676;
            this.checkAll.CheckedChanged += new System.EventHandler(this.checkAll_CheckedChanged);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(2, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 22);
            this.label4.TabIndex = 675;
            this.label4.Text = "Chọn loại danh mục";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fgFilter
            // 
            this.fgFilter.AllowFiltering = true;
            this.fgFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fgFilter.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgFilter.ColumnInfo = resources.GetString("fgFilter.ColumnInfo");
            this.fgFilter.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgFilter.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgFilter.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgFilter.Location = new System.Drawing.Point(3, 26);
            this.fgFilter.Margin = new System.Windows.Forms.Padding(2);
            this.fgFilter.Name = "fgFilter";
            this.fgFilter.Rows.Count = 1;
            this.fgFilter.Rows.DefaultSize = 20;
            this.fgFilter.Rows.MinSize = 18;
            this.fgFilter.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgFilter.Size = new System.Drawing.Size(121, 161);
            this.fgFilter.StyleInfo = resources.GetString("fgFilter.StyleInfo");
            this.fgFilter.TabIndex = 670;
            this.fgFilter.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgFilter_AfterEdit);
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button1.Location = new System.Drawing.Point(101, 194);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(24, 24);
            this.button1.TabIndex = 682;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // frmKeToanTaiSan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1432, 642);
            this.Controls.Add(this.pnFilter);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.txtTheTaiSan);
            this.Controls.Add(this.txtLoaiTaiSan);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTenTS);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbChiNhanh);
            this.Name = "frmKeToanTaiSan";
            this.ShowIcon = false;
            this.Text = "Kế toán tài sản";
            this.Deactivate += new System.EventHandler(this.frmKeToanTaiSan_Deactivate);
            this.Load += new System.EventHandler(this.frmKeToanTaiSan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTheTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnFilter)).EndInit();
            this.pnFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkAll.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgFilter)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucTextBox txtLoaiTaiSan;
        private VSCM.Base.Controls.ucTextBox txtTheTaiSan;
        private VSCM.Base.Controls.ucTextBox txtSoMay;
        private DevExpress.XtraEditors.PanelControl pnFilter;
        private DevExpress.XtraEditors.CheckEdit checkAll;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucFlexGrid fgFilter;
        private System.Windows.Forms.Button button1;
    }
}