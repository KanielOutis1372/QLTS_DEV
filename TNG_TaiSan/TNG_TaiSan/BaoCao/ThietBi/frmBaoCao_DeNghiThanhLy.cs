using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_DeNghiThanhLy : Form
    {
        public frmBaoCao_DeNghiThanhLy()
        {
            InitializeComponent();
            fg_thanhly.AutoSizeRow(0);
            fg_TongHop.AutoSizeRow(0);
        }

        private void frmBaoCao_DeNghiThanhLy_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh2.Properties.DataSource = dt;
            cbbChiNhanh3.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
            cbbChiNhanh2.EditValue = "";
            cbbChiNhanh3.EditValue = "";

            clsTL_LanThanhLy kh = new clsTL_LanThanhLy();
            DataTable dtLan = kh.SelectAll();
            cbbLanNhap.Properties.DataSource = dtLan;
            cbbLanNhap2.Properties.DataSource = dtLan;
            cbbLanNhap3.Properties.DataSource = dtLan;
            cbbLanNhap4.Properties.DataSource = dtLan;

            cbbLanNhap.EditValue = dtLan.Rows[0]["ID"];
            cbbLanNhap2.EditValue = dtLan.Rows[0]["ID"];
            cbbLanNhap3.EditValue = dtLan.Rows[0]["ID"];
            cbbLanNhap4.EditValue = dtLan.Rows[0]["ID"];

            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            DataRow newRow2 = dtTS.NewRow();
            newRow2[0] = 0;
            newRow2[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow2, 0);

            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTS2.Properties.DataSource = dtTS;
            cbbLoaiTS3.Properties.DataSource = dtTS;
            cbbLoaiTS4.Properties.DataSource = dtTS;


            cbbLoaiTaiSan.EditValue = 0;
            cbbLoaiTS2.EditValue = 0;
            cbbLoaiTS3.EditValue = 0;
            cbbLoaiTS4.EditValue = 0;

            XuLy_Header();

        }

        #region Load dữ liệu
        private void XuLy_Header()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dtXanh = cls.LayGiaTriLuong("GioiHanNam_LuongXanh");
            DataTable dtDo = cls.LayGiaTriLuong("GioiHanNam_LuongDo");
            var luongxanh = dtXanh.Rows[0]["GiaTri"].ToString();
            var luongdo = dtDo.Rows[0]["GiaTri"].ToString();

            fg_TongHop.Merge(0, 1, "STT", "STT", "STT");
            fg_TongHop.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");
            fg_TongHop.Merge(0, 1, "TongTaiSan", "TongTaiSan", "Tổng tài sản");
            fg_TongHop.Merge(0, 1, "SL_DeNghi", "SL_DeNghi", "SL đề nghị");
            fg_TongHop.Merge(0, 1, "SL_DaTiepNhanThanhLy", "SL_DaTiepNhanThanhLy", "SL đã tiếp nhận thanh lý");
            fg_TongHop.Merge(0, 1, "SL_DaThanhLy", "SL_DaThanhLy", "SL đã thanh lý");

            fg_TongHop.Merge(0, 0, "SL_ThanhLy_xanh", "SL_DieuChuyen_xanh", "TGSD < " + luongxanh + " Năm");
            fg_TongHop.Merge(1, 1, "SL_ThanhLy_xanh", "SL_ThanhLy_xanh", "Thanh Lý");
            fg_TongHop.Merge(1, 1, "SL_GiuLai_xanh", "SL_GiuLai_xanh", "Giữ Lại");
            fg_TongHop.Merge(1, 1, "SL_DieuChuyen_xanh", "SL_DieuChuyen_xanh", "Điều Chuyển");

            fg_TongHop.Merge(0, 0, "SL_ThanhLy_vang", "SL_DieuChuyen_vang", luongxanh + " - " + luongdo + " Năm");
            fg_TongHop.Merge(1, 1, "SL_ThanhLy_vang", "SL_ThanhLy_vang", "Thanh Lý");
            fg_TongHop.Merge(1, 1, "SL_GiuLai_vang", "SL_GiuLai_vang", "Giữ Lại");
            fg_TongHop.Merge(1, 1, "SL_DieuChuyen_vang", "SL_DieuChuyen_vang", "Điều Chuyển");

            fg_TongHop.Merge(0, 0, "SL_ThanhLy_do", "SL_DieuChuyen_do", "TGSD >= " + luongdo + " Năm");
            fg_TongHop.Merge(1, 1, "SL_ThanhLy_do", "SL_ThanhLy_do", "Thanh Lý");
            fg_TongHop.Merge(1, 1, "SL_GiuLai_do", "SL_GiuLai_do", "Giữ Lại");
            fg_TongHop.Merge(1, 1, "SL_DieuChuyen_do", "SL_DieuChuyen_do", "Điều Chuyển");

        }

        private void Load_fgThanhLy()
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.TaiSanDeNghiThanhLy_v3(Convert.ToString(cbbChiNhanh.EditValue), 1, Convert.ToInt32(cbbLanNhap.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            fg_thanhly.SetDataSource(dt, true);

            fg_thanhly.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_thanhly.Tree.Show(3);
        }

        private void Load_fgGiuLai()
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.TaiSanDeNghiThanhLy_v3(Convert.ToString(cbbChiNhanh2.EditValue), 2, Convert.ToInt32(cbbLanNhap2.EditValue), Convert.ToInt32(cbbLoaiTS2.EditValue));
            fg_GiuLai.SetDataSource(dt, true);
            fg_GiuLai.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_GiuLai.Tree.Show(3);
        }

        private void Load_fgDieuChuyen()
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.TaiSanDeNghiThanhLy_v3(Convert.ToString(cbbChiNhanh3.EditValue), 3, Convert.ToInt32(cbbLanNhap3.EditValue), Convert.ToInt32(cbbLoaiTS3.EditValue));
            fg_dieuchuyen.SetDataSource(dt, true);
            fg_dieuchuyen.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_dieuchuyen.Tree.Show(3);
        }

        private void Load_fgTongHop()
        {
            clsBaoCaoThietBi clsBaoCao = new clsBaoCaoThietBi();
            DataTable dt = clsBaoCao.BC_SoLuongTaiSan_DNTL_v4(Convert.ToInt32(cbbLanNhap4.EditValue), Convert.ToInt32(cbbLoaiTS4.EditValue));
            fg_TongHop.SetDataSource(dt, true);
            fg_TongHop.AutoSizeRows();
            fg_TongHop.AddSummaryRowAuto();
            fg_TongHop.FlexGrid_RemoveZero("TongTaiSan", "SL_DaTiepNhanThanhLy");

        }
        #endregion

        #region button

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fgThanhLy();
        }

        private void btnLoad2_Click(object sender, EventArgs e)
        {
            Load_fgGiuLai();
        }

        private void benLoad3_Click(object sender, EventArgs e)
        {
            Load_fgDieuChuyen();
        }

        private void btnLoad4_Click(object sender, EventArgs e)
        {
            Load_fgTongHop();
            XuLy_Header();
        }

        private void btnXem1_Click(object sender, EventArgs e)
        {

            //if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            //{
            //    MessageBox.Show("Hãy chọn chi nhánh");
            //    return;
            //}
            //if (Convert.ToInt32(cbbLanNhap.EditValue) == 0)
            //{
            //    MessageBox.Show("Hãy chọn lần nhập");
            //    return;
            //}
            //if (Convert.ToInt32(cbbLoaiTaiSan.EditValue) == 0)
            //{
            //    MessageBox.Show("Hãy chọn loại tài sản");
            //    return;
            //}
            
                rptBienBan_ThanhLy rpt = new rptBienBan_ThanhLy(Convert.ToString( cbbChiNhanh.EditValue), 1,  Convert.ToInt32(cbbLanNhap.EditValue), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            
        }

        private void btnXem2_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(cbbChiNhanh2.EditValue) == "")
            {
                MessageBox.Show("Hãy chọn chi nhánh");
                return;
            }
            
            if (Convert.ToInt32(cbbLanNhap2.EditValue) == 0)
            {
                MessageBox.Show("Hãy chọn lần nhập");
                return;
            }
            if (Convert.ToInt32(cbbLoaiTS2.EditValue) == 0)
            {
                MessageBox.Show("Hãy chọn lần nhập");
                return;
            }
            rptBienBan_ThanhLy rpt = new rptBienBan_ThanhLy(Convert.ToString(cbbChiNhanh2.EditValue), 2, Convert.ToInt32(cbbLanNhap2.EditValue), Convert.ToInt32(cbbLoaiTS2.EditValue));
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
            
        }

        private void btnLoad3_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(cbbChiNhanh3.EditValue) == "")
            {
                MessageBox.Show("Hãy chọn chi nhánh");
                return;
            }
            if (Convert.ToInt32(cbbLanNhap3.EditValue) == 0)
            {
                MessageBox.Show("Hãy chọn lần nhập");
                return;
            }
            if (Convert.ToInt32(cbbLoaiTS3.EditValue) == 0)
            {
                MessageBox.Show("Hãy chọn lần nhập");
                return;
            }

            rptBienBan_ThanhLy rpt = new rptBienBan_ThanhLy(Convert.ToString(cbbChiNhanh3.EditValue), 3, Convert.ToInt32(cbbLanNhap3.EditValue), Convert.ToInt32(cbbLoaiTS3.EditValue));
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
            
        }
        #endregion

        #region sự kiện

        private void fg_thanhly_AfterFilter(object sender, EventArgs e)
        {
            fg_thanhly.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_thanhly.Tree.Show(3);
        }

        private void fg_GiuLai_AfterFilter(object sender, EventArgs e)
        {
            fg_GiuLai.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_GiuLai.Tree.Show(3);
        }

        private void fg_dieuchuyen_AfterFilter(object sender, EventArgs e)
        {
            fg_dieuchuyen.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            fg_dieuchuyen.Tree.Show(3);
        }

        private void cbbLanNhap_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThanhLy();
        }

        private void cbbLanNhap3_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgDieuChuyen();
        }

        private void cbbLanNhap2_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgGiuLai();
        }

        private void cbbLanNhap4_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgTongHop();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThanhLy();
        }

        private void cbbLoaiTS2_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgGiuLai();
        }

        private void cbbLoaiTS3_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgDieuChuyen();
        }

        private void cbbLoaiTS4_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgTongHop();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgThanhLy();
        }

        private void cbbChiNhanh2_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgGiuLai();
        }

        private void cbbChiNhanh3_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgDieuChuyen();
        }

        private void fg_TongHop_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void fg_TongHop_DoubleClick(object sender, EventArgs e)
        {
            if (fg_TongHop.Row < 0)
            {
                return;
            }

            if (fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_ThanhLy_xanh" || fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_ThanhLy_vang" ||
                fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_ThanhLy_do")
            {
                tabControl1.SelectedTab = tabPage1;
                cbbChiNhanh.EditValue = fg_TongHop.GetDataDisplay(fg_TongHop.Row, "MaChiNhanh");
                cbbLoaiTaiSan.EditValue = cbbLoaiTS4.EditValue;
            }
            if (fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_GiuLai_xanh" || fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_GiuLai_vang" ||
                fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_GiuLai_do")
            {
                tabControl1.SelectedTab = tabPage2;
                cbbChiNhanh2.EditValue = fg_TongHop.GetDataDisplay(fg_TongHop.Row, "MaChiNhanh");
                cbbLoaiTS2.EditValue = cbbLoaiTS4.EditValue;
            }
            if (fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_DieuChuyen_xanh" || fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_DieuChuyen_vang" ||
                fg_TongHop.Cols[fg_TongHop.Col].Name == "SL_DieuChuyen_do")
            {
                tabControl1.SelectedTab = tabPage3;
                cbbChiNhanh3.EditValue = fg_TongHop.GetDataDisplay(fg_TongHop.Row, "MaChiNhanh");
                cbbLoaiTS3.EditValue = cbbLoaiTS4.EditValue;
            }
        }
        #endregion
    }
}
