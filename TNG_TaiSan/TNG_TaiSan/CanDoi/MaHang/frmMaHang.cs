using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
//using TNG_TaiSan.Classes.CanDoi;
using C1.Win.C1FlexGrid;
using VSCM.Base.Controls;
using System.Globalization;
using TNG_TaiSan.Classes.CanDoi;

namespace TNG_TaiSan.BangCanDoi.MaHang
{
    public partial class frmMaHang : Form
    {
        private DateTime currentWeekStartDate;

        private int idMaHang = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        public frmMaHang()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fgMaHang);
            m_oLocList.AddFilterControl(txtMaHang);

            // phân quyền
            //btnTaoMoi.KiemTraChucNang(4);
            //btnCoppy.KiemTraChucNang(4);
            //btnSua.KiemTraChucNang(4);
            //btnXoa.KiemTraChucNang(5);
        }

        private void frmMaHangKeHoach_Load(object sender, EventArgs e)
        {
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtCN = clsHT.GetDanhSach_ChiNhanh();
            DataRow dRowCN = dtCN.NewRow();
            dRowCN[0] = "";
            dRowCN[1] = "Tất cả";
            dtCN.Rows.InsertAt(dRowCN, 0);
            cbbChiNhanh.Properties.DataSource = dtCN;
            cbbChiNhanh.EditValue = "";
            //cbbChiNhanh.EditValue = GlobalModuls.Global.glbMaChiNhanh;
            //cbbChiNhanh.EditValue = "";
            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;

            //load cbb Trạng thái mã hàng
            var dtTT = new clsDanhMucChung().DanhSachTheoNhom("TrangThai_MaHang");
            DataRow dRowTT = dtTT.NewRow();
            dRowTT[0] = 0;
            dRowTT[1] = "Tất cả";
            dtTT.Rows.InsertAt(dRowTT, 0);
            cbbTrangThaiMH.Properties.DataSource = dtTT;
            cbbTrangThaiMH.EditValue = 0; //357: chưa vào 

            //dtpTuNgay.ValueChanged -= dtpTuNgay_ValueChanged;
            //dtpDenNgay.ValueChanged -= dtpDenNgay_ValueChanged;
            DateTime tuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime denNgay = tuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = tuNgay;
            dtpDenNgay.Value = denNgay;
            //dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            //dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;

            //Load_fg();
            //LoadFg_cols();
            ////DoMau();
            //DoSL();
            SetCurrentWeekStartDate();

            btnCoppy.Enabled = btnSua.Enabled = btnXoa.Enabled = btnTaoMoi.Enabled = false;
        }

        #region XỬ LÝ HIỂN THỊ 

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fgMaHang.Tree.Column = fgMaHang.Cols["MaHang"].Index;
            fgMaHang.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgMaHang.Tree.Show(1);
            //Cột bị group
            fgMaHang.Subtotal(AggregateEnum.Clear);
            fgMaHang.Subtotal(AggregateEnum.Count, 2, fgMaHang.Cols["TenChiNhanh"].Index, fgMaHang.Cols["TenChiNhanh"].Index, 1, "Chi nhánh: {0}");
            fgMaHang.AutoSizeRows();
            fgMaHang.AllowMerging = AllowMergingEnum.Nodes;
        }
        #endregion XỬ LÝ HIỂN THỊ

        #region LOAD DATA

        private void Load_fg()
        {
            //fgMaHang.ClearRows();
            //DateTime dNgayBatDau = dtpTuNgay.Value.Date;
            //DateTime dNgayKetThuc = dtpDenNgay.Value.Date;

            //var dt = new clsMaHang().MaHang_DanhSach(Convert.ToString(cbbChiNhanh.EditValue)); // loại cũ: dùng cho đóng gói
            var dt = new clsMaHang().ERP_MaHang_DanhSach(Convert.ToString(cbbChiNhanh.EditValue)); // loại mới: ERP

            fgMaHang.SetDataSource(dt, true);
            fgMaHang.AutoSizeRows();
            fgMaHang.AddSummaryRowAuto();

            // Vòng lặp để thiết lập màu nền cho từng dòng
            for (int row = fgMaHang.Rows.Fixed; row < fgMaHang.Rows.Count; row++)
            {
                // Lấy giá trị của cột ID_TrangThai tại dòng hiện tại
                int idTrangThai = Convert.ToInt32(fgMaHang[row, "ID_TrangThai"]);

                 //Thiết lập màu nền dựa trên giá trị ID_TrangThai
                switch (idTrangThai)
                {
                    case 339:
                        fgMaHang.Rows[row].StyleNew.BackColor = Color.Yellow;
                        break;
                    case 340:
                        fgMaHang.Rows[row].StyleNew.BackColor = Color.Green;
                        fgMaHang.Rows[row].StyleNew.ForeColor = Color.White;
                        break;
                    case 341:
                        fgMaHang.Rows[row].StyleNew.BackColor = Color.Silver;
                        break;
                    default:
                        //fgMaHang.Rows[row].StyleNew.BackColor = Color.White;
                        break;
                }
            }

        }

        #endregion LOAD DATA

        #region XỬ LÝ DATETIMEPICKER
        private int GetWeekOfMonth(DateTime date)
        {
            CultureInfo culture = CultureInfo.CurrentCulture;

            // Lấy thông tin về tuần của tháng hiện tại
            int weekOfMonth = culture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);

            return weekOfMonth;
        }
                
        
        private void SetCurrentWeekStartDate()
        {
            DateTime today = DateTime.Now;
            currentWeekStartDate = today.Date;

            // Tìm ngày đầu tiên của tuần (thứ hai)
            while (currentWeekStartDate.DayOfWeek != DayOfWeek.Monday)
            {
                currentWeekStartDate = currentWeekStartDate.AddDays(-1);
            }
        }

        private void UpdateDateTimePickers()
        {
            DateTime startDate = currentWeekStartDate;
            DateTime endDate = startDate.AddDays(6);

            dtpTuNgay.Value = startDate;
            dtpDenNgay.Value = endDate;
        }
        #endregion XỬ LÝ DATETIMEPICKER
       
        #region BUTTON

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            frmMaHang_Them frm = new frmMaHang_Them();
            frm.Text = "Thêm mới mã hàng";
            frm.typeForm = 1;
            frm.ShowDialog();
            Load_fg();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idMaHang > 0)
            {
                Get_Infor_MaHangAndInitFrm(2, "Cập nhật mã hàng");
            }
            else
            {
                MessageBox.Show("Chọn mã hàng cần cập nhật !");
                return;
            }
        }
        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idMaHang != 0)
            {
                DataTable dt = new clsMaHang().MaHang_Xoa(Convert.ToInt32(idMaHang));
                new Alert().ShowSuccess("Xóa mã hàng thành công.");
                this.DialogResult = DialogResult.OK;
                Load_fg();
                fgMaHangCT.ClearRows();
                idMaHang = 0;
            }
            else
            {
                MessageBox.Show("Chọn mã hàng cần xóa !");
            }
        }
        
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnCoppy_Click(object sender, EventArgs e)
        {

            if (idMaHang != 0)
            {
                Get_Infor_MaHangAndInitFrm(3, "Coppy mã hàng");
            }
            else
            {
                MessageBox.Show("Chọn mã hàng cần coppy !!!");
            }
        }

        private void btnTuanNay_Click(object sender, EventArgs e)
        {
            SetCurrentWeekStartDate();
            UpdateDateTimePickers();
        }

        private void btnTuanSau_Click(object sender, EventArgs e)
        {
            currentWeekStartDate = currentWeekStartDate.AddDays(7);
            UpdateDateTimePickers();
        }

        private void btnTuanTruoc_Click(object sender, EventArgs e)
        {
            currentWeekStartDate = currentWeekStartDate.AddDays(-7);
            UpdateDateTimePickers();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            //new frmImport_MaHang().ShowDialog();
            

        }


        private void btnSyncOne_Click(object sender, EventArgs e)
        {
            if (idMaHang == 0)
            {
                MessageBox.Show("Chọn mã hàng cần đồng bộ lại !!!");
                return;
            }

            DialogResult result = MessageBox.Show("Đồng bộ lại mã này từ ERP ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                new clsMaHang().DongBoDanChuyen(idMaHang);
                new Alert().ShowSuccess("Đồng bộ mã hàng thành công!");
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
        }

        private void btnSyncAll_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Reset tất cả mã hàng và đồng bộ lại ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                new clsMaHang().DongBoDanChuyen(0);
                new Alert().ShowSuccess("Đồng bộ thành công!");
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
            
        }

        #endregion BUTTON

        #region EVENT

        private void Get_Infor_MaHangAndInitFrm(int typeFrm, string nameFrm)
        {
            frmMaHang_Them frmSua = new frmMaHang_Them();
            frmSua.idMaHang = idMaHang;
            frmSua.tenMaHang = fgMaHang.GetDataDisplay(fgMaHang.Row, "MaHang");
            frmSua.maCN = fgMaHang.GetDataDisplay(fgMaHang.Row, "MaChiNhanh");
            //frmSua.idViTri = fgMaHang.GetIntValue(fgMaHang.Row, "ID_ViTri");
            frmSua.sThongTinSP = fgMaHang.GetDataDisplay(fgMaHang.Row, "ThongTinSP");
            frmSua.idMaHang = fgMaHang.GetIntValue(fgMaHang.Row, "ID");
            frmSua.idKhachHang = fgMaHang.GetIntValue(fgMaHang.Row, "ID_KhachHang");
            frmSua.idDongHang = fgMaHang.GetIntValue(fgMaHang.Row, "ID_DongHang");
            frmSua.idTrangThai = fgMaHang.GetIntValue(fgMaHang.Row, "ID_TrangThai");
            //frmSua.ngayVao = Convert.ToDateTime(fgMaHang.GetDataDisplay(fgMaHang.Row, "NgayKH_BatDau"));
            //frmSua.ngayRa = Convert.ToDateTime(fgMaHang.GetDataDisplay(fgMaHang.Row, "NgayKH_KetThuc"));
            frmSua.Text = nameFrm;
            frmSua.typeForm = typeFrm;
            frmSua.ShowDialog();
            fgMaHangCT.ClearRows();
            Load_fg();
            //Load_fgMaHangCT(idMaHang);
        }
        

        private void cbbViTri_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fgMaHang();
            
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbTrangThaiMH_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fgMaHang_Click(object sender, EventArgs e)
        {
            if (fgMaHang.MouseRow >= 1 && fgMaHang.MouseCol > 0)
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                int iID_MaHang = fgMaHang.GetIntValue(fgMaHang.Row, "ID");
                idMaHang = iID_MaHang;
                string sMaHang = fgMaHang.GetDataDisplay(fgMaHang.RowSel, "MaHang");
                //var dt = new clsMaHang().MaHang_NhomTS_DanhSach(iID_MaHang); // loại cũ: ĐÓNG GÓI
                var dt = new clsMaHang().ERP_MaHang_NhuCauThietBi(sMaHang); // loại mới: ERP

                fgMaHangCT.SetDataSource(dt, true);
                //fgMaHangCT.AddSummaryRowAuto();
                fgMaHangCT.AutoSizeRows();
                fgMaHangCT.FlexGrid_AddGrandAndSubTotalRow("TenNhomTaiSan", "TenViTri");
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
        }

        #endregion EVENT

    }
}

