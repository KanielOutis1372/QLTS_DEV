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
using System.Collections.Specialized;
using System.Data.SqlTypes;
using HeThong.Forms;
using TNG_TaiSan.TaiLieuDinhKem_File;
using TNG_TaiSan;


namespace TNG_TaiSan.CataLog
{
    public partial class frmCatalog_ThietBi : Form
    {
        string m_sMaLoaiTaiLieu = "Catalog_ThietBi";
        bool bQuyen_CapNhat = false;
        public frmCatalog_ThietBi()
        {
            InitializeComponent();
        }
        private void frmCatalog_KeCuGa_Load(object sender, EventArgs e)
        {
            //bQuyen_CapNhat = Functions.GetQuyen_By_FuncID("5251") == 1;
            bQuyen_CapNhat = true;
            Load_fgCatalog();
        }

        private void Load_fgCatalog()
        {
            C1FlexGrid fg = fgCatalog;
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.Rows.Count = fg.Rows.Fixed;

            clsDM_Catalogue cls = new clsDM_Catalogue();
            DataTable dt = cls.Select_DanhSach_Catalog();

            GlobalModuls.Functions.Fg_FillDataSource(fg, dt);

            fg.Row = -1;
            fg.EndUpdate();
            fg.AutoSizeRows();
            GlobalModuls.Functions.Fg_ResizeColumns(fg, "Ten_Catalogue", 100, 200);
            fg.Tag = 1;
        }

        private void fgCatalog_AfterEdit(object sender, RowColEventArgs e)
        {
            fgCatalog[e.Row, "Edit"] = true;
        }

        private void fgCatalog_KeyUp(object sender, KeyEventArgs e)
        {
            C1FlexGrid fg = fgCatalog;
            if (!fg.AllowEditing) return;

            switch (e.KeyCode)
            {
                case Keys.Insert:
                    fg.Rows.Add();
                    GlobalModuls.Functions.Fg_SetSTT(fg);
                    break;

                case Keys.Delete:
                    if (fg.GetDataDisplay(fg.Row, "ID_Catalogue") == "") fg.Rows.Remove(fg.Row);
                    else
                    {
                        fg.Rows[fg.Row].Visible = false;
                        fg[fg.Row, "Edit"] = true;
                    }
                    GlobalModuls.Functions.Fg_SetSTT(fg);
                    break;
            }
        }

        private void LockEdit_Catalog(bool bLock)
        {
            cmdCapNhat_Catalog.Visible = bLock;
            cmdHuy_Catalog.Visible = !bLock;
            cmdGhi_Catalog.Visible = !bLock;
            fgCatalog.AllowEditing = !bLock;
        }

        private void cmdCapNhat_Catalog_Click(object sender, EventArgs e)
        {
            //if (!bQuyen_CapNhat)
            //{
            //    MessageBox.Show("Bạn không có quyền thực hiện chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            LockEdit_Catalog(false);

        }

        private void cmdHuy_Catalog_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắn chắn muốn hủy không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            LockEdit_Catalog(true);
            Load_fgCatalog();
        }

