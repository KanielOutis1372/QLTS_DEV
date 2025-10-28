namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_LuanChuyen_New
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_LuanChuyen_New));
            this.fg_ChoMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fg_DiMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.label7 = new System.Windows.Forms.Label();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.fg_TT = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuon)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DiMuon)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fg_ChoMuon
            // 
            this.fg_ChoMuon.AllowEditing = false;
            this.fg_ChoMuon.AllowFiltering = true;
            this.fg_ChoMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChoMuon.ColumnInfo = resources.GetString("fg_ChoMuon.ColumnInfo");
            this.fg_ChoMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChoMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChoMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChoMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChoMuon.Location = new System.Drawing.Point(2, 2);
            this.fg_ChoMuon.Name = "fg_ChoMuon";
            this.fg_ChoMuon.Rows.Count = 1;
            this.fg_ChoMuon.Rows.DefaultSize = 20;
            this.fg_ChoMuon.Rows.MinSize = 18;
            this.fg_ChoMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChoMuon.Size = new System.Drawing.Size(1231, 150);
            this.fg_ChoMuon.StyleInfo = resources.GetString("fg_ChoMuon.StyleInfo");
            this.fg_ChoMuon.TabIndex = 446;
            this.fg_ChoMuon.Click += new System.EventHandler(this.fg_ChoMuon_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fg_DiMuon);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(1235, 263);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. BC đi mượn";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fg_DiMuon
            // 
            this.fg_DiMuon.AllowEditing = false;
            this.fg_DiMuon.AllowFiltering = true;
            this.fg_DiMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DiMuon.ColumnInfo = resources.GetString("fg_DiMuon.ColumnInfo");
            this.fg_DiMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DiMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DiMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DiMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DiMuon.Location = new System.Drawing.Point(2, 2);
            this.fg_DiMuon.Name = "fg_DiMuon";
            this.fg_DiMuon.Rows.Count = 1;
            this.fg_DiMuon.Rows.DefaultSize = 20;
            this.fg_DiMuon.Rows.MinSize = 18;
            this.fg_DiMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DiMuon.Size = new System.Drawing.Size(1231, 259);
            this.fg_DiMuon.StyleInfo = resources.GetString("fg_DiMuon.StyleInfo");
            this.fg_DiMuon.TabIndex = 447;
            this.fg_DiMuon.Click += new System.EventHandler(this.fg_DiMuon_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1243, 180);
            this.tabControl1.TabIndex = 683;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_ChoMuon);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(1235, 154);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1. BC Cho mượn";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(156, 31);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(76, 20);
            this.btnTaiDuLieu.TabIndex = 682;
            this.btnTaiDuLieu.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(7, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(146, 22);
            this.label7.TabIndex = 680;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(7, 31);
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
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(146, 25);
            this.cbbLoaiTaiSan.TabIndex = 681;
            this.cbbLoaiTaiSan.Tag = "0";
            this.cbbLoaiTaiSan.EditValueChanged += new System.EventHandler(this.cbbLoaiTaiSan_EditValueChanged);
            // 
            // fg_TT
            // 
            this.fg_TT.AllowFiltering = true;
            this.fg_TT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TT.ColumnInfo = resources.GetString("fg_TT.ColumnInfo");
            this.fg_TT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_TT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TT.Location = new System.Drawing.Point(0, 0);
            this.fg_TT.Margin = new System.Windows.Forms.Padding(2);
            this.fg_TT.Name = "fg_TT";
            this.fg_TT.Rows.Count = 1;
            this.fg_TT.Rows.DefaultSize = 20;
            this.fg_TT.Rows.MinSize = 18;
            this.fg_TT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_TT.Size = new System.Drawing.Size(1243, 488);
            this.fg_TT.StyleInfo = resources.GetString("fg_TT.StyleInfo");
            this.fg_TT.TabIndex = 4;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(7, 62);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.fg_TT);
            this.splitContainer1.Size = new System.Drawing.Size(1243, 672);
            this.splitContainer1.SplitterDistance = 180;
            this.splitContainer1.TabIndex = 684;
            // 
            // frmBC_LuanChuyen_New
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 736);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmBC_LuanChuyen_New";
            this.Text = "frmBC_LuanChuyen_New";
            this.Load += new System.EventHandler(this.frmBC_LuanChuyen_New_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuon)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_DiMuon)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TT)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg_ChoMuon;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_DiMuon;
        private System.Windows.Forms.TabControl tabControl1;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private System.Windows.Forms.Label label7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private VSCM.Base.Controls.ucFlexGrid fg_TT;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}