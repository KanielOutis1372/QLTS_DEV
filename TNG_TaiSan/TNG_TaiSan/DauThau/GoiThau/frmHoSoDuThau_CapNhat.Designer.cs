namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    partial class frmHoSoDuThau_CapNhat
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
            this.txtThongTin = new VSCM.Base.Controls.ucTextBox();
            this.cbbNhaCC = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.ucSearchLookupEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.dtpThoiGianNop = new System.Windows.Forms.DateTimePicker();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnHuy = new VSCM.Base.Controls.ucButton();
            this.btnLuu = new VSCM.Base.Controls.ucButton();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtThongTin.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhaCC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.txtThongTin);
            this.layoutControl1.Controls.Add(this.cbbNhaCC);
            this.layoutControl1.Controls.Add(this.dtpThoiGianNop);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(787, 142);
            this.layoutControl1.TabIndex = 3;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // txtThongTin
            // 
            this.txtThongTin.FieldGroup = "";
            this.txtThongTin.FieldName = "";
            this.txtThongTin.Location = new System.Drawing.Point(105, 38);
            this.txtThongTin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtThongTin.Name = "txtThongTin";
            this.txtThongTin.Properties.AutoHeight = false;
            this.txtThongTin.Properties.Name = "fProperties";
            this.txtThongTin.Size = new System.Drawing.Size(670, 92);
            this.txtThongTin.StyleController = this.layoutControl1;
            this.txtThongTin.TabIndex = 10;
            // 
            // cbbNhaCC
            // 
            this.cbbNhaCC.FieldGroup = "";
            this.cbbNhaCC.FieldName = "";
            this.cbbNhaCC.Location = new System.Drawing.Point(105, 12);
            this.cbbNhaCC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbbNhaCC.Name = "cbbNhaCC";
            this.cbbNhaCC.Properties.AutoHeight = false;
            this.cbbNhaCC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhaCC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhaCC.Properties.DisplayMember = "TenDayDu";
            this.cbbNhaCC.Properties.NullText = "";
            this.cbbNhaCC.Properties.ValueMember = "ID_NhaCC";
            this.cbbNhaCC.Properties.View = this.ucSearchLookupEdit1View;
            this.cbbNhaCC.Size = new System.Drawing.Size(285, 22);
            this.cbbNhaCC.StyleController = this.layoutControl1;
            this.cbbNhaCC.TabIndex = 8;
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
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Nhà cung cấp";
            this.gridColumn1.FieldName = "TenDayDu";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // dtpThoiGianNop
            // 
            this.dtpThoiGianNop.CustomFormat = "dd/MM/yyyy";
            this.dtpThoiGianNop.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThoiGianNop.Location = new System.Drawing.Point(487, 12);
            this.dtpThoiGianNop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpThoiGianNop.Name = "dtpThoiGianNop";
            this.dtpThoiGianNop.Size = new System.Drawing.Size(288, 22);
            this.dtpThoiGianNop.TabIndex = 7;
            this.dtpThoiGianNop.Value = new System.DateTime(2022, 4, 22, 11, 28, 18, 0);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem6,
            this.layoutControlItem4,
            this.layoutControlItem2});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(787, 142);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.txtThongTin;
            this.layoutControlItem6.CustomizationFormText = "Thông tin:";
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 26);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(767, 96);
            this.layoutControlItem6.Text = "Thông tin:";
            this.layoutControlItem6.TextSize = new System.Drawing.Size(90, 16);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.cbbNhaCC;
            this.layoutControlItem4.CustomizationFormText = "layoutControlItem4";
            this.layoutControlItem4.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(382, 26);
            this.layoutControlItem4.Text = "Nhà cung cấp:";
            this.layoutControlItem4.TextSize = new System.Drawing.Size(90, 17);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.dtpThoiGianNop;
            this.layoutControlItem2.CustomizationFormText = "Thời gian nộp:";
            this.layoutControlItem2.Location = new System.Drawing.Point(382, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(385, 26);
            this.layoutControlItem2.Text = "Thời gian nộp:";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(90, 17);
            // 
            // btnHuy
            // 
            this.btnHuy.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Appearance.Options.UseFont = true;
            this.btnHuy.Image = global::TNG_TaiSan.Properties.Resources.ico_Back;
            this.btnHuy.Location = new System.Drawing.Point(128, 139);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(114, 25);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Huỷ";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Appearance.Options.UseFont = true;
            this.btnLuu.Image = global::TNG_TaiSan.Properties.Resources.ico_Save;
            this.btnLuu.Location = new System.Drawing.Point(10, 139);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(114, 25);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // frmHoSoDuThau_CapNhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 170);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.layoutControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmHoSoDuThau_CapNhat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmHoSoDuThau_CapNhat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtThongTin.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhaCC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ucSearchLookupEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnHuy;
        private VSCM.Base.Controls.ucButton btnLuu;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private VSCM.Base.Controls.ucTextBox txtThongTin;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhaCC;
        private DevExpress.XtraGrid.Views.Grid.GridView ucSearchLookupEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.DateTimePicker dtpThoiGianNop;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
    }
}