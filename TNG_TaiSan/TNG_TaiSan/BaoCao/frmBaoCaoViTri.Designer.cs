namespace TNG_TaiSan.BaoCao
{
    partial class frmBaoCaoViTri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoViTri));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fg_chitiet = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_chitiet)).BeginInit();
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
            this.fg.Location = new System.Drawing.Point(2, 70);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(625, 507);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_BeforeEdit);
            this.fg.Click += new System.EventHandler(this.fg_Click);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.label3);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.label7);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbLoaiTaiSan);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.fg_chitiet);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1048, 643);
            this.splitContainerControl1.SplitterPosition = 630;
            this.splitContainerControl1.TabIndex = 702;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(271, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(208, 34);
            this.label3.TabIndex = 681;
            this.label3.Text = "Kích đúp cột SL máy chưa quét \r\nđể xem danh sách\r\n";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(6, 619);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(464, 17);
            this.label2.TabIndex = 680;
            this.label2.Text = "SL máy chưa quét = SL máy chưa được quét vị trí + SL máy quét sai vị trí";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(6, 595);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(452, 17);
            this.label1.TabIndex = 679;
            this.label1.Text = "SL máy đang sử dụng = SL máy trên chuyền + SL máy tại các bộ phận";
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(162, 38);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(103, 25);
            this.btnTaiDuLieu.TabIndex = 676;
            this.btnTaiDuLieu.Text = "Tải DL";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(13, 9);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(142, 27);
            this.label7.TabIndex = 677;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(13, 38);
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
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(143, 25);
            this.cbbLoaiTaiSan.TabIndex = 678;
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
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Loại tài sản";
            this.gridColumn3.FieldName = "TenLoai";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // fg_chitiet
            // 
            this.fg_chitiet.AllowFiltering = true;
            this.fg_chitiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_chitiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_chitiet.ColumnInfo = resources.GetString("fg_chitiet.ColumnInfo");
            this.fg_chitiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_chitiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_chitiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_chitiet.Location = new System.Drawing.Point(9, 70);
            this.fg_chitiet.Name = "fg_chitiet";
            this.fg_chitiet.Rows.Count = 1;
            this.fg_chitiet.Rows.DefaultSize = 20;
            this.fg_chitiet.Rows.MinSize = 18;
            this.fg_chitiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_chitiet.Size = new System.Drawing.Size(404, 507);
            this.fg_chitiet.StyleInfo = resources.GetString("fg_chitiet.StyleInfo");
            this.fg_chitiet.TabIndex = 1;
            // 
            // frmBaoCaoViTri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 643);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBaoCaoViTri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo vị trí";
            this.Load += new System.EventHandler(this.frmBaoCaoViTri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_chitiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucFlexGrid fg_chitiet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}