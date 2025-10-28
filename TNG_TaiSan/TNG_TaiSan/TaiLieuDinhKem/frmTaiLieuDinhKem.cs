using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan;

namespace TNG_TaiSan.TaiLieuDinhKem_File
{
    public partial class frmTaiLieuDinhKem : Form
    {
        string sRoot_Directory, sMa_LoaiTaiLieu, sMa_TaiLieu;
        string sTenFile = "";
        public bool bUpLoad_Successful = false;

        
        TNG_TaiSan.Classes.Functions.FileType m_filetype;

        public frmTaiLieuDinhKem(string Root_Directory, string Ma_LoaiTaiLieu, string Ma_TaiLieu, TNG_TaiSan.Classes.Functions.FileType type)
        {
            InitializeComponent();
            sRoot_Directory = Root_Directory;
            sMa_LoaiTaiLieu = Ma_LoaiTaiLieu;
            sMa_TaiLieu = Ma_TaiLieu;
            m_filetype = type;
        }

        private void cmdChonFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog fldDlg = new OpenFileDialog();

            switch (m_filetype)
            {
                case TNG_TaiSan.Classes.Functions.FileType.AllFile:
                    fldDlg.Filter = "All files|*.*";
                    break;
                case TNG_TaiSan.Classes.Functions.FileType.VanBan:
                    fldDlg.Filter = "Office Files|*.doc;*.docx;*.xls;*.xlsx";
                    break;
                case TNG_TaiSan.Classes.Functions.FileType.PDF:
                    fldDlg.Filter = "PDF Files|*.pdf";
                    break;
                case TNG_TaiSan.Classes.Functions.FileType.Video:
                    fldDlg.Filter = "Video Files|*.wmv;*.mp4;*.avi";
                    break;
                case TNG_TaiSan.Classes.Functions.FileType.Images:
                    fldDlg.Filter = "Images Files|*.jpg;*.png;*.gif";
                    break;
            }

            if (fldDlg.ShowDialog() == DialogResult.OK)
            {
                txtFileName.Text = fldDlg.FileName;
                sTenFile = fldDlg.FileName.Substring(fldDlg.FileName.LastIndexOf(@"\") + 1, fldDlg.FileName.Length - (fldDlg.FileName.LastIndexOf(@"\") + 1));

            }
        }

        private void cmdUpLoad_Click(object sender, EventArgs e)
        {
            //Chưa chọn file
            if (txtFileName.Text == "")
            {
                MessageBox.Show("Chưa chọn file upload", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string sTenThuMuc = sRoot_Directory;

            if (!GlobalModuls.Global.FTP_DirectoryExists(sMa_LoaiTaiLieu, sTenThuMuc))
            {
                if (!GlobalModuls.Global.FTP_MakeDir(sMa_LoaiTaiLieu, sTenThuMuc))
                {
                    MessageBox.Show(string.Format("Không thể tạo thư mục {0} trên máy chủ tài liệu!", sMa_LoaiTaiLieu), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtFileName.Text = "";
                    return;
                }
            }

            sTenThuMuc += @"\" + sMa_LoaiTaiLieu;

            if (!GlobalModuls.Global.FTP_DirectoryExists(sMa_TaiLieu, sTenThuMuc))
            {
                if (!GlobalModuls.Global.FTP_MakeDir(sMa_TaiLieu, sTenThuMuc))
                {
                    MessageBox.Show(string.Format("Không thể tạo thư mục {0} trên máy chủ tài liệu!", sMa_TaiLieu), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtFileName.Text = "";
                    return;
                }
            }


            sTenThuMuc += @"\" + sMa_TaiLieu;

            if (!GlobalModuls.Global.FTP_Upload(txtFileName.Text, sTenThuMuc))
            {
                MessageBox.Show("Tên file không để tiếng việt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtFileName.Text = "";
                return;
            }

            clsTaiLieuDinhKem_Files cls = new clsTaiLieuDinhKem_Files();
            cls.sTenThuMuc_ChuyenDoi = sTenThuMuc;
            cls.sTenFile = sTenFile;
            cls.Delete();

            cls.sMa_LoaiTaiLieu = sMa_LoaiTaiLieu;
            cls.sMa_TaiLieu = sMa_TaiLieu;

            cls.sTenDangNhap_Upload = GlobalModuls.Global.glbUName;
            cls.daNgay_Upload = GlobalModuls.Global.NgayLV();

            cls.Insert();

            bUpLoad_Successful = true;
            MessageBox.Show("Đã tải file lên máy chủ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}

