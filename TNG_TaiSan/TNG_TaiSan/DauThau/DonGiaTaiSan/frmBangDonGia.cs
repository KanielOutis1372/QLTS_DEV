using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Enumeration;
using TNG_SYSDB;
using C1.Win.C1List;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;

namespace TNG_TaiSan.DauThau.DonGiaTaiSan
{
    public partial class frmBangDonGia : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmBangDonGia()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter.AddFilterControl(txtTenNhaCC);
            fg.AllowEditing = true;
        }

        #region TẢI DỮ LIỆU
        private void frmBangDonGIa_Load(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            cbbLoaiTS.EditValueChanged -= cbbLoaiTS_EditValueChanged;
            cbbNhomTS.EditValueChanged -= cbbNhomTS_EditValueChanged;
            var dtnow = GlobalModuls.Global.NgayLV();
            dateNgayApDung.EditValue = dtnow;
            Load_ccbLoaiTS();
            Load_cbbNhomTS();
            Load_fg();
            fg.AutoSizeRows();
            AllowControl(false);
            cbbLoaiTS.EditValueChanged += cbbLoaiTS_EditValueChanged;
            cbbNhomTS.EditValueChanged += cbbNhomTS_EditValueChanged;
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_cbbNhomTS()
        {
            var dt = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue.ToString()));
            DataRow row = dt.NewRow();
            row[0] = 0;
            row[1] = "Tất cả";
            dt.Rows.InsertAt(row, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.EditValue = 0;
        } 

        private void Load_fg()
        {
            clsDT_ChaoGia chaoGia = new clsDT_ChaoGia();
            DataTable dtChaoGia = chaoGia.DonGiaApDung(Convert.ToDateTime(dateNgayApDung.EditValue)
                                                        , Convert.ToInt32(cbbLoaiTS.EditValue)
                                                        , Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(dtChaoGia, true);
            fg.SetSTT(true);
            Load_DanhSachChungLoai();
            Load_DanhSachNhaCC();
        } 

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            var dtRow = dtTS.NewRow();
            dtRow[0] = 0;
            dtRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(dtRow, 0);
            cbbLoaiTS.Properties.DataSource = dtTS;
            cbbLoaiTS.EditValue = 0;
        }
  
        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_cbbNhomTS();
            Load_fg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            Load_fg();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_DanhSachChungLoai()
        {
            var dt = new clsDM_ChungLoaiTS().DBDanhSachChungLoai(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));

            // Tạo GridLookUpEdit
            GridLookUpEdit comboChungLoai = new GridLookUpEdit();
            comboChungLoai.Properties.DataSource = dt;
            comboChungLoai.Properties.DisplayMember = "TenTaiSan";  // Hiển thị cột "TenViTri"
            comboChungLoai.Properties.ValueMember = "ID_ChungLoaiTS";          // Lưu giá trị cột "ID"
            comboChungLoai.Properties.PopupFormSize = new Size(400, 250);
            comboChungLoai.Properties.NullText = "";
            comboChungLoai.Properties.ImmediatePopup = true;  // Giữ popup mở khi nhập
            comboChungLoai.Properties.TextEditStyle = TextEditStyles.Standard;
            comboChungLoai.Properties.PopupFilterMode = PopupFilterMode.Contains;

            // Tạo GridView cho GridLookUpEdit
            GridView gridView = new GridView();
            gridView.OptionsView.ShowAutoFilterRow = true; // 🔥 Bật tìm kiếm dưới header
            gridView.OptionsFind.AllowFindPanel = false;   // ❌ Ẩn thanh tìm kiếm trên cùng
            gridView.OptionsBehavior.Editable = false;     // Không cho phép chỉnh sửa

            // Thêm cột vào GridView
            GridColumn colTenTaiSan = gridView.Columns.AddField("TenTaiSan");
            colTenTaiSan.Caption = "Chủng loại";
            colTenTaiSan.Visible = true;
            colTenTaiSan.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng

            GridColumn colKyHieu = gridView.Columns.AddField("KyHieu");
            colKyHieu.Caption = "Ký hiệu";
            colKyHieu.Visible = true;
            colKyHieu.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng

            GridColumn colDVT = gridView.Columns.AddField("DonViTinh");
            colDVT.Caption = "ĐVT";
            colDVT.Visible = true;
            colDVT.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng

            GridColumn colID = gridView.Columns.AddField("ID_ChungLoaiTS");
            colID.Caption = "ID_ChungLoaiTS";
            colID.Visible = false; // Ẩn cột ID

            // Gán GridView vào GridLookUpEdit
            comboChungLoai.Properties.View = gridView;

            // Xử lý khi chọn giá trị
            comboChungLoai.Closed += (s, e) =>
            {
                try
                {
                    GridLookUpEdit editor = (GridLookUpEdit)s;
                    object selectedValue = editor.EditValue;
                    string selectedText = editor.Text.Trim();

                    DataRow[] foundRows = dt.Select("ID_ChungLoaiTS = '" + selectedValue + "'");
                    if (foundRows.Length > 0)
                    {
                        DataRow row = foundRows[0];
                        fg.SetData(fg.RowSel, "ID_ChungLoaiTS", selectedValue);
                        fg.SetData(fg.RowSel, "KyHieu", row["KyHieu"]);
                        fg.SetData(fg.RowSel, "DonViTinh", row["DonViTinh"]);
                    }
                    else
                    {
                        fg.SetData(fg.RowSel, "ID_ChungLoaiTS", selectedText);
                        editor.EditValue = null;
                    }
                    gridView.ClearColumnsFilter();
                    fg.AutoSizeRows();
                }
                catch { }
            };

            comboChungLoai.ProcessNewValue += (s, e) =>
            {
                GridLookUpEdit editor = (GridLookUpEdit)s;
                string enteredText = e.DisplayValue.ToString().Trim();
                if (enteredText == "")
                {
                    fg.SetData(fg.RowSel, "ID_ChungLoaiTS", "");
                    fg.SetData(fg.RowSel, "KyHieu", "");
                    fg.SetData(fg.RowSel, "DonViTinh", "");
                }
                fg.AutoSizeRows();
            };

            // Căn giữa tiêu đề cột
            gridView.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // Gán vào cột trong C1FlexGrid
            fg.Cols["TenTaiSan"].Editor = comboChungLoai;
        }

        private void Load_DanhSachNhaCC()
        {
            var dt = new clsDM_NhaCungCap().DanhSach();

            // Tạo GridLookUpEdit
            GridLookUpEdit comboNhaCC = new GridLookUpEdit();
            comboNhaCC.Properties.DataSource = dt;
            comboNhaCC.Properties.DisplayMember = "TenDayDu";  // Hiển thị cột "TenViTri"
            comboNhaCC.Properties.ValueMember = "ID_NhaCC";          // Lưu giá trị cột "ID"
            comboNhaCC.Properties.PopupFormSize = new Size(200, 250);
            comboNhaCC.Properties.NullText = "";
            comboNhaCC.Properties.ImmediatePopup = true;  // Giữ popup mở khi nhập
            comboNhaCC.Properties.TextEditStyle = TextEditStyles.Standard;
            comboNhaCC.Properties.PopupFilterMode = PopupFilterMode.Contains;

            // Tạo GridView cho GridLookUpEdit
            GridView gridView = new GridView();
            gridView.OptionsView.ShowAutoFilterRow = true; // 🔥 Bật tìm kiếm dưới header
            gridView.OptionsFind.AllowFindPanel = false;   // ❌ Ẩn thanh tìm kiếm trên cùng
            gridView.OptionsBehavior.Editable = false;     // Không cho phép chỉnh sửa

            // Thêm cột vào GridView
            GridColumn colTenNhaCC = gridView.Columns.AddField("TenDayDu");
            colTenNhaCC.Caption = "Nhà cung cấp";
            colTenNhaCC.Visible = true;
            colTenNhaCC.OptionsFilter.AutoFilterCondition = AutoFilterCondition.Contains; // 🔥 Tìm kiếm gần đúng
            
            GridColumn colID = gridView.Columns.AddField("ID_NhaCC");
            colID.Caption = "ID_NhaCC";
            colID.Visible = false; // Ẩn cột ID

            // Gán GridView vào GridLookUpEdit
            comboNhaCC.Properties.View = gridView;

            // Xử lý khi chọn giá trị
            comboNhaCC.Closed += (s, e) =>
            {
                try
                {
                    GridLookUpEdit editor = (GridLookUpEdit)s;
                    object selectedValue = editor.EditValue;
                    string selectedText = editor.Text.Trim();

                    DataRow[] foundRows = dt.Select("ID_NhaCC = '" + selectedValue + "'");
                    if (foundRows.Length > 0)
                    {
                        DataRow row = foundRows[0];
                        fg.SetData(fg.RowSel, "ID_NhaCC", selectedValue);
                    }
                    else
                    {
                        fg.SetData(fg.RowSel, "ID_NhaCC", selectedText);
                        editor.EditValue = null;
                    }
                    gridView.ClearColumnsFilter();
                    fg.AutoSizeRows();
                }
                catch { }
            };

            comboNhaCC.ProcessNewValue += (s, e) =>
            {
                GridLookUpEdit editor = (GridLookUpEdit)s;
                string enteredText = e.DisplayValue.ToString().Trim();
                if (enteredText == "")
                {
                    fg.SetData(fg.RowSel, "ID_NhaCC", "");
                }
                fg.AutoSizeRows();
            };

            // Căn giữa tiêu đề cột
            gridView.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            // Gán vào cột trong C1FlexGrid
            fg.Cols["TenNhaCC"].Editor = comboNhaCC;
        }

        #endregion

        #region GROUP
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNCC"].Index, fg.Cols["TenNCC"].Index, 1, "Nhà cung cấp: {0}");
            //fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes; 

            
        } 
        #endregion
         
        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            frmImport_DonGia frm = new frmImport_DonGia();
            frm.Show();
        }

        private void ctxThemDong_Click(object sender, EventArgs e)
        {
            int rowIndex = fg.Rows.Count;
            fg.Rows.Insert(rowIndex);
            fg.SetSTT();
        }

        private void ctxXoaDonGia_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Xóa đơn giá áp dụng ?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                try
                {
                    int iID = fg.GetIntValue(fg.RowSel, "ID");
                    new clsDT_ChaoGia().DonGiaApDung_Delete(iID);
                    Load_fg();
                    new Alert().ShowSuccess("Xóa thành công!");
                }
                catch (Exception)
                {
                    new Alert().ShowError("Đã xảy ra lỗi!!!");
                }
            }
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            if (fg.GetDataDisplay(e.Row, "ID") != "")
            {
                fg.SetData(e.Row, "IsUpdate", true);
            }

            if (fg.GetIntValue(e.Row, "DonGia") < 0)
            {
                fg.SetData(e.Row, "DonGia", 0);
                MessageBox.Show("Đơn giá không được âm!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingSave();
        }

        private void HandlingSave()
        {
            try
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                // validate
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    if (fg.GetDataDisplay(i, "TenTaiSan") == "")
                    {
                        MessageBox.Show("Chủng loại trống tại dòng " + fg.GetIntValue(i, "STT") + "!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        VSCM.Base.Forms.WaitForm.CloseForm();
                        return;
                    }
                }

                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    if (fg.Rows[i].IsNode) continue;
                    int iID = fg.GetIntValue(i, "ID");
                    int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    if (iID_ChungLoaiTS == 0) return;
                    int iID_NhaCC = fg.GetIntValue(i, "ID_NhaCC");
                    DateTime daApDungTuNgay = Convert.ToDateTime(fg.GetDataDisplay(i, "ApDungTuNgay"));
                    DateTime daApDungDenNgay = Convert.ToDateTime(fg.GetDataDisplay(i, "ApDungDenNgay"));
                    int iDonGia = fg.GetIntValue(i, "DonGia");
                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    if (!fg.GetBoolValue(i, "IsUpdate") && iID == 0)
                    {
                        new clsDT_ChaoGia().DonGiaApDung_Insert(iID_ChungLoaiTS, iID_NhaCC, iDonGia, daApDungTuNgay, daApDungDenNgay, sGhiChu);
                    }
                    else
                    {
                        new clsDT_ChaoGia().DonGiaApDung_Update(iID, iID_ChungLoaiTS, iID_NhaCC, iDonGia, daApDungTuNgay, daApDungDenNgay, sGhiChu);
                    }
                }

                new Alert().ShowSuccess("Đã cập nhật!");
                Load_fg();
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
            catch
            {
                VSCM.Base.Forms.WaitForm.CloseForm();
                new Alert().ShowError("Đã xảy ra lỗi!!!");
            }
        }

        private void AllowControl(bool b)
        {
            btnCapNhat.Visible = !b;
            btnHuy.Visible = b;
            ctxThemDong.Visible = b;
            ctxXoaDonGia.Visible = b;
            fg.AllowEditing = b;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            AllowControl(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            AllowControl(false);
        }
    }
}
