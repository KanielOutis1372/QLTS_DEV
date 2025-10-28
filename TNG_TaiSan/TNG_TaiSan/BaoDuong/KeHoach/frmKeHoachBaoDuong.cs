using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.BaoDuong;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.BaoDuong.KeHoach;

namespace TNG_TaiSan.BaoDuong.KeHoach
{
    public partial class frmKeHoachBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable dtKh = new DataTable();

        public frmKeHoachBaoDuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_KeHoach);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(cbbTrangThai);
            //btnTaoLich.KiemTraChucNang(130);
            fg_KeHoach.AutoSizeRow(0);
        }

        private void frmKeHoachBaoDuong_Load(object sender, EventArgs e)
        {
            Load_Filter();
        }

        #region Load dữ liệu
        private void Load_Filter()
        {
            // Load từ ngày đến ngày 
            dtpTuNgay.Tag = dtpDenNgay.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay.Value = daTuNgay;
            dtpDenNgay.Value = daDenNgay;
            dtpTuNgay.Tag = dtpDenNgay.Tag = 1;
            //Loại tài sản
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRowTS = dtTS.NewRow();
            newRowTS[0] = 0;
            newRowTS[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRowTS, 0);
            cbbLoaiTaiSan.EditValue = 0;
            //Chi nhánh
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.SetDanhSachChiNhanhDuocPhanQuyen();
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";


        }
        private void Load_fg_KeHoach()
        {
            if (cbbChiNhanh.EditValue == null || cbbLoaiTaiSan.EditValue == null)
            // || dtpDenNgay1.EditValue == null | dtpTuNgay1 == null)
            {
                return;
            }
            clsBD_KeHoach keHoach = new clsBD_KeHoach();
            dtKh = keHoach.BaoDuong_KeHoach_v3((int)cbbLoaiTaiSan.EditValue, Convert.ToString(cbbChiNhanh.EditValue), 
                                                (DateTime)dtpTuNgay.Value, (DateTime)dtpDenNgay.Value, GlobalModuls.Global.glbUName);

            fg_KeHoach.SetDataSource(dtKh, true);
            m_oFilter.SetDataSource(dtKh);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg_KeHoach.ApplyFilters();

            //DateTime dateCheck = DateTime.Now;
            //CellStyle cs0 = fg_KeHoach.Styles.Add("Checkk");
            //cs0.BackColor = Color.Yellow;
            //Báo đỏ những tài sản chưa bảo dưỡng đúng hạn 
            //for (int i = fg_KeHoach.Rows.Fixed; i < fg_KeHoach.Rows.Count; i++)
            //{  
            //    if (fg_KeHoach.GetData(i, "LichBaoDuong_NgayKeHoach") != null & fg_KeHoach.GetData(i, "ThoiGianBaoDuongTiepTheo") != null)
            //    {
            //        var tgDinhKy = Convert.ToDateTime(fg_KeHoach.GetData(i, "ThoiGianBaoDuongTiepTheo"));
            //        var tgKeHoach= Convert.ToDateTime(fg_KeHoach.GetData(i, "LichBaoDuong_NgayKeHoach"));
            //        if (tgKeHoach < tgDinhKy)
            //        {
            //            var col = fg_KeHoach.GetCellRange(i, fg_KeHoach.Cols["ThoiGianBaoDuongTiepTheo"].Index, i, fg_KeHoach.Cols["ThoiGianBaoDuongTiepTheo"].Index);
            //            col.Style = cs0;
            //        }
            //    }
            //}

            fg_KeHoach.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
            fg_KeHoach.Tree.Show(3);
        }
        #endregion

        #region Sự kiện

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }
        private void dateTuNgay_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fg_KeHoach();
        }
        private void dateDenNgay_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fg_KeHoach();
        }
        private void fg_KeHoach_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fg_KeHoach_DoubleClick(object sender, EventArgs e)
        {
            if (fg_KeHoach.Row < 0 || fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID_TaiSan") == null || fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID_TaiSan") == 0)
            {
                return;
            }
            frmLichSu_BD frm = new frmLichSu_BD();
            frm.idLoaiTS = fg_KeHoach.GetIntValue(fg_KeHoach.Row, "ID_TaiSan");
            frm.ShowDialog();
        }
        #endregion

        #region button
        private void btnTaoLich_Click(object sender, EventArgs e)
        {
            frmTaoLichBaoDuong frmTaoLich = new frmTaoLichBaoDuong();
            frmTaoLich.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frmTaoLich.idLoaiTaiSan = (int)cbbLoaiTaiSan.EditValue;
            //frmTaoLich.tuNgay = (DateTime)dtpTuNgay1.EditValue;
            //frmTaoLich.denNgay = (DateTime)dtpDenNgay1.EditValue;

            if (frmTaoLich.sMaChiNhanh == "")
            {
                MessageBox.Show("Chọn chi nhánh muốn tạo lịch!!!");
                return;
            }

            frmTaoLich.idLoaiTaiSan = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frmTaoLich.ShowDialog();
            Load_fg_KeHoach();
        }
        private void btnMay_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == "" )
            {
                MessageBox.Show("Mời chọn chi nhánh");
                return;
            }
            frmDanhSachMayChuaBD frm = new frmDanhSachMayChuaBD();
            frm.machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.ShowDialog();
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg_KeHoach();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        //private void btnXemIn_Click(object sender, EventArgs e)
        //{
        //    rptBaoDuong_ThietBiDenHan rpt = new rptBaoDuong_ThietBiDenHan(dtKh, cbbChiNhanh.EditValue.ToString(), DateTime.Parse(dtpTuNgay1.EditValue.ToString()), DateTime.Parse(dtpDenNgay1.EditValue.ToString()));
        //    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
        //    rpt.Run(true);
        //    frm.Show();
        //}

        #endregion
    }
}
