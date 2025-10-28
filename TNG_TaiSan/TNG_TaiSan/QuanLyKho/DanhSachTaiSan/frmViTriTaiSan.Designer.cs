namespace TNG_TaiSan.DanhSachTaiSan
{
    partial class frmViTriTaiSan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmViTriTaiSan));
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip();
            this.thêmChứcNăngConToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaThôngTinChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xóaChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tảiLạiDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            this.btnSoMayTrongKho = new VSCM.Base.Controls.ucButton();
            this.btnBaoCaoViTri = new VSCM.Base.Controls.ucButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbLoaiTaiSan = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.treeView1);
            this.groupControl1.Location = new System.Drawing.Point(0, 63);
            this.groupControl1.Margin = new System.Windows.Forms.Padding(2);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(244, 451);
            this.groupControl1.TabIndex = 557;
            this.groupControl1.Text = "Danh mục vị trí";
            // 
            // treeView1
            // 
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Location = new System.Drawing.Point(2, 21);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(240, 428);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            this.treeView1.Click += new System.EventHandler(this.treeView1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmChứcNăngConToolStripMenuItem,
            this.sửaThôngTinChứcNăngToolStripMenuItem,
            this.xóaChứcNăngToolStripMenuItem,
            this.tảiLạiDữLiệuToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(151, 92);
            // 
            // thêmChứcNăngConToolStripMenuItem
            // 
            this.thêmChứcNăngConToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmChứcNăngConToolStripMenuItem.Name = "thêmChứcNăngConToolStripMenuItem";
            this.thêmChứcNăngConToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.thêmChứcNăngConToolStripMenuItem.Text = "Thêm vị trí";
            this.thêmChứcNăngConToolStripMenuItem.Click += new System.EventHandler(this.thêmChứcNăngConToolStripMenuItem_Click);
            // 
            // sửaThôngTinChứcNăngToolStripMenuItem
            // 
            this.sửaThôngTinChứcNăngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.sửaThôngTinChứcNăngToolStripMenuItem.Name = "sửaThôngTinChứcNăngToolStripMenuItem";
            this.sửaThôngTinChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.sửaThôngTinChứcNăngToolStripMenuItem.Text = "Sửa vị trí";
            this.sửaThôngTinChứcNăngToolStripMenuItem.Click += new System.EventHandler(this.sửaThôngTinChứcNăngToolStripMenuItem_Click);
            // 
            // xóaChứcNăngToolStripMenuItem
            // 
            this.xóaChứcNăngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.xóaChứcNăngToolStripMenuItem.Name = "xóaChứcNăngToolStripMenuItem";
            this.xóaChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.xóaChứcNăngToolStripMenuItem.Text = "Xóa vị trí";
            this.xóaChứcNăngToolStripMenuItem.Click += new System.EventHandler(this.xóaChứcNăngToolStripMenuItem_Click);
            // 
            // tảiLạiDữLiệuToolStripMenuItem
            // 
            this.tảiLạiDữLiệuToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.tảiLạiDữLiệuToolStripMenuItem.Name = "tảiLạiDữLiệuToolStripMenuItem";
            this.tảiLạiDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(150, 22);
            this.tảiLạiDữLiệuToolStripMenuItem.Text = "Tải Lại Dữ Liệu";
            this.tảiLạiDữLiệuToolStripMenuItem.Click += new System.EventHandler(this.tảiLạiDữLiệuToolStripMenuItem_Click);
            // 
            // groupControl2
            // 
            this.groupControl2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl2.Controls.Add(this.txtSoMay);
            this.groupControl2.Controls.Add(this.btnSoMayTrongKho);
            this.groupControl2.Controls.Add(this.btnBaoCaoViTri);
            this.groupControl2.Controls.Add(this.label2);
            this.groupControl2.Controls.Add(this.txtTenTS);
            this.groupControl2.Controls.Add(this.label8);
            this.groupControl2.Controls.Add(this.fg);
            this.groupControl2.Location = new System.Drawing.Point(0, 63);
            this.groupControl2.Margin = new System.Windows.Forms.Padding(2);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(1265, 449);
            this.groupControl2.TabIndex = 558;
            this.groupControl2.Text = "Danh sách tài sản";
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(132, 44);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(105, 25);
            this.txtSoMay.TabIndex = 632;
            this.txtSoMay.Tag = "SoMay";
            // 
            // btnSoMayTrongKho
            // 
            this.btnSoMayTrongKho.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSoMayTrongKho.Appearance.Options.UseFont = true;
            this.btnSoMayTrongKho.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnSoMayTrongKho.Location = new System.Drawing.Point(364, 42);
            this.btnSoMayTrongKho.Margin = new System.Windows.Forms.Padding(2);
            this.btnSoMayTrongKho.Name = "btnSoMayTrongKho";
            this.btnSoMayTrongKho.Size = new System.Drawing.Size(118, 25);
            this.btnSoMayTrongKho.TabIndex = 631;
            this.btnSoMayTrongKho.Text = "Số máy trong kho";
            this.btnSoMayTrongKho.Visible = false;
            this.btnSoMayTrongKho.Click += new System.EventHandler(this.btnSoMayTrongKho_Click);
            // 
            // btnBaoCaoViTri
            // 
            this.btnBaoCaoViTri.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBaoCaoViTri.Appearance.Options.UseFont = true;
            this.btnBaoCaoViTri.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnBaoCaoViTri.Location = new System.Drawing.Point(242, 42);
            this.btnBaoCaoViTri.Margin = new System.Windows.Forms.Padding(2);
            this.btnBaoCaoViTri.Name = "btnBaoCaoViTri";
            this.btnBaoCaoViTri.Size = new System.Drawing.Size(118, 25);
            this.btnBaoCaoViTri.TabIndex = 630;
            this.btnBaoCaoViTri.Text = "Báo cáo vị trí";
            this.btnBaoCaoViTri.Visible = false;
            this.btnBaoCaoViTri.Click += new System.EventHandler(this.btnBaoCaoViTri_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(4, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 22);
            this.label2.TabIndex = 628;
            this.label2.Text = "Tên tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(4, 44);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(127, 25);
            this.txtTenTS.TabIndex = 629;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(132, 21);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 22);
            this.label8.TabIndex = 626;
            this.label8.Text = "Số máy";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.fg.Location = new System.Drawing.Point(2, 74);
            this.fg.Margin = new System.Windows.Forms.Padding(2);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1264, 374);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_BeforeEdit);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.label7);
            this.splitContainerControl1.Panel1.Controls.Add(this.cbbLoaiTaiSan);
            this.splitContainerControl1.Panel1.Controls.Add(this.groupControl1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.groupControl2);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1514, 514);
            this.splitContainerControl1.SplitterPosition = 244;
            this.splitContainerControl1.TabIndex = 560;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(117, 31);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(63, 20);
            this.btnTaiDuLieu.TabIndex = 662;
            this.btnTaiDuLieu.Text = "Tải DL";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(5, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 22);
            this.label7.TabIndex = 674;
            this.label7.Text = "Loại tài sản";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoaiTaiSan
            // 
            this.cbbLoaiTaiSan.FieldGroup = "";
            this.cbbLoaiTaiSan.FieldName = "";
            this.cbbLoaiTaiSan.Location = new System.Drawing.Point(5, 30);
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
            this.cbbLoaiTaiSan.Size = new System.Drawing.Size(107, 25);
            this.cbbLoaiTaiSan.TabIndex = 675;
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
            // frmViTriTaiSan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1514, 514);
            this.Controls.Add(this.splitContainerControl1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmViTriTaiSan";
            this.Text = "frmViTriTaiSan";
            this.Load += new System.EventHandler(this.frmViTriTaiSan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl groupControl1;
        private System.Windows.Forms.TreeView treeView1;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngConToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaThôngTinChứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaChứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tảiLạiDữLiệuToolStripMenuItem;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private VSCM.Base.Controls.ucButton btnBaoCaoViTri;
        private VSCM.Base.Controls.ucButton btnSoMayTrongKho;
        private System.Windows.Forms.Label label7;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucTextBox txtSoMay;
    }
}