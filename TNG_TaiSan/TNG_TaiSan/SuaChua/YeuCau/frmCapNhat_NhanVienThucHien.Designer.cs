namespace TNG_TaiSan.SuaChua.YeuCau
{
    partial class frmCapNhat_NhanVienThucHien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCapNhat_NhanVienThucHien));
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.cbbNhanVienThucHien = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.ucLabel2 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel3 = new VSCM.Base.Controls.ucLabel();
            this.dtpNgay_BatDau = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayKetThuc = new System.Windows.Forms.DateTimePicker();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.fg_NoiDung = new VSCM.Base.Controls.ucFlexGrid();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxHoanThanh = new DevExpress.XtraEditors.CheckEdit();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhanVienThucHien.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_NoiDung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxHoanThanh.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(12, 15);
            this.ucLabel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(143, 17);
            this.ucLabel1.TabIndex = 0;
            this.ucLabel1.Text = "Nhân viên thực hiện:";
            // 
            // cbbNhanVienThucHien
            // 
            this.cbbNhanVienThucHien.FieldGroup = "";
            this.cbbNhanVienThucHien.FieldName = "";
            this.cbbNhanVienThucHien.Location = new System.Drawing.Point(169, 7);
            this.cbbNhanVienThucHien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbbNhanVienThucHien.Name = "cbbNhanVienThucHien";
            this.cbbNhanVienThucHien.Properties.AutoHeight = false;
            this.cbbNhanVienThucHien.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhanVienThucHien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhanVienThucHien.Properties.DisplayMember = "TenDayDu";
            this.cbbNhanVienThucHien.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhanVienThucHien.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhanVienThucHien.Properties.NullText = "";
            this.cbbNhanVienThucHien.Properties.ValueMember = "MaNhanVien";
            this.cbbNhanVienThucHien.Properties.View = this.gridView2;
            this.cbbNhanVienThucHien.Size = new System.Drawing.Size(528, 22);
            this.cbbNhanVienThucHien.TabIndex = 689;
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3,
            this.gridColumn1,
            this.gridColumn2});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // ucLabel2
            // 
            this.ucLabel2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel2.FieldGroup = "";
            this.ucLabel2.FieldName = "";
            this.ucLabel2.Location = new System.Drawing.Point(9, 48);
            this.ucLabel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(125, 17);
            this.ucLabel2.TabIndex = 690;
            this.ucLabel2.Text = "Thời gian bắt đầu:";
            // 
            // ucLabel3
            // 
            this.ucLabel3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel3.FieldGroup = "";
            this.ucLabel3.FieldName = "";
            this.ucLabel3.Location = new System.Drawing.Point(363, 48);
            this.ucLabel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(152, 17);
            this.ucLabel3.TabIndex = 691;
            this.ucLabel3.Text = "Thời gian hoàn thành:";
            // 
            // dtpNgay_BatDau
            // 
            this.dtpNgay_BatDau.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay_BatDau.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpNgay_BatDau.Location = new System.Drawing.Point(169, 44);
            this.dtpNgay_BatDau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpNgay_BatDau.Name = "dtpNgay_BatDau";
            this.dtpNgay_BatDau.Size = new System.Drawing.Size(164, 22);
            this.dtpNgay_BatDau.TabIndex = 692;
            // 
            // dtpNgayKetThuc
            // 
            this.dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpNgayKetThuc.Location = new System.Drawing.Point(532, 44);
            this.dtpNgayKetThuc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            this.dtpNgayKetThuc.Size = new System.Drawing.Size(164, 22);
            this.dtpNgayKetThuc.TabIndex = 693;
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(115, 485);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(105, 31);
            this.btnHuy.TabIndex = 698;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(5, 485);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(105, 31);
            this.btnLuu.TabIndex = 697;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // fg_NoiDung
            // 
            this.fg_NoiDung.AllowFiltering = true;
            this.fg_NoiDung.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.MultiColumn;
            this.fg_NoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_NoiDung.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_NoiDung.ColumnInfo = resources.GetString("fg_NoiDung.ColumnInfo");
            this.fg_NoiDung.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_NoiDung.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_NoiDung.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_NoiDung.Location = new System.Drawing.Point(5, 85);
            this.fg_NoiDung.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.fg_NoiDung.Name = "fg_NoiDung";
            this.fg_NoiDung.Rows.Count = 1;
            this.fg_NoiDung.Rows.DefaultSize = 20;
            this.fg_NoiDung.Rows.MinSize = 18;
            this.fg_NoiDung.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_NoiDung.Size = new System.Drawing.Size(999, 238);
            this.fg_NoiDung.StyleInfo = resources.GetString("fg_NoiDung.StyleInfo");
            this.fg_NoiDung.TabIndex = 699;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.Location = new System.Drawing.Point(5, 356);
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(998, 121);
            this.txtGhiChu.TabIndex = 700;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 331);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 17);
            this.label1.TabIndex = 701;
            this.label1.Text = "Ghi chú";
            // 
            // cbxHoanThanh
            // 
            this.cbxHoanThanh.Location = new System.Drawing.Point(725, 46);
            this.cbxHoanThanh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbxHoanThanh.Name = "cbxHoanThanh";
            this.cbxHoanThanh.Properties.Caption = "Đã hoàn thành";
            this.cbxHoanThanh.Size = new System.Drawing.Size(143, 21);
            this.cbxHoanThanh.TabIndex = 702;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Chức vụ";
            this.gridColumn3.FieldName = "TenChucVu";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Tên nhân viên";
            this.gridColumn1.FieldName = "TenDayDu";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Bộ phận";
            this.gridColumn2.FieldName = "TenBoPhan";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 2;
            // 
            // frmCapNhat_NhanVienThucHien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1007, 522);
            this.Controls.Add(this.cbxHoanThanh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.fg_NoiDung);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.dtpNgayKetThuc);
            this.Controls.Add(this.dtpNgay_BatDau);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.cbbNhanVienThucHien);
            this.Controls.Add(this.ucLabel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmCapNhat_NhanVienThucHien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmCapNhat_NhanVienThucHien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhanVienThucHien.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_NoiDung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbxHoanThanh.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucLabel ucLabel1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhanVienThucHien;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucLabel ucLabel2;
        private VSCM.Base.Controls.ucLabel ucLabel3;
        private System.Windows.Forms.DateTimePicker dtpNgay_BatDau;
        private System.Windows.Forms.DateTimePicker dtpNgayKetThuc;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private VSCM.Base.Controls.ucFlexGrid fg_NoiDung;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraEditors.CheckEdit cbxHoanThanh;
    }
}