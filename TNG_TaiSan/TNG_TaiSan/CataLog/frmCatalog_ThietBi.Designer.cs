namespace TNG_TaiSan.CataLog
{
    partial class frmCatalog_ThietBi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCatalog_ThietBi));
            this.fgCatalog = new VSCM.Base.Controls.ucFlexGrid();
            this.cmdHuy_Catalog = new System.Windows.Forms.Button();
            this.cmdCapNhat_Catalog = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmdDelete_File = new System.Windows.Forms.Button();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.cmdUpload_File = new System.Windows.Forms.Button();
            this.cmdGhi_Catalog = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.fgCatalog)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fgCatalog
            // 
            this.fgCatalog.AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None;
            this.fgCatalog.AllowEditing = false;
            this.fgCatalog.AllowFiltering = true;
            this.fgCatalog.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None;
            this.fgCatalog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fgCatalog.BackColor = System.Drawing.Color.White;
            this.fgCatalog.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgCatalog.ColumnInfo = resources.GetString("fgCatalog.ColumnInfo");
            this.fgCatalog.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgCatalog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fgCatalog.KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.None;
            this.fgCatalog.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgCatalog.Location = new System.Drawing.Point(6, 20);
            this.fgCatalog.Name = "fgCatalog";
            this.fgCatalog.Rows.Count = 1;
            this.fgCatalog.Rows.DefaultSize = 18;
            this.fgCatalog.Rows.MinSize = 21;
            this.fgCatalog.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgCatalog.Size = new System.Drawing.Size(230, 594);
            this.fgCatalog.StyleInfo = resources.GetString("fgCatalog.StyleInfo");
            this.fgCatalog.TabIndex = 44;
            this.fgCatalog.Tree.Column = 3;
            this.fgCatalog.AfterRowColChange += new C1.Win.C1FlexGrid.RangeEventHandler(this.fgCatalog_AfterRowColChange);
            this.fgCatalog.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fgCatalog_AfterEdit);
             
            this.fgCatalog.KeyUp += new System.Windows.Forms.KeyEventHandler(this.fgCatalog_KeyUp);
            // 
            // cmdHuy_Catalog
            // 
            this.cmdHuy_Catalog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdHuy_Catalog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdHuy_Catalog.ForeColor = System.Drawing.Color.Black;
            this.cmdHuy_Catalog.Image = ((System.Drawing.Image)(resources.GetObject("cmdHuy_Catalog.Image")));
            this.cmdHuy_Catalog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdHuy_Catalog.Location = new System.Drawing.Point(110, 620);
            this.cmdHuy_Catalog.Name = "cmdHuy_Catalog";
            this.cmdHuy_Catalog.Size = new System.Drawing.Size(100, 26);
            this.cmdHuy_Catalog.TabIndex = 519;
            this.cmdHuy_Catalog.Text = "   &Hủy";
            this.cmdHuy_Catalog.UseVisualStyleBackColor = true;
            this.cmdHuy_Catalog.Visible = false;
            this.cmdHuy_Catalog.Click += new System.EventHandler(this.cmdHuy_Catalog_Click);
            // 
            // cmdCapNhat_Catalog
            // 
            this.cmdCapNhat_Catalog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdCapNhat_Catalog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCapNhat_Catalog.ForeColor = System.Drawing.Color.Black;
            this.cmdCapNhat_Catalog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdCapNhat_Catalog.Location = new System.Drawing.Point(4, 619);
            this.cmdCapNhat_Catalog.Name = "cmdCapNhat_Catalog";
            this.cmdCapNhat_Catalog.Size = new System.Drawing.Size(100, 26);
            this.cmdCapNhat_Catalog.TabIndex = 518;
            this.cmdCapNhat_Catalog.Text = "    &Cập nhật";
            this.cmdCapNhat_Catalog.UseVisualStyleBackColor = true;
            this.cmdCapNhat_Catalog.Click += new System.EventHandler(this.cmdCapNhat_Catalog_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.cmdDelete_File);
            this.groupBox2.Controls.Add(this.webBrowser1);
            this.groupBox2.Controls.Add(this.cmdUpload_File);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(252, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(928, 654);
            this.groupBox2.TabIndex = 570;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Nội dung";
            // 
            // cmdDelete_File
            // 
            this.cmdDelete_File.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdDelete_File.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdDelete_File.ForeColor = System.Drawing.Color.Black;
            this.cmdDelete_File.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdDelete_File.Location = new System.Drawing.Point(112, 620);
            this.cmdDelete_File.Name = "cmdDelete_File";
            this.cmdDelete_File.Size = new System.Drawing.Size(100, 26);
            this.cmdDelete_File.TabIndex = 520;
            this.cmdDelete_File.Text = "    &Xóa file";
            this.cmdDelete_File.UseVisualStyleBackColor = true;
            this.cmdDelete_File.Click += new System.EventHandler(this.cmdDelete_File_Click);
            // 
            // webBrowser1
            // 
            this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser1.Location = new System.Drawing.Point(5, 17);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(917, 597);
            this.webBrowser1.TabIndex = 0;
            // 
            // cmdUpload_File
            // 
            this.cmdUpload_File.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdUpload_File.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdUpload_File.ForeColor = System.Drawing.Color.Black;
            this.cmdUpload_File.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdUpload_File.Location = new System.Drawing.Point(6, 620);
            this.cmdUpload_File.Name = "cmdUpload_File";
            this.cmdUpload_File.Size = new System.Drawing.Size(100, 26);
            this.cmdUpload_File.TabIndex = 519;
            this.cmdUpload_File.Text = "    &Tải file";
            this.cmdUpload_File.UseVisualStyleBackColor = true;
            this.cmdUpload_File.Click += new System.EventHandler(this.cmdUpload_File_Click);
            // 
            // cmdGhi_Catalog
            // 
            this.cmdGhi_Catalog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdGhi_Catalog.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGhi_Catalog.ForeColor = System.Drawing.Color.Black;
            this.cmdGhi_Catalog.Image = ((System.Drawing.Image)(resources.GetObject("cmdGhi_Catalog.Image")));
            this.cmdGhi_Catalog.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdGhi_Catalog.Location = new System.Drawing.Point(4, 620);
            this.cmdGhi_Catalog.Name = "cmdGhi_Catalog";
            this.cmdGhi_Catalog.Size = new System.Drawing.Size(100, 26);
            this.cmdGhi_Catalog.TabIndex = 517;
            this.cmdGhi_Catalog.Text = "    &Lưu lại";
            this.cmdGhi_Catalog.UseVisualStyleBackColor = true;
            this.cmdGhi_Catalog.Visible = false;
            this.cmdGhi_Catalog.Click += new System.EventHandler(this.cmdGhi_Catalog_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Controls.Add(this.fgCatalog);
            this.groupBox1.Controls.Add(this.cmdHuy_Catalog);
            this.groupBox1.Controls.Add(this.cmdCapNhat_Catalog);
            this.groupBox1.Controls.Add(this.cmdGhi_Catalog);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(242, 654);
            this.groupBox1.TabIndex = 569;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách Catalogue";
            // 
            // frmCatalog_ThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 662);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmCatalog_ThietBi";
            this.Text = "frmCatalog";
            this.Load += new System.EventHandler(this.frmCatalog_KeCuGa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fgCatalog)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal VSCM.Base.Controls.ucFlexGrid fgCatalog;
        private System.Windows.Forms.Button cmdHuy_Catalog;
        private System.Windows.Forms.Button cmdCapNhat_Catalog;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button cmdDelete_File;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.Button cmdUpload_File;
        private System.Windows.Forms.Button cmdGhi_Catalog;
        private System.Windows.Forms.GroupBox groupBox1;

    }
}