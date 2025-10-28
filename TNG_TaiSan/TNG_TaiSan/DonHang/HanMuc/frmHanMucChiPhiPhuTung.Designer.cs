namespace TNG_TaiSan.DonHang.HanMuc
{
    partial class frmHanMucChiPhiPhuTung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHanMucChiPhiPhuTung));
            this.cbbNam = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnCapNhatDoanhSo = new VSCM.Base.Controls.ucButton();
            this.btnReLoad = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cboThang = new System.Windows.Forms.ComboBox();
            this.btnSua = new VSCM.Base.Controls.ucButton();
            this.btnTaoDon = new VSCM.Base.Controls.ucButton();
            this.btnXoa = new VSCM.Base.Controls.ucButton();
            this.fg_HanMuc = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_ToTrinh = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.fg_DonDatHang = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_HanMuc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ToTrinh)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonDatHang)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbNam
            // 
            this.cbbNam.FormattingEnabled = true;
            this.cbbNam.Location = new System.Drawing.Point(4, 27);
            this.cbbNam.Name = "cbbNam";
            this.cbbNam.Size = new System.Drawing.Size(96, 21);
            this.cbbNam.TabIndex = 377;
            this.cbbNam.SelectedIndexChanged += new System.EventHandler(this.cbbNam_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(4, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 22);
            this.label2.TabIndex = 374;
            this.label2.Text = "Năm";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnCapNhatDoanhSo);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnReLoad);
            this.splitContainerControl1.Panel1.Controls.Add(this.label1);
            this.splitContainerControl1.Panel1.Controls.Add(this.cboThang);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnSua);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaoDon);
            this.splitContainerControl1.Panel1.Controls.Add(this.btnXoa);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_HanMuc);
            this.splitContainerControl1.Panel1.Controls.Add(this.label2);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbNam);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(804, 510);
            this.splitContainerControl1.SplitterPosition = 403;
            this.splitContainerControl1.TabIndex = 380;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // btnCapNhatDoanhSo
            // 
            this.btnCapNhatDoanhSo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhatDoanhSo.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatDoanhSo.Appearance.Options.UseFont = true;
            this.btnCapNhatDoanhSo.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnCapNhatDoanhSo.Location = new System.Drawing.Point(248, 377);
            this.btnCapNhatDoanhSo.Name = "btnCapNhatDoanhSo";
            this.btnCapNhatDoanhSo.Size = new System.Drawing.Size(133, 25);
            this.btnCapNhatDoanhSo.TabIndex = 633;
            this.btnCapNhatDoanhSo.Text = "&Cập nhật doanh số";
            this.btnCapNhatDoanhSo.Click += new System.EventHandler(this.btnCapNhatDoanhSo_Click);
            // 
            // btnReLoad
            // 
            this.btnReLoad.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReLoad.Appearance.Options.UseFont = true;
            this.btnReLoad.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnReLoad.Location = new System.Drawing.Point(198, 24);
            this.btnReLoad.Name = "btnReLoad";
            this.btnReLoad.Size = new System.Drawing.Size(88, 22);
            this.btnReLoad.TabIndex = 632;
            this.btnReLoad.Text = "&Tải dữ liệu";
            this.btnReLoad.Click += new System.EventHandler(this.btnReLoad_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(100, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 22);
            this.label1.TabIndex = 630;
            this.label1.Text = "Tháng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboThang
            // 
            this.cboThang.FormattingEnabled = true;
            this.cboThang.Location = new System.Drawing.Point(100, 27);
            this.cboThang.Name = "cboThang";
            this.cboThang.Size = new System.Drawing.Size(96, 21);
            this.cboThang.TabIndex = 631;
            this.cboThang.SelectedIndexChanged += new System.EventHandler(this.cboThang_SelectedIndexChanged);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Appearance.Options.UseFont = true;
            this.btnSua.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnSua.Location = new System.Drawing.Point(94, 377);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 25);
            this.btnSua.TabIndex = 628;
            this.btnSua.Text = "&Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaoDon.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoDon.Appearance.Options.UseFont = true;
            this.btnTaoDon.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnTaoDon.Location = new System.Drawing.Point(4, 377);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(88, 25);
            this.btnTaoDon.TabIndex = 627;
            this.btnTaoDon.Text = "&Thêm mới";
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Appearance.Options.UseFont = true;
            this.btnXoa.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnXoa.Location = new System.Drawing.Point(172, 377);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(74, 25);
            this.btnXoa.TabIndex = 629;
            this.btnXoa.Text = "&Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // fg_HanMuc
            // 
            this.fg_HanMuc.AllowEditing = false;
            this.fg_HanMuc.AllowFiltering = true;
            this.fg_HanMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_HanMuc.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_HanMuc.ColumnInfo = resources.GetString("fg_HanMuc.ColumnInfo");
            this.fg_HanMuc.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_HanMuc.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_HanMuc.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_HanMuc.Location = new System.Drawing.Point(4, 49);
            this.fg_HanMuc.Name = "fg_HanMuc";
            this.fg_HanMuc.Rows.Count = 1;
            this.fg_HanMuc.Rows.DefaultSize = 20;
            this.fg_HanMuc.Rows.MinSize = 18;
            this.fg_HanMuc.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_HanMuc.Size = new System.Drawing.Size(800, 323);
            this.fg_HanMuc.StyleInfo = resources.GetString("fg_HanMuc.StyleInfo");
            this.fg_HanMuc.TabIndex = 380;
            this.fg_HanMuc.Click += new System.EventHandler(this.fg_HanMuc_Click);
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(804, 102);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.fg_ToTrinh);
            this.xtraTabPage1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(798, 74);
            this.xtraTabPage1.Text = "1. Tờ trình trong tháng";
            // 
            // fg_ToTrinh
            // 
            this.fg_ToTrinh.AllowEditing = false;
            this.fg_ToTrinh.AllowFiltering = true;
            this.fg_ToTrinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ToTrinh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ToTrinh.ColumnInfo = resources.GetString("fg_ToTrinh.ColumnInfo");
            this.fg_ToTrinh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ToTrinh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ToTrinh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ToTrinh.Location = new System.Drawing.Point(-1, 0);
            this.fg_ToTrinh.Name = "fg_ToTrinh";
            this.fg_ToTrinh.Rows.Count = 1;
            this.fg_ToTrinh.Rows.DefaultSize = 20;
            this.fg_ToTrinh.Rows.MinSize = 18;
            this.fg_ToTrinh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ToTrinh.Size = new System.Drawing.Size(801, 74);
            this.fg_ToTrinh.StyleInfo = resources.GetString("fg_ToTrinh.StyleInfo");
            this.fg_ToTrinh.TabIndex = 381;
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.fg_DonDatHang);
            this.xtraTabPage2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(798, 151);
            this.xtraTabPage2.Text = "2. Đơn hàng đã đặt";
            // 
            // fg_DonDatHang
            // 
            this.fg_DonDatHang.AllowEditing = false;
            this.fg_DonDatHang.AllowFiltering = true;
            this.fg_DonDatHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_DonDatHang.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DonDatHang.ColumnInfo = resources.GetString("fg_DonDatHang.ColumnInfo");
            this.fg_DonDatHang.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DonDatHang.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DonDatHang.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DonDatHang.Location = new System.Drawing.Point(0, -1);
            this.fg_DonDatHang.Name = "fg_DonDatHang";
            this.fg_DonDatHang.Rows.Count = 1;
            this.fg_DonDatHang.Rows.DefaultSize = 20;
            this.fg_DonDatHang.Rows.MinSize = 18;
            this.fg_DonDatHang.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DonDatHang.Size = new System.Drawing.Size(798, 151);
            this.fg_DonDatHang.StyleInfo = resources.GetString("fg_DonDatHang.StyleInfo");
            this.fg_DonDatHang.TabIndex = 382;
            // 
            // frmHanMucChiPhiPhuTung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 510);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmHanMucChiPhiPhuTung";
            this.Text = "frmHanMucChiPhi";
            this.Load += new System.EventHandler(this.frmHanMucChiPhi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_HanMuc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ToTrinh)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonDatHang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbNam;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucFlexGrid fg_HanMuc;
        private VSCM.Base.Controls.ucButton btnSua;
        private VSCM.Base.Controls.ucButton btnTaoDon;
        private VSCM.Base.Controls.ucButton btnXoa;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_ToTrinh;
        private VSCM.Base.Controls.ucFlexGrid fg_DonDatHang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboThang;
        private VSCM.Base.Controls.ucButton btnReLoad;
        private VSCM.Base.Controls.ucButton btnCapNhatDoanhSo;
    }
}