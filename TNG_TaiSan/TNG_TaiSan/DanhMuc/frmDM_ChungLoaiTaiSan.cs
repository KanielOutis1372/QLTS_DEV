using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using System.Text.RegularExpressions;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_ChungLoaiTaiSan : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public bool m_bXoa = false;
        public frmDM_ChungLoaiTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTK_TenTS);
            m_oFilter.AddFilterControl(txtTK_KyHieu);

            //btnThemMoi.KiemTraChucNang(358);
            //btnCapNhat.KiemTraChucNang(358);
            //btnXoa.KiemTraChucNang(359);
            //btnTaiMau.KiemTraChucNang(195);
            //btnImport.KiemTraChucNang(196);
        }

        private void frmDM_ChungLoaiTaiSan_Load(object sender, EventArgs e)
        {
            Load_ccbLoaiTS();
        }

        private void Load_ccbNhomTS()
        {
            clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
            DataTable dt = nhom.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.EditValue = 0;
        }
        private void LoadDanhSach()
        {
            clsDM_Append cls = new clsDM_Append();
            DataTable dt = cls.GetChungLoai_By_LoaiAndNhom(Convert.ToInt32(cbbNhomTS.EditValue), Convert.ToInt32(cbbLoaiTS.EditValue));
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.FlexGrid_RemoveZero("SL_TaiSan", "SL_TaiSan");
            fg.AddSummaryRowAuto();

            //for (int i = 2; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetIntValue(i, "SL_TaiSan") == 0)
            //    {
            //        fg.Rows[i].Visible = false;
            //    }
            //}

            //Grouping_fg();
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            //DataRow newRow = dtTS.NewRow();
            //newRow[0] = 0;
            //newRow[1] = "Tất cả";
            //dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTS.Properties.DataSource = dtTS;
            cbbLoaiTS.EditValue = 3;
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
            fg.FlexGrid_AddGrandTotalRow("TenTaiSan", "Tổng");
            //fg.Subtotal(AggregateEnum.Count, 0, -1, fg.Cols["TenTaiSan"].Index, "Tổng");
        }

        private void btnThemMoi_Click_1(object sender, EventArgs e)
        {
            frmChungLoaiTS_them frmThem = new frmChungLoaiTS_them();
            //frmThem.idLoaiTS = Convert.ToInt32(cbbLoaiTS.EditValue);
            frmThem.Show();
            LoadDanhSach();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá những chủng loại đã chọn??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
                cls.Xoa(fg.GetIntValue(fg.Row, "ID_ChungLoaiTS"));
                new Alert().ShowSuccess("Xóa thành công");
                LoadDanhSach();
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    if (MessageBox.Show("Bạn có chắc chắn muốn xoá những chủng loại đã chọn??", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            //    {
            //        for (int i = fg.Rows.Count - 1; i > 0; i--)
            //        {
            //            if (fg.Rows[i].Selected == true)
            //            {
            //                var cls = new clsDM_Append();
            //                cls.DM_ChungLoaiTS_Delete_append(fg.GetIntValue(i, "ID_ChungLoaiTS"));
            //            }
            //        }
            //        fg.DeleteSelectedRows();
            //        new Alert().ShowSuccess("Xóa thành công");
            //    }
            //}
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_ccbNhomTS();
            LoadDanhSach();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn chủng loại cập nhật !!");
                return;
            }
            frmChungLoai_Sua frmSua = new frmChungLoai_Sua();
            frmSua.iD_ChungLoai = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
            frmSua.m_idAnh1 = Convert.ToString(fg.GetData(fg.Row, "Anh1"));
            frmSua.ShowDialog();
            LoadDanhSach();
        }

        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            if (m_bXoa == true)
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }

        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Cols[fg.Col].Name == "SL_TaiSan")
            {
                if (Convert.ToInt32(cbbLoaiTS.EditValue) == 0 || Convert.ToInt32(cbbNhomTS.EditValue) == 0)
                {
                    MessageBox.Show("Mời chọn loại tài sản/nhóm tài sản");
                    return;
                }
                frmChungLoaiTS_DongBoChungLoai frm = new frmChungLoaiTS_DongBoChungLoai();
                frm.idLoaiTS = Convert.ToInt32(cbbLoaiTS.EditValue);
                frm.idNhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
                frm.idChungLoai = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
                frm.Show();
            }
            else
            {
                if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
                {
                    return;
                }
                frmChungLoai_Sua frmSua = new frmChungLoai_Sua();
                frmSua.iD_ChungLoai = fg.GetIntValue(fg.Row, "ID_ChungLoaiTS");
                frmSua.m_idAnh1 = Convert.ToString(fg.GetData(fg.Row, "Anh1"));
                frmSua.ShowDialog();
                LoadDanhSach();
            }

        }

        private void btnTaiMau_Click(object sender, EventArgs e)
        {
            //DataTable excelTable = new clsDM_NhomTaiSan().SelectAll();
            //excelTable.Columns.Add("TenTaiSan", typeof(String));
            //excelTable.Columns.Add("KyHieu", typeof(String));
            //excelTable.Columns.Add("GhiChu", typeof(String));
            DataTable excelTable = new DataTable();
            excelTable.Columns.Add("TenTaiSan", typeof(String));
            excelTable.Columns.Add("KyHieu", typeof(String));
            excelTable.Columns.Add("DonViTinh", typeof(String));
            excelTable.Columns.Add("HangSanXuat", typeof(String));
            excelTable.Columns.Add("QuyCach", typeof(String));
            
            string[] selectedColumns = new[] { 
                "TenTaiSan",
                "KyHieu",
                "DonViTinh", 
                "HangSanXuat",
                "QuyCach"
            };
            DataTable dt = new DataView(excelTable).ToTable(false, selectedColumns);
            new ExcelPlugin().ExportToExcel(dt, "Import_DM_ChungLoaiTS");
        }

        private string ReplaceSpace(string input) 
        {
            return Regex.Replace(input.Trim(), @"\s+", " ");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            string sLoaiTaiSan = cbbLoaiTS.Text;
            string sNhomTaiSan = cbbNhomTS.Text;

            int iID_LoaiTaiSan = Convert.ToInt32(cbbLoaiTS.EditValue);
            int iID_NhomTaiSan = Convert.ToInt32(cbbNhomTS.EditValue);

            if (iID_LoaiTaiSan == 0 || iID_NhomTaiSan == 0)
            {
                MessageBox.Show("Chọn loại tài sản && Nhóm tài sản cụ thể!!!");
                return;
            }
            
            DialogResult result = MessageBox.Show("Import chủng loại với: Loại tài sản: \"" + sLoaiTaiSan + "\"; Nhóm tài sản: \"" + sNhomTaiSan + "\"", "Import chủng loại?"
                , MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
                if (dataExcel == null) { return; }
                int ID_NhomTaiSan = Convert.ToInt32(cbbNhomTS.EditValue);
                string sNguoiTao = GlobalModuls.Global.glbUName;
                foreach (DataRow row in dataExcel.Rows)
                {
                    string TenTaiSan = ReplaceSpace(row["TenTaiSan"].ToString());
                    string KyHieu = ReplaceSpace(row["KyHieu"].ToString());
                    string DonViTinh = ReplaceSpace(row["DonViTinh"].ToString());
                    string HangSanXuat = ReplaceSpace(row["HangSanXuat"].ToString());
                    string QuyCach = ReplaceSpace(row["QuyCach"].ToString());
                    var cls = new clsDM_ChungLoaiTS();
                    cls.pr_DM_ChungLoaiTS_Import_v2(ID_NhomTaiSan, TenTaiSan, KyHieu, DonViTinh, HangSanXuat, QuyCach, sNguoiTao);
                }
                new Alert().ShowSuccess("Import thành công !!!");
                LoadDanhSach();
            }
            else
            {
                return;
            }
        }

        private void btnLoađL_Click(object sender, EventArgs e)
        {
            LoadDanhSach();

        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void fg_AfterEdit(object sender, RowColEventArgs e)
        {
            if (fg.Cols[e.Col].Name == "SuDung")
            {
                if (fg.Row < 0)
                {
                    return;
                }
                clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
                int idCL = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
                bool suDung = fg.GetBoolValue(e.Row, "SuDung");
                cls.Update_SuDung(idCL, suDung);
                new Alert().ShowSuccess("Đã lưu");
            }
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            //for (int i = 2; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetIntValue(i,"SL_TaiSan") == 0 )
            //    {
            //        fg.Rows[i].Visible = true;
            //    }
            //}
        }

    }
}
