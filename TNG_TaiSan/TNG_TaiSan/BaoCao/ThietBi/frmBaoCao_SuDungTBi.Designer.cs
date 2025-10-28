namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_SuDungTBi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_SuDungTBi));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.label14 = new System.Windows.Forms.Label();
            this.dtpTuNgay1 = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLoad = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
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
            this.fg.Location = new System.Drawing.Point(0, 61);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(722, 361);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            this.fg.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_BeforeEdit);
            this.fg.DoubleClick += new System.EventHandler(this.fg_DoubleClick);
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(5, 4);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(129, 27);
            this.label14.TabIndex = 672;
            this.label14.Text = "Từ ngày";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTuNgay1
            // 
            this.dtpTuNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay1.Location = new System.Drawing.Point(5, 32);
            this.dtpTuNgay1.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTuNgay1.Name = "dtpTuNgay1";
            this.dtpTuNgay1.Size = new System.Drawing.Size(129, 22);
            this.dtpTuNgay1.TabIndex = 673;
            this.dtpTuNgay1.ValueChanged += new System.EventHandler(this.dtpTuNgay1_ValueChanged);
            // 
            // dtpDenNgay1
            // 
            this.dtpDenNgay1.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay1.Location = new System.Drawing.Point(136, 32);
            this.dtpDenNgay1.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDenNgay1.Name = "dtpDenNgay1";
            this.dtpDenNgay1.Size = new System.Drawing.Size(129, 22);
            this.dtpDenNgay1.TabIndex = 674;
            this.dtpDenNgay1.ValueChanged += new System.EventHandler(this.dtpDenNgay1_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(136, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 27);
            this.label1.TabIndex = 675;
            this.label1.Text = "Đến ngày";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLoad
            // 
            this.btnLoad.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Appearance.Options.UseFont = true;
            this.btnLoad.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnLoad.Location = new System.Drawing.Point(272, 30);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 25);
            this.btnLoad.TabIndex = 676;
            this.btnLoad.Text = "Tải dữ liệu";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // frmBaoCao_SuDungTBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(722, 422);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dtpTuNgay1);
            this.Controls.Add(this.dtpDenNgay1);
            this.Controls.Add(this.fg);
            this.Name = "frmBaoCao_SuDungTBi";
            this.Text = "frmBaoCao_SuDungTBi";
            this.Load += new System.EventHandler(this.frmBaoCao_SuDungTBi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpTuNgay1;
        private System.Windows.Forms.DateTimePicker dtpDenNgay1;
        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucButton btnLoad;

    }
}