namespace TNG_TaiSan.BaoDuong
{
    partial class frmBaoCaoSoLuogBDTheoNam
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCaoSoLuogBDTheoNam));
            this.ucFlexGrid1 = new VSCM.Base.Controls.ucFlexGrid();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbNam = new System.Windows.Forms.ComboBox();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.ucFlexGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // ucFlexGrid1
            // 
            this.ucFlexGrid1.AllowFiltering = true;
            this.ucFlexGrid1.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.ucFlexGrid1.ColumnInfo = "1,0,0,0,0,100,Columns:";
            this.ucFlexGrid1.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.ucFlexGrid1.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.ucFlexGrid1.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.ucFlexGrid1.Location = new System.Drawing.Point(1, 50);
            this.ucFlexGrid1.Name = "ucFlexGrid1";
            this.ucFlexGrid1.Rows.Count = 1;
            this.ucFlexGrid1.Rows.DefaultSize = 20;
            this.ucFlexGrid1.Rows.MinSize = 18;
            this.ucFlexGrid1.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.ucFlexGrid1.Size = new System.Drawing.Size(792, 402);
            this.ucFlexGrid1.StyleInfo = resources.GetString("ucFlexGrid1.StyleInfo");
            this.ucFlexGrid1.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 22);
            this.label5.TabIndex = 667;
            this.label5.Text = "Năm";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbNam
            // 
            this.cbbNam.FormattingEnabled = true;
            this.cbbNam.Location = new System.Drawing.Point(1, 24);
            this.cbbNam.Name = "cbbNam";
            this.cbbNam.Size = new System.Drawing.Size(63, 21);
            this.cbbNam.TabIndex = 668;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(70, 23);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(79, 22);
            this.btnTaiDuLieu.TabIndex = 666;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            // 
            // frmBaoCaoSoLuogBDTheoNam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 452);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbbNam);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.ucFlexGrid1);
            this.Name = "frmBaoCaoSoLuogBDTheoNam";
            this.Text = "frmBaoCaoSoLuogBDTheoNam";
            this.Load += new System.EventHandler(this.frmBaoCaoSoLuogBDTheoNam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ucFlexGrid1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid ucFlexGrid1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbbNam;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
    }
}