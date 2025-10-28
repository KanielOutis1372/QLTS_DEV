namespace TNG_TaiSan.QuanLyKho.KiemKe
{
    partial class frmChonNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChonNhanVien));
            this.fg_nhanvien = new VSCM.Base.Controls.ucFlexGrid();
            this.txtTenDangNhap = new VSCM.Base.Controls.ucTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTimKiem = new VSCM.Base.Controls.ucButton();
            this.txtHoTen = new VSCM.Base.Controls.ucTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaNS = new VSCM.Base.Controls.ucTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.asd = new System.Windows.Forms.Label();
            this.cbbBoPhan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDangNhap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaNS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbBoPhan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            this.SuspendLayout();
            // 
            // fg_nhanvien
            // 
            this.fg_nhanvien.AllowFiltering = true;
            this.fg_nhanvien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_nhanvien.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_nhanvien.ColumnInfo = resources.GetString("fg_nhanvien.ColumnInfo");
            this.fg_nhanvien.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_nhanvien.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_nhanvien.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_nhanvien.Location = new System.Drawing.Point(5, 64);
            this.fg_nhanvien.Margin = new System.Windows.Forms.Padding(4);
            this.fg_nhanvien.Name = "fg_nhanvien";
            this.fg_nhanvien.Rows.Count = 1;
            this.fg_nhanvien.Rows.DefaultSize = 20;
            this.fg_nhanvien.Rows.MinSize = 18;
            this.fg_nhanvien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_nhanvien.Size = new System.Drawing.Size(1109, 443);
            this.fg_nhanvien.StyleInfo = resources.GetString("fg_nhanvien.StyleInfo");
            this.fg_nhanvien.TabIndex = 699;
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.FieldGroup = "";
            this.txtTenDangNhap.FieldName = "";
            this.txtTenDangNhap.Location = new System.Drawing.Point(541, 31);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Properties.AutoHeight = false;
            this.txtTenDangNhap.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenDangNhap.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenDangNhap.Properties.Name = "fProperties";
            this.txtTenDangNhap.Size = new System.Drawing.Size(179, 25);
            this.txtTenDangNhap.TabIndex = 4;
            this.txtTenDangNhap.Tag = "TenDangNhap";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(541, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 27);
            this.label2.TabIndex = 714;
            this.label2.Text = "Tên Đăng Nhập";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Appearance.Options.UseFont = true;
            this.btnTimKiem.Image = global::TNG_TaiSan.Properties.Resources.ico_Search;
            this.btnTimKiem.Location = new System.Drawing.Point(918, 27);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 29);
            this.btnTimKiem.TabIndex = 6;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtHoTen
            // 
            this.txtHoTen.FieldGroup = "";
            this.txtHoTen.FieldName = "";
            this.txtHoTen.Location = new System.Drawing.Point(722, 31);
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(4);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Properties.AutoHeight = false;
            this.txtHoTen.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtHoTen.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtHoTen.Properties.Name = "fProperties";
            this.txtHoTen.Size = new System.Drawing.Size(193, 25);
            this.txtHoTen.TabIndex = 5;
            this.txtHoTen.Tag = "HoTen";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(722, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(193, 27);
            this.label4.TabIndex = 711;
            this.label4.Text = "Họ Tên";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtMaNS
            // 
            this.txtMaNS.FieldGroup = "";
            this.txtMaNS.FieldName = "";
            this.txtMaNS.Location = new System.Drawing.Point(345, 31);
            this.txtMaNS.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaNS.Name = "txtMaNS";
            this.txtMaNS.Properties.AutoHeight = false;
            this.txtMaNS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtMaNS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtMaNS.Properties.Name = "fProperties";
            this.txtMaNS.Size = new System.Drawing.Size(193, 25);
            this.txtMaNS.TabIndex = 3;
            this.txtMaNS.Tag = "MaNhanVien";
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(345, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 27);
            this.label3.TabIndex = 709;
            this.label3.Text = "Mã Nhân Sự";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // asd
            // 
            this.asd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.asd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.asd.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.asd.ForeColor = System.Drawing.Color.White;
            this.asd.Location = new System.Drawing.Point(150, 3);
            this.asd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.asd.Name = "asd";
            this.asd.Size = new System.Drawing.Size(193, 27);
            this.asd.TabIndex = 708;
            this.asd.Text = "Bộ Phận";
            this.asd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbBoPhan
            // 
            this.cbbBoPhan.FieldGroup = "";
            this.cbbBoPhan.FieldName = "";
            this.cbbBoPhan.Location = new System.Drawing.Point(150, 31);
            this.cbbBoPhan.Margin = new System.Windows.Forms.Padding(4);
            this.cbbBoPhan.Name = "cbbBoPhan";
            this.cbbBoPhan.Properties.AutoHeight = false;
            this.cbbBoPhan.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbBoPhan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbBoPhan.Properties.DisplayMember = "TenBoPhan";
            this.cbbBoPhan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbBoPhan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbBoPhan.Properties.NullText = "";
            this.cbbBoPhan.Properties.ValueMember = "MaBoPhan";
            this.cbbBoPhan.Properties.View = this.gridView1;
            this.cbbBoPhan.Size = new System.Drawing.Size(193, 25);
            this.cbbBoPhan.TabIndex = 2;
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
            this.gridColumn2.Caption = "Bộ Phận";
            this.gridColumn2.FieldName = "TenBoPhan";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(5, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 27);
            this.label1.TabIndex = 717;
            this.label1.Text = "Chi nhánh";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(5, 31);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbChiNhanh.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbChiNhanh.Size = new System.Drawing.Size(143, 25);
            this.cbbChiNhanh.TabIndex = 1;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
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
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Chi nhánh";
            this.gridColumn1.FieldName = "TenChiNhanh";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(99, 513);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(89, 31);
            this.btnHuy.TabIndex = 8;
            this.btnHuy.Text = "&Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(6, 513);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(89, 31);
            this.btnLuu.TabIndex = 7;
            this.btnLuu.Text = "&Lưu lại";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // frmChonNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1118, 547);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaNS);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.asd);
            this.Controls.Add(this.cbbBoPhan);
            this.Controls.Add(this.fg_nhanvien);
            this.Name = "frmChonNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn người thực hiện kiểm kê";
            this.Load += new System.EventHandler(this.frmChonNhanVien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDangNhap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaNS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbBoPhan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg_nhanvien;
        private VSCM.Base.Controls.ucTextBox txtTenDangNhap;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucButton btnTimKiem;
        private VSCM.Base.Controls.ucTextBox txtHoTen;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucTextBox txtMaNS;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label asd;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbBoPhan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;

    }
}