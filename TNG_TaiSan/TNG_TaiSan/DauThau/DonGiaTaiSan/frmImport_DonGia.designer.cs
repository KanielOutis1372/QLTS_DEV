namespace TNG_TaiSan.DauThau.DonGiaTaiSan
{
    partial class frmImport_DonGia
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.cbbNhomTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cbbLoaiTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cbbDonViChoMuon = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView5 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.dtpDenNgay = new DevExpress.XtraEditors.DateEdit();
            this.dtpTuNgay = new DevExpress.XtraEditors.DateEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnTaiMau = new VSCM.Base.Controls.ucButton();
            this.btnImport = new VSCM.Base.Controls.ucButton();
            this.label1 = new System.Windows.Forms.Label();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViChoMuon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay.Properties.VistaTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay.Properties.VistaTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.layoutControl1.Controls.Add(this.cbbNhomTS);
            this.layoutControl1.Controls.Add(this.cbbLoaiTS);
            this.layoutControl1.Controls.Add(this.cbbDonViChoMuon);
            this.layoutControl1.Controls.Add(this.dtpDenNgay);
            this.layoutControl1.Controls.Add(this.dtpTuNgay);
            this.layoutControl1.Location = new System.Drawing.Point(12, 12);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(634, 114);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // cbbNhomTS
            // 
            this.cbbNhomTS.FieldGroup = "";
            this.cbbNhomTS.FieldName = "";
            this.cbbNhomTS.Location = new System.Drawing.Point(435, 72);
            this.cbbNhomTS.Margin = new System.Windows.Forms.Padding(4);
            this.cbbNhomTS.Name = "cbbNhomTS";
            this.cbbNhomTS.Properties.AutoHeight = false;
            this.cbbNhomTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTS.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTS.Properties.NullText = "";
            this.cbbNhomTS.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTS.Properties.View = this.gridView1;
            this.cbbNhomTS.Size = new System.Drawing.Size(187, 30);
            this.cbbNhomTS.StyleController = this.layoutControl1;
            this.cbbNhomTS.TabIndex = 649;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // cbbLoaiTS
            // 
            this.cbbLoaiTS.FieldGroup = "";
            this.cbbLoaiTS.FieldName = "";
            this.cbbLoaiTS.Location = new System.Drawing.Point(129, 72);
            this.cbbLoaiTS.Margin = new System.Windows.Forms.Padding(4);
            this.cbbLoaiTS.Name = "cbbLoaiTS";
            this.cbbLoaiTS.Properties.AutoHeight = false;
            this.cbbLoaiTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoaiTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoaiTS.Properties.DisplayMember = "TenLoai";
            this.cbbLoaiTS.Properties.NullText = "";
            this.cbbLoaiTS.Properties.ValueMember = "ID_LoaiTaiSan";
            this.cbbLoaiTS.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbLoaiTS.Size = new System.Drawing.Size(185, 30);
            this.cbbLoaiTS.StyleController = this.layoutControl1;
            this.cbbLoaiTS.TabIndex = 650;
            this.cbbLoaiTS.EditValueChanged += new System.EventHandler(this.cbbLoaiTS_EditValueChanged);
            // 
            // ucSearchLookupEdit1View
            // 
            this.ucSearchLookupEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.ucSearchLookupEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ucSearchLookupEdit1View.Name = "ucSearchLookupEdit1View";
            this.ucSearchLookupEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.ucSearchLookupEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // cbbDonViChoMuon
            // 
            this.cbbDonViChoMuon.FieldGroup = "";
            this.cbbDonViChoMuon.FieldName = "";
            this.cbbDonViChoMuon.Location = new System.Drawing.Point(129, 38);
            this.cbbDonViChoMuon.Margin = new System.Windows.Forms.Padding(4);
            this.cbbDonViChoMuon.Name = "cbbDonViChoMuon";
            this.cbbDonViChoMuon.Properties.AutoHeight = false;
            this.cbbDonViChoMuon.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbDonViChoMuon.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbDonViChoMuon.Properties.DisplayMember = "TenDayDu";
            this.cbbDonViChoMuon.Properties.NullText = "";
            this.cbbDonViChoMuon.Properties.ValueMember = "ID_NhaCC";
            this.cbbDonViChoMuon.Properties.View = this.gridView5;
            this.cbbDonViChoMuon.Size = new System.Drawing.Size(493, 30);
            this.cbbDonViChoMuon.StyleController = this.layoutControl1;
            this.cbbDonViChoMuon.TabIndex = 649;
            // 
            // gridView5
            // 
            this.gridView5.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn12});
            this.gridView5.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView5.Name = "gridView5";
            this.gridView5.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView5.OptionsView.ShowGroupPanel = false;
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.EditValue = null;
            this.dtpDenNgay.Location = new System.Drawing.Point(435, 12);
            this.dtpDenNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpDenNgay.Properties.Mask.EditMask = "g";
            this.dtpDenNgay.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dtpDenNgay.Properties.VistaTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpDenNgay.Size = new System.Drawing.Size(187, 22);
            this.dtpDenNgay.StyleController = this.layoutControl1;
            this.dtpDenNgay.TabIndex = 649;
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.EditValue = null;
            this.dtpTuNgay.Location = new System.Drawing.Point(129, 12);
            this.dtpTuNgay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtpTuNgay.Properties.Mask.EditMask = "g";
            this.dtpTuNgay.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.dtpTuNgay.Properties.VistaTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dtpTuNgay.Size = new System.Drawing.Size(185, 22);
            this.dtpTuNgay.StyleController = this.layoutControl1;
            this.dtpTuNgay.TabIndex = 649;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItem4,
            this.layoutControlItem5});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(634, 114);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.dtpTuNgay;
            this.layoutControlItem1.CustomizationFormText = "Áp dụng từ ngày";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(306, 26);
            this.layoutControlItem1.Text = "Áp dụng từ ngày";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(114, 17);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.dtpDenNgay;
            this.layoutControlItem2.CustomizationFormText = "Áp dụng đến ngày";
            this.layoutControlItem2.Location = new System.Drawing.Point(306, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(308, 26);
            this.layoutControlItem2.Text = "Áp dụng đến ngày";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(114, 17);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.cbbDonViChoMuon;
            this.layoutControlItem3.CustomizationFormText = "Nhà cung cấp";
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 26);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(614, 34);
            this.layoutControlItem3.Text = "Nhà cung cấp";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(114, 17);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.cbbLoaiTS;
            this.layoutControlItem4.CustomizationFormText = "Loại tài sản";
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(306, 34);
            this.layoutControlItem4.Text = "Loại tài sản";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(114, 17);
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.cbbNhomTS;
            this.layoutControlItem5.CustomizationFormText = "Nhóm tài sản";
            this.layoutControlItem5.Location = new System.Drawing.Point(306, 60);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(308, 34);
            this.layoutControlItem5.Text = "Nhóm tài sản";
            this.layoutControlItem5.TextSize = new System.Drawing.Size(114, 17);
            // 
            // btnTaiMau
            // 
            this.btnTaiMau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTaiMau.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiMau.Appearance.Options.UseFont = true;
            this.btnTaiMau.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnTaiMau.Location = new System.Drawing.Point(10, 137);
            this.btnTaiMau.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaiMau.Name = "btnTaiMau";
            this.btnTaiMau.Size = new System.Drawing.Size(133, 27);
            this.btnTaiMau.TabIndex = 648;
            this.btnTaiMau.Text = "&Tải mẫu";
            this.btnTaiMau.Click += new System.EventHandler(this.btnTaiMau_Click);
            // 
            // btnImport
            // 
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnImport.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImport.Appearance.Options.UseFont = true;
            this.btnImport.Image = global::TNG_TaiSan.Properties.Resources.ico_Add;
            this.btnImport.Location = new System.Drawing.Point(146, 137);
            this.btnImport.Margin = new System.Windows.Forms.Padding(4);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(133, 27);
            this.btnImport.TabIndex = 647;
            this.btnImport.Text = "&Import";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(286, 143);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(283, 17);
            this.label1.TabIndex = 685;
            this.label1.Text = "Lưu ý: Giới hạn 1 lần import là 300 đầu mục";
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Nhóm tài sản";
            this.gridColumn2.FieldName = "TenNhomTS";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Loại tài sản";
            this.gridColumn1.FieldName = "TenLoai";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "Nhà cung cấp";
            this.gridColumn12.FieldName = "TenDayDu";
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 0;
            // 
            // frmImport_DonGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(655, 168);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnTaiMau);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.layoutControl1);
            this.Name = "frmImport_DonGia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Import Đơn Giá";
            this.Load += new System.EventHandler(this.frmImport_DonGia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoaiTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbDonViChoMuon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay.Properties.VistaTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpDenNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay.Properties.VistaTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtpTuNgay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private VSCM.Base.Controls.ucButton btnTaiMau;
        private VSCM.Base.Controls.ucButton btnImport;
        private DevExpress.XtraEditors.DateEdit dtpTuNgay;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.DateEdit dtpDenNgay;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbDonViChoMuon;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTS;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoaiTS;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private System.Windows.Forms.Label label1;
    }
}