using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.QR
{
    public partial class frmTaiSanInQRCode : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public int idLoaiTS = 0, idViTri = 0;
        public string MaChiNhanh = "";
        public frmTaiSanInQRCode()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTenChungLoai);
            m_oFilter.AddFilterControl(txtSoThe);
            fg.AutoSizeRow(0);
        }

        private void frmTaiSanInQRCode_Load(object sender, EventArgs e)
        {
            cbbLoaiTaiSan.EditValueChanged -= cbbLoaiTaiSan_EditValueChanged;
            cbbCNQuanLy.EditValueChanged -= cbbCNQuanLy_EditValueChanged;
            Load_ccbLoaiTS();
            Load_ccbChiNhanh();
            Load_cbbViTri();
            cbbLoaiTaiSan.EditValueChanged += cbbLoaiTaiSan_EditValueChanged;
            cbbCNQuanLy.EditValueChanged += cbbCNQuanLy_EditValueChanged;
        }

        private void Load_cbbViTri()
        {
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh(Convert.ToString(cbbCNQuanLy.EditValue));
            DataRow newRow = dtViTri.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtViTri.Rows.InsertAt(newRow, 0);
            cbbViTri.Properties.DataSource = dtViTri;
            cbbViTri.EditValue = idViTri;
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTaiSan.EditValue = 0;
            //if (idLoaiTS == 0)
            //{
            //    cbbLoaiTaiSan.EditValue = 3;
            //}
            //else
            //{
            //    cbbLoaiTaiSan.EditValue = idLoaiTS;
            //}
            
        }
        private void Load_ccbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.EditValue = MaChiNhanh;
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            var cls = new clsTaiSan();
            DataTable dt = cls.TaiSanInQRCode(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToString(cbbCNQuanLy.EditValue),  Convert.ToInt32(cbbViTri.EditValue) ,GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            //if (cbbCNQuanLy.EditValue == "")
            //{
            //    cbbViTri.EditValue = 0;
            //}
            //else
            //{
                Load_cbbViTri();
            //}
            LoadDanhSach();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            List<ThongTinTaiSan> listThietBi = new List<ThongTinTaiSan>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var thietBi = new ThongTinTaiSan();
                    if (fg.GetDataDisplay(i, "ID_TaiSan") != "")
                    {
                        thietBi.ID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenTaiSan") != "")
                    {
                        thietBi.TenTS = fg.GetData(i, "TenTaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenMay") != "")
                    {
                        thietBi.TenMay = fg.GetData(i, "TenMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoThe_TaiSan") != "")
                    {
                        thietBi.SoThe = fg.GetData(i, "SoThe_TaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenHangSX") != "")
                    {
                        thietBi.HangSX = fg.GetData(i, "TenHangSX").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "NamSanXuat") != "")
                    {
                        thietBi.Nam = fg.GetData(i, "NamSanXuat").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoMay") != "")
                    {
                        thietBi.SoMay = fg.GetData(i, "SoMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    listThietBi.Add(thietBi);
                }
            }
            if (listThietBi.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_TheTaiSan();
            do
            {
                var listPage = listThietBi.Skip((page - 1) * 8).Take(8).ToList();
                var rpt1 = new rptQRcode_TheTaiSan();
                rpt1.listTaiSan = listPage;
                //rpt1.TenChiNhanh = fg.GetDataDisplay(fg.Row, "TenChiNhanh");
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
            while (count == 8);
            
            var view = new frmPreviewForm(rpt.Document);
            view.ShowDialog();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            //if (fg.Row < 0)
            //{
            //    return;
            //} 
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            for (int i = 2; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    fg.SetData(i, "Chon", false);
                }
            }
        }
        private void fg_ValidateEdit(object sender, C1.Win.C1FlexGrid.ValidateEditEventArgs e)
        {
            if (fg.Cols[e.Col].Name == "isDaIn")
            {
                var id = fg.GetIntValue(e.Row, "ID_TaiSan");
                clsTaiSan cls = new clsTaiSan();
                cls.UpdateInQRCode(id);
                new Alert().ShowSuccess("Đã lưu");
            }
            if (fg.Cols[e.Col].Name == "isDaDan")
            {
                var id = fg.GetIntValue(e.Row, "ID_TaiSan");
                clsTaiSan cls = new clsTaiSan();
                cls.UpdateDanQRCode(id);
                new Alert().ShowSuccess("Đã lưu");
            }
        }

        private void btnChonALL_Click(object sender, EventArgs e)
        {
            for (int i = 2; i < fg.Rows.Count; i++)
            {
                fg[i, "Chon"] = true;
            }
        }

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            List<ThongTinTaiSan> listThietBi = new List<ThongTinTaiSan>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var thietBi = new ThongTinTaiSan();
                    if (fg.GetDataDisplay(i, "ID_TaiSan") != "")
                    {
                        thietBi.ID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenTaiSan") != "")
                    {
                        thietBi.TenTS = fg.GetData(i, "TenTaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenMay") != "")
                    {
                        thietBi.TenMay = fg.GetData(i, "TenMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoThe_TaiSan") != "")
                    {
                        thietBi.SoThe = fg.GetData(i, "SoThe_TaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenHangSX") != "")
                    {
                        thietBi.HangSX = fg.GetData(i, "TenHangSX").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "NamSanXuat") != "")
                    {
                        thietBi.Nam = fg.GetData(i, "NamSanXuat").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoMay") != "")
                    {
                        thietBi.SoMay = fg.GetData(i, "SoMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    listThietBi.Add(thietBi);
                }
            }
            if (listThietBi.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_TheTaiSan_Cu();
            do
            {
                var listPage = listThietBi.Skip((page - 1) * 6).Take(6).ToList();
                var rpt1 = new rptQRcode_TheTaiSan_Cu();
                rpt1.listTaiSan = listPage;
                //rpt1.TenChiNhanh = fg.GetDataDisplay(fg.Row, "TenChiNhanh");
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

        private void btnInQR85x40_Click(object sender, EventArgs e)
        {
            List<ThongTinTaiSan> listThietBi = new List<ThongTinTaiSan>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var thietBi = new ThongTinTaiSan();
                    if (fg.GetDataDisplay(i, "ID_TaiSan") != "")
                    {
                        thietBi.ID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenTaiSan") != "")
                    {
                        thietBi.TenTS = fg.GetData(i, "TenTaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenMay") != "")
                    {
                        thietBi.TenMay = fg.GetData(i, "TenMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoThe_TaiSan") != "")
                    {
                        thietBi.SoThe = fg.GetData(i, "SoThe_TaiSan").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "TenHangSX") != "")
                    {
                        thietBi.HangSX = fg.GetData(i, "TenHangSX").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "NamSanXuat") != "")
                    {
                        thietBi.Nam = fg.GetData(i, "NamSanXuat").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    if (fg.GetDataDisplay(i, "SoMay") != "")
                    {
                        thietBi.SoMay = fg.GetData(i, "SoMay").ToString();
                        thietBi.tenchinhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    }
                    listThietBi.Add(thietBi);
                }
            }
            if (listThietBi.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }

            int page = 1;
            int count = 0;
            var rpt = new rptQRcode_TheTaiSan_85x40();
            do
            {
                var listPage = listThietBi.Skip((page - 1) * 2).Take(2).ToList();
                var rpt1 = new rptQRcode_TheTaiSan_85x40();
                rpt1.listTaiSan = listPage;
                //rpt1.TenChiNhanh = fg.GetDataDisplay(fg.Row, "TenChiNhanh");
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
            while (count == 2);

            var view = new frmPreviewForm(rpt.Document);
            view.ShowDialog();
        }


    }
    public class ThongTinTaiSan
    {
        public int ID_TaiSan { set; get; }
        public string SoThe { set; get; }
        public string TenTS { set; get; }
        public string TenMay { set; get; }
        public string HangSX { set; get; }
        public string Nam { set; get; }
        public string SoMay { set; get; }
        public string tenchinhanh { set; get; }
    }
}
