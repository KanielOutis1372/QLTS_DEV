namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_ThueMuon_New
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_ThueMuon_New));
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.treeViewBC_ThueMuon = new System.Windows.Forms.TreeView();
            this.splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            this.fg_ThueMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.label1 = new System.Windows.Forms.Label();
            this.fg_ThueMuonCT = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu_BCThueMuon = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).BeginInit();
            this.splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueMuon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueMuonCT)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 36);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.treeViewBC_ThueMuon);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.splitContainerControl2);
            this.splitContainerControl1.Size = new System.Drawing.Size(1200, 634);
            this.splitContainerControl1.SplitterPosition = 250;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "z";
            // 
            // treeViewBC_ThueMuon
            // 
            this.treeViewBC_ThueMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewBC_ThueMuon.Location = new System.Drawing.Point(0, 0);
            this.treeViewBC_ThueMuon.Name = "treeViewBC_ThueMuon";
            this.treeViewBC_ThueMuon.Size = new System.Drawing.Size(250, 634);
            this.treeViewBC_ThueMuon.TabIndex = 0;
            this.treeViewBC_ThueMuon.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeViewBC_ThueMuon_AfterSelect);
            this.treeViewBC_ThueMuon.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.treeViewBC_ThueMuon_NodeMouseClick);
            // 
            // splitContainerControl2
            // 
            this.splitContainerControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl2.Horizontal = false;
            this.splitContainerControl2.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl2.Name = "splitContainerControl2";
            this.splitContainerControl2.Panel1.Controls.Add(this.fg_ThueMuon);
            this.splitContainerControl2.Panel1.Text = "Panel1";
            this.splitContainerControl2.Panel2.Controls.Add(this.label1);
            this.splitContainerControl2.Panel2.Controls.Add(this.fg_ThueMuonCT);
            this.splitContainerControl2.Panel2.Text = "Panel2";
            this.splitContainerControl2.Size = new System.Drawing.Size(945, 634);
            this.splitContainerControl2.SplitterPosition = 295;
            this.splitContainerControl2.TabIndex = 0;
            this.splitContainerControl2.Text = "splitContainerControl2";
            // 
            // fg_ThueMuon
            // 
            this.fg_ThueMuon.AllowEditing = false;
            this.fg_ThueMuon.AllowFiltering = true;
            this.fg_ThueMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ThueMuon.ColumnInfo = resources.GetString("fg_ThueMuon.ColumnInfo");
            this.fg_ThueMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ThueMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ThueMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ThueMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ThueMuon.Location = new System.Drawing.Point(0, 0);
            this.fg_ThueMuon.Name = "fg_ThueMuon";
            this.fg_ThueMuon.Rows.Count = 2;
            this.fg_ThueMuon.Rows.DefaultSize = 20;
            this.fg_ThueMuon.Rows.Fixed = 2;
            this.fg_ThueMuon.Rows.MinSize = 18;
            this.fg_ThueMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ThueMuon.Size = new System.Drawing.Size(945, 295);
            this.fg_ThueMuon.StyleInfo = resources.GetString("fg_ThueMuon.StyleInfo");
            this.fg_ThueMuon.TabIndex = 447;
            this.fg_ThueMuon.Click += new System.EventHandler(this.fg_ThueMuon_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(3, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 16);
            this.label1.TabIndex = 449;
            this.label1.Text = "NOTE: Click 2 lần vào ô cần xem chi tiết danh sáchthẻ tài sản";
            // 
            // fg_ThueMuonCT
            // 
            this.fg_ThueMuonCT.AllowEditing = false;
            this.fg_ThueMuonCT.AllowFiltering = true;
            this.fg_ThueMuonCT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ThueMuonCT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ThueMuonCT.ColumnInfo = resources.GetString("fg_ThueMuonCT.ColumnInfo");
            this.fg_ThueMuonCT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ThueMuonCT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ThueMuonCT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ThueMuonCT.Location = new System.Drawing.Point(0, 0);
            this.fg_ThueMuonCT.Name = "fg_ThueMuonCT";
            this.fg_ThueMuonCT.Rows.Count = 2;
            this.fg_ThueMuonCT.Rows.DefaultSize = 20;
            this.fg_ThueMuonCT.Rows.Fixed = 2;
            this.fg_ThueMuonCT.Rows.MinSize = 18;
            this.fg_ThueMuonCT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ThueMuonCT.Size = new System.Drawing.Size(945, 309);
            this.fg_ThueMuonCT.StyleInfo = resources.GetString("fg_ThueMuonCT.StyleInfo");
            this.fg_ThueMuonCT.TabIndex = 448;
            this.fg_ThueMuonCT.DoubleClick += new System.EventHandler(this.fg_ThueMuonCT_DoubleClick);
            // 
            // btnTaiDuLieu_BCThueMuon
            // 
            this.btnTaiDuLieu_BCThueMuon.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu_BCThueMuon.Location = new System.Drawing.Point(11, 11);
            this.btnTaiDuLieu_BCThueMuon.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu_BCThueMuon.Name = "btnTaiDuLieu_BCThueMuon";
            this.btnTaiDuLieu_BCThueMuon.Size = new System.Drawing.Size(76, 20);
            this.btnTaiDuLieu_BCThueMuon.TabIndex = 679;
            this.btnTaiDuLieu_BCThueMuon.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu_BCThueMuon.Click += new System.EventHandler(this.btnTaiDuLieu_BCThueMuon_Click);
            // 
            // frmBC_ThueMuon_New
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 670);
            this.Controls.Add(this.btnTaiDuLieu_BCThueMuon);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBC_ThueMuon_New";
            this.Text = " ";
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl2)).EndInit();
            this.splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueMuon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueMuonCT)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.TreeView treeViewBC_ThueMuon;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private VSCM.Base.Controls.ucFlexGrid fg_ThueMuon;
        private VSCM.Base.Controls.ucFlexGrid fg_ThueMuonCT;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu_BCThueMuon;
        private System.Windows.Forms.Label label1;

    }
}