        private void cmdGhi_Catalog_Click(object sender, EventArgs e)
        {
            C1FlexGrid fg = fgCatalog;
            //Kiểm tra dữ liệu
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                if (fg.GetDataDisplay(i, "Edit").ToLower() != "true") continue;

                if (fg.GetDataDisplay(i, "Ten_Catalogue") == "")
                {
                    MessageBox.Show("Bạn chưa nhập đủ thông tin (STT: " + fg[i, "STT"].ToString() + ")", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            clsDM_Catalogue cls;

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.Rows[i].IsNode) continue;
                if (fg.GetDataDisplay(i, "Edit").ToLower() != "true") continue;

                cls = new clsDM_Catalogue();

                if (fg.Rows[i].Visible == false)
                {
                    cls.iID_Catalogue = int.Parse(fg[i, "ID_Catalogue"].ToString());
                    cls.SelectOne();
                    cls.bTinhTrangTonTai = false;
                    cls.Update();
                }
                else
                {
                    cls.sTen_Catalogue = fg.GetDataDisplay(i, "Ten_Catalogue").Trim();
                    cls.daNgay_CapNhat = GlobalModuls.Global.NgayLV();
                    cls.bTinhTrangTonTai = true;

                    if (fg.GetDataDisplay(i, "ID_Catalogue") != "")
                    {
                        cls.iID_Catalogue = int.Parse(fg[i, "ID_Catalogue"].ToString());
                        cls.Update();
                    }
                    else cls.Insert();
                }
            }

            LockEdit_Catalog(true);
            Load_fgCatalog();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmdUpload_File_Click(object sender, EventArgs e)
        {
            //if (!bQuyen_CapNhat)
            //{
            //    MessageBox.Show("Bạn không có quyền thực hiện chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            //if (fgCatalog.Row < fgCatalog.Rows.Fixed || fgCatalog.GetDataDisplay(fgCatalog.Row, "ID_Catalogue") == "")
            //{
            //    MessageBox.Show("Bạn chưa chọn Catalogue!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            //clsTaiLieuDinhKem_Files cls = new clsTaiLieuDinhKem_Files();
            //cls.sMa_LoaiTaiLieu = m_sMaLoaiTaiLieu;
            //cls.sMa_TaiLieu = fgCatalog.GetDataDisplay(fgCatalog.Row, "ID_Catalogue");

            //DataTable dt = cls.Select_wMaTaiLieu();

            //if (dt.Rows.Count > 0)
            //{
            //    MessageBox.Show("Bạn đã upload Catalog này rồi, bạn phải xóa trước khi upload file mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            //TNG_TaiSan.TaiLieuDinhKem_File.frmTaiLieuDinhKem frm = new TNG_TaiSan.TaiLieuDinhKem_File.frmTaiLieuDinhKem ("TaiSan", (string)cls.sMa_LoaiTaiLieu.Value, (string)cls.sMa_TaiLieu, Functions.FileType.PDF);
            //frm.StartPosition = FormStartPosition.CenterScreen;
            //frm.ShowDialog();

            //LoadPdf(fgCatalog[fgCatalog.Row, "ID_Catalogue"].ToString());

            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK && string.IsNullOrWhiteSpace(openFileDialog1.FileName) == false)
            {
                string filePath = openFileDialog1.FileName;
                var duongDan = filePath.Split('\\');

                fgCatalog[fgCatalog.Row, "TenFile"] = duongDan[duongDan.Length - 1];
                fgCatalog[fgCatalog.Row, "TenThuMuc_ChuyenDoi"] = filePath;

                Functions.UpLoad_TaiLieu(fgCatalog.GetDataDisplay(fgCatalog.Row, "ID_Catalogue"), Functions.MaLoaiTaiLieu.Catalog.ToString(), filePath, duongDan[duongDan.Length - 1]);
                MessageBox.Show("Thành công");
            }
        }

