using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.QR;
using TNG_TaiSan.DanhSachTaiSan;

namespace TNG_TaiSan.DanhMuc.QR
{
    public partial class frmDanhMucViTri : HeThong.FormBaseTNG
    {
        public frmDanhMucViTri()
        {
            InitializeComponent();
            //btnThemMoi.KiemTraChucNang(345);
            //btnCapNhat.KiemTraChucNang(345);
            //btnXoa.KiemTraChucNang(346);
        }

        private void frmDanhMucViTri_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dt;

        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg()
        {
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh(Convert.ToString(cbbChiNhanh.EditValue));
            fg.SetDataSource(dtViTri, true);
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    fg[i, "Chon"] = false;
                }
            }
        }

        private void btnChonAll_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "Chon"] = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            List<ThongTinViTri> listViTri = new List<ThongTinViTri>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var vitri = new ThongTinViTri();
                    if (fg.GetDataDisplay(i, "ID") != "")
                    {
                        vitri.idvitri = fg.GetIntValue(i, "ID");
                    }
                    if (fg.GetDataDisplay(i, "TenViTri") != "")
                    {
                        vitri.tenvitri = fg.GetData(i, "TenViTri").ToString();
                    }
                    listViTri.Add(vitri);
                }
            }

            if (listViTri.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_ViTri();
            do
            {
                var listPage = listViTri.Skip((page - 1) * 6).Take(6).ToList();
                var rpt1 = new rptQRcode_ViTri();
                rpt1.listViTri = listPage;
                rpt1.TenChiNhanh = cbbChiNhanh.Text;
                rpt1.Run();
                for (int i = 0; i < rpt1.Document.Pages.Count; i++)
                {
                    rpt.Document.Pages.Add(rpt1.Document.Pages[i]);
                }
                count = listPage.Count();
                page++;
            }
            while (count == 6);

            var view = new frmPreviewForm(rpt.Document);
            view.ShowDialog();
        }

        private void fg_MouseClick(object sender, MouseEventArgs e)
        {
            //int demDong = 0;
            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetBoolValue(i, "Chon") == true)
            //    {
            //        demDong++;
            //    }
            //}
            //if (demDong > 6)
            //{
            //    MessageBox.Show("Số lượng in QR không vượt quá 6 vị trí");
            //    fg[fg.Row, "Chon"] = false;
            //    return;
            //}
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmViTriTaiSan_ThemMoi frm = new frmViTriTaiSan_ThemMoi();
            frm.machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fg();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn vị trí cần chỉnh sửa");
                return;
            }
            int id = fg.GetIntValue(fg.Row, "ID");
            frmViTriTaiSan_CapNhat frm = new frmViTriTaiSan_CapNhat();
            frm.idvitri = Convert.ToInt32(id);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Load_fg();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn vị trí cần xóa");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = fg.GetIntValue(fg.Row, "ID");
                clsViTri vitri = new clsViTri();
                vitri.ViTri_Xoa(id);
                new Alert().ShowSuccess("Đã xoá thay đổi thành công.");
                Load_fg();
            }
        }

        private void btnIn2_Click(object sender, EventArgs e)
        {
            List<ThongTinViTri> listViTri = new List<ThongTinViTri>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var vitri = new ThongTinViTri();
                    if (fg.GetDataDisplay(i, "ID") != "")
                    {
                        vitri.idvitri = fg.GetIntValue(i, "ID");
                    }
                    if (fg.GetDataDisplay(i, "TenViTri") != "")
                    {
                        vitri.tenvitri = fg.GetData(i, "TenViTri").ToString();
                    }

                    listViTri.Add(vitri);
                }
            }

            if (listViTri.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_ViTri_New();
            do
            {
                var listPage = listViTri.Skip((page - 1) * 4).Take(4).ToList();
                var rpt1 = new rptQRcode_ViTri_New();
                rpt1.listViTri = listPage;
                rpt1.TenChiNhanh = cbbChiNhanh.Text;
                rpt1.Run();
                if (listPage.Count != 0)
                {
                    for (int i = 0; i < rpt1.Document.Pages.Count; i++)
                    {
                        rpt.Document.Pages.Add(rpt1.Document.Pages[i]);
                    }
                }
                count = listPage.Count();
                page++;
            }
            while (count == 4);

            var view = new frmPreviewForm(rpt.Document);
            view.ShowDialog();
        }
    }

    public class ThongTinViTri
    {
        public int idvitri { get; set; }
        public string tenvitri { get; set; }

    }
}
