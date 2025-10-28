namespace TNG_TaiSan.CanDoi.DanChuyen
{
    partial class frmChonMayTrenChuyen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChonMayTrenChuyen));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblSL_ConThieu = new System.Windows.Forms.Label();
            this.lblSL_DaDC = new System.Windows.Forms.Label();
            this.lblTenNhomTaiSan = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPickAll = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // fg
            // 
            this.fg.AllowFiltering = true;
            this.fg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fg.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg.ColumnInfo = resources.GetString("fg.ColumnInfo");
            this.fg.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg.Location = new System.Drawing.Point(11, 136);
            this.fg.Margin = new System.Windows.Forms.Padding(2);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(924, 353);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 1;
            this.fg.AfterEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_AfterEdit);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTrangThai);
            this.groupBox1.Controls.Add(this.lblSL_ConThieu);
            this.groupBox1.Controls.Add(this.lblSL_DaDC);
            this.groupBox1.Controls.Add(this.lblTenNhomTaiSan);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(454, 119);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin số lượng điều chuyển";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.Location = new System.Drawing.Point(233, 92);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(0, 18);
            this.lblTrangThai.TabIndex = 6;
            // 
            // lblSL_ConThieu
            // 
            this.lblSL_ConThieu.AutoSize = true;
            this.lblSL_ConThieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSL_ConThieu.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblSL_ConThieu.Location = new System.Drawing.Point(190, 60);
            this.lblSL_ConThieu.Name = "lblSL_ConThieu";
            this.lblSL_ConThieu.Size = new System.Drawing.Size(37, 18);
            this.lblSL_ConThieu.TabIndex = 5;
            this.lblSL_ConThieu.Text = "SL?";
            // 
            // lblSL_DaDC
            // 
            this.lblSL_DaDC.AutoSize = true;
            this.lblSL_DaDC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSL_DaDC.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblSL_DaDC.Location = new System.Drawing.Point(190, 92);
            this.lblSL_DaDC.Name = "lblSL_DaDC";
            this.lblSL_DaDC.Size = new System.Drawing.Size(37, 18);
            this.lblSL_DaDC.TabIndex = 4;
            this.lblSL_DaDC.Text = "SL?";
            // 
            // lblTenNhomTaiSan
            // 
            this.lblTenNhomTaiSan.AutoSize = true;
            this.lblTenNhomTaiSan.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenNhomTaiSan.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTenNhomTaiSan.Location = new System.Drawing.Point(190, 29);
            this.lblTenNhomTaiSan.Name = "lblTenNhomTaiSan";
            this.lblTenNhomTaiSan.Size = new System.Drawing.Size(36, 18);
            this.lblTenNhomTaiSan.TabIndex = 3;
            this.lblTenNhomTaiSan.Text = "Tên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số lượng điều chuyển";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số lượng còn thiếu:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tên nhóm tài sản: ";
            // 
            // btnPickAll
            // 
            this.btnPickAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnPickAll.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete2;
            this.btnPickAll.Location = new System.Drawing.Point(782, 104);
            this.btnPickAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnPickAll.Name = "btnPickAll";
            this.btnPickAll.Size = new System.Drawing.Size(101, 28);
            this.btnPickAll.TabIndex = 693;
            this.btnPickAll.Text = "Bỏ chọn tất cả";
            this.btnPickAll.Visible = false;
            this.btnPickAll.Click += new System.EventHandler(this.btnPickAll_Click);
            // 
            // frmChonMayTrenChuyen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(946, 500);
            this.Controls.Add(this.btnPickAll);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.fg);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChonMayTrenChuyen";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn máy trên chuyền";
            this.Load += new System.EventHandler(this.frmChonMayTrenChuyen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblSL_ConThieu;
        private System.Windows.Forms.Label lblSL_DaDC;
        private System.Windows.Forms.Label lblTenNhomTaiSan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTrangThai;
        private DevExpress.XtraEditors.SimpleButton btnPickAll;

    }
}