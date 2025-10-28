using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using VSCM.Base.Utils;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.BaoDuong.BaoCao;
using System.Text.RegularExpressions;

namespace TNG_TaiSan.BaoDuong
{
    public partial class frmBaoCaoThongKeThietBiBaoDuong : Form
    {
        private List<string> lst;
        private DataTable dtChiNhanh, dtNhomTaiSan, dtSoLuong;
        private DataTable dtChiNhanh2;
        public frmBaoCaoThongKeThietBiBaoDuong()
        {
            InitializeComponent();
            fg_ThucHien.AutoSizeRow(0);
            fg_ViTri.AutoSizeRow(0);
            fg_nhom.AutoSizeRow(0);
            fg_nhom.Cols.Frozen = fg_nhom.Cols["TenNhomTS"].Index + 1;
        }

        private void frmBaoCaoThongKeThietBiBaoDuong_Load(object sender, EventArgs e)
        {
            tabControl1.TabPages.Remove(tabPage1);
            //clsHeThong_Append cls = new clsHeThong_Append();
            //dtChiNhanh2 = cls.Get_DanhSach_ChiNhanh_May();
            //DataRow newRow = dtChiNhanh2.NewRow();
            //newRow[0] = "";
            //newRow[1] = "Tất cả";
            //dtChiNhanh2.Rows.InsertAt(newRow, 0);
            //cbbChiNhanh.Properties.DataSource = dtChiNhanh2;
            //cbbChiNhanh.Tag = 0;
            //cbbChiNhanh.Tag = 1;
            //cbbChiNhanh.EditValue = ""; 

            // Load từ ngày đến ngày 
            //dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            //DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            //DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            //dtpTuNgay.Value = daTuNgay;
            //dtpDenNgay.Value = daDenNgay;
            //dtpTuNgay.Tag = dtpDenNgay.Tag = 1;

            XuLyHienThi_fg_nhom();

            int startYear = 2021; // Năm bắt đầu
            int nowYear = DateTime.Now.Year;
            int endYear = nowYear + 3 * 1; // Năm kết thúc, cách 5 năm so với năm hiện tại
            int yearCount = endYear - startYear + 1;
            string[] years = new string[yearCount];
            for (int i = 0; i < yearCount; i++)
            {
                years[i] = (startYear + i).ToString();
            }
            Array.Reverse(years);
            cbbNam.Items.AddRange(years);
            cbbNam.Text = Convert.ToString(nowYear);


            var dtnow = GlobalModuls.Global.NgayLV();
            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i);
            }
            cboThang.Tag = 0;
            cboThang.Text = dtnow.Month.ToString();
            cbbNam.Tag = 1;
            cboThang.Tag = 1;

            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRowTS = dtTS.NewRow();
            newRowTS[0] = 0;
            newRowTS[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRowTS, 0);
            cbbLoaiTS3.Properties.DataSource = dtTS;
            cbbLoaiTS3.EditValue = 3;

