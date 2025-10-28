namespace TNG_TaiSan.DanhMuc
{
    partial class frmDanhMucChucNang_ChiTiet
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
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.txtTenChucNang = new System.Windows.Forms.TextBox();
            this.txtIDChucNang = new System.Windows.Forms.TextBox();
            this.cbbCNLv2 = new System.Windows.Forms.ComboBox();
            this.cbbCNLv1 = new System.Windows.Forms.ComboBox();
            this.cbbLevel = new System.Windows.Forms.ComboBox();
            this.ucLabel3 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel6 = new VSCM.Base.Controls.ucLabel();
            this.lblLv2 = new VSCM.Base.Controls.ucLabel();
            this.lblLv1 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel2 = new VSCM.Base.Controls.ucLabel();
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.cbxXem = new System.Windows.Forms.CheckBox();
            this.cbxThemMoi = new System.Windows.Forms.CheckBox();
            this.cbxCapNhat = new System.Windows.Forms.CheckBox();
            this.cbxXoa = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(106, 111);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(88, 25);
            this.btnHuy.TabIndex = 451;
            this.btnHuy.Text = "&Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(12, 111);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(88, 25);
            this.btnLuu.TabIndex = 449;
            this.btnLuu.Text = "&Lưu lại";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(119, 69);
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(251, 36);
            this.txtMoTa.TabIndex = 463;
            // 
            // txtTenChucNang
            // 
            this.txtTenChucNang.Location = new System.Drawing.Point(119, 40);
            this.txtTenChucNang.Name = "txtTenChucNang";
            this.txtTenChucNang.Size = new System.Drawing.Size(251, 20);
            this.txtTenChucNang.TabIndex = 462;
            // 
            // txtIDChucNang
            // 
            this.txtIDChucNang.Location = new System.Drawing.Point(119, 12);
            this.txtIDChucNang.Name = "txtIDChucNang";
            this.txtIDChucNang.Size = new System.Drawing.Size(251, 20);
            this.txtIDChucNang.TabIndex = 461;
            // 
            // cbbCNLv2
            // 
            this.cbbCNLv2.FormattingEnabled = true;
            this.cbbCNLv2.Location = new System.Drawing.Point(501, 64);
            this.cbbCNLv2.Name = "cbbCNLv2";
            this.cbbCNLv2.Size = new System.Drawing.Size(250, 21);
            this.cbbCNLv2.TabIndex = 460;
            // 
            // cbbCNLv1
            // 
            this.cbbCNLv1.FormattingEnabled = true;
            this.cbbCNLv1.Location = new System.Drawing.Point(501, 37);
            this.cbbCNLv1.Name = "cbbCNLv1";
            this.cbbCNLv1.Size = new System.Drawing.Size(250, 21);
            this.cbbCNLv1.TabIndex = 459;
            this.cbbCNLv1.SelectedIndexChanged += new System.EventHandler(this.cbbCNLv1_SelectedIndexChanged);
            // 
            // cbbLevel
            // 
            this.cbbLevel.FormattingEnabled = true;
            this.cbbLevel.Items.AddRange(new object[] {
            "1",
            "2",
            "3"});
            this.cbbLevel.Location = new System.Drawing.Point(501, 10);
            this.cbbLevel.Name = "cbbLevel";
            this.cbbLevel.Size = new System.Drawing.Size(57, 21);
            this.cbbLevel.TabIndex = 458;
            this.cbbLevel.SelectedIndexChanged += new System.EventHandler(this.cbbLevel_SelectedIndexChanged);
            // 
            // ucLabel3
            // 
            this.ucLabel3.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel3.FieldGroup = "";
            this.ucLabel3.FieldName = "";
            this.ucLabel3.Location = new System.Drawing.Point(391, 13);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(25, 13);
            this.ucLabel3.TabIndex = 457;
            this.ucLabel3.Text = "Level";
            // 
            // ucLabel6
            // 
            this.ucLabel6.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel6.FieldGroup = "";
            this.ucLabel6.FieldName = "";
            this.ucLabel6.Location = new System.Drawing.Point(16, 68);
            this.ucLabel6.Name = "ucLabel6";
            this.ucLabel6.Size = new System.Drawing.Size(29, 13);
            this.ucLabel6.TabIndex = 456;
            this.ucLabel6.Text = "Mô Tả";
            // 
            // lblLv2
            // 
            this.lblLv2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLv2.FieldGroup = "";
            this.lblLv2.FieldName = "";
            this.lblLv2.Location = new System.Drawing.Point(391, 67);
            this.lblLv2.Name = "lblLv2";
            this.lblLv2.Size = new System.Drawing.Size(92, 13);
            this.lblLv2.TabIndex = 455;
            this.lblLv2.Text = "Chức năng cha Lv2";
            // 
            // lblLv1
            // 
            this.lblLv1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLv1.FieldGroup = "";
            this.lblLv1.FieldName = "";
            this.lblLv1.Location = new System.Drawing.Point(391, 40);
            this.lblLv1.Name = "lblLv1";
            this.lblLv1.Size = new System.Drawing.Size(92, 13);
            this.lblLv1.TabIndex = 454;
            this.lblLv1.Text = "Chức năng gốc Lv1";
            // 
            // ucLabel2
            // 
            this.ucLabel2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel2.FieldGroup = "";
            this.ucLabel2.FieldName = "";
            this.ucLabel2.Location = new System.Drawing.Point(16, 40);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(74, 13);
            this.ucLabel2.TabIndex = 453;
            this.ucLabel2.Text = "Tên Chức Năng";
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(16, 13);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(67, 13);
            this.ucLabel1.TabIndex = 452;
            this.ucLabel1.Text = "ID Chức Năng";
            // 
            // cbxXem
            // 
            this.cbxXem.AutoSize = true;
            this.cbxXem.Location = new System.Drawing.Point(391, 111);
            this.cbxXem.Name = "cbxXem";
            this.cbxXem.Size = new System.Drawing.Size(47, 17);
            this.cbxXem.TabIndex = 464;
            this.cbxXem.Text = "Xem";
            this.cbxXem.UseVisualStyleBackColor = true;
            // 
            // cbxThemMoi
            // 
            this.cbxThemMoi.AutoSize = true;
            this.cbxThemMoi.Location = new System.Drawing.Point(478, 111);
            this.cbxThemMoi.Name = "cbxThemMoi";
            this.cbxThemMoi.Size = new System.Drawing.Size(72, 17);
            this.cbxThemMoi.TabIndex = 465;
            this.cbxThemMoi.Text = "Thêm mới";
            this.cbxThemMoi.UseVisualStyleBackColor = true;
            // 
            // cbxCapNhat
            // 
            this.cbxCapNhat.AutoSize = true;
            this.cbxCapNhat.Location = new System.Drawing.Point(564, 111);
            this.cbxCapNhat.Name = "cbxCapNhat";
            this.cbxCapNhat.Size = new System.Drawing.Size(69, 17);
            this.cbxCapNhat.TabIndex = 466;
            this.cbxCapNhat.Text = "Cập nhật";
            this.cbxCapNhat.UseVisualStyleBackColor = true;
            // 
            // cbxXoa
            // 
            this.cbxXoa.AutoSize = true;
            this.cbxXoa.Location = new System.Drawing.Point(650, 111);
            this.cbxXoa.Name = "cbxXoa";
            this.cbxXoa.Size = new System.Drawing.Size(45, 17);
            this.cbxXoa.TabIndex = 467;
            this.cbxXoa.Text = "Xóa";
            this.cbxXoa.UseVisualStyleBackColor = true;
            // 
            // frmDanhMucChucNang_ChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(766, 143);
            this.Controls.Add(this.cbxXoa);
            this.Controls.Add(this.cbxCapNhat);
            this.Controls.Add(this.cbxThemMoi);
            this.Controls.Add(this.cbxXem);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.txtTenChucNang);
            this.Controls.Add(this.txtIDChucNang);
            this.Controls.Add(this.cbbCNLv2);
            this.Controls.Add(this.cbbCNLv1);
            this.Controls.Add(this.cbbLevel);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel6);
            this.Controls.Add(this.lblLv2);
            this.Controls.Add(this.lblLv1);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.ucLabel1);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Name = "frmDanhMucChucNang_ChiTiet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm chức năng";
            this.Load += new System.EventHandler(this.frmDanhMucChucNang_ChiTiet_Load);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.frmDanhMucChucNang_ChiTiet_KeyUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.TextBox txtTenChucNang;
        private System.Windows.Forms.TextBox txtIDChucNang;
        private System.Windows.Forms.ComboBox cbbCNLv2;
        private System.Windows.Forms.ComboBox cbbCNLv1;
        private System.Windows.Forms.ComboBox cbbLevel;
        private VSCM.Base.Controls.ucLabel ucLabel3;
        private VSCM.Base.Controls.ucLabel ucLabel6;
        private VSCM.Base.Controls.ucLabel lblLv2;
        private VSCM.Base.Controls.ucLabel lblLv1;
        private VSCM.Base.Controls.ucLabel ucLabel2;
        private VSCM.Base.Controls.ucLabel ucLabel1;
        private System.Windows.Forms.CheckBox cbxXem;
        private System.Windows.Forms.CheckBox cbxThemMoi;
        private System.Windows.Forms.CheckBox cbxCapNhat;
        private System.Windows.Forms.CheckBox cbxXoa;

    }
}