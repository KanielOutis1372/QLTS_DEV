namespace TNG_TaiSan.DanhMuc
{
	partial class frmDanhMucChucNang_ThemNguoiDung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhMucChucNang_ThemNguoiDung));
            this.fg_nhanvien = new VSCM.Base.Controls.ucFlexGrid();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.asd = new System.Windows.Forms.Label();
            this.cbbBoPhan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnXacNhan = new VSCM.Base.Controls.ucButton();
            this.txtMaNS = new VSCM.Base.Controls.ucTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHoTen = new VSCM.Base.Controls.ucTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnTimKiem = new VSCM.Base.Controls.ucButton();
            this.txtTenDangNhap = new VSCM.Base.Controls.ucTextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbBoPhan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaNS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDangNhap.Properties)).BeginInit();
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
            this.fg_nhanvien.Location = new System.Drawing.Point(2, 49);
            this.fg_nhanvien.Name = "fg_nhanvien";
            this.fg_nhanvien.Rows.Count = 1;
            this.fg_nhanvien.Rows.DefaultSize = 20;
            this.fg_nhanvien.Rows.MinSize = 18;
            this.fg_nhanvien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_nhanvien.Size = new System.Drawing.Size(867, 398);
            this.fg_nhanvien.StyleInfo = resources.GetString("fg_nhanvien.StyleInfo");
            this.fg_nhanvien.TabIndex = 445;
            this.fg_nhanvien.Click += new System.EventHandler(this.fg_nhanvien_Click);
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(2, 24);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(107, 21);
            this.cbbChiNhanh.TabIndex = 479;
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
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(2, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 22);
            this.label3.TabIndex = 480;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // asd
            // 
            this.asd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.asd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.asd.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.asd.ForeColor = System.Drawing.Color.White;
            this.asd.Location = new System.Drawing.Point(111, 1);
            this.asd.Name = "asd";
            this.asd.Size = new System.Drawing.Size(167, 22);
            this.asd.TabIndex = 482;
            this.asd.Text = "Bộ Phận";
            this.asd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbBoPhan
            // 
            this.cbbBoPhan.FieldGroup = "";
            this.cbbBoPhan.FieldName = "";
            this.cbbBoPhan.Location = new System.Drawing.Point(111, 24);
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
            this.cbbBoPhan.Size = new System.Drawing.Size(167, 21);
            this.cbbBoPhan.TabIndex = 481;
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
            // btnXacNhan
            // 
            this.btnXacNhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXacNhan.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.Appearance.Options.UseFont = true;
            this.btnXacNhan.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnXacNhan.Location = new System.Drawing.Point(2, 453);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(92, 25);
            this.btnXacNhan.TabIndex = 678;
            this.btnXacNhan.Text = "&Xác Nhận";
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // txtMaNS
            // 
            this.txtMaNS.FieldGroup = "";
            this.txtMaNS.FieldName = "";
            this.txtMaNS.Location = new System.Drawing.Point(280, 24);
            this.txtMaNS.Name = "txtMaNS";
            this.txtMaNS.Properties.AutoHeight = false;
            this.txtMaNS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtMaNS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtMaNS.Properties.Name = "fProperties";
            this.txtMaNS.Size = new System.Drawing.Size(155, 21);
            this.txtMaNS.TabIndex = 680;
            this.txtMaNS.Tag = "MaNhanVien";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(280, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 22);
            this.label2.TabIndex = 679;
            this.label2.Text = "Mã Nhân Sự";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtHoTen
            // 
            this.txtHoTen.FieldGroup = "";
            this.txtHoTen.FieldName = "";
            this.txtHoTen.Location = new System.Drawing.Point(595, 24);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Properties.AutoHeight = false;
            this.txtHoTen.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtHoTen.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtHoTen.Properties.Name = "fProperties";
            this.txtHoTen.Size = new System.Drawing.Size(155, 21);
            this.txtHoTen.TabIndex = 682;
            this.txtHoTen.Tag = "HoTen";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(595, 1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(155, 22);
            this.label4.TabIndex = 681;
            this.label4.Text = "Họ Tên";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Appearance.Options.UseFont = true;
            this.btnTimKiem.Image = global::TNG_TaiSan.Properties.Resources.ico_Search;
            this.btnTimKiem.Location = new System.Drawing.Point(756, 20);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(90, 25);
            this.btnTimKiem.TabIndex = 683;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.FieldGroup = "";
            this.txtTenDangNhap.FieldName = "";
            this.txtTenDangNhap.Location = new System.Drawing.Point(438, 24);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Properties.AutoHeight = false;
            this.txtTenDangNhap.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenDangNhap.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenDangNhap.Properties.Name = "fProperties";
            this.txtTenDangNhap.Size = new System.Drawing.Size(155, 21);
            this.txtTenDangNhap.TabIndex = 685;
            this.txtTenDangNhap.Tag = "TenDangNhap";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(438, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 22);
            this.label1.TabIndex = 684;
            this.label1.Text = "Tên Đăng Nhập";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmDanhMucChucNang_ThemNguoiDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 482);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaNS);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.asd);
            this.Controls.Add(this.cbbBoPhan);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.fg_nhanvien);
            this.Name = "frmDanhMucChucNang_ThemNguoiDung";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmDanhMucChucNang_ThemNguoiDung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbBoPhan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaNS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtHoTen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDangNhap.Properties)).EndInit();
            this.ResumeLayout(false);

		}

		#endregion

        private VSCM.Base.Controls.ucFlexGrid fg_nhanvien;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label asd;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbBoPhan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucButton btnXacNhan;
        private VSCM.Base.Controls.ucTextBox txtMaNS;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucTextBox txtHoTen;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucButton btnTimKiem;
        private VSCM.Base.Controls.ucTextBox txtTenDangNhap;
        private System.Windows.Forms.Label label1;

    }
}