            XuLyHienThi();
        }

        private void XuLyHienThi()
        {
            fgBC_CTMMTB.Merge(0, 1, "ID_TaiSan", "ID_TaiSan", "ID_TaiSan");
            fgBC_CTMMTB.Merge(0, 1, "STT", "STT", "STT");
            fgBC_CTMMTB.Merge(0, 1, "SoThe_TaiSan", "SoThe_TaiSan", "Số thẻ");
            fgBC_CTMMTB.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên tài sản");
            fgBC_CTMMTB.Merge(0, 1, "TenMay", "TenMay", "TenMay");
            fgBC_CTMMTB.Merge(0, 1, "SoMay", "SoMay", "Số máy");
            fgBC_CTMMTB.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fgBC_CTMMTB.Merge(0, 1, "HangSX", "HangSX", "Hãng sản xuất");
            fgBC_CTMMTB.Merge(1, 1, "ChiNhanh_QL", "ChiNhanh_QL", "Quản lý");
            fgBC_CTMMTB.Merge(1, 1, "ChiNhanh_TT", "ChiNhanh_TT", "Thực tế");
            fgBC_CTMMTB.Merge(0, 0, "ChiNhanh_QL", "ChiNhanh_TT", "Chi nhánh");
            fgBC_CTMMTB.Merge(0, 1, "TenViTri", "TenViTri", "Vị trí hiện tại");
            fgBC_CTMMTB.Merge(0, 1, "MaNhanVien", "MaNhanVien", "Mã nhân sự");
            fgBC_CTMMTB.Merge(0, 1, "HoTen", "HoTen", "Người thực hiện");
        }

        #region Tab1 theo NhomTaiSan

        private void XuLyHienThi_fg_nhom()
        {
            DataTable chiNhanhs = new clsDM_ChiNhanh_Append().DanhSachChiNhanhTheoHeThong();
            int vitri = fg_nhom.Cols["Tong"].Index + 1;
            int col = 0;
            foreach (DataRow drr in chiNhanhs.Rows)
            {
                fg_nhom.Cols.Insert(vitri + col);
                fg_nhom.Cols[vitri + col].DataType = typeof(decimal);
                fg_nhom.Cols[vitri + col].Format = "N0"; //
                fg_nhom.Cols[vitri + col].Width = 50;
                fg_nhom.Cols[vitri + col].Name = drr["MaChiNhanh"].ToString() ;
                fg_nhom[0, vitri + col] = drr["TenChiNhanh"].ToString();
                col++;
            }
            fg_nhom.Cols.Frozen = fg_nhom.Cols["Tong"].Index + 1;
        
        }

        private void Load_fg_nhom()
        {
            //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsBD_BaoCaoThucHienBaoDuong cls = new clsBD_BaoCaoThucHienBaoDuong();
            //DataTable dt = cls.SoLuongBaoDuong_TheoNhomTS(Convert.ToInt32(cbbNam.Text),
            //    Convert.ToInt32(cboThang.Text), Convert.ToInt32(cbbLoaiTS3.EditValue));
            //fg_nhom.SetDataSource(dt, true);

            //fg_nhom.AddSummaryRowAuto();
            //fg_nhom.FlexGrid_RemoveZero("VD", "Tong");
            //VSCM.Base.Forms.WaitForm.CloseForm();

            clsDM_NhomTaiSan clsNhom = new clsDM_NhomTaiSan();
            DataTable dtNhom = clsNhom.DanhSachNhomCoTaiSan(Convert.ToInt32(cbbLoaiTS3.EditValue));
            fg_nhom.SetDataSource(dtNhom, true);

            DataTable chiNhanhs = new clsDM_ChiNhanh_Append().DanhSachChiNhanhTheoHeThong();
            foreach (DataRow drr1 in chiNhanhs.Rows)
            {
                DataTable dtSoLieu = cls.BaoCao_SoLuongBaoDuong_TheoNhomTS(Convert.ToInt32(cbbNam.Text),Convert.ToInt32(cboThang.Text), 0);
                                                                      
                for (int i = fg_nhom.Rows.Fixed; i < fg_nhom.Rows.Count; i++)
                {
                    DataRow[] drr = dtSoLieu.Select(string.Format("MaChiNhanh = '{0}' AND ID_NhomTaiSan = '{1}'", drr1["MaChiNhanh"].ToString(), fg_nhom.GetIntValue(i, "ID_NhomTaiSan")));
                    foreach (DataRow item in drr)
                    {
                        fg_nhom[i, drr1["MaChiNhanh"].ToString()] = item["SoLuong"];
                    }
                }
            }
            fg_nhom.AddSummaryRowAuto();
        }

        private void TinhTong() {
        
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg_TheoNam();
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg_nhom();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            var frm = new frmBaoCaoDanhSachThietBi();
            frm.iThang = Convert.ToInt32(cboThang.Text);
            frm.iNam = Convert.ToInt32(cbbNam.Text);
            frm.sMaChiNhanh = fg_nhom.Cols[fg_nhom.Col].Name;
            frm.iID_NhomTS = fg_nhom.GetIntValue(fg_nhom.Row, "ID_NhomTaiSan");
            frm.ShowDialog();
        }
        #endregion

        #region Tab2 Theo Nam
        private void cbbNam2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg_TheoNam();
        }

        private void btnTaiDuLieu2_Click(object sender, EventArgs e)
        {
            Load_fg_TheoNam();
        }

        private void Load_fg_TheoNam()
        {
            var clsSL = new clsBD_BaoCaoThucHienBaoDuong();
            DataTable dt = clsSL.SoLuongBaoDuong_TungThang(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cbbLoaiTS3.EditValue));
            fg_TheoNam.SetDataSource(dt, true);

            fg_TheoNam.AddSummaryRowAuto();
            fg_TheoNam.FlexGrid_RemoveZero("T1", "Tong");
        }

        private void fg_TheoNam_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_TheoNam.Row >= fg_TheoNam.Rows.Fixed)
            //{
            //    var frm = new frmBaoCaoDanhSachTheoThang();
            //    if (fg_TheoNam.Cols[fg_TheoNam.Col].Name != "Tong")
            //    {
            //        frm.iThang = Convert.ToInt32(fg_TheoNam.Cols[fg_TheoNam.Col].Name);
            //    }
            //    frm.iNam = Convert.ToInt32(cbbNam2.Text);
            //    frm.sMaChiNhanh = fg_TheoNam.GetDataDisplay(fg_TheoNam.Row, "MaChiNhanh");
            //    frm.ShowDialog();
            //}
        }

        private void fg_TheoNam_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region Tab3 theo tháng
        private void Load_fg_ThucHien()
        {
            //clsBD_BaoCaoThucHienBaoDuong cls = new clsBD_BaoCaoThucHienBaoDuong();
            //DataTable dt = cls.BaoDuong_BaoCaoThucHienBaoDuong_v2(Convert.ToString(cbbChiNhanh.EditValue), 
            //       Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            //fg_ThucHien.SetDataSource(dt, true);
            //fg_ThucHien.AddSummaryRowAuto();
            //fg_ThucHien.FlexGrid_RemoveZero("TongSL_QL", "SL_DangCho");
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
            Load_fg_vitri();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
            Load_fg_vitri();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
            Load_fg_vitri();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_ThucHien();
            Load_fg_vitri();
        }

        private void Load_fg_vitri()
        {
            //clsBD_BaoCaoThucHienBaoDuong cls = new clsBD_BaoCaoThucHienBaoDuong();
            //DataTable dt = cls.BaoCaoChiTietTheoToMay_v2(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpTuNgay.Value)
            //             , Convert.ToDateTime(dtpDenNgay.Value), Convert.ToInt32(cbbLoaiTaiSan.EditValue));
            //fg_ViTri.SetDataSource(dt, true);
            //fg_ViTri.AddSummaryRowAuto();
            //fg_ViTri.AutoSizeRows();
            //fg_ViTri.FlexGrid_RemoveZero("SL_CanBaoDuong", "SL_ConLai");
        }

        private void fg_ViTri_Click(object sender, EventArgs e)
        {

        }

        private void fg_ThucHien_DoubleClick(object sender, EventArgs e)
        {
            if (fg_ThucHien.Row < 0)
            {
                return;
            }
            frmBaoCaoThongKeThietBiBaoDuong_ChiTiet frm = new frmBaoCaoThongKeThietBiBaoDuong_ChiTiet();
            frm.Machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.idChungLoaiTS = fg_ThucHien.GetIntValue(fg_ThucHien.Row, "ID_ChungLoaiTS");
            frm.tuNgay = Convert.ToDateTime(dtpTuNgay.Value);
            frm.denNgay = Convert.ToDateTime(dtpDenNgay.Value);
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "STT" || fg_ThucHien.Cols[fg_ThucHien.Col].Name == "TenTaiSan" || fg_ThucHien.Cols[fg_ThucHien.Col].Name == "KyHieu")
            {
                return;
            }
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "TongSL_QL")
            {
                frm.DanhDau = "Tong";
            }
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "SL_DenHan")
            {
                frm.DanhDau = "DenHan";
            }
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "SL_CanBaoDuong")
            {
                frm.DanhDau = "CanBD";
            }
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "SL_DaBaoDuong")
            {
                frm.DanhDau = "DaBD";
            }
            if (fg_ThucHien.Cols[fg_ThucHien.Col].Name == "SL_DangCho")
            {
                frm.DanhDau = "ChoBD";
            }
            frm.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                return;
            }
            rptTongHop_KH rpt = new rptTongHop_KH(Convert.ToString(cbbChiNhanh.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                return;
            }
            int Nam = DateTime.Now.Year;
            rptTongHop_KHBD_TheoThang rpt = new rptTongHop_KHBD_TheoThang(Convert.ToString(cbbChiNhanh.EditValue), Nam);
            TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            rpt.Run(true);
            frm.Show();
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void btnLoadDL3_Click(object sender, EventArgs e)
        {
            Load_fg_nhom();
            Load_fg_TheoNam();
        }

        private void cbbLoaiTS2_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fg_nhom();
            Load_fg_TheoNam();
        }
        #endregion

        private void fg_TheoNam_Click_1(object sender, EventArgs e)
        {
           // XuLyHienThi();
            if (fg_TheoNam.RowSel > 1)
            {
                string sMaChiNhanh = fg_TheoNam.GetDataDisplay(fg_TheoNam.RowSel, "MaChiNhanh");
                string sNameOfCol = fg_TheoNam.Cols[fg_TheoNam.ColSel].Name;
                bool res = DoesNotContainNumber(sNameOfCol);
                DataTable dt = new DataTable();
                if (res)
                {
                    dt = new clsBD_BaoCaoThucHienBaoDuong().BaoDuong_BCChiTietMMTB(sMaChiNhanh, 0);
                }
                else
                {
                    int iThang = Convert.ToInt32(sNameOfCol.Substring(1));
                    dt = new clsBD_BaoCaoThucHienBaoDuong().BaoDuong_BCChiTietMMTB(sMaChiNhanh, iThang);
                }
                fgBC_CTMMTB.SetDataSource(dt, true);
                fgBC_CTMMTB.AddSummaryRowAuto();
            }
        }
        public bool DoesNotContainNumber(string input)
        {
            // Kiểm tra nếu không có số trong chuỗi
            return !Regex.IsMatch(input, @"\d");
        }

    }
}
