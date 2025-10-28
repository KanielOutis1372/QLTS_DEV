namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBC_ThietBi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBC_ThietBi));
            this.fgTBCN = new VSCM.Base.Controls.ucFlexGrid();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdRefresh = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDenNgay = new C1.Win.C1Input.C1DateEdit();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new C1.Win.C1Input.C1DateEdit();
            this.cmbChiNhanh = new VSCM.Base.Controls.ucCheckedComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.fgTBCN)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbChiNhanh.Properties)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fgTBCN
            // 
            this.fgTBCN.AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None;
            this.fgTBCN.AllowEditing = false;
            this.fgTBCN.AllowFiltering = true;
            this.fgTBCN.BackColor = System.Drawing.Color.White;
            this.fgTBCN.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgTBCN.ColumnInfo = resources.GetString("fgTBCN.ColumnInfo");
            this.fgTBCN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgTBCN.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgTBCN.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fgTBCN.KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.None;
            this.fgTBCN.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgTBCN.Location = new System.Drawing.Point(3, 20);
            this.fgTBCN.Name = "fgTBCN";
            this.fgTBCN.Rows.Count = 1;
            this.fgTBCN.Rows.DefaultSize = 18;
            this.fgTBCN.Rows.MinSize = 20;
            this.fgTBCN.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.RowRange;
            this.fgTBCN.Size = new System.Drawing.Size(1174, 475);
            this.fgTBCN.StyleInfo = resources.GetString("fgTBCN.StyleInfo");
            this.fgTBCN.TabIndex = 46;
            this.fgTBCN.Click += new System.EventHandler(this.fgTBCN_Click);
            this.fgTBCN.DoubleClick += new System.EventHandler(this.fgTBCN_DoubleClick);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.cmdRefresh);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.dtpDenNgay);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.dtpTuNgay);
            this.groupBox3.Controls.Add(this.cmbChiNhanh);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(2, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1180, 57);
            this.groupBox3.TabIndex = 51;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Chọn thông tin";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkGreen;
            this.label2.Location = new System.Drawing.Point(743, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(383, 17);
            this.label2.TabIndex = 371;
            this.label2.Text = "(Click đúp vào cột +/- để xem danh sách thiết bị thừa)";
            // 
            // cmdRefresh
            // 
            this.cmdRefresh.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdRefresh.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.cmdRefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdRefresh.Location = new System.Drawing.Point(640, 20);
            this.cmdRefresh.Name = "cmdRefresh";
            this.cmdRefresh.Size = new System.Drawing.Size(90, 25);
            this.cmdRefresh.TabIndex = 370;
            this.cmdRefresh.Text = "    &Refresh";
            this.cmdRefresh.UseVisualStyleBackColor = true;
            this.cmdRefresh.Click += new System.EventHandler(this.cmdRefresh_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(185, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 17);
            this.label1.TabIndex = 297;
            this.label1.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.AutoSize = false;
            this.dtpDenNgay.BackColor = System.Drawing.Color.White;
            this.dtpDenNgay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.EmptyAsNull = true;
            this.dtpDenNgay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.FormatType = C1.Win.C1Input.FormatTypeEnum.CustomFormat;
            this.dtpDenNgay.Location = new System.Drawing.Point(248, 22);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(110, 20);
            this.dtpDenNgay.TabIndex = 296;
            this.dtpDenNgay.Tag = null;
            this.dtpDenNgay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.dtpDenNgay.VerticalAlign = C1.Win.C1Input.VerticalAlignEnum.Middle;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(9, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 17);
            this.label5.TabIndex = 294;
            this.label5.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.AutoSize = false;
            this.dtpTuNgay.BackColor = System.Drawing.Color.White;
            this.dtpTuNgay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.EmptyAsNull = true;
            this.dtpTuNgay.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.FormatType = C1.Win.C1Input.FormatTypeEnum.CustomFormat;
            this.dtpTuNgay.Location = new System.Drawing.Point(65, 22);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(110, 20);
            this.dtpTuNgay.TabIndex = 293;
            this.dtpTuNgay.Tag = null;
            this.dtpTuNgay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.dtpTuNgay.VerticalAlign = C1.Win.C1Input.VerticalAlignEnum.Middle;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // cmbChiNhanh
            // 
            this.cmbChiNhanh.FieldGroup = "";
            this.cmbChiNhanh.FieldName = "";
            this.cmbChiNhanh.Location = new System.Drawing.Point(432, 22);
            this.cmbChiNhanh.Name = "cmbChiNhanh";
            this.cmbChiNhanh.Properties.AutoHeight = false;
            this.cmbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cmbChiNhanh.Properties.DropDownRows = 20;
            this.cmbChiNhanh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cmbChiNhanh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cmbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cmbChiNhanh.Size = new System.Drawing.Size(200, 21);
            this.cmbChiNhanh.TabIndex = 47;
            this.cmbChiNhanh.EditValueChanged += new System.EventHandler(this.cmbChiNhanh_EditValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(368, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 17);
            this.label8.TabIndex = 48;
            this.label8.Text = "Chi nhánh:";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.fgTBCN);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(2, 62);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1180, 498);
            this.groupBox1.TabIndex = 52;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Báo cáo sử dụng thiết bị";
            // 
            // frmBC_ThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1184, 561);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmBC_ThietBi";
            this.ShowIcon = false;
            this.Text = "Báo cáo sử dụng thiết bị";
            this.Load += new System.EventHandler(this.frmBC_ThietBi_Load);
            this.Shown += new System.EventHandler(this.frmBC_SuDungTBCN_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.fgTBCN)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbChiNhanh.Properties)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal VSCM.Base.Controls.ucFlexGrid fgTBCN;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        internal C1.Win.C1Input.C1DateEdit dtpTuNgay;
        private VSCM.Base.Controls.ucCheckedComboBox cmbChiNhanh;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        internal C1.Win.C1Input.C1DateEdit dtpDenNgay;
        private System.Windows.Forms.Button cmdRefresh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
    }
}