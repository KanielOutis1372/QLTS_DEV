namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    partial class frmBC_SoLuongNEW_ChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_SoLuongNEW_ChiTiet));
            this.fg_CT = new VSCM.Base.Controls.ucFlexGrid();
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.tabChiTiet = new System.Windows.Forms.TabPage();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.tab = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.tabChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.tab.SuspendLayout();
            this.SuspendLayout();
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
            this.fg_CT.Size = new System.Drawing.Size(920, 547);
            this.fg_CT.StyleInfo = resources.GetString("fg_CT.StyleInfo");
            this.fg_CT.TabIndex = 645;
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
            // tabChiTiet
            // 
            this.tabChiTiet.Controls.Add(this.fg_CT);
            this.tabChiTiet.Location = new System.Drawing.Point(4, 25);
            this.tabChiTiet.Name = "tabChiTiet";
            this.tabChiTiet.Padding = new System.Windows.Forms.Padding(3);
            this.tabChiTiet.Size = new System.Drawing.Size(926, 553);
            this.tabChiTiet.TabIndex = 0;
            this.tabChiTiet.Text = "1. Chi tiết";
            this.tabChiTiet.UseVisualStyleBackColor = true;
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
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(13, 13);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(105, 25);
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
            this.tab.Location = new System.Drawing.Point(29, 60);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(934, 582);
            this.tab.TabIndex = 646;
            // 
            // frmBC_SoLuongNEW_ChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1244, 646);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBC_SoLuongNEW_ChiTiet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết báo cáo số lượng thẻ tài sản ";
            this.Load += new System.EventHandler(this.frmBC_SoLuongNEW_ChiTiet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_CT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.tabChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.tab.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg_CT;
        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.TabPage tabChiTiet;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private System.Windows.Forms.TabControl tab;
    }
}