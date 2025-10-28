namespace TNG_TaiSan.BaoCao.ThietBi.BC_LuanChuyen_v2
{
    partial class frmBCLuanChuyen_Xuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCLuanChuyen_Xuat));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.tab = new System.Windows.Forms.TabControl();
            this.tabChiTiet = new System.Windows.Forms.TabPage();
            this.fg_CT = new VSCM.Base.Controls.ucFlexGrid();
            this.tabChoMuon = new System.Windows.Forms.TabPage();
            this.fg_ChoMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.tabDonVingoai = new System.Windows.Forms.TabPage();
            this.fg_DVN = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.tab.SuspendLayout();
            this.tabChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).BeginInit();
            this.tabChoMuon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuon)).BeginInit();
            this.tabDonVingoai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DVN)).BeginInit();
            this.SuspendLayout();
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
            this.splitContainerControl1.TabIndex = 645;
            this.splitContainerControl1.Text = "splitContainerControl1";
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
            // tab
            // 
            this.tab.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tab.Controls.Add(this.tabChiTiet);
            this.tab.Controls.Add(this.tabChoMuon);
            this.tab.Controls.Add(this.tabDonVingoai);
            this.tab.Location = new System.Drawing.Point(29, 60);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(906, 582);
            this.tab.TabIndex = 646;
            // 
            // tabChiTiet
            // 
            this.tabChiTiet.Controls.Add(this.fg_CT);
            this.tabChiTiet.Location = new System.Drawing.Point(4, 25);
            this.tabChiTiet.Name = "tabChiTiet";
            this.tabChiTiet.Padding = new System.Windows.Forms.Padding(3);
            this.tabChiTiet.Size = new System.Drawing.Size(898, 553);
            this.tabChiTiet.TabIndex = 0;
            this.tabChiTiet.Text = "1. Chi tiết";
            this.tabChiTiet.UseVisualStyleBackColor = true;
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
            this.fg_CT.Size = new System.Drawing.Size(892, 547);
            this.fg_CT.StyleInfo = resources.GetString("fg_CT.StyleInfo");
            this.fg_CT.TabIndex = 645;
            // 
            // tabChoMuon
            // 
            this.tabChoMuon.Controls.Add(this.fg_ChoMuon);
            this.tabChoMuon.Location = new System.Drawing.Point(4, 25);
            this.tabChoMuon.Name = "tabChoMuon";
            this.tabChoMuon.Padding = new System.Windows.Forms.Padding(3);
            this.tabChoMuon.Size = new System.Drawing.Size(898, 553);
            this.tabChoMuon.TabIndex = 1;
            this.tabChoMuon.Text = "2. Tổng MMTB cho mượn nội bộ";
            this.tabChoMuon.UseVisualStyleBackColor = true;
            // 
            // fg_ChoMuon
            // 
            this.fg_ChoMuon.AllowFiltering = true;
            this.fg_ChoMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChoMuon.ColumnInfo = resources.GetString("fg_ChoMuon.ColumnInfo");
            this.fg_ChoMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChoMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChoMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChoMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChoMuon.Location = new System.Drawing.Point(3, 3);
            this.fg_ChoMuon.Name = "fg_ChoMuon";
            this.fg_ChoMuon.Rows.Count = 1;
            this.fg_ChoMuon.Rows.DefaultSize = 20;
            this.fg_ChoMuon.Rows.MinSize = 18;
            this.fg_ChoMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChoMuon.Size = new System.Drawing.Size(892, 547);
            this.fg_ChoMuon.StyleInfo = resources.GetString("fg_ChoMuon.StyleInfo");
            this.fg_ChoMuon.TabIndex = 683;
            // 
            // tabDonVingoai
            // 
            this.tabDonVingoai.Controls.Add(this.fg_DVN);
            this.tabDonVingoai.Location = new System.Drawing.Point(4, 25);
            this.tabDonVingoai.Name = "tabDonVingoai";
            this.tabDonVingoai.Padding = new System.Windows.Forms.Padding(3);
            this.tabDonVingoai.Size = new System.Drawing.Size(898, 553);
            this.tabDonVingoai.TabIndex = 2;
            this.tabDonVingoai.Text = "2. Tổng MMTB cho đơn vị ngoài mượn";
            this.tabDonVingoai.UseVisualStyleBackColor = true;
            // 
            // fg_DVN
            // 
            this.fg_DVN.AllowFiltering = true;
            this.fg_DVN.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DVN.ColumnInfo = resources.GetString("fg_DVN.ColumnInfo");
            this.fg_DVN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DVN.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DVN.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DVN.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DVN.Location = new System.Drawing.Point(3, 3);
            this.fg_DVN.Name = "fg_DVN";
            this.fg_DVN.Rows.Count = 1;
            this.fg_DVN.Rows.DefaultSize = 20;
            this.fg_DVN.Rows.MinSize = 18;
            this.fg_DVN.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DVN.Size = new System.Drawing.Size(892, 547);
            this.fg_DVN.StyleInfo = resources.GetString("fg_DVN.StyleInfo");
            this.fg_DVN.TabIndex = 684;
            // 
            // frmBCLuanChuyen_Xuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1244, 646);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBCLuanChuyen_Xuat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo luân chuyển - Xuất tài sản";
            this.Load += new System.EventHandler(this.frmBCLuanChuyen_Xuat_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.tab.ResumeLayout(false);
            this.tabChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).EndInit();
            this.tabChoMuon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuon)).EndInit();
            this.tabDonVingoai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_DVN)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg_CT;
        private System.Windows.Forms.TabControl tab;
        private System.Windows.Forms.TabPage tabChiTiet;
        private System.Windows.Forms.TabPage tabChoMuon;
        private VSCM.Base.Controls.ucFlexGrid fg_ChoMuon;
        private System.Windows.Forms.TabPage tabDonVingoai;
        private VSCM.Base.Controls.ucFlexGrid fg_DVN;
    }
}