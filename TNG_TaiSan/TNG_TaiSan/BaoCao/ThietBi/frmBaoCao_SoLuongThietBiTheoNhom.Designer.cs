namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_SoLuongThietBiTheoNhom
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_SoLuongThietBiTheoNhom));
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.fg_QLy = new VSCM.Base.Controls.ucFlexGrid();
            this.tab_Xuat = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fg_ChoMuonNB = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fg_ChoMuonNgoai = new VSCM.Base.Controls.ucFlexGrid();
            this.tab_Nhap = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.fg_MuonNB = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.fg_MuonNgoai = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.fg_Thue = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fg_QLy)).BeginInit();
            this.tab_Xuat.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuonNB)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuonNgoai)).BeginInit();
            this.tab_Nhap.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonNB)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonNgoai)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_Thue)).BeginInit();
            this.SuspendLayout();
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(14, 11);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(105, 27);
            this.btnTaiDuLieu.TabIndex = 639;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // fg_QLy
            // 
            this.fg_QLy.AllowFiltering = true;
            this.fg_QLy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_QLy.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_QLy.ColumnInfo = resources.GetString("fg_QLy.ColumnInfo");
            this.fg_QLy.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_QLy.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_QLy.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_QLy.Location = new System.Drawing.Point(2, 47);
            this.fg_QLy.Name = "fg_QLy";
            this.fg_QLy.Rows.Count = 1;
            this.fg_QLy.Rows.DefaultSize = 20;
            this.fg_QLy.Rows.MinSize = 18;
            this.fg_QLy.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_QLy.Size = new System.Drawing.Size(1325, 645);
            this.fg_QLy.StyleInfo = resources.GetString("fg_QLy.StyleInfo");
            this.fg_QLy.TabIndex = 680;
            this.fg_QLy.Visible = false;
            // 
            // tab_Xuat
            // 
            this.tab_Xuat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tab_Xuat.Controls.Add(this.tabPage1);
            this.tab_Xuat.Controls.Add(this.tabPage2);
            this.tab_Xuat.Location = new System.Drawing.Point(2, 78);
            this.tab_Xuat.Name = "tab_Xuat";
            this.tab_Xuat.SelectedIndex = 0;
            this.tab_Xuat.Size = new System.Drawing.Size(1325, 604);
            this.tab_Xuat.TabIndex = 681;
            this.tab_Xuat.Visible = false;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_ChoMuonNB);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1317, 606);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1. Cho mượn nội bộ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fg_ChoMuonNB
            // 
            this.fg_ChoMuonNB.AllowFiltering = true;
            this.fg_ChoMuonNB.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChoMuonNB.ColumnInfo = resources.GetString("fg_ChoMuonNB.ColumnInfo");
            this.fg_ChoMuonNB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChoMuonNB.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChoMuonNB.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChoMuonNB.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChoMuonNB.Location = new System.Drawing.Point(3, 3);
            this.fg_ChoMuonNB.Name = "fg_ChoMuonNB";
            this.fg_ChoMuonNB.Rows.Count = 1;
            this.fg_ChoMuonNB.Rows.DefaultSize = 20;
            this.fg_ChoMuonNB.Rows.MinSize = 18;
            this.fg_ChoMuonNB.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChoMuonNB.Size = new System.Drawing.Size(1311, 600);
            this.fg_ChoMuonNB.StyleInfo = resources.GetString("fg_ChoMuonNB.StyleInfo");
            this.fg_ChoMuonNB.TabIndex = 681;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fg_ChoMuonNgoai);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1317, 575);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. Cho đơn vị ngoài mượn";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fg_ChoMuonNgoai
            // 
            this.fg_ChoMuonNgoai.AllowFiltering = true;
            this.fg_ChoMuonNgoai.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChoMuonNgoai.ColumnInfo = resources.GetString("fg_ChoMuonNgoai.ColumnInfo");
            this.fg_ChoMuonNgoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChoMuonNgoai.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChoMuonNgoai.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChoMuonNgoai.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChoMuonNgoai.Location = new System.Drawing.Point(3, 3);
            this.fg_ChoMuonNgoai.Name = "fg_ChoMuonNgoai";
            this.fg_ChoMuonNgoai.Rows.Count = 1;
            this.fg_ChoMuonNgoai.Rows.DefaultSize = 20;
            this.fg_ChoMuonNgoai.Rows.MinSize = 18;
            this.fg_ChoMuonNgoai.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChoMuonNgoai.Size = new System.Drawing.Size(1311, 569);
            this.fg_ChoMuonNgoai.StyleInfo = resources.GetString("fg_ChoMuonNgoai.StyleInfo");
            this.fg_ChoMuonNgoai.TabIndex = 681;
            // 
            // tab_Nhap
            // 
            this.tab_Nhap.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tab_Nhap.Controls.Add(this.tabPage3);
            this.tab_Nhap.Controls.Add(this.tabPage4);
            this.tab_Nhap.Controls.Add(this.tabPage5);
            this.tab_Nhap.Location = new System.Drawing.Point(12, 63);
            this.tab_Nhap.Name = "tab_Nhap";
            this.tab_Nhap.SelectedIndex = 0;
            this.tab_Nhap.Size = new System.Drawing.Size(1304, 629);
            this.tab_Nhap.TabIndex = 682;
            this.tab_Nhap.Visible = false;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.fg_MuonNB);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1296, 600);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "1. Mượn nội bộ TNG";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // fg_MuonNB
            // 
            this.fg_MuonNB.AllowFiltering = true;
            this.fg_MuonNB.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_MuonNB.ColumnInfo = resources.GetString("fg_MuonNB.ColumnInfo");
            this.fg_MuonNB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_MuonNB.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_MuonNB.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_MuonNB.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_MuonNB.Location = new System.Drawing.Point(3, 3);
            this.fg_MuonNB.Name = "fg_MuonNB";
            this.fg_MuonNB.Rows.Count = 1;
            this.fg_MuonNB.Rows.DefaultSize = 20;
            this.fg_MuonNB.Rows.MinSize = 18;
            this.fg_MuonNB.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_MuonNB.Size = new System.Drawing.Size(1290, 594);
            this.fg_MuonNB.StyleInfo = resources.GetString("fg_MuonNB.StyleInfo");
            this.fg_MuonNB.TabIndex = 682;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.fg_MuonNgoai);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1100, 586);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "2. Mượn đơn vị ngoài";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // fg_MuonNgoai
            // 
            this.fg_MuonNgoai.AllowFiltering = true;
            this.fg_MuonNgoai.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_MuonNgoai.ColumnInfo = resources.GetString("fg_MuonNgoai.ColumnInfo");
            this.fg_MuonNgoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_MuonNgoai.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_MuonNgoai.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_MuonNgoai.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_MuonNgoai.Location = new System.Drawing.Point(3, 3);
            this.fg_MuonNgoai.Name = "fg_MuonNgoai";
            this.fg_MuonNgoai.Rows.Count = 1;
            this.fg_MuonNgoai.Rows.DefaultSize = 20;
            this.fg_MuonNgoai.Rows.MinSize = 18;
            this.fg_MuonNgoai.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_MuonNgoai.Size = new System.Drawing.Size(1094, 580);
            this.fg_MuonNgoai.StyleInfo = resources.GetString("fg_MuonNgoai.StyleInfo");
            this.fg_MuonNgoai.TabIndex = 682;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.fg_Thue);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1100, 586);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "3. Thuê đơn vị ngoài";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // fg_Thue
            // 
            this.fg_Thue.AllowFiltering = true;
            this.fg_Thue.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_Thue.ColumnInfo = resources.GetString("fg_Thue.ColumnInfo");
            this.fg_Thue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_Thue.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_Thue.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_Thue.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_Thue.Location = new System.Drawing.Point(3, 3);
            this.fg_Thue.Name = "fg_Thue";
            this.fg_Thue.Rows.Count = 1;
            this.fg_Thue.Rows.DefaultSize = 20;
            this.fg_Thue.Rows.MinSize = 18;
            this.fg_Thue.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_Thue.Size = new System.Drawing.Size(1094, 580);
            this.fg_Thue.StyleInfo = resources.GetString("fg_Thue.StyleInfo");
            this.fg_Thue.TabIndex = 682;
            // 
            // frmBaoCao_SoLuongThietBiTheoNhom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1328, 690);
            this.Controls.Add(this.tab_Nhap);
            this.Controls.Add(this.tab_Xuat);
            this.Controls.Add(this.fg_QLy);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Name = "frmBaoCao_SoLuongThietBiTheoNhom";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmBaoCao_SoLuongThietBiTheoNhom_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_QLy)).EndInit();
            this.tab_Xuat.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuonNB)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChoMuonNgoai)).EndInit();
            this.tab_Nhap.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonNB)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_MuonNgoai)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_Thue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg_QLy;
        private System.Windows.Forms.TabControl tab_Xuat;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_ChoMuonNB;
        private System.Windows.Forms.TabControl tab_Nhap;
        private System.Windows.Forms.TabPage tabPage3;
        private VSCM.Base.Controls.ucFlexGrid fg_MuonNB;
        private System.Windows.Forms.TabPage tabPage4;
        private VSCM.Base.Controls.ucFlexGrid fg_MuonNgoai;
        private System.Windows.Forms.TabPage tabPage5;
        private VSCM.Base.Controls.ucFlexGrid fg_Thue;
        private VSCM.Base.Controls.ucFlexGrid fg_ChoMuonNgoai;
    }
}