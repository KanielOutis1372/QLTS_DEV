namespace TNG_TaiSan.BaoCao.ThietBi
{
    partial class frmBaoCao_DanhSach_TB_SuDung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoCao_DanhSach_TB_SuDung));
            this.fgBaoCao = new VSCM.Base.Controls.ucFlexGrid();
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // fgBaoCao
            // 
            this.fgBaoCao.AllowEditing = false;
            this.fgBaoCao.AllowFiltering = true;
            this.fgBaoCao.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgBaoCao.ColumnInfo = resources.GetString("fgBaoCao.ColumnInfo");
            this.fgBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fgBaoCao.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgBaoCao.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgBaoCao.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgBaoCao.Location = new System.Drawing.Point(0, 0);
            this.fgBaoCao.Name = "fgBaoCao";
            this.fgBaoCao.Rows.Count = 2;
            this.fgBaoCao.Rows.DefaultSize = 20;
            this.fgBaoCao.Rows.Fixed = 2;
            this.fgBaoCao.Rows.MinSize = 18;
            this.fgBaoCao.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgBaoCao.Size = new System.Drawing.Size(841, 382);
            this.fgBaoCao.StyleInfo = resources.GetString("fgBaoCao.StyleInfo");
            this.fgBaoCao.TabIndex = 446;
            this.fgBaoCao.Click += new System.EventHandler(this.fgBaoCao_Click);
            this.fgBaoCao.DoubleClick += new System.EventHandler(this.fgBaoCao_DoubleClick);
            // 
            // frmBaoCao_DanhSach_TB_SuDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(841, 382);
            this.Controls.Add(this.fgBaoCao);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmBaoCao_DanhSach_TB_SuDung";
            this.Text = "frmBaoCao_DanhSach_TB_SuDung";
            this.Load += new System.EventHandler(this.frmBaoCao_DanhSach_TB_SuDung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fgBaoCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucFlexGrid fgBaoCao;
    }
}