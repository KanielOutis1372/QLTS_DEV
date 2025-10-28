namespace TNG_TaiSan.KeToan.ChotKhauHaoThang
{
    partial class frmKT_ChotKhauHaoThang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmKT_ChotKhauHaoThang));
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label7 = new System.Windows.Forms.Label();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.fg_ChiTietChotKhauHao = new VSCM.Base.Controls.ucFlexGrid();
            this.fg_DanhSachChotKhauHao = new VSCM.Base.Controls.ucFlexGrid();
            this.cbbNhomTS = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label2 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTietChotKhauHao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSachChotKhauHao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(211, 29);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpDenNgay.TabIndex = 606;
            this.dtpDenNgay.Tag = "0";
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.dtpDenNgay_ValueChanged);
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(130, 29);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpTuNgay.TabIndex = 605;
            this.dtpTuNgay.Tag = "0";
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(129, 5);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(162, 22);
            this.label14.TabIndex = 604;
            this.label14.Text = "Ngày chốt";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(4, 29);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(2);
            this.cbbChiNhanh.Name = "cbbChiNhanh";
            this.cbbChiNhanh.Properties.AutoHeight = false;
            this.cbbChiNhanh.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbChiNhanh.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbChiNhanh.Properties.DisplayMember = "TenChiNhanh";
            this.cbbChiNhanh.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbChiNhanh.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbChiNhanh.Properties.NullText = "";
            this.cbbChiNhanh.Properties.ValueMember = "MaChiNhanh";
            this.cbbChiNhanh.Properties.View = this.gridView2;
            this.cbbChiNhanh.Size = new System.Drawing.Size(123, 21);
            this.cbbChiNhanh.TabIndex = 721;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(4, 5);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(123, 22);
            this.label7.TabIndex = 720;
            this.label7.Text = "Chi nhánh";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = global::TNG_TaiSan.Properties.Resources.ico_Update;
            this.btnTaiDuLieu.Location = new System.Drawing.Point(296, 27);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(92, 22);
            this.btnTaiDuLieu.TabIndex = 722;
            this.btnTaiDuLieu.Text = "Tải Dữ Liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // fg_ChiTietChotKhauHao
            // 
            this.fg_ChiTietChotKhauHao.AllowFiltering = true;
            this.fg_ChiTietChotKhauHao.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ChiTietChotKhauHao.ColumnInfo = resources.GetString("fg_ChiTietChotKhauHao.ColumnInfo");
            this.fg_ChiTietChotKhauHao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_ChiTietChotKhauHao.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ChiTietChotKhauHao.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ChiTietChotKhauHao.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ChiTietChotKhauHao.Location = new System.Drawing.Point(3, 18);
            this.fg_ChiTietChotKhauHao.Margin = new System.Windows.Forms.Padding(2);
            this.fg_ChiTietChotKhauHao.Name = "fg_ChiTietChotKhauHao";
            this.fg_ChiTietChotKhauHao.Rows.Count = 1;
            this.fg_ChiTietChotKhauHao.Rows.DefaultSize = 20;
            this.fg_ChiTietChotKhauHao.Rows.MinSize = 18;
            this.fg_ChiTietChotKhauHao.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_ChiTietChotKhauHao.Size = new System.Drawing.Size(1444, 459);
            this.fg_ChiTietChotKhauHao.StyleInfo = resources.GetString("fg_ChiTietChotKhauHao.StyleInfo");
            this.fg_ChiTietChotKhauHao.TabIndex = 724;
            // 
            // fg_DanhSachChotKhauHao
            // 
            this.fg_DanhSachChotKhauHao.AllowFiltering = true;
            this.fg_DanhSachChotKhauHao.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_DanhSachChotKhauHao.ColumnInfo = resources.GetString("fg_DanhSachChotKhauHao.ColumnInfo");
            this.fg_DanhSachChotKhauHao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fg_DanhSachChotKhauHao.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_DanhSachChotKhauHao.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_DanhSachChotKhauHao.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_DanhSachChotKhauHao.Location = new System.Drawing.Point(3, 18);
            this.fg_DanhSachChotKhauHao.Margin = new System.Windows.Forms.Padding(2);
            this.fg_DanhSachChotKhauHao.Name = "fg_DanhSachChotKhauHao";
            this.fg_DanhSachChotKhauHao.Rows.Count = 1;
            this.fg_DanhSachChotKhauHao.Rows.DefaultSize = 20;
            this.fg_DanhSachChotKhauHao.Rows.MinSize = 18;
            this.fg_DanhSachChotKhauHao.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fg_DanhSachChotKhauHao.Size = new System.Drawing.Size(1444, 210);
            this.fg_DanhSachChotKhauHao.StyleInfo = resources.GetString("fg_DanhSachChotKhauHao.StyleInfo");
            this.fg_DanhSachChotKhauHao.TabIndex = 725;
            this.fg_DanhSachChotKhauHao.Click += new System.EventHandler(this.fg_DanhSachChotKhauHao_Click);
            // 
            // cbbNhomTS
            // 
            this.cbbNhomTS.FieldGroup = "";
            this.cbbNhomTS.FieldName = "";
            this.cbbNhomTS.Location = new System.Drawing.Point(896, 28);
            this.cbbNhomTS.Name = "cbbNhomTS";
            this.cbbNhomTS.Properties.AutoHeight = false;
            this.cbbNhomTS.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbNhomTS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbNhomTS.Properties.DisplayMember = "TenNhomTS";
            this.cbbNhomTS.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbNhomTS.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbNhomTS.Properties.NullText = "";
            this.cbbNhomTS.Properties.ValueMember = "ID_NhomTaiSan";
            this.cbbNhomTS.Properties.View = this.gridView3;
            this.cbbNhomTS.Size = new System.Drawing.Size(128, 22);
            this.cbbNhomTS.TabIndex = 729;
            this.cbbNhomTS.Visible = false;
            // 
            // gridView3
            // 
            this.gridView3.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2});
            this.gridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView3.Name = "gridView3";
            this.gridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView3.OptionsView.ShowGroupPanel = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(896, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 22);
            this.label2.TabIndex = 728;
            this.label2.Text = "Nhóm tài sản";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Visible = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(4, 56);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Size = new System.Drawing.Size(1450, 715);
            this.splitContainer1.SplitterDistance = 231;
            this.splitContainer1.TabIndex = 730;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.fg_DanhSachChotKhauHao);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1450, 231);
            this.groupBox1.TabIndex = 726;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách chốt khấu hao tháng";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.fg_ChiTietChotKhauHao);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1450, 480);
            this.groupBox2.TabIndex = 725;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chi tiết chốt khấu hao tháng";
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Nhóm tài sản";
            this.gridColumn2.FieldName = "TenNhomTS";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Chi nhánh";
            this.gridColumn3.FieldName = "TenChiNhanh";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // frmKT_ChotKhauHaoThang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1454, 783);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.cbbNhomTS);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.label14);
            this.Name = "frmKT_ChotKhauHaoThang";
            this.Text = "Chốt khấu hao tháng";
            this.Load += new System.EventHandler(this.frmKT_ChotKhauHaoThang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ChiTietChotKhauHao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_DanhSachChotKhauHao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbNhomTS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label14;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private System.Windows.Forms.Label label7;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
        private VSCM.Base.Controls.ucFlexGrid fg_ChiTietChotKhauHao;
        private VSCM.Base.Controls.ucFlexGrid fg_DanhSachChotKhauHao;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbNhomTS;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}