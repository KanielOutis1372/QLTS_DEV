namespace TNG_TaiSan.TroGiup.BoHuongDan
{
    partial class frmHuongDan_SuDung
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
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.thêmChứcNăngConToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmChứcNăngChaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaChắcNăngChaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xoáChứcNăngChaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmChứcNăngConToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmChứcNăngConToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaChứcNăngConToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.xoáChứcNăngConToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmMôTảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaMôTảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xoáMôTảToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tảiLạiDữLiệuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.txtMoTa = new DevExpress.XtraRichEdit.RichEditControl();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.btnTimKiem = new VSCM.Base.Controls.ucButton();
            this.ucLabel1 = new VSCM.Base.Controls.ucLabel();
            this.txtTimKiem = new VSCM.Base.Controls.ucTextBox();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).BeginInit();
            this.splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimKiem.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.treeView1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.splitContainerControl2);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1078, 510);
            this.splitContainerControl1.SplitterPosition = 251;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // treeView1
            // 
            this.treeView1.ContextMenuStrip = this.contextMenuStrip1;
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(251, 510);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmChứcNăngConToolStripMenuItem,
            this.thêmChứcNăngConToolStripMenuItem1,
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem,
            this.tảiLạiDữLiệuToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(288, 100);
            // 
            // thêmChứcNăngConToolStripMenuItem
            // 
            this.thêmChứcNăngConToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmChứcNăngChaToolStripMenuItem,
            this.sửaChắcNăngChaToolStripMenuItem,
            this.xoáChứcNăngChaToolStripMenuItem});
            this.thêmChứcNăngConToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmChứcNăngConToolStripMenuItem.Name = "thêmChứcNăngConToolStripMenuItem";
            this.thêmChứcNăngConToolStripMenuItem.Size = new System.Drawing.Size(287, 24);
            this.thêmChứcNăngConToolStripMenuItem.Text = "Thêm, Sửa, Xoá Chức năng cha";
            this.thêmChứcNăngConToolStripMenuItem.Click += new System.EventHandler(this.thêmChứcNăngConToolStripMenuItem_Click);
            // 
            // thêmChứcNăngChaToolStripMenuItem
            // 
            this.thêmChứcNăngChaToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add1;
            this.thêmChứcNăngChaToolStripMenuItem.Name = "thêmChứcNăngChaToolStripMenuItem";
            this.thêmChứcNăngChaToolStripMenuItem.Size = new System.Drawing.Size(214, 24);
            this.thêmChứcNăngChaToolStripMenuItem.Text = "Thêm chức năng cha";
            this.thêmChứcNăngChaToolStripMenuItem.Click += new System.EventHandler(this.thêmChứcNăngChaToolStripMenuItem_Click);
            // 
            // sửaChắcNăngChaToolStripMenuItem
            // 
            this.sửaChắcNăngChaToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit1;
            this.sửaChắcNăngChaToolStripMenuItem.Name = "sửaChắcNăngChaToolStripMenuItem";
            this.sửaChắcNăngChaToolStripMenuItem.Size = new System.Drawing.Size(214, 24);
            this.sửaChắcNăngChaToolStripMenuItem.Text = "Sửa chức năng cha";
            this.sửaChắcNăngChaToolStripMenuItem.Click += new System.EventHandler(this.sửaChắcNăngChaToolStripMenuItem_Click);
            // 
            // xoáChứcNăngChaToolStripMenuItem
            // 
            this.xoáChứcNăngChaToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.xoáChứcNăngChaToolStripMenuItem.Name = "xoáChứcNăngChaToolStripMenuItem";
            this.xoáChứcNăngChaToolStripMenuItem.Size = new System.Drawing.Size(214, 24);
            this.xoáChứcNăngChaToolStripMenuItem.Text = "Xoá chức năng cha";
            this.xoáChứcNăngChaToolStripMenuItem.Click += new System.EventHandler(this.xoáChứcNăngChaToolStripMenuItem_Click);
            // 
            // thêmChứcNăngConToolStripMenuItem1
            // 
            this.thêmChứcNăngConToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmChứcNăngConToolStripMenuItem2,
            this.sửaChứcNăngConToolStripMenuItem1,
            this.xoáChứcNăngConToolStripMenuItem1});
            this.thêmChứcNăngConToolStripMenuItem1.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmChứcNăngConToolStripMenuItem1.Name = "thêmChứcNăngConToolStripMenuItem1";
            this.thêmChứcNăngConToolStripMenuItem1.Size = new System.Drawing.Size(287, 24);
            this.thêmChứcNăngConToolStripMenuItem1.Text = "Thêm , Sửa, Xoá Chức năng con";
            this.thêmChứcNăngConToolStripMenuItem1.Click += new System.EventHandler(this.thêmChứcNăngConToolStripMenuItem1_Click);
            // 
            // thêmChứcNăngConToolStripMenuItem2
            // 
            this.thêmChứcNăngConToolStripMenuItem2.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmChứcNăngConToolStripMenuItem2.Name = "thêmChứcNăngConToolStripMenuItem2";
            this.thêmChứcNăngConToolStripMenuItem2.Size = new System.Drawing.Size(215, 24);
            this.thêmChứcNăngConToolStripMenuItem2.Text = "Thêm chức năng con";
            this.thêmChứcNăngConToolStripMenuItem2.Click += new System.EventHandler(this.thêmChứcNăngConToolStripMenuItem2_Click);
            // 
            // sửaChứcNăngConToolStripMenuItem1
            // 
            this.sửaChứcNăngConToolStripMenuItem1.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit1;
            this.sửaChứcNăngConToolStripMenuItem1.Name = "sửaChứcNăngConToolStripMenuItem1";
            this.sửaChứcNăngConToolStripMenuItem1.Size = new System.Drawing.Size(215, 24);
            this.sửaChứcNăngConToolStripMenuItem1.Text = "Sửa chức năng con";
            this.sửaChứcNăngConToolStripMenuItem1.Click += new System.EventHandler(this.sửaChứcNăngConToolStripMenuItem1_Click);
            // 
            // xoáChứcNăngConToolStripMenuItem1
            // 
            this.xoáChứcNăngConToolStripMenuItem1.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete1;
            this.xoáChứcNăngConToolStripMenuItem1.Name = "xoáChứcNăngConToolStripMenuItem1";
            this.xoáChứcNăngConToolStripMenuItem1.Size = new System.Drawing.Size(215, 24);
            this.xoáChứcNăngConToolStripMenuItem1.Text = "Xoá chức năng con";
            this.xoáChứcNăngConToolStripMenuItem1.Click += new System.EventHandler(this.xoáChứcNăngConToolStripMenuItem1_Click);
            // 
            // thêmSửaXoáMôTảChứcNăngToolStripMenuItem
            // 
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmMôTảToolStripMenuItem,
            this.sửaMôTảToolStripMenuItem,
            this.xoáMôTảToolStripMenuItem});
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem.Name = "thêmSửaXoáMôTảChứcNăngToolStripMenuItem";
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem.Size = new System.Drawing.Size(287, 24);
            this.thêmSửaXoáMôTảChứcNăngToolStripMenuItem.Text = "Thêm,Sửa,Xoá Mô tả chức năng";
            // 
            // thêmMôTảToolStripMenuItem
            // 
            this.thêmMôTảToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.thêmMôTảToolStripMenuItem.Name = "thêmMôTảToolStripMenuItem";
            this.thêmMôTảToolStripMenuItem.Size = new System.Drawing.Size(158, 24);
            this.thêmMôTảToolStripMenuItem.Text = "Thêm mô tả";
            this.thêmMôTảToolStripMenuItem.Click += new System.EventHandler(this.thêmMôTảToolStripMenuItem_Click);
            // 
            // sửaMôTảToolStripMenuItem
            // 
            this.sửaMôTảToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.sửaMôTảToolStripMenuItem.Name = "sửaMôTảToolStripMenuItem";
            this.sửaMôTảToolStripMenuItem.Size = new System.Drawing.Size(158, 24);
            this.sửaMôTảToolStripMenuItem.Text = "Sửa mô tả";
            this.sửaMôTảToolStripMenuItem.Click += new System.EventHandler(this.sửaMôTảToolStripMenuItem_Click);
            // 
            // xoáMôTảToolStripMenuItem
            // 
            this.xoáMôTảToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.xoáMôTảToolStripMenuItem.Name = "xoáMôTảToolStripMenuItem";
            this.xoáMôTảToolStripMenuItem.Size = new System.Drawing.Size(158, 24);
            this.xoáMôTảToolStripMenuItem.Text = "Xoá mô tả";
            // 
            // tảiLạiDữLiệuToolStripMenuItem
            // 
            this.tảiLạiDữLiệuToolStripMenuItem.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.tảiLạiDữLiệuToolStripMenuItem.Name = "tảiLạiDữLiệuToolStripMenuItem";
            this.tảiLạiDữLiệuToolStripMenuItem.Size = new System.Drawing.Size(287, 24);
            this.tảiLạiDữLiệuToolStripMenuItem.Text = "Tải Lại Dữ Liệu";
            this.tảiLạiDữLiệuToolStripMenuItem.Click += new System.EventHandler(this.tảiLạiDữLiệuToolStripMenuItem_Click);
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Horizontal = false;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl2.Name = "splitContainerControl2";
            this.splitContainerControl2.Panel1.Controls.Add(this.groupControl1);
            this.splitContainerControl2.Panel1.Text = "Panel1";
            this.splitContainerControl2.Panel2.Controls.Add(this.groupControl2);
            this.splitContainerControl2.Panel2.Text = "Panel2";
            this.splitContainerControl2.Size = new System.Drawing.Size(822, 510);
            this.splitContainerControl2.SplitterPosition = 293;
            this.splitContainerControl2.TabIndex = 0;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.txtMoTa);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(822, 293);
            this.groupControl1.TabIndex = 0;
            this.groupControl1.Text = "Hướng dẫn sử dụng chi tiết";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMoTa.Location = new System.Drawing.Point(2, 24);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Options.Fields.UseCurrentCultureDateTimeFormat = false;
            this.txtMoTa.Options.MailMerge.KeepLastParagraph = false;
            this.txtMoTa.ReadOnly = true;
            this.txtMoTa.Size = new System.Drawing.Size(818, 267);
            this.txtMoTa.TabIndex = 0;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.btnTimKiem);
            this.groupControl2.Controls.Add(this.ucLabel1);
            this.groupControl2.Controls.Add(this.txtTimKiem);
            this.groupControl2.Controls.Add(this.webBrowser1);
            this.groupControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl2.Location = new System.Drawing.Point(0, 0);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(822, 212);
            this.groupControl2.TabIndex = 0;
            this.groupControl2.Text = "Video hướng dẫn";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Appearance.Options.UseFont = true;
            this.btnTimKiem.Image = global::TNG_TaiSan.Properties.Resources.ico_Search;
            this.btnTimKiem.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.btnTimKiem.Location = new System.Drawing.Point(390, 39);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(50, 25);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // ucLabel1
            // 
            this.ucLabel1.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel1.FieldGroup = "";
            this.ucLabel1.FieldName = "";
            this.ucLabel1.Location = new System.Drawing.Point(5, 42);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(30, 17);
            this.ucLabel1.TabIndex = 2;
            this.ucLabel1.Text = "URL:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.FieldGroup = "";
            this.txtTimKiem.FieldName = "";
            this.txtTimKiem.Location = new System.Drawing.Point(41, 39);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Properties.AutoHeight = false;
            this.txtTimKiem.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTimKiem.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTimKiem.Properties.Name = "fProperties";
            this.txtTimKiem.Size = new System.Drawing.Size(343, 25);
            this.txtTimKiem.TabIndex = 1;
            // 
            // webBrowser1
            // 
            this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser1.Location = new System.Drawing.Point(5, 80);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(812, 127);
            this.webBrowser1.TabIndex = 0;
            // 
            // frmHuongDan_SuDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 510);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmHuongDan_SuDung";
            this.Text = "frmBoHuongDan";
            this.Load += new System.EventHandler(this.frmBoHuongDan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).EndInit();
            this.splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtTimKiem.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.TreeView treeView1;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngConToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tảiLạiDữLiệuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngConToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngChaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaChắcNăngChaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xoáChứcNăngChaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thêmChứcNăngConToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem sửaChứcNăngConToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem xoáChứcNăngConToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem thêmSửaXoáMôTảChứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thêmMôTảToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaMôTảToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xoáMôTảToolStripMenuItem;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private VSCM.Base.Controls.ucButton btnTimKiem;
        private VSCM.Base.Controls.ucLabel ucLabel1;
        private VSCM.Base.Controls.ucTextBox txtTimKiem;
        private DevExpress.XtraRichEdit.RichEditControl txtMoTa;
    }
}