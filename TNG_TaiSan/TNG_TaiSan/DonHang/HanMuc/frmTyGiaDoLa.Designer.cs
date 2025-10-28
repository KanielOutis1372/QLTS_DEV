namespace TNG_TaiSan.DonHang.HanMuc
{
    partial class frmTyGiaDoLa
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
            this.ucLabel5 = new VSCM.Base.Controls.ucLabel();
            this.btnApDung = new System.Windows.Forms.Button();
            this.txtTyGia = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTyGia.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ucLabel5
            // 
            this.ucLabel5.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucLabel5.FieldGroup = "";
            this.ucLabel5.FieldName = "";
            this.ucLabel5.Location = new System.Drawing.Point(12, 12);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(42, 13);
            this.ucLabel5.TabIndex = 388;
            this.ucLabel5.Text = "Tỷ Giá $ ";
            // 
            // btnApDung
            // 
            this.btnApDung.Location = new System.Drawing.Point(71, 44);
            this.btnApDung.Name = "btnApDung";
            this.btnApDung.Size = new System.Drawing.Size(85, 26);
            this.btnApDung.TabIndex = 390;
            this.btnApDung.Text = "Áp Dụng";
            this.btnApDung.UseVisualStyleBackColor = true;
            this.btnApDung.Click += new System.EventHandler(this.btnApDung_Click);
            // 
            // txtTyGia
            // 
            this.txtTyGia.Location = new System.Drawing.Point(60, 9);
            this.txtTyGia.Name = "txtTyGia";
            this.txtTyGia.Size = new System.Drawing.Size(135, 20);
            this.txtTyGia.TabIndex = 391;
            // 
            // frmTyGiaDoLa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(228, 82);
            this.Controls.Add(this.txtTyGia);
            this.Controls.Add(this.btnApDung);
            this.Controls.Add(this.ucLabel5);
            this.Name = "frmTyGiaDoLa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đặt tỷ giá $";
            ((System.ComponentModel.ISupportInitialize)(this.txtTyGia.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucLabel ucLabel5;
        private System.Windows.Forms.Button btnApDung;
        private DevExpress.XtraEditors.TextEdit txtTyGia;
    }
}