namespace TNG_TaiSan.DanhMuc
{
    partial class frmDanhMucChucNang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhMucChucNang));
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.btnThemNhanh2 = new VSCM.Base.Controls.ucButton();
            this.btnThemNhanh = new VSCM.Base.Controls.ucButton();
            this.btnImport = new VSCM.Base.Controls.ucButton();
            this.fg_nhanvien = new VSCM.Base.Controls.ucFlexGrid();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.thêmNgườiDùngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tảiLạiDữLiệuToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.thêmChứcNăngConToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaThôngTinChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xóaChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tảiLạiDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêm4ChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).BeginInit();
            this.contextMenuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupControl2
            // 
            this.groupControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl2.Controls.Add(this.btnTaiDuLieu);
            this.groupControl2.Controls.Add(this.btnThemNhanh2);
            this.groupControl2.Controls.Add(this.btnThemNhanh);
            this.groupControl2.Controls.Add(this.btnImport);
            this.groupControl2.Controls.Add(this.fg_nhanvien);
            this.groupControl2.Location = new System.Drawing.Point(377, 4);
            this.groupControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(981, 506);
            this.groupControl2.TabIndex = 457;
            this.groupControl2.Text = "Người Dùng";
            // 
            // btnThemNhanh2
            // 
            this.btnThemNhanh2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemNhanh2.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanh2.Appearance.Options.UseFont = true;
            this.btnThemNhanh2.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemNhanh2.Location = new System.Drawing.Point(640, 469);
            this.btnThemNhanh2.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemNhanh2.Name = "btnThemNhanh2";
            this.btnThemNhanh2.Size = new System.Drawing.Size(292, 31);
            this.btnThemNhanh2.TabIndex = 447;
            this.btnThemNhanh2.Text = "Thêm nhiều chức năng cho 1 chức vụ";
            this.btnThemNhanh2.Visible = false;
            this.btnThemNhanh2.Click += new System.EventHandler(this.btnThemNhanh2_Click);
            // 
            // btnThemNhanh
            // 
            this.btnThemNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemNhanh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanh.Appearance.Options.UseFont = true;
            this.btnThemNhanh.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnThemNhanh.Location = new System.Drawing.Point(378, 469);
            this.btnThemNhanh.Margin = new System.Windows.Forms.Padding(4);
            this.btnThemNhanh.Name = "btnThemNhanh";
            this.btnThemNhanh.Size = new System.Drawing.Size(260, 31);
            this.btnThemNhanh.TabIndex = 446;
            this.btnThemNhanh.Text = "Thêm 1 chức vụ cho 1 chức năng";
            this.btnThemNhanh.Visible = false;
            this.btnThemNhanh.Click += new System.EventHandler(this.btnThemNhanh_Click);
            // 
            // btnImport
            // 
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnImport.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImport.Appearance.Options.UseFont = true;
            this.btnImport.Image = global::TNG_TaiSan.Properties.Resources.ico_Excel;
            this.btnImport.Location = new System.Drawing.Point(226, 469);
            this.btnImport.Margin = new System.Windows.Forms.Padding(4);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(149, 31);
            this.btnImport.TabIndex = 445;
            this.btnImport.Text = "Import Từ Excel";
            this.btnImport.Visible = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // fg_nhanvien
            // 
            this.fg_nhanvien.AllowFiltering = true;
            this.fg_nhanvien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_nhanvien.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_nhanvien.ColumnInfo = resources.GetString("fg_nhanvien.ColumnInfo");
            this.fg_nhanvien.ContextMenuStrip = this.contextMenuStrip2;
            this.fg_nhanvien.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_nhanvien.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_nhanvien.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_nhanvien.Location = new System.Drawing.Point(3, 26);
            this.fg_nhanvien.Margin = new System.Windows.Forms.Padding(4);
            this.fg_nhanvien.Name = "fg_nhanvien";
            this.fg_nhanvien.Rows.Count = 1;
            this.fg_nhanvien.Rows.DefaultSize = 20;
            this.fg_nhanvien.Rows.MinSize = 18;
            this.fg_nhanvien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg_nhanvien.Size = new System.Drawing.Size(975, 440);
            this.fg_nhanvien.StyleInfo = resources.GetString("fg_nhanvien.StyleInfo");
            this.fg_nhanvien.TabIndex = 444;
            this.fg_nhanvien.Click += new System.EventHandler(this.fg_nhanvien_Click);
            this.fg_nhanvien.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fg_nhanvien_KeyUp);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tảiLạiDữLiệuToolStripMenuItem2,
            this.thêmNgườiDùngToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(202, 214);
            // 
            // thêmNgườiDùngToolStripMenuItem
            // 
            this.thêmNgườiDùngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmNgườiDùngToolStripMenuItem.Name = "thêmNgườiDùngToolStripMenuItem";
            this.thêmNgườiDùngToolStripMenuItem.Size = new System.Drawing.Size(201, 24);
            this.thêmNgườiDùngToolStripMenuItem.Text = "Thêm Người Dùng";
            this.thêmNgườiDùngToolStripMenuItem.Visible = false;
            this.thêmNgườiDùngToolStripMenuItem.Click += new System.EventHandler(this.thêmNgườiDùngToolStripMenuItem_Click);
            // 
            // tảiLạiDữLiệuToolStripMenuItem2
            // 
            this.tảiLạiDữLiệuToolStripMenuItem2.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.tảiLạiDữLiệuToolStripMenuItem2.Name = "tảiLạiDữLiệuToolStripMenuItem2";
            this.tảiLạiDữLiệuToolStripMenuItem2.Size = new System.Drawing.Size(201, 24);
            this.tảiLạiDữLiệuToolStripMenuItem2.Text = "Tải Lại Dữ Liệu";
            this.tảiLạiDữLiệuToolStripMenuItem2.Visible = false;
            this.tảiLạiDữLiệuToolStripMenuItem2.Click += new System.EventHandler(this.tảiLạiDữLiệuToolStripMenuItem2_Click);
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.groupControl1.Controls.Add(this.treeView1);
            this.groupControl1.Location = new System.Drawing.Point(4, 4);
            this.groupControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(369, 506);
            this.groupControl1.TabIndex = 556;
            this.groupControl1.Text = "Danh Mục Chức Năng";
            // 
            // treeView1
            // 
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Location = new System.Drawing.Point(2, 24);
            this.treeView1.Margin = new System.Windows.Forms.Padding(4);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(365, 480);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            this.treeView1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.treeView1_MouseUp);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmChứcNăngConToolStripMenuItem,
            this.sửaThôngTinChứcNăngToolStripMenuItem,
            this.xóaChứcNăngToolStripMenuItem,
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem,
            this.tảiLạiDữLiệuToolStripMenuItem,
            this.thêm4ChứcNăngToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(274, 148);
            // 
            // thêmChứcNăngConToolStripMenuItem
            // 
            this.thêmChứcNăngConToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmChứcNăngConToolStripMenuItem.Name = "thêmChứcNăngConToolStripMenuItem";
            this.thêmChứcNăngConToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.thêmChứcNăngConToolStripMenuItem.Text = "Thêm chức năng con";
            this.thêmChứcNăngConToolStripMenuItem.Click += new System.EventHandler(this.thêmChứcNăngConToolStripMenuItem_Click);
            // 
            // sửaThôngTinChứcNăngToolStripMenuItem
            // 
            this.sửaThôngTinChứcNăngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.sửaThôngTinChứcNăngToolStripMenuItem.Name = "sửaThôngTinChứcNăngToolStripMenuItem";
            this.sửaThôngTinChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.sửaThôngTinChứcNăngToolStripMenuItem.Text = "Sửa thông tin chức năng";
            this.sửaThôngTinChứcNăngToolStripMenuItem.Click += new System.EventHandler(this.sửaThôngTinChứcNăngToolStripMenuItem_Click);
            // 
            // xóaChứcNăngToolStripMenuItem
            // 
            this.xóaChứcNăngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.xóaChứcNăngToolStripMenuItem.Name = "xóaChứcNăngToolStripMenuItem";
            this.xóaChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.xóaChứcNăngToolStripMenuItem.Text = "Xóa chức năng";
            this.xóaChứcNăngToolStripMenuItem.Click += new System.EventHandler(this.xóaChứcNăngToolStripMenuItem_Click);
            // 
            // thêmMụcChứcNăngGốcLv1ToolStripMenuItem
            // 
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Upload;
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem.Name = "thêmMụcChứcNăngGốcLv1ToolStripMenuItem";
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem.Text = "Thêm mục chức năng gốc Lv1";
            this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem.Click += new System.EventHandler(this.thêmMụcChứcNăngGốcLv1ToolStripMenuItem_Click);
            // 
            // tảiLạiDữLiệuToolStripMenuItem
            // 
            this.tảiLạiDữLiệuToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.tảiLạiDữLiệuToolStripMenuItem.Name = "tảiLạiDữLiệuToolStripMenuItem";
            this.tảiLạiDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.tảiLạiDữLiệuToolStripMenuItem.Text = "Tải Lại Dữ Liệu";
            this.tảiLạiDữLiệuToolStripMenuItem.Click += new System.EventHandler(this.tảiLạiDữLiệuToolStripMenuItem_Click);
            // 
            // thêm4ChứcNăngToolStripMenuItem
            // 
            this.thêm4ChứcNăngToolStripMenuItem.Name = "thêm4ChứcNăngToolStripMenuItem";
            this.thêm4ChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(273, 24);
            this.thêm4ChứcNăngToolStripMenuItem.Text = "Thêm 4 chức năng";
            this.thêm4ChứcNăngToolStripMenuItem.Visible = false;
            this.thêm4ChứcNăngToolStripMenuItem.Click += new System.EventHandler(this.thêm4ChứcNăngToolStripMenuItem_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(8, 473);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(107, 27);
            this.btnTaiDuLieu.TabIndex = 448;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // frmDanhMucChucNang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1356, 510);
            this.Controls.Add(this.groupControl1);
            this.Controls.Add(this.groupControl2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDanhMucChucNang";
            this.Text = "frmDanhMucChucNang";
            this.Load += new System.EventHandler(this.frmDanhMucChucNang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhanvien)).EndInit();
            this.contextMenuStrip2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl2;
        private VSCM.Base.Controls.ucFlexGrid fg_nhanvien;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngConToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaThôngTinChứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaChứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thêmMụcChứcNăngGốcLv1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tảiLạiDữLiệuToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem thêmNgườiDùngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tảiLạiDữLiệuToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem thêm4ChứcNăngToolStripMenuItem;
        private VSCM.Base.Controls.ucButton btnImport;
        private VSCM.Base.Controls.ucButton btnThemNhanh;
        private VSCM.Base.Controls.ucButton btnThemNhanh2;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
    }
}