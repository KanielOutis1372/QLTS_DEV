namespace TNG_TaiSan.QuanLyKho.KhoTaiSan
{
    partial class frmLuaChonTaiSan_TrongKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLuaChonTaiSan_TrongKho));
            this.cbbNhomTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbLoaiTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.txtKyHieu = new VSCM.Base.Controls.ucTextBox();
            this.btnChon = new VSCM.Base.Controls.ucButton();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnSelectAll = new VSCM.Base.Controls.ucButton();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbNhomTS
            // 
            this.cbbNhomTS.FieldGroup = "";
            this.cbbNhomTS.FieldName = "";
            this.cbbNhomTS.Location = new System.Drawing.Point(139, 26);
            this.cbbNhomTS.Name = "cbbNhomTS";
            this.cbbNhomTS.Properties.AutoHeight = false;
            this.cbbNhomTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTS.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTS.Properties.NullText = "";
            this.cbbNhomTS.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTS.Properties.View = this.gridView1;
            this.cbbNhomTS.Size = new System.Drawing.Size(147, 22);
            this.cbbNhomTS.TabIndex = 653;
            this.cbbNhomTS.EditValueChanged += new System.EventHandler(this.cbbNhomTS_EditValueChanged);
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
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(139, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 22);
            this.label2.TabIndex = 652;
            this.label2.Text = "Nhóm tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTS
            // 
            this.cbbLoaiTS.FieldGroup = "";
            this.cbbLoaiTS.FieldName = "";
            this.cbbLoaiTS.Location = new System.Drawing.Point(3, 26);
            this.cbbLoaiTS.Name = "cbbLoaiTS";
            this.cbbLoaiTS.Properties.AutoHeight = false;
            this.cbbLoaiTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiTS.Properties.DisplayMember = "TenLoai";
            this.cbbLoaiTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoaiTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoaiTS.Properties.NullText = "";
            this.cbbLoaiTS.Properties.ValueMember = "ID_LoaiTaiSan";
            this.cbbLoaiTS.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbLoaiTS.Size = new System.Drawing.Size(135, 22);
            this.cbbLoaiTS.TabIndex = 651;
            this.cbbLoaiTS.EditValueChanged += new System.EventHandler(this.cbbLoaiTS_EditValueChanged);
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
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 22);
            this.label4.TabIndex = 650;
            this.label4.Text = "Loại tài sản";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(287, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 22);
            this.label1.TabIndex = 647;
            this.label1.Text = "Tên chủng loại";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(446, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 22);
            this.label3.TabIndex = 646;
            this.label3.Text = "Ký hiệu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(287, 26);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(158, 22);
            this.txtTenTS.TabIndex = 648;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.FieldGroup = "";
            this.txtKyHieu.FieldName = "";
            this.txtKyHieu.Location = new System.Drawing.Point(446, 26);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Properties.AutoHeight = false;
            this.txtKyHieu.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtKyHieu.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtKyHieu.Properties.Name = "fProperties";
            this.txtKyHieu.Size = new System.Drawing.Size(151, 22);
            this.txtKyHieu.TabIndex = 649;
            this.txtKyHieu.Tag = "KyHieu";
            // 
            // btnChon
            // 
            this.btnChon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnChon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChon.Appearance.Options.UseFont = true;
            this.btnChon.Image = global::TNG_TaiSan.Properties.Resources.ico_Forward1;
            this.btnChon.Location = new System.Drawing.Point(3, 465);
            this.btnChon.Name = "btnChon";
            this.btnChon.Size = new System.Drawing.Size(102, 22);
            this.btnChon.TabIndex = 655;
            this.btnChon.Text = "&Xác nhận";
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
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
            this.fg.Location = new System.Drawing.Point(2, 54);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(938, 405);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 656;
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSelectAll.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectAll.Appearance.Options.UseFont = true;
            this.btnSelectAll.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnSelectAll.Location = new System.Drawing.Point(107, 465);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(102, 22);
            this.btnSelectAll.TabIndex = 657;
            this.btnSelectAll.Text = "&Chọn tất cả";
            this.btnSelectAll.Visible = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update1;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(599, 26);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(85, 22);
            this.btnTaiDuLieu.TabIndex = 658;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Nhóm tài sản";
            this.gridColumn2.FieldName = "TenNhomTS";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Loại tài sản";
            this.gridColumn1.FieldName = "TenLoai";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // frmLuaChonTaiSan_TrongKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 492);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.btnChon);
            this.Controls.Add(this.cbbNhomTS);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbLoaiTS);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTenTS);
            this.Controls.Add(this.txtKyHieu);
            this.Controls.Add(this.btnSelectAll);
            this.Name = "frmLuaChonTaiSan_TrongKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lựa chọn tài sản";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmLuaChonTaiSan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTS;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTS;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private VSCM.Base.Controls.ucTextBox txtKyHieu;
        private VSCM.Base.Controls.ucButton btnChon;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnSelectAll;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;

    }
}