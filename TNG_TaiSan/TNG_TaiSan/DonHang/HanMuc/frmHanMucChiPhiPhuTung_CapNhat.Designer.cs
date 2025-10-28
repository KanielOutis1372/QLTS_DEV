namespace TNG_TaiSan.DonHang.HanMuc
{
    partial class frmHanMucChiPhiPhuTung_CapNhat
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
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.ucLabel5 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel4 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel3 = new VSCM.Base.Controls.ucLabel();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.ucLabel2 = new VSCM.Base.Controls.ucLabel();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.spnTyLe = new DevExpress.XtraEditors.SpinEdit();
            this.spnDoanhSo = new DevExpress.XtraEditors.SpinEdit();
            this.spnNam = new DevExpress.XtraEditors.SpinEdit();
            this.spnThang = new DevExpress.XtraEditors.SpinEdit();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTyLe.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnDoanhSo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnNam.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThang.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(353, 186);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(113, 31);
            this.btnHuy.TabIndex = 405;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(233, 186);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(113, 31);
            this.btnLuu.TabIndex = 404;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // ucLabel5
            // 
            this.ucLabel5.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel5.FieldGroup = "";
            this.ucLabel5.FieldName = "";
            this.ucLabel5.Location = new System.Drawing.Point(9, 153);
            this.ucLabel5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(62, 17);
            this.ucLabel5.TabIndex = 402;
            this.ucLabel5.Text = "Tỷ lệ (%):";
            // 
            // ucLabel4
            // 
            this.ucLabel4.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel4.FieldGroup = "";
            this.ucLabel4.FieldName = "";
            this.ucLabel4.Location = new System.Drawing.Point(8, 106);
            this.ucLabel4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(64, 17);
            this.ucLabel4.TabIndex = 401;
            this.ucLabel4.Text = "Doanh số:";
            // 
            // ucLabel3
            // 
            this.ucLabel3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel3.FieldGroup = "";
            this.ucLabel3.FieldName = "";
            this.ucLabel3.Location = new System.Drawing.Point(289, 62);
            this.ucLabel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(33, 17);
            this.ucLabel3.TabIndex = 399;
            this.ucLabel3.Text = "Năm:";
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
            // ucLabel2
            // 
            this.ucLabel2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel2.FieldGroup = "";
            this.ucLabel2.FieldName = "";
            this.ucLabel2.Location = new System.Drawing.Point(8, 63);
            this.ucLabel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(44, 17);
            this.ucLabel2.TabIndex = 397;
            this.ucLabel2.Text = "Tháng:";
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(89, 10);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(376, 21);
            this.cbbChiNhanh.TabIndex = 396;
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(8, 16);
            this.ucLabel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(71, 17);
            this.ucLabel1.TabIndex = 395;
            this.ucLabel1.Text = "Chi nhánh: ";
            // 
            // spnTyLe
            // 
            this.spnTyLe.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnTyLe.Location = new System.Drawing.Point(89, 151);
            this.spnTyLe.Name = "spnTyLe";
            this.spnTyLe.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnTyLe.Properties.DisplayFormat.FormatString = "{0:#,0.######}";
            this.spnTyLe.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTyLe.Properties.EditFormat.FormatString = "{0:#,0.######}";
            this.spnTyLe.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTyLe.Size = new System.Drawing.Size(376, 22);
            this.spnTyLe.TabIndex = 409;
            // 
            // spnDoanhSo
            // 
            this.spnDoanhSo.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnDoanhSo.Location = new System.Drawing.Point(89, 104);
            this.spnDoanhSo.Name = "spnDoanhSo";
            this.spnDoanhSo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnDoanhSo.Properties.DisplayFormat.FormatString = "{0:#,0}";
            this.spnDoanhSo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnDoanhSo.Properties.EditFormat.FormatString = "{0:#,0}";
            this.spnDoanhSo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnDoanhSo.Size = new System.Drawing.Size(376, 22);
            this.spnDoanhSo.TabIndex = 408;
            // 
            // spnNam
            // 
            this.spnNam.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnNam.Location = new System.Drawing.Point(89, 59);
            this.spnNam.Name = "spnNam";
            this.spnNam.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnNam.Size = new System.Drawing.Size(136, 22);
            this.spnNam.TabIndex = 406;
            // 
            // spnThang
            // 
            this.spnThang.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnThang.Location = new System.Drawing.Point(329, 58);
            this.spnThang.Name = "spnThang";
            this.spnThang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnThang.Size = new System.Drawing.Size(136, 22);
            this.spnThang.TabIndex = 407;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // frmHanMucChiPhi_CapNhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 225);
            this.Controls.Add(this.spnTyLe);
            this.Controls.Add(this.spnDoanhSo);
            this.Controls.Add(this.spnNam);
            this.Controls.Add(this.spnThang);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.ucLabel4);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.ucLabel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmHanMucChiPhi_CapNhat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmHanMucChiPhi_CapNhat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTyLe.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnDoanhSo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnNam.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThang.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private VSCM.Base.Controls.ucLabel ucLabel5;
        private VSCM.Base.Controls.ucLabel ucLabel4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucLabel ucLabel3;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private VSCM.Base.Controls.ucLabel ucLabel2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private VSCM.Base.Controls.ucLabel ucLabel1;
        private DevExpress.XtraEditors.SpinEdit spnTyLe;
        private DevExpress.XtraEditors.SpinEdit spnDoanhSo;
        private DevExpress.XtraEditors.SpinEdit spnNam;
        private DevExpress.XtraEditors.SpinEdit spnThang;

    }
}