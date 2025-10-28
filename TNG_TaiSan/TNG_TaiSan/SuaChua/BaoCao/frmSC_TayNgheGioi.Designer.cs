namespace TNG_TaiSan.SuaChua.BaoCao
{
    partial class frmSC_TayNgheGioi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSC_TayNgheGioi));
            this.cbbNhomTaiSan1 = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label2 = new System.Windows.Forms.Label();
            this.fg_1 = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.cbbNhomTaiSan2 = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label1 = new System.Windows.Forms.Label();
            this.fg2 = new VSCM.Base.Controls.ucFlexGrid();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnLoadDL_2 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg2)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbNhomTaiSan1
            // 
            this.cbbNhomTaiSan1.FieldGroup = "";
            this.cbbNhomTaiSan1.FieldName = "";
            this.cbbNhomTaiSan1.Location = new System.Drawing.Point(5, 35);
            this.cbbNhomTaiSan1.Margin = new System.Windows.Forms.Padding(4);
            this.cbbNhomTaiSan1.Name = "cbbNhomTaiSan1";
            this.cbbNhomTaiSan1.Properties.AutoHeight = false;
            this.cbbNhomTaiSan1.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTaiSan1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTaiSan1.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTaiSan1.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTaiSan1.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTaiSan1.Properties.NullText = "";
            this.cbbNhomTaiSan1.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTaiSan1.Properties.View = this.gridView2;
            this.cbbNhomTaiSan1.Size = new System.Drawing.Size(219, 25);
            this.cbbNhomTaiSan1.TabIndex = 664;
            this.cbbNhomTaiSan1.EditValueChanged += new System.EventHandler(this.cbbNhomTaiSan1_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(5, 6);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 27);
            this.label2.TabIndex = 663;
            this.label2.Text = "Nhóm tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fg_1
            // 
            this.fg_1.AllowFiltering = true;
            this.fg_1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_1.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_1.ColumnInfo = resources.GetString("fg_1.ColumnInfo");
            this.fg_1.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_1.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_1.Location = new System.Drawing.Point(5, 65);
            this.fg_1.Name = "fg_1";
            this.fg_1.Rows.Count = 1;
            this.fg_1.Rows.DefaultSize = 20;
            this.fg_1.Rows.MinSize = 18;
            this.fg_1.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_1.Size = new System.Drawing.Size(1297, 268);
            this.fg_1.StyleInfo = resources.GetString("fg_1.StyleInfo");
            this.fg_1.TabIndex = 665;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.simpleButton1);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbNhomTaiSan1);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.fg2);
            this.splitContainerControl1.Panel2.Controls.Add(this.cbbNhomTaiSan2);
            this.splitContainerControl1.Panel2.Controls.Add(this.label1);
            this.splitContainerControl1.Panel2.Controls.Add(this.btnLoadDL_2);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1305, 660);
            this.splitContainerControl1.SplitterPosition = 355;
            this.splitContainerControl1.TabIndex = 667;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // cbbNhomTaiSan2
            // 
            this.cbbNhomTaiSan2.FieldGroup = "";
            this.cbbNhomTaiSan2.FieldName = "";
            this.cbbNhomTaiSan2.Location = new System.Drawing.Point(4, 52);
            this.cbbNhomTaiSan2.Margin = new System.Windows.Forms.Padding(4);
            this.cbbNhomTaiSan2.Name = "cbbNhomTaiSan2";
            this.cbbNhomTaiSan2.Properties.AutoHeight = false;
            this.cbbNhomTaiSan2.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTaiSan2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTaiSan2.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTaiSan2.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTaiSan2.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTaiSan2.Properties.NullText = "";
            this.cbbNhomTaiSan2.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTaiSan2.Properties.View = this.gridView1;
            this.cbbNhomTaiSan2.Size = new System.Drawing.Size(219, 25);
            this.cbbNhomTaiSan2.TabIndex = 671;
            this.cbbNhomTaiSan2.EditValueChanged += new System.EventHandler(this.cbbNhomTaiSan2_EditValueChanged);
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
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(4, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 27);
            this.label1.TabIndex = 670;
            this.label1.Text = "Nhóm tài sản";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fg2
            // 
            this.fg2.AllowFiltering = true;
            this.fg2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg2.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg2.ColumnInfo = resources.GetString("fg2.ColumnInfo");
            this.fg2.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg2.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg2.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg2.Location = new System.Drawing.Point(5, 82);
            this.fg2.Name = "fg2";
            this.fg2.Rows.Count = 1;
            this.fg2.Rows.DefaultSize = 20;
            this.fg2.Rows.MinSize = 18;
            this.fg2.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg2.Size = new System.Drawing.Size(1297, 206);
            this.fg2.StyleInfo = resources.GetString("fg2.StyleInfo");
            this.fg2.TabIndex = 673;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.simpleButton1.Location = new System.Drawing.Point(341, 34);
            this.simpleButton1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(107, 26);
            this.simpleButton1.TabIndex = 667;
            this.simpleButton1.Text = "Báo cáo";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Tên nhóm tài sản";
            this.gridColumn1.FieldName = "TenNhomTS";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(228, 34);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(107, 26);
            this.btnTaiDuLieu.TabIndex = 666;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Tên nhóm tài sản";
            this.gridColumn2.FieldName = "TenNhomTS";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // btnLoadDL_2
            // 
            this.btnLoadDL_2.Image = ((System.Drawing.Image)(resources.GetObject("btnLoadDL_2.Image")));
            this.btnLoadDL_2.Location = new System.Drawing.Point(226, 51);
            this.btnLoadDL_2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLoadDL_2.Name = "btnLoadDL_2";
            this.btnLoadDL_2.Size = new System.Drawing.Size(107, 26);
            this.btnLoadDL_2.TabIndex = 672;
            this.btnLoadDL_2.Text = "Tải dữ liệu";
            this.btnLoadDL_2.Click += new System.EventHandler(this.btnLoadDL_2_Click);
            // 
            // frmSC_TayNgheGioi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1305, 660);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmSC_TayNgheGioi";
            this.Text = "frmSC_TayNgheGioi";
            this.Load += new System.EventHandler(this.frmSC_TayNgheGioi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTaiSan1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucFlexGrid fg_1;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTaiSan2;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton btnLoadDL_2;
        private VSCM.Base.Controls.ucFlexGrid fg2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
    }
}