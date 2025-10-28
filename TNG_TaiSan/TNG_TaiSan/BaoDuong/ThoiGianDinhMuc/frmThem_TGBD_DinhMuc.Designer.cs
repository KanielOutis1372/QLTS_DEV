namespace TNG_TaiSan.BaoDuong.ThoiGianDinhMuc
{
    partial class frmThem_TGBD_DinhMuc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThem_TGBD_DinhMuc));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.cbbNhomTaiSan = new DevExpress.XtraEditors.GridLookUpEdit();
            this.lblNhomTaiSan = new DevExpress.XtraLayout.LayoutControlItem();
            this.gridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.txtNoiDung = new DevExpress.XtraEditors.TextEdit();
            this.LblNoiDung = new DevExpress.XtraLayout.LayoutControlItem();
            this.spnSoNam = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.spnSoThang = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.spnSoNgay = new DevExpress.XtraEditors.SpinEdit();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNhomTaiSan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoiDung.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LblNoiDung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoNam.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoThang.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.spnSoNgay);
            this.layoutControl1.Controls.Add(this.spnSoThang);
            this.layoutControl1.Controls.Add(this.spnSoNam);
            this.layoutControl1.Controls.Add(this.txtNoiDung);
            this.layoutControl1.Controls.Add(this.cbbNhomTaiSan);
            this.layoutControl1.Location = new System.Drawing.Point(0, 3);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(754, 119);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lblNhomTaiSan,
            this.LblNoiDung,
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(754, 119);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // cbbNhomTaiSan
            // 
            this.cbbNhomTaiSan.Location = new System.Drawing.Point(134, 12);
            this.cbbNhomTaiSan.Name = "cbbNhomTaiSan";
            this.cbbNhomTaiSan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTaiSan.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTaiSan.Properties.NullText = "[Chọn nhóm tài sản]";
            this.cbbNhomTaiSan.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTaiSan.Properties.View = this.gridLookUpEdit1View;
            this.cbbNhomTaiSan.Size = new System.Drawing.Size(608, 22);
            this.cbbNhomTaiSan.StyleController = this.layoutControl1;
            this.cbbNhomTaiSan.TabIndex = 4;
            // 
            // lblNhomTaiSan
            // 
            this.lblNhomTaiSan.Control = this.cbbNhomTaiSan;
            this.lblNhomTaiSan.CustomizationFormText = "Nhóm tài sản";
            this.lblNhomTaiSan.Location = new System.Drawing.Point(0, 0);
            this.lblNhomTaiSan.Name = "lblNhomTaiSan";
            this.lblNhomTaiSan.Size = new System.Drawing.Size(734, 26);
            this.lblNhomTaiSan.Text = "Nhóm tài sản";
            this.lblNhomTaiSan.TextSize = new System.Drawing.Size(118, 17);
            // 
            // gridLookUpEdit1View
            // 
            this.gridLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridLookUpEdit1View.Name = "gridLookUpEdit1View";
            this.gridLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridLookUpEdit1View.OptionsView.ShowAutoFilterRow = true;
            this.gridLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(134, 38);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(608, 22);
            this.txtNoiDung.StyleController = this.layoutControl1;
            this.txtNoiDung.TabIndex = 5;
            // 
            // LblNoiDung
            // 
            this.LblNoiDung.Control = this.txtNoiDung;
            this.LblNoiDung.CustomizationFormText = "Nội dung công việc";
            this.LblNoiDung.Location = new System.Drawing.Point(0, 26);
            this.LblNoiDung.Name = "LblNoiDung";
            this.LblNoiDung.Size = new System.Drawing.Size(734, 26);
            this.LblNoiDung.Text = "Nội dung công việc";
            this.LblNoiDung.TextSize = new System.Drawing.Size(118, 17);
            // 
            // spnSoNam
            // 
            this.spnSoNam.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnSoNam.Location = new System.Drawing.Point(134, 64);
            this.spnSoNam.Name = "spnSoNam";
            this.spnSoNam.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnSoNam.Properties.DisplayFormat.FormatString = "{0:n}";
            this.spnSoNam.Properties.EditFormat.FormatString = "{0:n}";
            this.spnSoNam.Properties.IsFloatValue = false;
            this.spnSoNam.Properties.Mask.EditMask = "n0";
            this.spnSoNam.Size = new System.Drawing.Size(130, 22);
            this.spnSoNam.StyleController = this.layoutControl1;
            this.spnSoNam.TabIndex = 6;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.spnSoNam;
            this.layoutControlItem1.CustomizationFormText = "Số năm";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 52);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(256, 47);
            this.layoutControlItem1.Text = "Số năm";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(118, 17);
            // 
            // spnSoThang
            // 
            this.spnSoThang.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnSoThang.Location = new System.Drawing.Point(390, 64);
            this.spnSoThang.Name = "spnSoThang";
            this.spnSoThang.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnSoThang.Properties.Mask.EditMask = "n0";
            this.spnSoThang.Size = new System.Drawing.Size(113, 22);
            this.spnSoThang.StyleController = this.layoutControl1;
            this.spnSoThang.TabIndex = 7;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.spnSoThang;
            this.layoutControlItem2.CustomizationFormText = "Số tháng";
            this.layoutControlItem2.Location = new System.Drawing.Point(256, 52);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(239, 47);
            this.layoutControlItem2.Text = "Số tháng";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(118, 17);
            // 
            // spnSoNgay
            // 
            this.spnSoNgay.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnSoNgay.Location = new System.Drawing.Point(629, 64);
            this.spnSoNgay.Name = "spnSoNgay";
            this.spnSoNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spnSoNgay.Properties.Mask.EditMask = "n0";
            this.spnSoNgay.Size = new System.Drawing.Size(113, 22);
            this.spnSoNgay.StyleController = this.layoutControl1;
            this.spnSoNgay.TabIndex = 8;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.spnSoNgay;
            this.layoutControlItem3.CustomizationFormText = "Số ngày";
            this.layoutControlItem3.Location = new System.Drawing.Point(495, 52);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(239, 47);
            this.layoutControlItem3.Text = "Số ngày";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(118, 17);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = ((System.Drawing.Image)(resources.GetObject("btnHuy.Image")));
            this.btnHuy.Location = new System.Drawing.Point(119, 121);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 31);
            this.btnHuy.TabIndex = 415;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = ((System.Drawing.Image)(resources.GetObject("btnLuu.Image")));
            this.btnLuu.Location = new System.Drawing.Point(9, 121);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(104, 31);
            this.btnLuu.TabIndex = 414;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Tên nhóm tài sản";
            this.gridColumn1.FieldName = "TenNhomTS";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // frmThem_TGBD_DinhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 162);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.layoutControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmThem_TGBD_DinhMuc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thêm thời gian bảo dưỡng định mức";
            this.Load += new System.EventHandler(this.frmThem_TGBD_DinhMuc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblNhomTaiSan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtNoiDung.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LblNoiDung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoNam.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoThang.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSoNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraEditors.SpinEdit spnSoNgay;
        private DevExpress.XtraEditors.SpinEdit spnSoThang;
        private DevExpress.XtraEditors.SpinEdit spnSoNam;
        private DevExpress.XtraEditors.TextEdit txtNoiDung;
        private DevExpress.XtraEditors.GridLookUpEdit cbbNhomTaiSan;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit1View;
        private DevExpress.XtraLayout.LayoutControlItem lblNhomTaiSan;
        private DevExpress.XtraLayout.LayoutControlItem LblNoiDung;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
    }
}