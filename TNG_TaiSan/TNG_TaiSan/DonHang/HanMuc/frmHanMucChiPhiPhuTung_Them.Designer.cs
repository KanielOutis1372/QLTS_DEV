namespace TNG_TaiSan.DonHang.HanMuc
{
    partial class frmHanMucChiPhiPhuTung_Them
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
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Năm = new VSCM.Base.Controls.ucLabel();
            this.ucLabel3 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel4 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel5 = new VSCM.Base.Controls.ucLabel();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.spnThang = new DevExpress.XtraEditors.SpinEdit();
            this.spnNam = new DevExpress.XtraEditors.SpinEdit();
            this.spnDoanhSo = new DevExpress.XtraEditors.SpinEdit();
            this.spnTyLe = new DevExpress.XtraEditors.SpinEdit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnNam.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnDoanhSo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTyLe.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(6, 14);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(55, 13);
            this.ucLabel1.TabIndex = 0;
            this.ucLabel1.Text = "Chi nhánh: ";
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(67, 9);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(282, 21);
            this.cbbChiNhanh.TabIndex = 1;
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
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // Năm
            // 
            this.Năm.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Năm.FieldGroup = "";
            this.Năm.FieldName = "";
            this.Năm.Location = new System.Drawing.Point(6, 52);
            this.Năm.Name = "Năm";
            this.Năm.Size = new System.Drawing.Size(25, 13);
            this.Năm.TabIndex = 380;
            this.Năm.Text = "Năm:";
            // 
            // ucLabel3
            // 
            this.ucLabel3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel3.FieldGroup = "";
            this.ucLabel3.FieldName = "";
            this.ucLabel3.Location = new System.Drawing.Point(208, 51);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(34, 13);
            this.ucLabel3.TabIndex = 382;
            this.ucLabel3.Text = "Tháng:";
            // 
            // ucLabel4
            // 
            this.ucLabel4.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel4.FieldGroup = "";
            this.ucLabel4.FieldName = "";
            this.ucLabel4.Location = new System.Drawing.Point(6, 87);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(49, 13);
            this.ucLabel4.TabIndex = 385;
            this.ucLabel4.Text = "Doanh số:";
            // 
            // ucLabel5
            // 
            this.ucLabel5.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel5.FieldGroup = "";
            this.ucLabel5.FieldName = "";
            this.ucLabel5.Location = new System.Drawing.Point(7, 127);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(49, 13);
            this.ucLabel5.TabIndex = 387;
            this.ucLabel5.Text = "Tỷ lệ (%):";
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(266, 157);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(85, 25);
            this.btnHuy.TabIndex = 7;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(176, 157);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(85, 25);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // spnThang
            // 
            this.spnThang.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnThang.Location = new System.Drawing.Point(247, 50);
            this.spnThang.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.spnThang.Name = "spnThang";
            this.spnThang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnThang.Size = new System.Drawing.Size(102, 20);
            this.spnThang.TabIndex = 3;
            // 
            // spnNam
            // 
            this.spnNam.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnNam.Location = new System.Drawing.Point(67, 50);
            this.spnNam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.spnNam.Name = "spnNam";
            this.spnNam.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnNam.Size = new System.Drawing.Size(102, 20);
            this.spnNam.TabIndex = 2;
            // 
            // spnDoanhSo
            // 
            this.spnDoanhSo.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnDoanhSo.Location = new System.Drawing.Point(67, 87);
            this.spnDoanhSo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.spnDoanhSo.Name = "spnDoanhSo";
            this.spnDoanhSo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnDoanhSo.Properties.DisplayFormat.FormatString = "{0:#,0}";
            this.spnDoanhSo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnDoanhSo.Properties.EditFormat.FormatString = "{0:#,0}";
            this.spnDoanhSo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnDoanhSo.Size = new System.Drawing.Size(282, 20);
            this.spnDoanhSo.TabIndex = 4;
            // 
            // spnTyLe
            // 
            this.spnTyLe.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnTyLe.Location = new System.Drawing.Point(67, 125);
            this.spnTyLe.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.spnTyLe.Name = "spnTyLe";
            this.spnTyLe.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnTyLe.Properties.DisplayFormat.FormatString = "{0:#,0.######}";
            this.spnTyLe.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTyLe.Properties.EditFormat.FormatString = "{0:#,0.######}";
            this.spnTyLe.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTyLe.Size = new System.Drawing.Size(282, 20);
            this.spnTyLe.TabIndex = 5;
            // 
            // frmHanMucChiPhiPhuTung_Them
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 192);
            this.Controls.Add(this.spnTyLe);
            this.Controls.Add(this.spnDoanhSo);
            this.Controls.Add(this.spnNam);
            this.Controls.Add(this.spnThang);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.ucLabel4);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.Năm);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.ucLabel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmHanMucChiPhiPhuTung_Them";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm hạn mức chi phí";
            this.Load += new System.EventHandler(this.frmHanMucChiPhi_Them_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnNam.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnDoanhSo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTyLe.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucLabel ucLabel1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucLabel Năm;
        private VSCM.Base.Controls.ucLabel ucLabel3;
        private VSCM.Base.Controls.ucLabel ucLabel4;
        private VSCM.Base.Controls.ucLabel ucLabel5;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private DevExpress.XtraEditors.SpinEdit spnThang;
        private DevExpress.XtraEditors.SpinEdit spnNam;
        private DevExpress.XtraEditors.SpinEdit spnDoanhSo;
        private DevExpress.XtraEditors.SpinEdit spnTyLe;
    }
}