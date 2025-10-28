namespace TNG_TaiSan.PheDuyet
{
    partial class frmThongTinPheDuyet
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
            this.btnKhongDuyet = new VSCM.Base.Controls.ucButton();
            this.btnHuyDuyet = new VSCM.Base.Controls.ucButton();
            this.btnPheDuyet = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblCongViec = new System.Windows.Forms.Label();
            this.lblNguoiTrinh = new System.Windows.Forms.Label();
            this.lblLanDuyet = new System.Windows.Forms.Label();
            this.lblThoiGianTrinh = new System.Windows.Forms.Label();
            this.lblNguoiDuyet = new System.Windows.Forms.Label();
            this.lblThoiGianDuyet = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnKhongDuyet
            // 
            this.btnKhongDuyet.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKhongDuyet.Appearance.Options.UseFont = true;
            this.btnKhongDuyet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnKhongDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Abort;
            this.btnKhongDuyet.Location = new System.Drawing.Point(123, 102);
            this.btnKhongDuyet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnKhongDuyet.Name = "btnKhongDuyet";
            this.btnKhongDuyet.Size = new System.Drawing.Size(112, 20);
            this.btnKhongDuyet.TabIndex = 481;
            this.btnKhongDuyet.Text = "&Không duyệt";
            this.btnKhongDuyet.Click += new System.EventHandler(this.btnKhongDuyet_Click);
            // 
            // btnHuyDuyet
            // 
            this.btnHuyDuyet.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyDuyet.Appearance.Options.UseFont = true;
            this.btnHuyDuyet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnHuyDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnHuyDuyet.Location = new System.Drawing.Point(239, 102);
            this.btnHuyDuyet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnHuyDuyet.Name = "btnHuyDuyet";
            this.btnHuyDuyet.Size = new System.Drawing.Size(112, 20);
            this.btnHuyDuyet.TabIndex = 475;
            this.btnHuyDuyet.Text = "&Hủy duyệt";
            this.btnHuyDuyet.Click += new System.EventHandler(this.btnHuyDuyet_Click);
            // 
            // btnPheDuyet
            // 
            this.btnPheDuyet.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPheDuyet.Appearance.Options.UseFont = true;
            this.btnPheDuyet.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat;
            this.btnPheDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnPheDuyet.Location = new System.Drawing.Point(13, 102);
            this.btnPheDuyet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPheDuyet.Name = "btnPheDuyet";
            this.btnPheDuyet.Size = new System.Drawing.Size(106, 20);
            this.btnPheDuyet.TabIndex = 472;
            this.btnPheDuyet.Text = "&Duyệt";
            this.btnPheDuyet.Click += new System.EventHandler(this.btnPheDuyet_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 482;
            this.label1.Text = "Công việc:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 483;
            this.label2.Text = "Người trình:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 10);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 13);
            this.label3.TabIndex = 484;
            this.label3.Text = "Lần duyệt";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 75);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 13);
            this.label4.TabIndex = 485;
            this.label4.Text = "Thời gian trình:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 139);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 486;
            this.label5.Text = "Người duyệt:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 162);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 13);
            this.label6.TabIndex = 487;
            this.label6.Text = "Thời gian duyệt:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 184);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 13);
            this.label7.TabIndex = 488;
            this.label7.Text = "Ghi chú:";
            // 
            // lblCongViec
            // 
            this.lblCongViec.AutoSize = true;
            this.lblCongViec.Location = new System.Drawing.Point(97, 32);
            this.lblCongViec.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCongViec.Name = "lblCongViec";
            this.lblCongViec.Size = new System.Drawing.Size(58, 13);
            this.lblCongViec.TabIndex = 489;
            this.lblCongViec.Text = "Công việc:";
            // 
            // lblNguoiTrinh
            // 
            this.lblNguoiTrinh.AutoSize = true;
            this.lblNguoiTrinh.Location = new System.Drawing.Point(97, 53);
            this.lblNguoiTrinh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNguoiTrinh.Name = "lblNguoiTrinh";
            this.lblNguoiTrinh.Size = new System.Drawing.Size(61, 13);
            this.lblNguoiTrinh.TabIndex = 490;
            this.lblNguoiTrinh.Text = "Người trình:";
            // 
            // lblLanDuyet
            // 
            this.lblLanDuyet.AutoSize = true;
            this.lblLanDuyet.Location = new System.Drawing.Point(97, 10);
            this.lblLanDuyet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLanDuyet.Name = "lblLanDuyet";
            this.lblLanDuyet.Size = new System.Drawing.Size(54, 13);
            this.lblLanDuyet.TabIndex = 491;
            this.lblLanDuyet.Text = "Lần duyệt";
            // 
            // lblThoiGianTrinh
            // 
            this.lblThoiGianTrinh.AutoSize = true;
            this.lblThoiGianTrinh.Location = new System.Drawing.Point(96, 75);
            this.lblThoiGianTrinh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblThoiGianTrinh.Name = "lblThoiGianTrinh";
            this.lblThoiGianTrinh.Size = new System.Drawing.Size(77, 13);
            this.lblThoiGianTrinh.TabIndex = 492;
            this.lblThoiGianTrinh.Text = "Thời gian trình:";
            // 
            // lblNguoiDuyet
            // 
            this.lblNguoiDuyet.AutoSize = true;
            this.lblNguoiDuyet.Location = new System.Drawing.Point(97, 139);
            this.lblNguoiDuyet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNguoiDuyet.Name = "lblNguoiDuyet";
            this.lblNguoiDuyet.Size = new System.Drawing.Size(67, 13);
            this.lblNguoiDuyet.TabIndex = 493;
            this.lblNguoiDuyet.Text = "Người duyệt:";
            // 
            // lblThoiGianDuyet
            // 
            this.lblThoiGianDuyet.AutoSize = true;
            this.lblThoiGianDuyet.Location = new System.Drawing.Point(97, 162);
            this.lblThoiGianDuyet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblThoiGianDuyet.Name = "lblThoiGianDuyet";
            this.lblThoiGianDuyet.Size = new System.Drawing.Size(83, 13);
            this.lblThoiGianDuyet.TabIndex = 494;
            this.lblThoiGianDuyet.Text = "Thời gian duyệt:";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(98, 184);
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(47, 13);
            this.lblGhiChu.TabIndex = 495;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // frmThongTinPheDuyet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(362, 207);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.lblThoiGianDuyet);
            this.Controls.Add(this.lblNguoiDuyet);
            this.Controls.Add(this.lblThoiGianTrinh);
            this.Controls.Add(this.lblLanDuyet);
            this.Controls.Add(this.lblNguoiTrinh);
            this.Controls.Add(this.lblCongViec);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKhongDuyet);
            this.Controls.Add(this.btnHuyDuyet);
            this.Controls.Add(this.btnPheDuyet);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThongTinPheDuyet";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin phê duyệt";
            this.Load += new System.EventHandler(this.frmThongTinPheDuyet_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnKhongDuyet;
        private VSCM.Base.Controls.ucButton btnHuyDuyet;
        private VSCM.Base.Controls.ucButton btnPheDuyet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblCongViec;
        private System.Windows.Forms.Label lblNguoiTrinh;
        private System.Windows.Forms.Label lblLanDuyet;
        private System.Windows.Forms.Label lblThoiGianTrinh;
        private System.Windows.Forms.Label lblNguoiDuyet;
        private System.Windows.Forms.Label lblThoiGianDuyet;
        private System.Windows.Forms.Label lblGhiChu;
    }
}