        private void cmdDelete_File_Click(object sender, EventArgs e)
        {
            //if (!bQuyen_CapNhat)
            //{
            //    MessageBox.Show("Bạn không có quyền thực hiện chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            if (fgCatalog.Row < fgCatalog.Rows.Fixed || fgCatalog.GetDataDisplay(fgCatalog.Row, "ID_Catalogue") == "")
            {
                MessageBox.Show("Bạn chưa chọn Catalogue!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            clsTaiLieuDinhKem_Files cls = new clsTaiLieuDinhKem_Files();
            cls.sMa_LoaiTaiLieu = Functions.MaLoaiTaiLieu.Catalog.ToString();
            cls.sMa_TaiLieu = fgCatalog[fgCatalog.Row, "ID_Catalogue"].ToString();
            DataTable dt = cls.Select_wMaTaiLieu();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có file Catalog!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa file này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            //Xóa tài liệu cũ
            string DuongDan_File = dt.Rows[0]["TenThuMuc_ChuyenDoi"].ToString();
            string Ten_File = dt.Rows[0]["TenFile"].ToString();

            if (!GlobalModuls.Global.FTP_Delete(Ten_File, DuongDan_File))
            {
                MessageBox.Show("Không xóa được file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            cls = new clsTaiLieuDinhKem_Files();
            cls.sTenThuMuc_ChuyenDoi = DuongDan_File;
            cls.sTenFile = Ten_File;
            cls.Delete();

            webBrowser1.Navigate("about:blank");

            MessageBox.Show("Đã xóa file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadPdf(string id_NoiDung)
        {
            clsTaiLieuDinhKem_Files o = new clsTaiLieuDinhKem_Files();
            o.sMa_LoaiTaiLieu = Functions.MaLoaiTaiLieu.Catalog.ToString();
            o.sMa_TaiLieu = id_NoiDung;
            DataTable dt = o.Select_wMaTaiLieu();
            //DataTable dt = o.SelectOne();

            if (dt.Rows.Count > 0)
            {
                 
                string sTen_File = dt.Rows[0]["TenFile"].ToString();
                string sDuongDan = dt.Rows[0]["TenThuMuc_ChuyenDoi"].ToString();
                Functions.Download_TaiLieuDinhKem(sTen_File, sDuongDan, true);
                //open pdf
                string sFilePath = string.Format("{0}\\{1}\\{2}", Functions.sThuMuc_Download, sDuongDan, sTen_File);

                webBrowser1.Navigate(sFilePath);
            }


        }
        //private void Download_TaiLieu()
        //{
        //    string sTenThuMuc_ChuyenDoi = fgCatalog.GetDataDisplay(fgCatalog.Row, "TenThuMuc_ChuyenDoi");
        //    string sTenFile = fgCatalog.GetDataDisplay(fgCatalog.Row, "TenFile");
        //    if (sTenThuMuc_ChuyenDoi.Length > 0)
        //    {
        //        Functions.Download_TaiLieuDinhKem(sTenThuMuc_ChuyenDoi, sTenFile, true);
        //       // Functions.Download_TaiLieuDinhKem(FilePath, DuongDan_File, Ten_File)
        //    }
        //}
        private void fgCatalog_AfterRowColChange(object sender, RangeEventArgs e)
        {
            if (cmdGhi_Catalog.Visible) return;
            if (fgCatalog.Tag.ToString() == "0") return;
            if (e.NewRange.r1 == e.OldRange.r1) return;
            LoadPdf(fgCatalog[fgCatalog.Row, "ID_Catalogue"].ToString());
            //Download_TaiLieu(fgCatalog[fgCatalog.Row, "ID_Catalogue"].ToString());
        }

        private void fgCatalog_DoubleClick(string id_NoiDung)
        {
            if (MessageBox.Show("Trạm đã có sơ đồ bạn có muốn tải file không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsTaiLieuDinhKem_Files o = new clsTaiLieuDinhKem_Files();
                o.sMa_LoaiTaiLieu = Functions.MaLoaiTaiLieu.Catalog.ToString();
                o.sMa_TaiLieu = id_NoiDung;
                DataTable dt = o.Select_wMaTaiLieu();
                //string sDuongDan_File = fgCatalog.GetDataDisplay(fgCatalog.Row, "DuongDan");
                //string sTen_File = fgCatalog.GetDataDisplay(fgCatalog.Row, "TenFile");
                string sTen_File = dt.Rows[0]["TenFile"].ToString();
                string sDuongDan = dt.Rows[0]["TenThuMuc_ChuyenDoi"].ToString();
                Functions.Download_TaiLieuDinhKem(sTen_File, sDuongDan, true);
            }
        }
    }
}
