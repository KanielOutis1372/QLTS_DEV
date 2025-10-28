namespace TNG_TaiSan.BaoCao
{
    partial class frmBaoCao_TyLeCongNhan_SuDungTB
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_TyLeCongNhan_SuDungTB));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbChiNhanh = new C1.Win.C1List.C1Combo();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpNgay = new C1.Win.C1Input.C1DateEdit();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.fgBC = new VSCM.Base.Controls.ucFlexGrid();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.fgThongKe = new VSCM.Base.Controls.ucFlexGrid();
            this.cmdRefresh = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbChiNhanh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpNgay)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgBC)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fgThongKe)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.cmdRefresh);
            this.groupBox1.Controls.Add(this.cmbChiNhanh);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpNgay);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1080, 52);
            this.groupBox1.TabIndex = 580;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chọn thông tin";
            // 
            // cmbChiNhanh
            // 
            this.cmbChiNhanh.AddItemSeparator = ';';
            this.cmbChiNhanh.AutoSize = false;
            this.cmbChiNhanh.Caption = "";
            this.cmbChiNhanh.CaptionHeight = 17;
            this.cmbChiNhanh.CaptionVisible = false;
            this.cmbChiNhanh.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cmbChiNhanh.ColumnCaptionHeight = 17;
            this.cmbChiNhanh.ColumnFooterHeight = 17;
            this.cmbChiNhanh.ColumnHeaders = false;
            this.cmbChiNhanh.ColumnWidth = 100;
            this.cmbChiNhanh.ComboStyle = C1.Win.C1List.ComboStyleEnum.DropdownList;
            this.cmbChiNhanh.ContentHeight = 15;
            this.cmbChiNhanh.DataMode = C1.Win.C1List.DataModeEnum.AddItem;
            this.cmbChiNhanh.DeadAreaBackColor = System.Drawing.Color.Empty;
            this.cmbChiNhanh.DefColWidth = 30;
            this.cmbChiNhanh.DisplayMember = "Ten";
            this.cmbChiNhanh.EditorBackColor = System.Drawing.Color.White;
            this.cmbChiNhanh.EditorFont = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChiNhanh.EditorForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbChiNhanh.EditorHeight = 15;
            this.cmbChiNhanh.ExtendRightColumn = true;
            this.cmbChiNhanh.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChiNhanh.Images.Add(((System.Drawing.Image)(resources.GetObject("cmbChiNhanh.Images"))));
            this.cmbChiNhanh.ItemHeight = 15;
            this.cmbChiNhanh.Location = new System.Drawing.Point(291, 20);
            this.cmbChiNhanh.MatchCol = C1.Win.C1List.MatchColEnum.AllCols;
            this.cmbChiNhanh.MatchEntryTimeout = ((long)(2000));
            this.cmbChiNhanh.MaxDropDownItems = ((short)(25));
            this.cmbChiNhanh.MaxLength = 32767;
            this.cmbChiNhanh.MouseCursor = System.Windows.Forms.Cursors.Default;
            this.cmbChiNhanh.Name = "cmbChiNhanh";
            this.cmbChiNhanh.RowSubDividerColor = System.Drawing.Color.DarkGray;
            this.cmbChiNhanh.Size = new System.Drawing.Size(170, 21);
            this.cmbChiNhanh.TabIndex = 571;
            this.cmbChiNhanh.RowChange += new System.EventHandler(this.cmbChiNhanh_RowChange);
            this.cmbChiNhanh.PropBag = resources.GetString("cmbChiNhanh.PropBag");
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(228, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 13);
            this.label5.TabIndex = 570;
            this.label5.Text = "Chi nhánh:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(38, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 13);
            this.label3.TabIndex = 567;
            this.label3.Text = "Ngày:";
            // 
            // dtpNgay
            // 
            this.dtpNgay.AutoSize = false;
            this.dtpNgay.BackColor = System.Drawing.Color.White;
            this.dtpNgay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgay.FormatType = C1.Win.C1Input.FormatTypeEnum.CustomFormat;
            this.dtpNgay.Location = new System.Drawing.Point(80, 20);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(114, 21);
            this.dtpNgay.TabIndex = 566;
            this.dtpNgay.Tag = null;
            this.dtpNgay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.dtpNgay.VerticalAlign = C1.Win.C1Input.VerticalAlignEnum.Middle;
            this.dtpNgay.ValueChanged += new System.EventHandler(this.dtpNgay_ValueChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Controls.Add(this.fgBC);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(2, 56);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(607, 505);
            this.groupBox2.TabIndex = 581;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Công nhân sử dụng TB";
            // 
            // fgBC
            // 
            this.fgBC.AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None;
            this.fgBC.AllowEditing = false;
            this.fgBC.AllowFiltering = true;
            this.fgBC.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None;
            this.fgBC.BackColor = System.Drawing.Color.White;
            this.fgBC.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgBC.ColumnInfo = resources.GetString("fgBC.ColumnInfo");
            this.fgBC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgBC.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgBC.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fgBC.KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.None;
            this.fgBC.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgBC.Location = new System.Drawing.Point(3, 17);
            this.fgBC.Name = "fgBC";
            this.fgBC.Rows.Count = 1;
            this.fgBC.Rows.DefaultSize = 18;
            this.fgBC.Rows.MinSize = 21;
            this.fgBC.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgBC.Size = new System.Drawing.Size(601, 485);
            this.fgBC.StyleInfo = resources.GetString("fgBC.StyleInfo");
            this.fgBC.TabIndex = 648;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.fgThongKe);
            this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(615, 56);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(467, 505);
            this.groupBox3.TabIndex = 649;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Thống kê";
            // 
            // fgThongKe
            // 
            this.fgThongKe.AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None;
            this.fgThongKe.AllowEditing = false;
            this.fgThongKe.AllowFiltering = true;
            this.fgThongKe.AllowSorting = C1.Win.C1FlexGrid.AllowSortingEnum.None;
            this.fgThongKe.BackColor = System.Drawing.Color.White;
            this.fgThongKe.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgThongKe.ColumnInfo = resources.GetString("fgThongKe.ColumnInfo");
            this.fgThongKe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgThongKe.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgThongKe.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fgThongKe.KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.None;
            this.fgThongKe.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgThongKe.Location = new System.Drawing.Point(3, 17);
            this.fgThongKe.Name = "fgThongKe";
            this.fgThongKe.Rows.Count = 1;
            this.fgThongKe.Rows.DefaultSize = 18;
            this.fgThongKe.Rows.MinSize = 21;
            this.fgThongKe.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgThongKe.Size = new System.Drawing.Size(461, 485);
            this.fgThongKe.StyleInfo = resources.GetString("fgThongKe.StyleInfo");
            this.fgThongKe.TabIndex = 648;
            // 
            // cmdRefresh
            // 
            this.cmdRefresh.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdRefresh.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.cmdRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdRefresh.Location = new System.Drawing.Point(469, 18);
            this.cmdRefresh.Margin = new System.Windows.Forms.Padding(2);
            this.cmdRefresh.Name = "cmdRefresh";
            this.cmdRefresh.Size = new System.Drawing.Size(90, 24);
            this.cmdRefresh.TabIndex = 572;
            this.cmdRefresh.Text = "    &Refresh";
            this.cmdRefresh.UseVisualStyleBackColor = true;
            this.cmdRefresh.Click += new System.EventHandler(this.cmdRefresh_Click);
            // 
            // frmBaoCao_TyLeCongNhan_SuDungTB
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmBaoCao_TyLeCongNhan_SuDungTB";
            this.ShowIcon = false;
            this.Text = "Báo cáo tỷ lệ sử dụng thiết bị";
            this.Load += new System.EventHandler(this.frmBaoCao_TyLeCongNhan_SuDungTB_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbChiNhanh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpNgay)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgBC)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.fgThongKe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        internal C1.Win.C1List.C1Combo cmbChiNhanh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        internal C1.Win.C1Input.C1DateEdit dtpNgay;
        private System.Windows.Forms.GroupBox groupBox2;
        internal VSCM.Base.Controls.ucFlexGrid fgBC;
        private System.Windows.Forms.GroupBox groupBox3;
        internal VSCM.Base.Controls.ucFlexGrid fgThongKe;
        private System.Windows.Forms.Button cmdRefresh;
    }
}