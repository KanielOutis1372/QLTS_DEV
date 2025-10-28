namespace TNG_TaiSan.SuaChua.YeuCau
{
    partial class frmSC_ThucHienSuaChua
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSC_ThucHienSuaChua));
            this.btnHuyHoanThanh = new VSCM.Base.Controls.ucButton();
            this.btnHoanThanh = new VSCM.Base.Controls.ucButton();
            this.cbbChiNhanh = new VSCM.Base.Controls.ucSearchLookupEdit();
            this.gridView3 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTuNgay2 = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay2 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTenTaiSan = new VSCM.Base.Controls.ucTextBox();
            this.fg_ThucHien = new VSCM.Base.Controls.ucFlexGrid();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.xoáYêuCầuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTaiDuLieu = new VSCM.Base.Controls.ucButton();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCapNhat = new VSCM.Base.Controls.ucButton();
            this.cbbTrangThai = new DevExpress.XtraEditors.GridLookUpEdit();
            this.gridLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.txtSoMay = new VSCM.Base.Controls.ucTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlCanhBao = new DevExpress.XtraEditors.PanelControl();
            this.txtBaoDo = new DevExpress.XtraEditors.TextEdit();
            this.txtBaoVang = new DevExpress.XtraEditors.TextEdit();
            this.btnApDung = new VSCM.Base.Controls.ucButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTaiSan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThucHien)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCanhBao)).BeginInit();
            this.pnlCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoDo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoVang.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // btnHuyHoanThanh
            // 
            this.btnHuyHoanThanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHuyHoanThanh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuyHoanThanh.Appearance.Options.UseFont = true;
            this.btnHuyHoanThanh.Image = global::TNG_TaiSan.Properties.Resources.ico_Delete;
            this.btnHuyHoanThanh.Location = new System.Drawing.Point(86, 447);
            this.btnHuyHoanThanh.Name = "btnHuyHoanThanh";
            this.btnHuyHoanThanh.Size = new System.Drawing.Size(114, 22);
            this.btnHuyHoanThanh.TabIndex = 694;
            this.btnHuyHoanThanh.Text = "&Hủy Hoàn thành";
            this.btnHuyHoanThanh.Click += new System.EventHandler(this.btnHuyHoanThanh_Click);
            // 
            // btnHoanThanh
            // 
            this.btnHoanThanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHoanThanh.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHoanThanh.Appearance.Options.UseFont = true;
            this.btnHoanThanh.Image = global::TNG_TaiSan.Properties.Resources.ico_Check1;
            this.btnHoanThanh.Location = new System.Drawing.Point(86, 447);
            this.btnHoanThanh.Name = "btnHoanThanh";
            this.btnHoanThanh.Size = new System.Drawing.Size(114, 22);
            this.btnHoanThanh.TabIndex = 693;
            this.btnHoanThanh.Text = "&Hoàn thành";
            this.btnHoanThanh.Click += new System.EventHandler(this.btnHoanThanh_Click);
            // 
            // cbbChiNhanh
            // 
            this.cbbChiNhanh.FieldGroup = "";
            this.cbbChiNhanh.FieldName = "";
            this.cbbChiNhanh.Location = new System.Drawing.Point(2, 25);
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
            this.cbbChiNhanh.Size = new System.Drawing.Size(94, 22);
            this.cbbChiNhanh.TabIndex = 657;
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
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Chi nhánh";
            this.gridColumn2.FieldName = "TenChiNhanh";
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(2, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 22);
            this.label1.TabIndex = 656;
            this.label1.Text = "Chi nhánh";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(98, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 22);
            this.label3.TabIndex = 674;
            this.label3.Text = "Ngày yêu cầu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpTuNgay2
            // 
            this.dtpTuNgay2.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay2.Location = new System.Drawing.Point(98, 26);
            this.dtpTuNgay2.Name = "dtpTuNgay2";
            this.dtpTuNgay2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpTuNgay2.Size = new System.Drawing.Size(95, 20);
            this.dtpTuNgay2.TabIndex = 675;
            this.dtpTuNgay2.ValueChanged += new System.EventHandler(this.dtpTuNgay2_ValueChanged);
            // 
            // dtpDenNgay2
            // 
            this.dtpDenNgay2.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay2.Location = new System.Drawing.Point(194, 26);
            this.dtpDenNgay2.Name = "dtpDenNgay2";
            this.dtpDenNgay2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpDenNgay2.Size = new System.Drawing.Size(97, 20);
            this.dtpDenNgay2.TabIndex = 676;
            this.dtpDenNgay2.ValueChanged += new System.EventHandler(this.dtpDenNgay2_ValueChanged);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(292, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 22);
            this.label4.TabIndex = 687;
            this.label4.Text = "Tên tài sản";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTenTaiSan
            // 
            this.txtTenTaiSan.FieldGroup = "";
            this.txtTenTaiSan.FieldName = "";
            this.txtTenTaiSan.Location = new System.Drawing.Point(292, 25);
            this.txtTenTaiSan.Name = "txtTenTaiSan";
            this.txtTenTaiSan.Properties.AutoHeight = false;
            this.txtTenTaiSan.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtTenTaiSan.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtTenTaiSan.Properties.Name = "fProperties";
            this.txtTenTaiSan.Size = new System.Drawing.Size(167, 22);
            this.txtTenTaiSan.TabIndex = 688;
            this.txtTenTaiSan.Tag = "TenTaiSan";
            // 
            // fg_ThucHien
            // 
            this.fg_ThucHien.AllowFiltering = true;
            this.fg_ThucHien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fg_ThucHien.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
            this.fg_ThucHien.ColumnInfo = resources.GetString("fg_ThucHien.ColumnInfo");
            this.fg_ThucHien.ContextMenuStrip = this.contextMenuStrip1;
            this.fg_ThucHien.FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Heavy;
            this.fg_ThucHien.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.fg_ThucHien.KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross;
            this.fg_ThucHien.Location = new System.Drawing.Point(2, 53);
            this.fg_ThucHien.Name = "fg_ThucHien";
            this.fg_ThucHien.Rows.Count = 1;
            this.fg_ThucHien.Rows.DefaultSize = 20;
            this.fg_ThucHien.Rows.MinSize = 18;
            this.fg_ThucHien.SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.ListBox;
            this.fg_ThucHien.Size = new System.Drawing.Size(1396, 388);
            this.fg_ThucHien.StyleInfo = resources.GetString("fg_ThucHien.StyleInfo");
            this.fg_ThucHien.TabIndex = 691;
            this.fg_ThucHien.BeforeEdit += new C1.Win.C1FlexGrid.RowColEventHandler(this.fg_ThucHien_BeforeEdit);
            this.fg_ThucHien.Click += new System.EventHandler(this.fg_ThucHien_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.xoáYêuCầuToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(166, 176);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // xoáYêuCầuToolStripMenuItem
            // 
            this.xoáYêuCầuToolStripMenuItem.Name = "xoáYêuCầuToolStripMenuItem";
            this.xoáYêuCầuToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.xoáYêuCầuToolStripMenuItem.Text = "Xoá yêu cầu";
            this.xoáYêuCầuToolStripMenuItem.Click += new System.EventHandler(this.xoáYêuCầuToolStripMenuItem_Click);
            // 
            // btnTaiDuLieu
            // 
            this.btnTaiDuLieu.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaiDuLieu.Appearance.Options.UseFont = true;
            this.btnTaiDuLieu.Image = ((System.Drawing.Image)(resources.GetObject("btnTaiDuLieu.Image")));
            this.btnTaiDuLieu.Location = new System.Drawing.Point(734, 23);
            this.btnTaiDuLieu.Name = "btnTaiDuLieu";
            this.btnTaiDuLieu.Size = new System.Drawing.Size(76, 20);
            this.btnTaiDuLieu.TabIndex = 692;
            this.btnTaiDuLieu.Text = "&Tải dữ liệu";
            this.btnTaiDuLieu.Click += new System.EventHandler(this.btnTaiDuLieu_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(598, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 22);
            this.label2.TabIndex = 380;
            this.label2.Text = "Trạng thái";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapNhat.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhat.Appearance.Options.UseFont = true;
            this.btnCapNhat.Image = global::TNG_TaiSan.Properties.Resources.ico_Edit;
            this.btnCapNhat.Location = new System.Drawing.Point(3, 447);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(80, 22);
            this.btnCapNhat.TabIndex = 645;
            this.btnCapNhat.Text = "&Cập nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.Location = new System.Drawing.Point(599, 25);
            this.cbbTrangThai.Margin = new System.Windows.Forms.Padding(2);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cbbTrangThai.Properties.DisplayMember = "TenDanhMuc";
            this.cbbTrangThai.Properties.NullText = "[Chọn trạng thái]";
            this.cbbTrangThai.Properties.ValueMember = "ID";
            this.cbbTrangThai.Properties.View = this.gridLookUpEdit1View;
            this.cbbTrangThai.Size = new System.Drawing.Size(132, 20);
            this.cbbTrangThai.TabIndex = 381;
            this.cbbTrangThai.EditValueChanged += new System.EventHandler(this.cbbTrangThai_EditValueChanged);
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
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Trạng thái";
            this.gridColumn1.FieldName = "TenDanhMuc";
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.OptionsFilter.AutoFilterCondition = DevExpress.XtraGrid.Columns.AutoFilterCondition.Contains;
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            // 
            // txtSoMay
            // 
            this.txtSoMay.FieldGroup = "";
            this.txtSoMay.FieldName = "";
            this.txtSoMay.Location = new System.Drawing.Point(461, 25);
            this.txtSoMay.Name = "txtSoMay";
            this.txtSoMay.Properties.AutoHeight = false;
            this.txtSoMay.Properties.LookAndFeel.SkinName = "Office 2010 Silver";
            this.txtSoMay.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.txtSoMay.Properties.Name = "fProperties";
            this.txtSoMay.Size = new System.Drawing.Size(136, 22);
            this.txtSoMay.TabIndex = 700;
            this.txtSoMay.Tag = "SoMay";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(236)))));
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(461, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 22);
            this.label7.TabIndex = 699;
            this.label7.Text = "Số máy";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCanhBao
            // 
            this.pnlCanhBao.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlCanhBao.Controls.Add(this.txtBaoDo);
            this.pnlCanhBao.Controls.Add(this.txtBaoVang);
            this.pnlCanhBao.Controls.Add(this.btnApDung);
            this.pnlCanhBao.Controls.Add(this.label5);
            this.pnlCanhBao.Controls.Add(this.label6);
            this.pnlCanhBao.Location = new System.Drawing.Point(1153, 6);
            this.pnlCanhBao.Name = "pnlCanhBao";
            this.pnlCanhBao.Size = new System.Drawing.Size(245, 44);
            this.pnlCanhBao.TabIndex = 695;
            // 
            // txtBaoDo
            // 
            this.txtBaoDo.Location = new System.Drawing.Point(116, 23);
            this.txtBaoDo.Name = "txtBaoDo";
            this.txtBaoDo.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaoDo.Properties.Appearance.Options.UseFont = true;
            this.txtBaoDo.Properties.Mask.EditMask = "n0";
            this.txtBaoDo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBaoDo.Size = new System.Drawing.Size(45, 18);
            this.txtBaoDo.TabIndex = 651;
            // 
            // txtBaoVang
            // 
            this.txtBaoVang.Location = new System.Drawing.Point(116, 4);
            this.txtBaoVang.Name = "txtBaoVang";
            this.txtBaoVang.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaoVang.Properties.Appearance.Options.UseFont = true;
            this.txtBaoVang.Properties.Mask.EditMask = "n0";
            this.txtBaoVang.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.txtBaoVang.Size = new System.Drawing.Size(45, 18);
            this.txtBaoVang.TabIndex = 650;
            // 
            // btnApDung
            // 
            this.btnApDung.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnApDung.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApDung.Appearance.Options.UseFont = true;
            this.btnApDung.Location = new System.Drawing.Point(175, 10);
            this.btnApDung.Name = "btnApDung";
            this.btnApDung.Size = new System.Drawing.Size(62, 25);
            this.btnApDung.TabIndex = 649;
            this.btnApDung.Text = "&Áp dụng";
            this.btnApDung.Click += new System.EventHandler(this.btnApDung_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(0, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "Cảnh báo đỏ (phút)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(0, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Cảnh báo vàng (phút)";
            // 
            // frmSC_ThucHienSuaChua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 473);
            this.Controls.Add(this.txtSoMay);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.pnlCanhBao);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbbTrangThai);
            this.Controls.Add(this.btnHuyHoanThanh);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnHoanThanh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbChiNhanh);
            this.Controls.Add(this.btnTaiDuLieu);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.fg_ThucHien);
            this.Controls.Add(this.dtpTuNgay2);
            this.Controls.Add(this.txtTenTaiSan);
            this.Controls.Add(this.dtpDenNgay2);
            this.Controls.Add(this.label4);
            this.Name = "frmSC_ThucHienSuaChua";
            this.Text = "frmSC_ThucHienSuaChua";
            this.Load += new System.EventHandler(this.frmSC_ThucHienSuaChua_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbbChiNhanh.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenTaiSan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fg_ThucHien)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cbbTrangThai.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoMay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCanhBao)).EndInit();
            this.pnlCanhBao.ResumeLayout(false);
            this.pnlCanhBao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoDo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBaoVang.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private VSCM.Base.Controls.ucButton btnHuyHoanThanh;
        private VSCM.Base.Controls.ucButton btnHoanThanh;
        private VSCM.Base.Controls.ucSearchLookupEdit cbbChiNhanh;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTuNgay2;
        private System.Windows.Forms.DateTimePicker dtpDenNgay2;
        private System.Windows.Forms.Label label4;
        private VSCM.Base.Controls.ucTextBox txtTenTaiSan;
        private VSCM.Base.Controls.ucFlexGrid fg_ThucHien;
        private VSCM.Base.Controls.ucButton btnTaiDuLieu;
        private System.Windows.Forms.Label label2;
        private VSCM.Base.Controls.ucButton btnCapNhat;
        private DevExpress.XtraEditors.GridLookUpEdit cbbTrangThai;
        private DevExpress.XtraGrid.Views.Grid.GridView gridLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraEditors.PanelControl pnlCanhBao;
        private DevExpress.XtraEditors.TextEdit txtBaoDo;
        private DevExpress.XtraEditors.TextEdit txtBaoVang;
        private VSCM.Base.Controls.ucButton btnApDung;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem xoáYêuCầuToolStripMenuItem;
        private VSCM.Base.Controls.ucTextBox txtSoMay;
        private System.Windows.Forms.Label label7;

    }
}