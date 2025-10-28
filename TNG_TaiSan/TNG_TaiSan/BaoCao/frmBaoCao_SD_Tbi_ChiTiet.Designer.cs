namespace TNG_TaiSan.BaoCao
{
    partial class frmBaoCao_SD_Tbi_ChiTiet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_SD_Tbi_ChiTiet));
            this.cmdRefresh = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fg_hienco = new VSCM.Base.Controls.ucFlexGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fg_dangSD = new VSCM.Base.Controls.ucFlexGrid();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_hienco)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fg_dangSD)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdRefresh
            // 
            this.cmdRefresh.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdRefresh.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.cmdRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdRefresh.Location = new System.Drawing.Point(9, 6);
            this.cmdRefresh.Name = "cmdRefresh";
            this.cmdRefresh.Size = new System.Drawing.Size(90, 28);
            this.cmdRefresh.TabIndex = 371;
            this.cmdRefresh.Text = "    &Refresh";
            this.cmdRefresh.UseVisualStyleBackColor = true;
            this.cmdRefresh.Click += new System.EventHandler(this.cmdRefresh_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(4, 45);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1143, 538);
            this.tabControl1.TabIndex = 372;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fg_hienco);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1135, 509);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "1. Máy hiện có";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fg_hienco
            // 
            this.fg_hienco.AllowFiltering = true;
            this.fg_hienco.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_hienco.ColumnInfo = resources.GetString("fg_hienco.ColumnInfo");
            this.fg_hienco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_hienco.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_hienco.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_hienco.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_hienco.Location = new System.Drawing.Point(3, 3);
            this.fg_hienco.Name = "fg_hienco";
            this.fg_hienco.Rows.Count = 1;
            this.fg_hienco.Rows.DefaultSize = 20;
            this.fg_hienco.Rows.MinSize = 18;
            this.fg_hienco.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_hienco.Size = new System.Drawing.Size(1129, 503);
            this.fg_hienco.StyleInfo = resources.GetString("fg_hienco.StyleInfo");
            this.fg_hienco.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fg_dangSD);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1135, 509);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "2. Máy đang sử dụng";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fg_dangSD
            // 
            this.fg_dangSD.AllowFiltering = true;
            this.fg_dangSD.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_dangSD.ColumnInfo = resources.GetString("fg_dangSD.ColumnInfo");
            this.fg_dangSD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_dangSD.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_dangSD.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_dangSD.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_dangSD.Location = new System.Drawing.Point(3, 3);
            this.fg_dangSD.Name = "fg_dangSD";
            this.fg_dangSD.Rows.Count = 1;
            this.fg_dangSD.Rows.DefaultSize = 20;
            this.fg_dangSD.Rows.MinSize = 18;
            this.fg_dangSD.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_dangSD.Size = new System.Drawing.Size(1129, 503);
            this.fg_dangSD.StyleInfo = resources.GetString("fg_dangSD.StyleInfo");
            this.fg_dangSD.TabIndex = 1;
            // 
            // frmBaoCao_SD_Tbi_ChiTiet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 587);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.cmdRefresh);
            this.Name = "frmBaoCao_SD_Tbi_ChiTiet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết báo cáo sử dụng";
            this.Load += new System.EventHandler(this.frmBaoCao_SD_Tbi_ChiTiet_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_hienco)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fg_dangSD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdRefresh;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private VSCM.Base.Controls.ucFlexGrid fg_hienco;
        private System.Windows.Forms.TabPage tabPage2;
        private VSCM.Base.Controls.ucFlexGrid fg_dangSD;
    }
}