namespace TNG_TaiSan.PheDuyet
{
    partial class frmDanhSachDuyetCaNhan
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhSachDuyetCaNhan));
            this.label1 = new System.Windows.Forms.Label();
            this.cbbLoai = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbKho = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnChoDuyet = new DevExpress.XtraEditors.SimpleButton();
            this.btnDaDuyet = new DevExpress.XtraEditors.SimpleButton();
            this.fgPheDuyet = new VSCM.Base.Controls.ucFlexGrid();
            this.btnTaiDuLieu = new DevExpress.XtraEditors.SimpleButton();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbKho.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgPheDuyet)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(5, 2);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 27);
            this.label1.TabIndex = 447;
            this.label1.Text = "Loại trình ký";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbLoai
            // 
            this.cbbLoai.FieldGroup = "";
            this.cbbLoai.FieldName = "";
            this.cbbLoai.Location = new System.Drawing.Point(5, 31);
            this.cbbLoai.Margin = new System.Windows.Forms.Padding(4);
            this.cbbLoai.Name = "cbbLoai";
            this.cbbLoai.Properties.AutoHeight = false;
            this.cbbLoai.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbLoai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbLoai.Properties.DisplayMember = "TenLoaiTrinh";
            this.cbbLoai.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbLoai.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbLoai.Properties.NullText = "";
            this.cbbLoai.Properties.ValueMember = "BangThongTin";
            this.cbbLoai.Properties.View = this.gridView2;
            this.cbbLoai.Size = new System.Drawing.Size(244, 25);
            this.cbbLoai.TabIndex = 448;
            this.cbbLoai.EditValueChanged += new System.EventHandler(this.cbbLoai_EditValueChanged);
            // 
            // gridView2
            // 
            this.gridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1});
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(371, 2);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(194, 27);
            this.label4.TabIndex = 445;
            this.label4.Text = "Kho";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbKho
            // 
            this.cbbKho.FieldGroup = "";
            this.cbbKho.FieldName = "";
            this.cbbKho.Location = new System.Drawing.Point(371, 31);
            this.cbbKho.Margin = new System.Windows.Forms.Padding(4);
            this.cbbKho.Name = "cbbKho";
            this.cbbKho.Properties.AutoHeight = false;
            this.cbbKho.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.cbbKho.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbKho.Properties.DisplayMember = "TenKho";
            this.cbbKho.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.cbbKho.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cbbKho.Properties.NullText = "";
            this.cbbKho.Properties.ValueMember = "ID_DMKhoTS";
            this.cbbKho.Properties.View = this.gridView1;
            this.cbbKho.Size = new System.Drawing.Size(195, 25);
            this.cbbKho.TabIndex = 446;
            this.cbbKho.EditValueChanged += new System.EventHandler(this.cbbKho_EditValueChanged);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn3});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(250, 31);
            this.cbbChiNhanh.Margin = new System.Windows.Forms.Padding(4);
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
            this.cbbChiNhanh.Properties.View = this.gridView3;
            this.cbbChiNhanh.Size = new System.Drawing.Size(119, 25);
            this.cbbChiNhanh.TabIndex = 444;
            this.cbbChiNhanh.EditValueChanged += new System.EventHandler(this.cbbChiNhanh_EditValueChanged);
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
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(250, 2);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 27);
            this.label3.TabIndex = 443;
            this.label3.Text = "Chi nhánh";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnChoDuyet
            // 
            this.btnChoDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Check1;
            this.btnChoDuyet.Location = new System.Drawing.Point(570, 31);
            this.btnChoDuyet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnChoDuyet.Name = "btnChoDuyet";
            this.btnChoDuyet.Size = new System.Drawing.Size(107, 25);
            this.btnChoDuyet.TabIndex = 449;
            this.btnChoDuyet.Text = "Chờ duyệt";
            this.btnChoDuyet.Click += new System.EventHandler(this.btnChoDuyet_Click);
            // 
            // btnDaDuyet
            // 
            this.btnDaDuyet.Image = global::TNG_TaiSan.Properties.Resources.ico_Check;
            this.btnDaDuyet.Location = new System.Drawing.Point(684, 31);
            this.btnDaDuyet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDaDuyet.Name = "btnDaDuyet";
            this.btnDaDuyet.Size = new System.Drawing.Size(107, 25);
            this.btnDaDuyet.TabIndex = 450;
            this.btnDaDuyet.Text = "Đã duyệt";
            this.btnDaDuyet.Click += new System.EventHandler(this.btnDaDuyet_Click);
            // 
            // fgPheDuyet
            // 
            this.fgPheDuyet.AllowFiltering = true;
            this.fgPheDuyet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.fgPheDuyet.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fgPheDuyet.ColumnInfo = resources.GetString("fgPheDuyet.ColumnInfo");
            this.fgPheDuyet.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fgPheDuyet.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fgPheDuyet.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fgPheDuyet.Location = new System.Drawing.Point(-3, 62);
            this.fgPheDuyet.Margin = new System.Windows.Forms.Padding(4);
            this.fgPheDuyet.Name = "fgPheDuyet";
            this.fgPheDuyet.Rows.Count = 1;
            this.fgPheDuyet.Rows.DefaultSize = 20;
            this.fgPheDuyet.Rows.MinSize = 18;
            this.fgPheDuyet.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row;
            this.fgPheDuyet.Size = new System.Drawing.Size(1116, 529);
            this.fgPheDuyet.StyleInfo = resources.GetString("fgPheDuyet.StyleInfo");
            this.fgPheDuyet.TabIndex = 451;
            this.fgPheDuyet.DoubleClick += new System.EventHandler(this.fgPheDuyet_DoubleClick);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(797, 30);
            this.btnTaiDuLieu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(104, 26);
            this.btnTaiDuLieu.TabIndex = 634;
            this.btnTaiDuLieu.Text = "Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Bảng thông tin";
            this.gridColumn1.FieldName = "TenLoaiTrinh";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Tên kho";
            this.gridColumn3.FieldName = "TenKho";
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 0;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // frmDanhSachDuyetCaNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 588);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.fgPheDuyet);
            this.Controls.Add(this.btnDaDuyet);
            this.Controls.Add(this.btnChoDuyet);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbLoai);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbbKho);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmDanhSachDuyetCaNhan";
            this.Text = "Danh sách duyệt";
            this.Load += new System.EventHandler(this.frmDanhSachDuyetCaNhan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbLoai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbKho.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fgPheDuyet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbLoai;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbKho;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.SimpleButton btnChoDuyet;
        private DevExpress.XtraEditors.SimpleButton btnDaDuyet;
        private VSCM.Base.Controls.ucFlexGrid fgPheDuyet;
        private DevExpress.XtraEditors.SimpleButton btnTaiDuLieu;
    }
}
