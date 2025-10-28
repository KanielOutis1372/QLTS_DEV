namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBCKetQua_DieuChuyen_CDChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBCKetQua_DieuChuyen_CDChiTiet));
            this.fg_DanhSach = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_ChiTiet = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fg_totrinh = new VSCM.Base.Controls.ucFlexGrid();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.fgTheTaiSan = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_totrinh)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgTheTaiSan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fg_DanhSach
            // 
            this.fg_DanhSach.AllowEditing = false;
            this.fg_DanhSach.AllowFiltering = true;
            this.fg_DanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_DanhSach.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DanhSach.ColumnInfo = resources.GetString("fg_DanhSach.ColumnInfo");
            this.fg_DanhSach.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DanhSach.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DanhSach.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DanhSach.Location = new System.Drawing.Point(1, 40);
            this.fg_DanhSach.Margin = new System.Windows.Forms.Padding(4);
            this.fg_DanhSach.Name = "fg_DanhSach";
            this.fg_DanhSach.Rows.Count = 1;
            this.fg_DanhSach.Rows.DefaultSize = 20;
            this.fg_DanhSach.Rows.MinSize = 18;
            this.fg_DanhSach.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DanhSach.Size = new System.Drawing.Size(1185, 207);
            this.fg_DanhSach.StyleInfo = resources.GetString("fg_DanhSach.StyleInfo");
            this.fg_DanhSach.TabIndex = 378;
            this.fg_DanhSach.Click += new System.EventHandler(this.fg_DanhSach_Click);
            // 
            // fg_ChiTiet
            // 
            this.fg_ChiTiet.AllowEditing = false;
            this.fg_ChiTiet.AllowFiltering = true;
            this.fg_ChiTiet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTiet.ColumnInfo = resources.GetString("fg_ChiTiet.ColumnInfo");
            this.fg_ChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChiTiet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTiet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTiet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTiet.Location = new System.Drawing.Point(4, 4);
            this.fg_ChiTiet.Margin = new System.Windows.Forms.Padding(4);
            this.fg_ChiTiet.Name = "fg_ChiTiet";
            this.fg_ChiTiet.Rows.Count = 1;
            this.fg_ChiTiet.Rows.DefaultSize = 20;
            this.fg_ChiTiet.Rows.MinSize = 18;
            this.fg_ChiTiet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTiet.Size = new System.Drawing.Size(1174, 333);
            this.fg_ChiTiet.StyleInfo = resources.GetString("fg_ChiTiet.StyleInfo");
            this.fg_ChiTiet.TabIndex = 403;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_ChiTiet);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(1182, 341);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1.Chi tiết phiếu xuất";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fg_totrinh
            // 
            this.fg_totrinh.AllowEditing = false;
            this.fg_totrinh.AllowFiltering = true;
            this.fg_totrinh.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_totrinh.ColumnInfo = resources.GetString("fg_totrinh.ColumnInfo");
            this.fg_totrinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_totrinh.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_totrinh.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_totrinh.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_totrinh.Location = new System.Drawing.Point(4, 4);
            this.fg_totrinh.Margin = new System.Windows.Forms.Padding(4);
            this.fg_totrinh.Name = "fg_totrinh";
            this.fg_totrinh.Rows.Count = 1;
            this.fg_totrinh.Rows.DefaultSize = 20;
            this.fg_totrinh.Rows.MinSize = 18;
            this.fg_totrinh.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_totrinh.Size = new System.Drawing.Size(1267, 165);
            this.fg_totrinh.StyleInfo = resources.GetString("fg_totrinh.StyleInfo");
            this.fg_totrinh.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 14);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1190, 370);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fg_totrinh);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(1275, 173);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. Tờ trình kèm theo";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.fgTheTaiSan);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage3.Size = new System.Drawing.Size(1275, 173);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "3.Danh sách tài sản";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // fgTheTaiSan
            // 
            this.fgTheTaiSan.AllowEditing = false;
            this.fgTheTaiSan.AllowFiltering = true;
            this.fgTheTaiSan.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgTheTaiSan.ColumnInfo = resources.GetString("fgTheTaiSan.ColumnInfo");
            this.fgTheTaiSan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgTheTaiSan.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgTheTaiSan.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgTheTaiSan.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgTheTaiSan.Location = new System.Drawing.Point(4, 4);
            this.fgTheTaiSan.Margin = new System.Windows.Forms.Padding(4);
            this.fgTheTaiSan.Name = "fgTheTaiSan";
            this.fgTheTaiSan.Rows.Count = 1;
            this.fgTheTaiSan.Rows.DefaultSize = 20;
            this.fgTheTaiSan.Rows.MinSize = 18;
            this.fgTheTaiSan.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgTheTaiSan.Size = new System.Drawing.Size(1267, 165);
            this.fgTheTaiSan.StyleInfo = resources.GetString("fgTheTaiSan.StyleInfo");
            this.fgTheTaiSan.TabIndex = 643;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(4, 4);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(120, 28);
            this.btnTaiDuLieu.TabIndex = 648;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(0, 0);
            this.splitContainerControl1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.btnTaiDuLieu);
            this.splitContainerControl1.Panel1.Controls.Add(this.fg_DanhSach);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1190, 649);
            this.splitContainerControl1.SplitterPosition = 260;
            this.splitContainerControl1.TabIndex = 380;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // frmBCKetQua_DieuChuyen_CDChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1190, 649);
            this.Controls.Add(this.splitContainerControl1);
            this.Name = "frmBCKetQua_DieuChuyen_CDChiTiet";
            this.Text = "Thực hiện theo kế hoạch giảm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmBCKetQua_DieuChuyen_CDChiTiet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTiet)).EndInit();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_totrinh)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgTheTaiSan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg_DanhSach;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTiet;
        private System.Windows.Forms.TabPage tabPage1;
        private VSCM.Base.Controls.ucFlexGrid fg_totrinh;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private VSCM.Base.Controls.ucFlexGrid fgTheTaiSan;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
    }
}