namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    partial class frmCapPhuTung_ChotSoBoSung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCapPhuTung_ChotSoBoSung));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fgCapPhat = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnTaoPhieuXuat = new VSCM.Base.Controls.ucButton();
            this.fg_PhuTung = new VSCM.Base.Controls.ucFlexGrid();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgCapPhat)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(2, 38);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1339, 600);
            this.tabControl1.TabIndex = 720;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fgCapPhat);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1331, 571);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "1. Cấp phát nhanh";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fgCapPhat
            // 
            this.fgCapPhat.AllowFiltering = true;
            this.fgCapPhat.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgCapPhat.ColumnInfo = resources.GetString("fgCapPhat.ColumnInfo");
            this.fgCapPhat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgCapPhat.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgCapPhat.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgCapPhat.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgCapPhat.Location = new System.Drawing.Point(3, 3);
            this.fgCapPhat.Name = "fgCapPhat";
            this.fgCapPhat.Rows.Count = 1;
            this.fgCapPhat.Rows.DefaultSize = 20;
            this.fgCapPhat.Rows.MinSize = 18;
            this.fgCapPhat.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fgCapPhat.Size = new System.Drawing.Size(1325, 565);
            this.fgCapPhat.StyleInfo = resources.GetString("fgCapPhat.StyleInfo");
            this.fgCapPhat.TabIndex = 723;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.fg_PhuTung);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1331, 571);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "2. Cấp phụ tùng";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnTaoPhieuXuat
            // 
            this.btnTaoPhieuXuat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoPhieuXuat.Appearance.Options.UseFont = true;
            this.btnTaoPhieuXuat.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoPhieuXuat.Image")));
            this.btnTaoPhieuXuat.Location = new System.Drawing.Point(6, 6);
            this.btnTaoPhieuXuat.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaoPhieuXuat.Name = "btnTaoPhieuXuat";
            this.btnTaoPhieuXuat.Size = new System.Drawing.Size(204, 25);
            this.btnTaoPhieuXuat.TabIndex = 729;
            this.btnTaoPhieuXuat.Text = "&Tạo phiếu xuất bổ sung";
            this.btnTaoPhieuXuat.Click += new System.EventHandler(this.btnTaoPhieuXuat_Click);
            // 
            // fg_PhuTung
            // 
            this.fg_PhuTung.AllowFiltering = true;
            this.fg_PhuTung.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_PhuTung.ColumnInfo = resources.GetString("fg_PhuTung.ColumnInfo");
            this.fg_PhuTung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_PhuTung.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_PhuTung.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_PhuTung.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_PhuTung.Location = new System.Drawing.Point(3, 3);
            this.fg_PhuTung.Name = "fg_PhuTung";
            this.fg_PhuTung.Rows.Count = 1;
            this.fg_PhuTung.Rows.DefaultSize = 20;
            this.fg_PhuTung.Rows.MinSize = 18;
            this.fg_PhuTung.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_PhuTung.Size = new System.Drawing.Size(1325, 565);
            this.fg_PhuTung.StyleInfo = resources.GetString("fg_PhuTung.StyleInfo");
            this.fg_PhuTung.TabIndex = 721;
            // 
            // frmCapPhuTung_ChotSoBoSung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 639);
            this.Controls.Add(this.btnTaoPhieuXuat);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmCapPhuTung_ChotSoBoSung";
            this.Text = "Chốt sổ bổ sung";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmCapPhuTung_ChotSoBoSung_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgCapPhat)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_PhuTung)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fgCapPhat;
        private System.Windows.Forms.TabPage tabPage3;
        private VSCM.Base.Controls.ucButton btnTaoPhieuXuat;
        private VSCM.Base.Controls.ucFlexGrid fg_PhuTung;

    }
}