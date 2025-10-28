namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_SoLuong_New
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_SoLuong_New));
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.fg_TT = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_DonViSuDung_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.fg_QL = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_DonViQuanLy_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_TT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonViSuDung_ChiTiet)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_QL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonViQuanLy_ChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(21, 6);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(76, 20);
            this.btnTaiDuLieu.TabIndex = 678;
            this.btnTaiDuLieu.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.AllowDrop = true;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1120, 723);
            this.tabControl1.TabIndex = 679;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(1112, 697);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1. BC theo đơn vị sử dụng";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(2, 2);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.fg_TT);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.fg_DonViSuDung_ChiTiet);
            this.splitContainer2.Size = new System.Drawing.Size(1108, 693);
            this.splitContainer2.SplitterDistance = 275;
            this.splitContainer2.TabIndex = 447;
            // 
            // fg_TT
            // 
            this.fg_TT.AllowEditing = false;
            this.fg_TT.AllowFiltering = true;
            this.fg_TT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_TT.ColumnInfo = resources.GetString("fg_TT.ColumnInfo");
            this.fg_TT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_TT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_TT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_TT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_TT.Location = new System.Drawing.Point(0, 0);
            this.fg_TT.Name = "fg_TT";
            this.fg_TT.Rows.Count = 2;
            this.fg_TT.Rows.DefaultSize = 20;
            this.fg_TT.Rows.Fixed = 2;
            this.fg_TT.Rows.MinSize = 18;
            this.fg_TT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_TT.Size = new System.Drawing.Size(1108, 275);
            this.fg_TT.StyleInfo = resources.GetString("fg_TT.StyleInfo");
            this.fg_TT.TabIndex = 446;
            this.fg_TT.Click += new System.EventHandler(this.fg_TT_Click);
            // 
            // fg_DonViSuDung_ChiTiet
            // 
            this.fg_DonViSuDung_ChiTiet.AllowFiltering = true;
            this.fg_DonViSuDung_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DonViSuDung_ChiTiet.ColumnInfo = resources.GetString("fg_DonViSuDung_ChiTiet.ColumnInfo");
            this.fg_DonViSuDung_ChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DonViSuDung_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DonViSuDung_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DonViSuDung_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DonViSuDung_ChiTiet.Location = new System.Drawing.Point(0, 0);
            this.fg_DonViSuDung_ChiTiet.Margin = new System.Windows.Forms.Padding(2);
            this.fg_DonViSuDung_ChiTiet.Name = "fg_DonViSuDung_ChiTiet";
            this.fg_DonViSuDung_ChiTiet.Rows.Count = 1;
            this.fg_DonViSuDung_ChiTiet.Rows.DefaultSize = 20;
            this.fg_DonViSuDung_ChiTiet.Rows.MinSize = 18;
            this.fg_DonViSuDung_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DonViSuDung_ChiTiet.Size = new System.Drawing.Size(1108, 414);
            this.fg_DonViSuDung_ChiTiet.StyleInfo = resources.GetString("fg_DonViSuDung_ChiTiet.StyleInfo");
            this.fg_DonViSuDung_ChiTiet.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(1112, 697);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. BC theo đơn vị quản lý";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(2, 2);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.fg_QL);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.fg_DonViQuanLy_ChiTiet);
            this.splitContainer3.Size = new System.Drawing.Size(1108, 693);
            this.splitContainer3.SplitterDistance = 273;
            this.splitContainer3.TabIndex = 448;
            // 
            // fg_QL
            // 
            this.fg_QL.AllowEditing = false;
            this.fg_QL.AllowFiltering = true;
            this.fg_QL.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_QL.ColumnInfo = resources.GetString("fg_QL.ColumnInfo");
            this.fg_QL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_QL.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_QL.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_QL.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_QL.Location = new System.Drawing.Point(0, 0);
            this.fg_QL.Name = "fg_QL";
            this.fg_QL.Rows.Count = 2;
            this.fg_QL.Rows.DefaultSize = 20;
            this.fg_QL.Rows.Fixed = 2;
            this.fg_QL.Rows.MinSize = 18;
            this.fg_QL.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_QL.Size = new System.Drawing.Size(1108, 273);
            this.fg_QL.StyleInfo = resources.GetString("fg_QL.StyleInfo");
            this.fg_QL.TabIndex = 447;
            this.fg_QL.Click += new System.EventHandler(this.fg_QL_Click);
            // 
            // fg_DonViQuanLy_ChiTiet
            // 
            this.fg_DonViQuanLy_ChiTiet.AllowFiltering = true;
            this.fg_DonViQuanLy_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DonViQuanLy_ChiTiet.ColumnInfo = resources.GetString("fg_DonViQuanLy_ChiTiet.ColumnInfo");
            this.fg_DonViQuanLy_ChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DonViQuanLy_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DonViQuanLy_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DonViQuanLy_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DonViQuanLy_ChiTiet.Location = new System.Drawing.Point(0, 0);
            this.fg_DonViQuanLy_ChiTiet.Margin = new System.Windows.Forms.Padding(2);
            this.fg_DonViQuanLy_ChiTiet.Name = "fg_DonViQuanLy_ChiTiet";
            this.fg_DonViQuanLy_ChiTiet.Rows.Count = 1;
            this.fg_DonViQuanLy_ChiTiet.Rows.DefaultSize = 20;
            this.fg_DonViQuanLy_ChiTiet.Rows.MinSize = 18;
            this.fg_DonViQuanLy_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DonViQuanLy_ChiTiet.Size = new System.Drawing.Size(1108, 416);
            this.fg_DonViQuanLy_ChiTiet.StyleInfo = resources.GetString("fg_DonViQuanLy_ChiTiet.StyleInfo");
            this.fg_DonViQuanLy_ChiTiet.TabIndex = 2;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Location = new System.Drawing.Point(1, 32);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.treeView1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainerControl1.Panel2.Controls.Add(this.splitContainer1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1345, 723);
            this.splitContainerControl1.SplitterPosition = 220;
            this.splitContainerControl1.TabIndex = 680;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // treeView1
            // 
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Location = new System.Drawing.Point(0, 0);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(220, 723);
            this.treeView1.TabIndex = 2;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeView1_NodeMouseClick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer1.Size = new System.Drawing.Size(1120, 723);
            this.splitContainer1.SplitterDistance = 202;
            this.splitContainer1.TabIndex = 680;
            // 
            // frmBC_SoLuong_New
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1348, 759);
            this.Controls.Add(this.splitContainerControl1);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmBC_SoLuong_New";
            this.Text = "frmBC_SoLuong_New";
            this.Load += new System.EventHandler(this.frmBC_SoLuong_New_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_TT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonViSuDung_ChiTiet)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_QL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DonViQuanLy_ChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_TT;
        private VSCM.Base.Controls.ucFlexGrid fg_QL;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private VSCM.Base.Controls.ucFlexGrid fg_DonViSuDung_ChiTiet;
        private VSCM.Base.Controls.ucFlexGrid fg_DonViQuanLy_ChiTiet;
    }
}