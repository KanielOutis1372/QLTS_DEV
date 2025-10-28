namespace TNG_TaiSan.DanhSachTaiSan
{
    partial class frmThemTSVaoCLTS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThemTSVaoCLTS));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.cbbCNQuanLy = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCapNhat = new VSCM.Base.Controls.ucButton();
            this.btnReload = new VSCM.Base.Controls.ucButton();
            this.btnCapNhat_NhieuTS = new VSCM.Base.Controls.ucButton();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSoMay = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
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
            this.fg.Location = new System.Drawing.Point(-4, 67);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1287, 513);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 646;
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // cbbCNQuanLy
            // 
            this.cbbCNQuanLy.FieldGroup = "";
            this.cbbCNQuanLy.FieldName = "";
            this.cbbCNQuanLy.Location = new System.Drawing.Point(4, 35);
            this.cbbCNQuanLy.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbCNQuanLy.Size = new System.Drawing.Size(169, 25);
            this.cbbCNQuanLy.TabIndex = 648;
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
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(4, 4);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 29);
            this.label3.TabIndex = 647;
            this.label3.Text = "CN Quản Lý";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Appearance.Options.UseFont = true;
            this.btnCapNhat.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhat.Location = new System.Drawing.Point(4, 592);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(183, 27);
            this.btnCapNhat.TabIndex = 649;
            this.btnCapNhat.Text = "&Cập Nhật Chủng Loại";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnReload
            // 
            this.btnReload.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReload.Appearance.Options.UseFont = true;
            this.btnReload.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnReload.Location = new System.Drawing.Point(413, 31);
            this.btnReload.Margin = new System.Windows.Forms.Padding(4);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(108, 27);
            this.btnReload.TabIndex = 650;
            this.btnReload.Text = "&Tải dữ liệu";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnCapNhat_NhieuTS
            // 
            this.btnCapNhat_NhieuTS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat_NhieuTS.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat_NhieuTS.Appearance.Options.UseFont = true;
            this.btnCapNhat_NhieuTS.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhat_NhieuTS.Location = new System.Drawing.Point(191, 592);
            this.btnCapNhat_NhieuTS.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat_NhieuTS.Name = "btnCapNhat_NhieuTS";
            this.btnCapNhat_NhieuTS.Size = new System.Drawing.Size(218, 27);
            this.btnCapNhat_NhieuTS.TabIndex = 651;
            this.btnCapNhat_NhieuTS.Text = "&Cập Nhật  nhiều Chủng Loại";
            this.btnCapNhat_NhieuTS.Click += new System.EventHandler(this.btnCapNhat_NhieuTS_Click);
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(175, 4);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(232, 29);
            this.label8.TabIndex = 652;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoMay
            // 
            this.txtSoMay.BackColor = System.Drawing.Color.White;
            this.txtSoMay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoMay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoMay.ForeColor = System.Drawing.Color.Black;
            this.txtSoMay.Location = new System.Drawing.Point(175, 34);
            this.txtSoMay.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoMay.Multiline = true;
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Size = new System.Drawing.Size(232, 25);
            this.txtSoMay.TabIndex = 653;
            this.txtSoMay.Tag = "SoMay";
            // 
            // frmThemTSVaoCLTS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 625);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.btnCapNhat_NhieuTS);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.cbbCNQuanLy);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmThemTSVaoCLTS";
            this.Text = "frmThemTSVaoCLTS";
            this.Load += new System.EventHandler(this.frmThemTSVaoCLTS_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbCNQuanLy;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucButton btnCapNhat;
        private VSCM.Base.Controls.ucButton btnReload;
        private VSCM.Base.Controls.ucButton btnCapNhat_NhieuTS;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSoMay;
    }
}