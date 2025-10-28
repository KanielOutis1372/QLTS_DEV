namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    partial class frmHoSoDuThau_BaoGia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHoSoDuThau_BaoGia));
            this.fg = new VSCM.Base.Controls.ucFlexGrid();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenTS = new VSCM.Base.Controls.ucTextBox();
            this.txtKyHieu = new VSCM.Base.Controls.ucTextBox();
            this.btnTaiMau = new VSCM.Base.Controls.ucButton();
            this.btnImPort = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.fg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).BeginInit();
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
            this.fg.Location = new System.Drawing.Point(-1, 66);
            this.fg.Margin = new System.Windows.Forms.Padding(4);
            this.fg.Name = "fg";
            this.fg.Rows.Count = 1;
            this.fg.Rows.DefaultSize = 20;
            this.fg.Rows.MinSize = 18;
            this.fg.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg.Size = new System.Drawing.Size(1030, 433);
            this.fg.StyleInfo = resources.GetString("fg.StyleInfo");
            this.fg.TabIndex = 0;
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(121, 507);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(110, 25);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(4, 507);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(110, 25);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 2);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(195, 29);
            this.label2.TabIndex = 374;
            this.label2.Text = "Tên tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(200, 2);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(195, 29);
            this.label3.TabIndex = 373;
            this.label3.Text = "Ký hiệu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTS
            // 
            this.txtTenTS.FieldGroup = "";
            this.txtTenTS.FieldName = "";
            this.txtTenTS.Location = new System.Drawing.Point(3, 33);
            this.txtTenTS.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenTS.Name = "txtTenTS";
            this.txtTenTS.Properties.AutoHeight = false;
            this.txtTenTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTS.Properties.Name = "fProperties";
            this.txtTenTS.Size = new System.Drawing.Size(196, 25);
            this.txtTenTS.TabIndex = 376;
            this.txtTenTS.Tag = "TenTaiSan";
            // 
            // txtKyHieu
            // 
            this.txtKyHieu.FieldGroup = "";
            this.txtKyHieu.FieldName = "";
            this.txtKyHieu.Location = new System.Drawing.Point(200, 33);
            this.txtKyHieu.Margin = new System.Windows.Forms.Padding(4);
            this.txtKyHieu.Name = "txtKyHieu";
            this.txtKyHieu.Properties.AutoHeight = false;
            this.txtKyHieu.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtKyHieu.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtKyHieu.Properties.Name = "fProperties";
            this.txtKyHieu.Size = new System.Drawing.Size(196, 25);
            this.txtKyHieu.TabIndex = 375;
            this.txtKyHieu.Tag = "KyHieu";
            // 
            // btnTaiMau
            // 
            this.btnTaiMau.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiMau.Appearance.Options.UseFont = true;
            this.btnTaiMau.Image = global::TNG_TaiSan.Properties.Resources.ico_Excel;
            this.btnTaiMau.Location = new System.Drawing.Point(404, 33);
            this.btnTaiMau.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiMau.Name = "btnTaiMau";
            this.btnTaiMau.Size = new System.Drawing.Size(116, 25);
            this.btnTaiMau.TabIndex = 377;
            this.btnTaiMau.Text = "Tải mẫu";
            this.btnTaiMau.Click += new System.EventHandler(this.btnTaiMau_Click);
            // 
            // btnImPort
            // 
            this.btnImPort.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImPort.Appearance.Options.UseFont = true;
            this.btnImPort.Image = global::TNG_TaiSan.Properties.Resources.ico_Download;
            this.btnImPort.Location = new System.Drawing.Point(524, 33);
            this.btnImPort.Margin = new System.Windows.Forms.Padding(4);
            this.btnImPort.Name = "btnImPort";
            this.btnImPort.Size = new System.Drawing.Size(116, 25);
            this.btnImPort.TabIndex = 378;
            this.btnImPort.Text = "Import";
            this.btnImPort.Click += new System.EventHandler(this.btnImPort_Click);
            // 
            // frmHoSoDuThau_BaoGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1031, 537);
            this.Controls.Add(this.btnImPort);
            this.Controls.Add(this.btnTaiMau);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTenTS);
            this.Controls.Add(this.txtKyHieu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.fg);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmHoSoDuThau_BaoGia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmHoSoDuThau_BaoGia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtKyHieu.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fg;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private VSCM.Base.Controls.ucTextBox txtTenTS;
        private VSCM.Base.Controls.ucTextBox txtKyHieu;
        private VSCM.Base.Controls.ucButton btnTaiMau;
        private VSCM.Base.Controls.ucButton btnImPort;
    }
}