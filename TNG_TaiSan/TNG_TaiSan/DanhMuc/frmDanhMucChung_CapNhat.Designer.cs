namespace TNG_TaiSan.DanhMuc
{
    partial class frmDanhMucChung_CapNhat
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.colMauChu = new DevExpress.XtraEditors.ColorEdit();
            this.colMauNen = new DevExpress.XtraEditors.ColorEdit();
            this.spnThuTu = new DevExpress.XtraEditors.SpinEdit();
            this.txtGiatri = new DevExpress.XtraEditors.TextEdit();
            this.txtTenDanhMuc = new DevExpress.XtraEditors.TextEdit();
            this.txtMaDanhMuc = new DevExpress.XtraEditors.TextEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem7 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colMauChu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colMauNen.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThuTu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGiatri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDanhMuc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDanhMuc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.colMauChu);
            this.layoutControl1.Controls.Add(this.colMauNen);
            this.layoutControl1.Controls.Add(this.spnThuTu);
            this.layoutControl1.Controls.Add(this.txtGiatri);
            this.layoutControl1.Controls.Add(this.txtTenDanhMuc);
            this.layoutControl1.Controls.Add(this.txtMaDanhMuc);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(635, 122);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // colMauChu
            // 
            this.colMauChu.EditValue = System.Drawing.Color.Empty;
            this.colMauChu.Location = new System.Drawing.Point(395, 84);
            this.colMauChu.Name = "colMauChu";
            this.colMauChu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.colMauChu.Size = new System.Drawing.Size(228, 20);
            this.colMauChu.StyleController = this.layoutControl1;
            this.colMauChu.TabIndex = 9;
            this.colMauChu.FormatEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.colMauChu_FormatEditValue);
            this.colMauChu.CustomDisplayText += new DevExpress.XtraEditors.Controls.CustomDisplayTextEventHandler(this.colMauChu_CustomDisplayText);
            // 
            // colMauNen
            // 
            this.colMauNen.EditValue = System.Drawing.Color.Empty;
            this.colMauNen.Location = new System.Drawing.Point(88, 84);
            this.colMauNen.Name = "colMauNen";
            this.colMauNen.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.colMauNen.Properties.ColorText = DevExpress.XtraEditors.Controls.ColorText.Integer;
            this.colMauNen.Properties.CustomColors = new System.Drawing.Color[] {
        System.Drawing.Color.Black,
        System.Drawing.Color.White,
        System.Drawing.Color.Wheat,
        System.Drawing.Color.Orange,
        System.Drawing.Color.PaleGreen,
        System.Drawing.Color.PaleTurquoise,
        System.Drawing.Color.Red,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty,
        System.Drawing.Color.Empty};
            this.colMauNen.Properties.DisplayFormat.FormatString = "{0:x6}";
            this.colMauNen.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colMauNen.Properties.EditFormat.FormatString = "{0:x6}";
            this.colMauNen.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.colMauNen.Size = new System.Drawing.Size(227, 20);
            this.colMauNen.StyleController = this.layoutControl1;
            this.colMauNen.TabIndex = 8;
            this.colMauNen.FormatEditValue += new DevExpress.XtraEditors.Controls.ConvertEditValueEventHandler(this.colMauNen_FormatEditValue);
            this.colMauNen.CustomDisplayText += new DevExpress.XtraEditors.Controls.CustomDisplayTextEventHandler(this.colMauNen_CustomDisplayText);
            // 
            // spnThuTu
            // 
            this.spnThuTu.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnThuTu.Location = new System.Drawing.Point(395, 60);
            this.spnThuTu.Name = "spnThuTu";
            this.spnThuTu.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnThuTu.Size = new System.Drawing.Size(228, 20);
            this.spnThuTu.StyleController = this.layoutControl1;
            this.spnThuTu.TabIndex = 7;
            // 
            // txtGiatri
            // 
            this.txtGiatri.Location = new System.Drawing.Point(88, 60);
            this.txtGiatri.Name = "txtGiatri";
            this.txtGiatri.Size = new System.Drawing.Size(227, 20);
            this.txtGiatri.StyleController = this.layoutControl1;
            this.txtGiatri.TabIndex = 6;
            // 
            // txtTenDanhMuc
            // 
            this.txtTenDanhMuc.Location = new System.Drawing.Point(88, 36);
            this.txtTenDanhMuc.Name = "txtTenDanhMuc";
            this.txtTenDanhMuc.Size = new System.Drawing.Size(535, 20);
            this.txtTenDanhMuc.StyleController = this.layoutControl1;
            this.txtTenDanhMuc.TabIndex = 5;
            // 
            // txtMaDanhMuc
            // 
            this.txtMaDanhMuc.Location = new System.Drawing.Point(88, 12);
            this.txtMaDanhMuc.Name = "txtMaDanhMuc";
            this.txtMaDanhMuc.Size = new System.Drawing.Size(535, 20);
            this.txtMaDanhMuc.StyleController = this.layoutControl1;
            this.txtMaDanhMuc.TabIndex = 4;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem5,
            this.layoutControlItem6,
            this.layoutControlItem7});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(635, 122);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.txtMaDanhMuc;
            this.layoutControlItem1.CustomizationFormText = "Mã danh mục";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(615, 24);
            this.layoutControlItem1.Text = "Mã danh mục";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(73, 13);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.txtTenDanhMuc;
            this.layoutControlItem3.CustomizationFormText = "Tên danh mục";
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(615, 24);
            this.layoutControlItem3.Text = "Tên danh mục";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(73, 13);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.txtGiatri;
            this.layoutControlItem4.CustomizationFormText = "Giá trị mặc định";
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 48);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(307, 24);
            this.layoutControlItem4.Text = "Giá trị mặc định";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(73, 13);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.spnThuTu;
            this.layoutControlItem5.CustomizationFormText = "Thứ tự hiển thị";
            this.layoutControlItem5.Location = new System.Drawing.Point(307, 48);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(308, 24);
            this.layoutControlItem5.Text = "Thứ tự hiển thị";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(73, 13);
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.colMauNen;
            this.layoutControlItem6.CustomizationFormText = "Màu nền";
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 72);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(307, 30);
            this.layoutControlItem6.Text = "Màu nền";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(73, 13);
            // 
            // layoutControlItem7
            // 
            this.layoutControlItem7.Control = this.colMauChu;
            this.layoutControlItem7.CustomizationFormText = "Màu chữ";
            this.layoutControlItem7.Location = new System.Drawing.Point(307, 72);
            this.layoutControlItem7.Name = "layoutControlItem7";
            this.layoutControlItem7.Size = new System.Drawing.Size(308, 30);
            this.layoutControlItem7.Text = "Màu chữ";
            this.layoutControlItem7.TextSize = new System.Drawing.Size(73, 13);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Location = new System.Drawing.Point(118, 118);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 25);
            this.btnHuy.TabIndex = 413;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Location = new System.Drawing.Point(12, 118);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 25);
            this.btnLuu.TabIndex = 412;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.txtMaDanhMuc;
            this.layoutControlItem2.CustomizationFormText = "Mã danh mục";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem1";
            this.layoutControlItem2.Size = new System.Drawing.Size(615, 314);
            this.layoutControlItem2.Text = "Mã danh mục";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(63, 13);
            this.layoutControlItem2.TextToControlDistance = 5;
            // 
            // frmDanhMucChung_CapNhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(635, 148);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.layoutControl1);
            this.Name = "frmDanhMucChung_CapNhat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cập nhật danh mục";
            this.Load += new System.EventHandler(this.frmDanhMucChung_CapNhat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.colMauChu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colMauNen.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnThuTu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtGiatri.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenDanhMuc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaDanhMuc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.ColorEdit colMauChu;
        private DevExpress.XtraEditors.ColorEdit colMauNen;
        private DevExpress.XtraEditors.SpinEdit spnThuTu;
        private DevExpress.XtraEditors.TextEdit txtGiatri;
        private DevExpress.XtraEditors.TextEdit txtTenDanhMuc;
        private DevExpress.XtraEditors.TextEdit txtMaDanhMuc;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem7;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;

    }
}