namespace TNG_TaiSan.TaiLieuDinhKem_File
{
    partial class frmTaiLieuDinhKem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTaiLieuDinhKem));
            this.label7 = new System.Windows.Forms.Label();
            this.cmdChonFile = new System.Windows.Forms.Button();
            this.cmdUpLoad = new System.Windows.Forms.Button();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(8, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(51, 13);
            this.label7.TabIndex = 563;
            this.label7.Text = "Tên file:";
            // 
            // cmdChonFile
            // 
            this.cmdChonFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmdChonFile.Image = ((System.Drawing.Image)(resources.GetObject("cmdChonFile.Image")));
            this.cmdChonFile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdChonFile.Location = new System.Drawing.Point(86, 41);
            this.cmdChonFile.Name = "cmdChonFile";
            this.cmdChonFile.Size = new System.Drawing.Size(100, 24);
            this.cmdChonFile.TabIndex = 562;
            this.cmdChonFile.Text = "    Chọn File";
            this.cmdChonFile.UseVisualStyleBackColor = true;
            this.cmdChonFile.Click += new System.EventHandler(this.cmdChonFile_Click);
            // 
            // cmdUpLoad
            // 
            this.cmdUpLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cmdUpLoad.Image = ((System.Drawing.Image)(resources.GetObject("cmdUpLoad.Image")));
            this.cmdUpLoad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdUpLoad.Location = new System.Drawing.Point(191, 41);
            this.cmdUpLoad.Name = "cmdUpLoad";
            this.cmdUpLoad.Size = new System.Drawing.Size(100, 24);
            this.cmdUpLoad.TabIndex = 560;
            this.cmdUpLoad.Text = "    &Upload";
            this.cmdUpLoad.UseVisualStyleBackColor = true;
            this.cmdUpLoad.Click += new System.EventHandler(this.cmdUpLoad_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.BackColor = System.Drawing.Color.White;
            this.txtFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtFileName.Location = new System.Drawing.Point(68, 10);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.ReadOnly = true;
            this.txtFileName.Size = new System.Drawing.Size(314, 20);
            this.txtFileName.TabIndex = 561;
            // 
            // frmTaiLieuDinhKem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 75);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmdChonFile);
            this.Controls.Add(this.cmdUpLoad);
            this.Controls.Add(this.txtFileName);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmTaiLieuDinhKem";
            this.Text = "frmTaiLieuDinhKem";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Button cmdChonFile;
        internal System.Windows.Forms.Button cmdUpLoad;
        private System.Windows.Forms.TextBox txtFileName;
    }
}