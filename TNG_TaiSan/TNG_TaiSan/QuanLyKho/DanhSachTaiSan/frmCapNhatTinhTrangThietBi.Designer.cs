namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    partial class frmCapNhatTinhTrangThietBi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCapNhatTinhTrangThietBi));
            this.label8 = new System.Windows.Forms.Label();
            this.txtSoMay = new System.Windows.Forms.TextBox();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.cbbCNQuanLy = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.txtTenChungLoai = new VSCM.Base.Controls.ucTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbNhomTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView5 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.btnCapNhat = new VSCM.Base.Controls.ucButton();
            this.btnThemMoi = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView5)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(597, 3);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(139, 27);
            this.label8.TabIndex = 677;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtSoMay
            // 
            this.txtSoMay.BackColor = System.Drawing.Color.White;
            this.txtSoMay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoMay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoMay.ForeColor = System.Drawing.Color.Black;
            this.txtSoMay.Location = new System.Drawing.Point(597, 32);
            this.txtSoMay.Margin = new System.Windows.Forms.Padding(4);
            this.txtSoMay.Multiline = true;
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Size = new System.Drawing.Size(139, 25);
            this.txtSoMay.TabIndex = 678;
            this.txtSoMay.Tag = "SoMay";
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(740, 32);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(111, 25);
            this.btnTaiDuLieu.TabIndex = 676;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // cbbCNQuanLy
            // 
            this.cbbCNQuanLy.FieldGroup = "";
            this.cbbCNQuanLy.FieldName = "";
            this.cbbCNQuanLy.Location = new System.Drawing.Point(164, 32);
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
            this.cbbCNQuanLy.Size = new System.Drawing.Size(120, 25);
            this.cbbCNQuanLy.TabIndex = 675;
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
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 3);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(159, 27);
            this.label7.TabIndex = 672;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(164, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 27);
            this.label3.TabIndex = 674;
            this.label3.Text = "CN Quản Lý";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(3, 32);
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
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(160, 25);
            this.cbbLoaiTaiSan.TabIndex = 673;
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
            this.fg.Location = new System.Drawing.Point(3, 65);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg.Size = new System.Drawing.Size(1187, 581);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 679;
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            // 
            // txtTenChungLoai
            // 
            this.txtTenChungLoai.FieldGroup = "";
            this.txtTenChungLoai.FieldName = "";
            this.txtTenChungLoai.Location = new System.Drawing.Point(425, 32);
            this.txtTenChungLoai.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenChungLoai.Name = "txtTenChungLoai";
            this.txtTenChungLoai.Properties.AutoHeight = false;
            this.txtTenChungLoai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenChungLoai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenChungLoai.Properties.Name = "fProperties";
            this.txtTenChungLoai.Size = new System.Drawing.Size(171, 25);
            this.txtTenChungLoai.TabIndex = 681;
            this.txtTenChungLoai.Tag = "TenTaiSan";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(425, 3);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 27);
            this.label6.TabIndex = 680;
            this.label6.Text = "Tên tài sản";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbNhomTS
            // 
            this.cbbNhomTS.FieldGroup = "";
            this.cbbNhomTS.FieldName = "";
            this.cbbNhomTS.Location = new System.Drawing.Point(285, 31);
            this.cbbNhomTS.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbNhomTS.Properties.View = this.gridView5;
            this.cbbNhomTS.Size = new System.Drawing.Size(139, 25);
            this.cbbNhomTS.TabIndex = 683;
            this.cbbNhomTS.EditValueChanged += new System.EventHandler(this.cbbNhomTS_EditValueChanged);
            // 
            // gridView5
            // 
            this.gridView5.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn5});
            this.gridView5.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView5.Name = "gridView5";
            this.gridView5.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView5.OptionsView.ShowGroupPanel = false;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Nhóm tài sản";
            this.gridColumn5.FieldName = "TenNhomTS";
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 0;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(285, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 27);
            this.label4.TabIndex = 682;
            this.label4.Text = "Nhóm tài sản";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Appearance.Options.UseFont = true;
            this.btnCapNhat.Image = ((System.Drawing.Image)(resources.GetObject("btnCapNhat.Image")));
            this.btnCapNhat.Location = new System.Drawing.Point(1073, 3);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(105, 31);
            this.btnCapNhat.TabIndex = 684;
            this.btnCapNhat.Text = "&Cập nhật mã số kế toán";
            this.btnCapNhat.Visible = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMoi.Appearance.Options.UseFont = true;
            this.btnThemMoi.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemMoi.Location = new System.Drawing.Point(856, 32);
            this.btnThemMoi.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(154, 25);
            this.btnThemMoi.TabIndex = 685;
            this.btnThemMoi.Text = "Thêm mới tài sản";
            this.btnThemMoi.Click += new System.EventHandler(this.ucButton1_Click);
            // 
            // frmCapNhatTinhTrangThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1191, 650);
            this.Controls.Add(this.btnThemMoi);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.cbbNhomTS);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTenChungLoai);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.fg);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.cbbCNQuanLy);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbLoaiTaiSan);
            this.Name = "frmCapNhatTinhTrangThietBi";
            this.Text = "frmCapNhatTinhTrangThietBi";
            this.Load += new System.EventHandler(this.frmCapNhatTinhTrangThietBi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbCNQuanLy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenChungLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSoMay;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbCNQuanLy;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucTextBox txtTenChungLoai;
        private System.Windows.Forms.Label label6;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTS;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucButton btnCapNhat;
        private VSCM.Base.Controls.ucButton btnThemMoi;
    }
}