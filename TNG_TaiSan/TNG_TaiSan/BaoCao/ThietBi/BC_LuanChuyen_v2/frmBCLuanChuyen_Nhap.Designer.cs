namespace TNG_TaiSan.BaoCao.ThietBi.BC_LuanChuyen_v2
{
    partial class frmBCLuanChuyen_Nhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCLuanChuyen_Nhap));
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_CT = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.tab = new System.Windows.Forms.TabControl();
            this.tabCT = new System.Windows.Forms.TabPage();
            this.tabMuon = new System.Windows.Forms.TabPage();
            this.fg_Muon = new VSCM.Base.Controls.ucFlexGrid();
            this.TabMuonDVN = new System.Windows.Forms.TabPage();
            this.tabThueDVN = new System.Windows.Forms.TabPage();
            this.fg_MuonDVN = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_ThueDVN = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.tab.SuspendLayout();
            this.tabCT.SuspendLayout();
            this.tabMuon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_Muon)).BeginInit();
            this.TabMuonDVN.SuspendLayout();
            this.tabThueDVN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonDVN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueDVN)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(13, 13);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(105, 32);
            this.btnTaiDuLieu.TabIndex = 645;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // fg
            // 
            this.fg.AllowEditing = false;
            this.fg.AllowFiltering = true;
            this.fg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg.ColumnInfo = resources.GetString("fg.ColumnInfo");
            this.fg.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg.Location = new System.Drawing.Point(4, 60);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(257, 582);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 644;
            this.fg.Click += new System.EventHandler(this.fg_Click);
            // 
            // fg_CT
            // 
            this.fg_CT.AllowEditing = false;
            this.fg_CT.AllowFiltering = true;
            this.fg_CT.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_CT.ColumnInfo = resources.GetString("fg_CT.ColumnInfo");
            this.fg_CT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_CT.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_CT.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_CT.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_CT.Location = new System.Drawing.Point(3, 3);
            this.fg_CT.Margin = new System.Windows.Forms.Padding(4);
            this.fg_CT.Name = "fg_CT";
            this.fg_CT.Rows.Count = 1;
            this.fg_CT.Rows.DefaultSize = 20;
            this.fg_CT.Rows.MinSize = 18;
            this.fg_CT.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_CT.Size = new System.Drawing.Size(913, 547);
            this.fg_CT.StyleInfo = resources.GetString("fg_CT.StyleInfo");
            this.fg_CT.TabIndex = 645;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.tab);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1244, 646);
            this.splitContainerControl1.SplitterPosition = 276;
            this.splitContainerControl1.TabIndex = 646;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // tab
            // 
            this.tab.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tab.Controls.Add(this.tabCT);
            this.tab.Controls.Add(this.tabMuon);
            this.tab.Controls.Add(this.TabMuonDVN);
            this.tab.Controls.Add(this.tabThueDVN);
            this.tab.Location = new System.Drawing.Point(24, 60);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(927, 582);
            this.tab.TabIndex = 646;
            // 
            // tabCT
            // 
            this.tabCT.Controls.Add(this.fg_CT);
            this.tabCT.Location = new System.Drawing.Point(4, 25);
            this.tabCT.Name = "tabCT";
            this.tabCT.Padding = new System.Windows.Forms.Padding(3);
            this.tabCT.Size = new System.Drawing.Size(919, 553);
            this.tabCT.TabIndex = 0;
            this.tabCT.Text = "1. Chi tiết";
            this.tabCT.UseVisualStyleBackColor = true;
            // 
            // tabMuon
            // 
            this.tabMuon.Controls.Add(this.fg_Muon);
            this.tabMuon.Location = new System.Drawing.Point(4, 25);
            this.tabMuon.Name = "tabMuon";
            this.tabMuon.Padding = new System.Windows.Forms.Padding(3);
            this.tabMuon.Size = new System.Drawing.Size(919, 553);
            this.tabMuon.TabIndex = 1;
            this.tabMuon.Text = "2. Tổng MMTB đi mượn";
            this.tabMuon.UseVisualStyleBackColor = true;
            // 
            // fg_Muon
            // 
            this.fg_Muon.AllowFiltering = true;
            this.fg_Muon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_Muon.ColumnInfo = resources.GetString("fg_Muon.ColumnInfo");
            this.fg_Muon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_Muon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_Muon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_Muon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_Muon.Location = new System.Drawing.Point(3, 3);
            this.fg_Muon.Name = "fg_Muon";
            this.fg_Muon.Rows.Count = 1;
            this.fg_Muon.Rows.DefaultSize = 20;
            this.fg_Muon.Rows.MinSize = 18;
            this.fg_Muon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_Muon.Size = new System.Drawing.Size(913, 547);
            this.fg_Muon.StyleInfo = resources.GetString("fg_Muon.StyleInfo");
            this.fg_Muon.TabIndex = 684;
            // 
            // TabMuonDVN
            // 
            this.TabMuonDVN.Controls.Add(this.fg_MuonDVN);
            this.TabMuonDVN.Location = new System.Drawing.Point(4, 25);
            this.TabMuonDVN.Name = "TabMuonDVN";
            this.TabMuonDVN.Padding = new System.Windows.Forms.Padding(3);
            this.TabMuonDVN.Size = new System.Drawing.Size(919, 553);
            this.TabMuonDVN.TabIndex = 2;
            this.TabMuonDVN.Text = "2. Tổng MMTB mượn đơn vị ngoài";
            this.TabMuonDVN.UseVisualStyleBackColor = true;
            // 
            // tabThueDVN
            // 
            this.tabThueDVN.Controls.Add(this.fg_ThueDVN);
            this.tabThueDVN.Location = new System.Drawing.Point(4, 25);
            this.tabThueDVN.Name = "tabThueDVN";
            this.tabThueDVN.Padding = new System.Windows.Forms.Padding(3);
            this.tabThueDVN.Size = new System.Drawing.Size(919, 553);
            this.tabThueDVN.TabIndex = 3;
            this.tabThueDVN.Text = "2. Tổng MMTB thuê đơn vị ngoài";
            this.tabThueDVN.UseVisualStyleBackColor = true;
            // 
            // fg_MuonDVN
            // 
            this.fg_MuonDVN.AllowFiltering = true;
            this.fg_MuonDVN.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_MuonDVN.ColumnInfo = resources.GetString("fg_MuonDVN.ColumnInfo");
            this.fg_MuonDVN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_MuonDVN.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_MuonDVN.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_MuonDVN.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_MuonDVN.Location = new System.Drawing.Point(3, 3);
            this.fg_MuonDVN.Name = "fg_MuonDVN";
            this.fg_MuonDVN.Rows.Count = 1;
            this.fg_MuonDVN.Rows.DefaultSize = 20;
            this.fg_MuonDVN.Rows.MinSize = 18;
            this.fg_MuonDVN.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_MuonDVN.Size = new System.Drawing.Size(913, 547);
            this.fg_MuonDVN.StyleInfo = resources.GetString("fg_MuonDVN.StyleInfo");
            this.fg_MuonDVN.TabIndex = 685;
            // 
            // fg_ThueDVN
            // 
            this.fg_ThueDVN.AllowFiltering = true;
            this.fg_ThueDVN.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ThueDVN.ColumnInfo = resources.GetString("fg_ThueDVN.ColumnInfo");
            this.fg_ThueDVN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ThueDVN.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ThueDVN.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ThueDVN.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ThueDVN.Location = new System.Drawing.Point(3, 3);
            this.fg_ThueDVN.Name = "fg_ThueDVN";
            this.fg_ThueDVN.Rows.Count = 1;
            this.fg_ThueDVN.Rows.DefaultSize = 20;
            this.fg_ThueDVN.Rows.MinSize = 18;
            this.fg_ThueDVN.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ThueDVN.Size = new System.Drawing.Size(913, 547);
            this.fg_ThueDVN.StyleInfo = resources.GetString("fg_ThueDVN.StyleInfo");
            this.fg_ThueDVN.TabIndex = 686;
            // 
            // frmBCLuanChuyen_Nhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1244, 646);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBCLuanChuyen_Nhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo luân chuyển - Nhập tài sản";
            this.Load += new System.EventHandler(this.frmBCLuanChuyen_Nhap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.tab.ResumeLayout(false);
            this.tabCT.ResumeLayout(false);
            this.tabMuon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_Muon)).EndInit();
            this.TabMuonDVN.ResumeLayout(false);
            this.tabThueDVN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonDVN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThueDVN)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucFlexGrid fg_CT;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private System.Windows.Forms.TabControl tab;
        private System.Windows.Forms.TabPage tabCT;
        private System.Windows.Forms.TabPage tabMuon;
        private VSCM.Base.Controls.ucFlexGrid fg_Muon;
        private System.Windows.Forms.TabPage TabMuonDVN;
        private System.Windows.Forms.TabPage tabThueDVN;
        private VSCM.Base.Controls.ucFlexGrid fg_MuonDVN;
        private VSCM.Base.Controls.ucFlexGrid fg_ThueDVN;
    }
}