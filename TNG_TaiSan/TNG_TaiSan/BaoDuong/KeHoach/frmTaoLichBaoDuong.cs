using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoDuong.KeHoach
{
    public partial class frmTaoLichBaoDuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;

        public string sMaChiNhanh = "";
        public int idLoaiTaiSan = 0;
        public DateTime tuNgay = DateTime.Now;
        public DateTime denNgay = DateTime.Now;
        public frmTaoLichBaoDuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);
            fg.AutoSizeRow(0);
        }

        private void frmTaoLichBaoDuong_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append chinhanh = new clsDM_ChiNhanh_Append();
            DataTable dtChiNhanh = chinhanh.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dtChiNhanh;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = sMaChiNhanh;

            //Từ ngày
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay1.Value = daTuNgay;
            dtpDenNgay1.Value = daDenNgay;
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 1;

            //Loại tài sản
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            DataRow newRowTS = dtTS.NewRow();
            newRowTS[0] = 0;
            newRowTS[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRowTS, 0);
            cbbLoaiTaiSan.EditValue = idLoaiTaiSan;


        }

        private void Load_fg()
        {
            if (cbbLoaiTaiSan.EditValue == null || cbbChiNhanh.EditValue == null || dtpDenNgay1.Value == null || dtpTuNgay1.Value == null)
                return;

            if ((DateTime)dtpTuNgay1.Value > (DateTime)dtpDenNgay1.Value) return;
            clsBD_LichBaoDuong lichBD = new clsBD_LichBaoDuong();
            DataTable dtTaoLich = lichBD.TaoLichBaoDuong_v3(Convert.ToInt32(cbbLoaiTaiSan.EditValue), cbbChiNhanh.EditValue.ToString()
                                                          , (DateTime)dtpTuNgay1.Value, (DateTime)dtpDenNgay1.Value);
            fg.SetDataSource(dtTaoLich, true);
            fg.AddSummaryRowAuto();
            //if (dtTaoLich != null && dtTaoLich.Rows.Count > 0)
            //{
            //    try
            //    {
            //        DataTable dt = dtTaoLich.Select("MaDaTaoLich = 2").CopyToDataTable();
            //        if (dt != null && dt.Rows.Count > 0)
            //        {
            //            fg.SetDataSource(dt, true);
            //            fg.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenNhomTS");
            //        }
            //    }
            //    catch
            //    {
            //        MessageBox.Show("Không có dữ liệu!");
            //    }
            //}
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChonALL_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                fg[i, "Chon"] = true;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            
            if (cbbChiNhanh.EditValue == null || cbbChiNhanh.EditValue == "")
            {
                MessageBox.Show("Hãy chọn chi nhánh cần tạo lịch bảo dưỡng.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            KiemTra();
            if (exist) return;
            try
            {
                VSCM.Base.Forms.WaitForm.ShowSplashScreen();
                clsBD_LichBaoDuong Lich = new clsBD_LichBaoDuong();
                string sNguoiTao = GlobalModuls.Global.glbUName;
                DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                int iTrangThai = 20;
                DateTime NgayBatDau = Convert.ToDateTime(dtpTuNgay1.Value);
                DateTime NgayKetThuc = Convert.ToDateTime(dtpDenNgay1.Value);
                DataTable dtLich = Lich.BD_LichBaoDuong_Insert(sMaChiNhanh, sNguoiTao, daNgayTao, iTrangThai, NgayBatDau, NgayKetThuc);
                if (dtLich.Rows.Count > 0)
                {
                    int idLichBD = Convert.ToInt32(dtLich.Rows[0]["New_ID"]);
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.GetData(i, "NgayKeHoach") == null)
                        {
                            continue;
                        }
                        int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                        DateTime daNgayKeHoach = Convert.ToDateTime(fg.GetData(i, "NgayKeHoach"));
                        Lich.BD_LichBaoDuong_ChiTiet_Insert(idLichBD, iID_TaiSan, daNgayKeHoach);
                    }
                    new Alert().ShowSuccess("Tạo kế hoạch thành công!");
                    VSCM.Base.Forms.WaitForm.CloseForm();
                    this.Close();
                }
            }
            catch
            {
                new Alert().ShowError("Tạo kế hoạch thất bại!");
                VSCM.Base.Forms.WaitForm.CloseForm();
            }
        }
        bool exist = false;
        private void KiemTra()
        {
            exist = false;
            var rangeDay = (DateTime)dtpDenNgay1.Value - (DateTime)dtpTuNgay1.Value;
            if (rangeDay.TotalDays > 31)
            {
                MessageBox.Show("Thời gian tạo lịch quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                exist = true;
            }

            if (((DateTime)dtpDenNgay1.Value - DateTime.Now).TotalDays > 180)
            {
                MessageBox.Show("Thời gian tạo lịch cách ngày hiện tại quá xa. Tối đa 180 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
                exist = true;
            }

            //var cls = new clsBD_LichBaoDuong();
            //DataTable dt = cls.DanhSachLichBaoDuong(cbbChiNhanh.EditValue.ToString(), GlobalModuls.Global.glbUName);
            //foreach (DataRow dr in dt.Rows)
            //{
            //    if ((DateTime)dtpTuNgay1.EditValue > (DateTime)dr["TuNgay"] && (DateTime)dtpTuNgay1.EditValue < (DateTime)dr["DenNgay"])
            //    {
            //        exist = true;
            //        MessageBox.Show("Đã có lịch trong khoảng thời gian này, không thể tạo thêm!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //    if ((DateTime)dtpDenNgay1.EditValue > (DateTime)dr["TuNgay"] && (DateTime)dtpDenNgay1.EditValue < (DateTime)dr["DenNgay"])
            //    {
            //        exist = true;
            //        MessageBox.Show("Đã có lịch trong khoảng thời gian này, không thể tạo thêm!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }
            //}
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenTaiSan"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 2, fg.Cols["TenNhomTS"].Index, fg.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpTuNgay1_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay1_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void dtpTuNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

    }
}
