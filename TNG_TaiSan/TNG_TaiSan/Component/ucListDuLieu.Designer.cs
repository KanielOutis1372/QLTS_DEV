namespace TNG_TaiSan.Component
{
    partial class ucListDuLieu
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTenBieuDo = new System.Windows.Forms.Label();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenBieuDo
            // 
            this.lblTenBieuDo.BackColor = System.Drawing.Color.Transparent;
            this.lblTenBieuDo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenBieuDo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTenBieuDo.Location = new System.Drawing.Point(11, 9);
            this.lblTenBieuDo.Name = "lblTenBieuDo";
            this.lblTenBieuDo.Size = new System.Drawing.Size(342, 18);
            this.lblTenBieuDo.TabIndex = 0;
            this.lblTenBieuDo.Text = "Danh sách 1";
            this.lblTenBieuDo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelControl1
            // 
            this.panelControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl1.Location = new System.Drawing.Point(4, 31);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(357, 263);
            this.panelControl1.TabIndex = 1;
            // 
            // ucListDuLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.lblTenBieuDo);
            this.Name = "ucListDuLieu";
            this.Size = new System.Drawing.Size(364, 308);
            this.Load += new System.EventHandler(this.ucBieuDoCot_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTenBieuDo;
        private DevExpress.XtraEditors.PanelControl panelControl1;
    }
}
