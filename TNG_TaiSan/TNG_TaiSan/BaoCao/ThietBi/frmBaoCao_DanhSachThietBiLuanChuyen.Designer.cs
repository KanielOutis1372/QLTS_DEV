namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_DanhSachThietBiLuanChuyen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_DanhSachThietBiLuanChuyen));
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.tabDaMuon = new DevExpress.XtraTab.XtraTabPage();
            this.fgDaMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.tabChoMuon = new DevExpress.XtraTab.XtraTabPage();
            this.fgChoMuon = new VSCM.Base.Controls.ucFlexGrid();
            this.tabXuat = new DevExpress.XtraTab.XtraTabPage();
            this.fg_Xuat = new VSCM.Base.Controls.ucFlexGrid();
            this.tabNhan = new DevExpress.XtraTab.XtraTabPage();
            this.fg_nhan = new VSCM.Base.Controls.ucFlexGrid();
            this.tabDaMuon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgDaMuon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.tabChoMuon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgChoMuon)).BeginInit();
            this.tabXuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_Xuat)).BeginInit();
            this.tabNhan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhan)).BeginInit();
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
            this.btnTaiDuLieu.Size = new System.Drawing.Size(105, 25);
            this.btnTaiDuLieu.TabIndex = 643;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // tabDaMuon
            // 
            this.tabDaMuon.Controls.Add(this.fgDaMuon);
            this.tabDaMuon.Name = "tabDaMuon";
            this.tabDaMuon.Size = new System.Drawing.Size(1193, 547);
            this.tabDaMuon.Text = "2. Đã mượn";
            // 
            // fgDaMuon
            // 
            this.fgDaMuon.AllowEditing = false;
            this.fgDaMuon.AllowFiltering = true;
            this.fgDaMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgDaMuon.ColumnInfo = resources.GetString("fgDaMuon.ColumnInfo");
            this.fgDaMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgDaMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgDaMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgDaMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgDaMuon.Location = new System.Drawing.Point(0, 0);
            this.fgDaMuon.Margin = new System.Windows.Forms.Padding(4);
            this.fgDaMuon.Name = "fgDaMuon";
            this.fgDaMuon.Rows.Count = 1;
            this.fgDaMuon.Rows.DefaultSize = 20;
            this.fgDaMuon.Rows.MinSize = 18;
            this.fgDaMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgDaMuon.Size = new System.Drawing.Size(1193, 547);
            this.fgDaMuon.StyleInfo = resources.GetString("fgDaMuon.StyleInfo");
            this.fgDaMuon.TabIndex = 645;
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 49);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.tabChoMuon;
            this.xtraTabControl1.Size = new System.Drawing.Size(1199, 579);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabChoMuon,
            this.tabDaMuon,
            this.tabXuat,
            this.tabNhan});
            this.xtraTabControl1.Click += new System.EventHandler(this.xtraTabControl1_Click);
            // 
            // tabChoMuon
            // 
            this.tabChoMuon.Controls.Add(this.fgChoMuon);
            this.tabChoMuon.Name = "tabChoMuon";
            this.tabChoMuon.Size = new System.Drawing.Size(1193, 547);
            this.tabChoMuon.Text = "1. Cho mượn";
            // 
            // fgChoMuon
            // 
            this.fgChoMuon.AllowEditing = false;
            this.fgChoMuon.AllowFiltering = true;
            this.fgChoMuon.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgChoMuon.ColumnInfo = resources.GetString("fgChoMuon.ColumnInfo");
            this.fgChoMuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgChoMuon.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgChoMuon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgChoMuon.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgChoMuon.Location = new System.Drawing.Point(0, 0);
            this.fgChoMuon.Margin = new System.Windows.Forms.Padding(4);
            this.fgChoMuon.Name = "fgChoMuon";
            this.fgChoMuon.Rows.Count = 1;
            this.fgChoMuon.Rows.DefaultSize = 20;
            this.fgChoMuon.Rows.MinSize = 18;
            this.fgChoMuon.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgChoMuon.Size = new System.Drawing.Size(1193, 547);
            this.fgChoMuon.StyleInfo = resources.GetString("fgChoMuon.StyleInfo");
            this.fgChoMuon.TabIndex = 644;
            // 
            // tabXuat
            // 
            this.tabXuat.Controls.Add(this.fg_Xuat);
            this.tabXuat.Name = "tabXuat";
            this.tabXuat.Size = new System.Drawing.Size(1193, 547);
            this.tabXuat.Text = "3. Xuất điều chuyển";
            // 
            // fg_Xuat
            // 
            this.fg_Xuat.AllowEditing = false;
            this.fg_Xuat.AllowFiltering = true;
            this.fg_Xuat.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_Xuat.ColumnInfo = resources.GetString("fg_Xuat.ColumnInfo");
            this.fg_Xuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_Xuat.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_Xuat.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_Xuat.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_Xuat.Location = new System.Drawing.Point(0, 0);
            this.fg_Xuat.Margin = new System.Windows.Forms.Padding(4);
            this.fg_Xuat.Name = "fg_Xuat";
            this.fg_Xuat.Rows.Count = 1;
            this.fg_Xuat.Rows.DefaultSize = 20;
            this.fg_Xuat.Rows.MinSize = 18;
            this.fg_Xuat.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_Xuat.Size = new System.Drawing.Size(1193, 547);
            this.fg_Xuat.StyleInfo = resources.GetString("fg_Xuat.StyleInfo");
            this.fg_Xuat.TabIndex = 646;
            // 
            // tabNhan
            // 
            this.tabNhan.Controls.Add(this.fg_nhan);
            this.tabNhan.Name = "tabNhan";
            this.tabNhan.Size = new System.Drawing.Size(1193, 547);
            this.tabNhan.Text = "4. nhận điều chuyển";
            // 
            // fg_nhan
            // 
            this.fg_nhan.AllowEditing = false;
            this.fg_nhan.AllowFiltering = true;
            this.fg_nhan.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_nhan.ColumnInfo = resources.GetString("fg_nhan.ColumnInfo");
            this.fg_nhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_nhan.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_nhan.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_nhan.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_nhan.Location = new System.Drawing.Point(0, 0);
            this.fg_nhan.Margin = new System.Windows.Forms.Padding(4);
            this.fg_nhan.Name = "fg_nhan";
            this.fg_nhan.Rows.Count = 1;
            this.fg_nhan.Rows.DefaultSize = 20;
            this.fg_nhan.Rows.MinSize = 18;
            this.fg_nhan.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_nhan.Size = new System.Drawing.Size(1193, 547);
            this.fg_nhan.StyleInfo = resources.GetString("fg_nhan.StyleInfo");
            this.fg_nhan.TabIndex = 647;
            // 
            // frmBaoCao_DanhSachThietBiLuanChuyen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 628);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "frmBaoCao_DanhSachThietBiLuanChuyen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thiết bị luân chuyển - Chi nhánh ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmBaoCao_DanhSachThietBiLuanChuyen_Load);
            this.tabDaMuon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgDaMuon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.tabChoMuon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgChoMuon)).EndInit();
            this.tabXuat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_Xuat)).EndInit();
            this.tabNhan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_nhan)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private DevExpress.XtraTab.XtraTabPage tabDaMuon;
        private VSCM.Base.Controls.ucFlexGrid fgDaMuon;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage tabChoMuon;
        private VSCM.Base.Controls.ucFlexGrid fgChoMuon;
        private DevExpress.XtraTab.XtraTabPage tabXuat;
        private VSCM.Base.Controls.ucFlexGrid fg_Xuat;
        private DevExpress.XtraTab.XtraTabPage tabNhan;
        private VSCM.Base.Controls.ucFlexGrid fg_nhan;
    }
}