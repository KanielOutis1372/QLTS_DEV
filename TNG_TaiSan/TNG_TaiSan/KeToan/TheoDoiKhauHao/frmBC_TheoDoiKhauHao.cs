using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_TheoDoiKhauHao : Form
    {
        public frmBC_TheoDoiKhauHao()
        {
            InitializeComponent();
        }


        private void frmBC_TheoDoiKhauHao_Load(object sender, EventArgs e)
        {
            XuLyHienThiKhauHaoChiNhanh();
            Load_cbbNamChiNhanh();
            LoadDanhSachChiNhanh();
            Load_cbbChiNhanh();
            //Load_cbbNam();
            //Load_cbbThang();
            Load_cbbNgayChot();
            Load_ccbLoaiTS();
            LoadDanhSach();

        }

        #region Load dữ liệu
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
        }
        private void Load_cbbChiNhanh()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
        }
        private void Load_ccbNhomTS()
        {
            clsDM_NhomTaiSan nhomTS = new clsDM_NhomTaiSan();
            DataTable dt = nhomTS.DanhSachTheoLoai((int)cbbLoaiTaiSan.EditValue);
            DataRow newRow = dt.NewRow();
            newRow[0] = 0;
            newRow["TenNhomTS"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbNhomTS.Properties.DataSource = dt;
            cbbNhomTS.Tag = 0;
            cbbNhomTS.Tag = 1;
            cbbNhomTS.EditValue = 0;
        }
      
        
        private void Load_cbbNgayChot()
        {
            DateTime nowDate = DateTime.Now;
            cbbNgayChot.Text = Convert.ToString(nowDate);
        }
        private void LoadDanhSach()
        {
            //VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            if (cbbChiNhanh.EditValue == null
                | cbbLoaiTaiSan.EditValue == null
                | cbbNhomTS.EditValue == null
                //| cbbNam.Text == "" | cbbThang.Text == ""
                | cbbNgayChot.Text == ""
                )
            {
                return;
            }
            string maChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            //int nam = Convert.ToInt32(cbbNam.Text);
            //int thang = Convert.ToInt32(cbbThang.Text);
            int loaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            int nhomTS = Convert.ToInt32(cbbNhomTS.EditValue);
            DateTime ngayXet = Convert.ToDateTime(cbbNgayChot.Text);
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = null;
            dt = cls.BCKhauHao_ChiTietTaiSan2(maChiNhanh, ngayXet, loaiTS, nhomTS);
            fg_TheoDoiKhauHaoTaiSan.SetDataSource(dt, true);
            fg_TheoDoiKhauHaoTaiSan.AddSummaryRowAuto();

            for (int i = fg_TheoDoiKhauHaoTaiSan.Rows.Fixed + 1; i < fg_TheoDoiKhauHaoTaiSan.Rows.Count; i++)
            {
                var nguyenGia = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "NguyenGia");
                var soThangKhauHao = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "SoThangKhauHao");
                var ngayBatDau = fg_TheoDoiKhauHaoTaiSan.GetData(i, "ngayBatDau");
                if (nguyenGia == 0)
                {
                    CellStyle cs0 = fg_TheoDoiKhauHaoTaiSan.Styles.Add("NguyenGia");
                    cs0.BackColor = Color.Orange;
                    fg_TheoDoiKhauHaoTaiSan.SetCellStyle(i, fg_TheoDoiKhauHaoTaiSan.Cols["NguyenGia"].Index, cs0);
                }
                if (soThangKhauHao == 0)
                {
                    CellStyle cs0 = fg_TheoDoiKhauHaoTaiSan.Styles.Add("SoThangKhauHao");
                    cs0.BackColor = Color.Orange;
                    fg_TheoDoiKhauHaoTaiSan.SetCellStyle(i, fg_TheoDoiKhauHaoTaiSan.Cols["SoThangKhauHao"].Index, cs0);

                }
                if (ngayBatDau == null)
                {
                    CellStyle cs0 = fg_TheoDoiKhauHaoTaiSan.Styles.Add("ngayBatDau");
                    cs0.BackColor = Color.Orange;
                    fg_TheoDoiKhauHaoTaiSan.SetCellStyle(i, fg_TheoDoiKhauHaoTaiSan.Cols["ngayBatDau"].Index, cs0);

                }

            }
            if (fg_TheoDoiKhauHaoTaiSan.Rows.Count > 0)
            {
                btn_ChotKhauHao.Visible = true;
            }
            else
            {
                btn_ChotKhauHao.Visible = false;
            }
            //VSCM.Base.Forms.WaitForm.CloseForm();

        }
        private void LoadDanhSachChiNhanh()
        {
            if (cbbNamKhauHaoChiNhanh.Text == ""
                )
            {
                return;
            }
            int nam = Convert.ToInt32(cbbNamKhauHaoChiNhanh.Text);
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = null;
            dt = cls.BCKhauHao_ChiTietChiNhanh(nam);
            fg_TheoDoiKhauHaoChiNhanh.SetDataSource(dt, true);
            fg_TheoDoiKhauHaoChiNhanh.AddSummaryRowAuto();
        }
        #endregion

        #region Khấu hao tài sản

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
            {
                Load_ccbNhomTS();
                LoadDanhSach();
            }
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void cbbNgayChot_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btn_ChotKhauHao_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận chốt khấu hao tại thời điểm " + cbbNgayChot.Text, "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                string machiNhanh = cbbChiNhanh.Text;
                DateTime ngayChotKhauHao = Convert.ToDateTime(cbbNgayChot.Text);
                var tongNguyenGia = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(1, "NguyenGia");
                var tongKhauHao = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(1, "GiaTriKhauHao");
                var tongConLai = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(1, "GiaTriConLai");
                clsBaoCao_New cls = new clsBaoCao_New();
                int data = cls.BCKhauHao_InsertChotKhauHaoTheoNgay(machiNhanh, ngayChotKhauHao, tongNguyenGia, tongKhauHao, tongConLai);
                if (data > 0)
                {

                    for (int i = fg_TheoDoiKhauHaoTaiSan.Rows.Fixed + 1; i < fg_TheoDoiKhauHaoTaiSan.Rows.Count; i++)
                    {
                        var idTaiSan = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "ID_TaiSan");
                        var soThangKhauHao = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "KyHienTai");
                        var khauHao = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "GiaTriKhauHao");
                        var conLai = fg_TheoDoiKhauHaoTaiSan.GetDecimalValue(i, "GiaTriConLai");
                        cls.BCKhauHao_InsertChotKhauHaoChiTiet(data, idTaiSan, soThangKhauHao, khauHao, conLai);
                    }
                    VSCM.Base.Forms.WaitForm.CloseForm();
                    new Alert().ShowSuccess("Tạo chốt khấu hao thành công");
                    return;
                }
                else
                {
                    new Alert().ShowError("Tạo chốt khấu hao thất bại");
                    return;
                }
            }
        }

        #endregion


        #region Khấu hao theo chi nhánh
        private void Load_cbbNamChiNhanh()
        {
            int startYear = 2021; // Năm bắt đầu
            int nowYear = DateTime.Now.Year;
            int endYear = nowYear + 3 * 1;
            int yearCount = endYear - startYear + 1;
            string[] years = new string[yearCount];
            for (int i = 0; i < yearCount; i++)
            {
                years[i] = (startYear + i).ToString();
            }
            Array.Reverse(years);
            cbbNamKhauHaoChiNhanh.Items.AddRange(years);
            cbbNamKhauHaoChiNhanh.Text = Convert.ToString(nowYear);
        }
        private void XuLyHienThiKhauHaoChiNhanh()
        {
            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 1, "STT", "STT", "STT");
            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T1", "CL_T1", "Tháng 1");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T1", "NG_T1", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T1", "KH_T1", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T1", "CL_T1", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T2", "CL_T2", "Tháng 2");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T2", "NG_T2", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T2", "KH_T2", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T2", "CL_T2", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T3", "CL_T3", "Tháng 3");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T3", "NG_T3", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T3", "KH_T3", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T3", "CL_T3", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T4", "CL_T4", "Tháng 4");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T4", "NG_T4", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T4", "KH_T4", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T4", "CL_T4", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T5", "CL_T5", "Tháng 5");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T5", "NG_T5", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T5", "KH_T5", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T5", "CL_T5", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T6", "CL_T6", "Tháng 6");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T6", "NG_T6", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T6", "KH_T6", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T6", "CL_T6", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T7", "CL_T7", "Tháng 7");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T7", "NG_T7", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T7", "KH_T7", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T7", "CL_T7", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T8", "CL_T8", "Tháng 8");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T8", "NG_T8", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T8", "KH_T8", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T8", "CL_T8", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T9", "CL_T9", "Tháng 9");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T9", "NG_T9", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T9", "KH_T9", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T9", "CL_T9", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T10", "CL_T10", "Tháng 10");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T10", "NG_T10", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T10", "KH_T10", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T10", "CL_T10", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T11", "CL_T11", "Tháng 11");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T11", "NG_T11", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T11", "KH_T11", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T11", "CL_T11", "Còn lại");

            fg_TheoDoiKhauHaoChiNhanh.Merge(0, 0, "NG_T12", "CL_T12", "Tháng 12");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "NG_T12", "NG_T12", "Nguyên giá");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "KH_T12", "KH_T12", "Khấu hao");
            fg_TheoDoiKhauHaoChiNhanh.Merge(1, 1, "CL_T12", "CL_T12", "Còn lại");
        }
        private void cbbNamKhauHaoChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachChiNhanh();
        }
        private void simpleButton1_Click(object sender, EventArgs e)
        {
            LoadDanhSachChiNhanh();
        }
        #endregion


        private void fg_TheoDoiKhauHaoChiNhanh_Click(object sender, EventArgs e)
        {
            if (fg_TheoDoiKhauHaoChiNhanh.Row < fg_TheoDoiKhauHaoChiNhanh.Rows.Fixed)
            {
                return;
            }

            if (fg_TheoDoiKhauHaoChiNhanh.Rows[fg_TheoDoiKhauHaoChiNhanh.Row].IsNode == true)
            {
                return;
            }
            var mouseEventArgs = e as MouseEventArgs;
            if (mouseEventArgs == null) return;

            var hitTestInfo = fg_TheoDoiKhauHaoChiNhanh.HitTest(mouseEventArgs.X, mouseEventArgs.Y);
            if (hitTestInfo.Row < 0 || hitTestInfo.Column < 0) return;

            // Lấy tên cột hiện tại
            var columnName = fg_TheoDoiKhauHaoChiNhanh.Cols[hitTestInfo.Column].Name;
            int index = columnName.LastIndexOf("_T");
            if (index != -1)
            {
                // Lấy phần bên phải sau ký tự 'o'
                string rightPart = cbbNamKhauHaoChiNhanh.Text+"-"+columnName.Substring(index+2)+"-1";
                cbbNgayChot.Text = rightPart;
            }
            //Lấy chi nhánh
            var maChiNhanh = fg_TheoDoiKhauHaoChiNhanh.GetDataDisplay(fg_TheoDoiKhauHaoChiNhanh.RowSel, "MaChiNhanh");
            cbbChiNhanh.EditValue = maChiNhanh;

            LoadDanhSach();
           
        }

       



    }
}
