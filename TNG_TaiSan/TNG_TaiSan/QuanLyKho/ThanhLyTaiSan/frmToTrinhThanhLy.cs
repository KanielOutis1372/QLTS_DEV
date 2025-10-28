using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.QuanLyKho.ThanhLyTaiSan;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.ThanhLyTaiSan
{
    public partial class frmToTrinhThanhLy : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        private int iID_ToTrinh = 0;
        private int iID_TrangThai;
        public frmToTrinhThanhLy()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoDon);

            btnThem.KiemTraChucNang(414);
            btnSua.KiemTraChucNang(414);
            btnXoa.KiemTraChucNang(415);
            fg_TheTS.AutoSizeRow(0);
        }

        private void frmToTrinhThanhLy_Load(object sender, EventArgs e)
        {
            ///tu ngay den ngay
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 0;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            dtpTuNgay1.Value = daTuNgay;
            dtpDenNgay1.Value = daDenNgay;
            dtpTuNgay1.Tag = dtpDenNgay1.Tag = 1;

            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }

        #region Xu ly du lieu

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_DanhSachToTrinh();
        }

        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            Load_DanhSachToTrinh();
        }

        private void fg_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                return;
            }
            iID_ToTrinh = fg.GetIntValue(fg.RowSel, "ID");
            iID_TrangThai = fg.GetIntValue(fg.RowSel, "iddmTrangThai");
            Load_TrinhDuyet();
            Load_DanhSachTheTaiSan();
        }

        private void Load_DanhSachToTrinh()
        {
            clsKho_ToTrinhThanhLy thanhly = new clsKho_ToTrinhThanhLy();
            DataTable dt = thanhly.DanhSachToTrinh(dtpTuNgay1.Value, dtpDenNgay1.Value, Convert.ToString(cbbChiNhanh.EditValue));
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.ChangeColorStatus("", "iddmTrangThai", "MauNen", "MauChu");
            fg_TheTS.ClearRows();
        }

        private void Load_DanhSachTheTaiSan()
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            clsKho_ToTrinhThanhLy thanhly = new clsKho_ToTrinhThanhLy();
            DataTable dt = thanhly.DanhSachTheTaiSan(fg.GetIntValue(fg.Row, "ID"));
            fg_TheTS.SetDataSource(dt, true);
            fg_TheTS.AddSummaryRowAuto();
            fg_TheTS.AutoSizeRows();
        }

        private void dtpTuNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_DanhSachToTrinh();
        }

        private void dtpDenNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_DanhSachToTrinh();
        }

        private void fg_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_ChiTiet_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                return;
            }
            //frmThanhLyTS_CapNhat frmSua = new frmThanhLyTS_CapNhat();
            //frmSua.iD = fg.GetIntValue(fg.Row, "ID");
            //frmSua.machinhanh = Convert.ToString(fg.GetData(fg.Row, "MaChiNhanh"));
            //frmSua.ShowDialog();
        }
        #endregion

        #region button
        private void btnThem_Click(object sender, EventArgs e)
        {
            frmToTrinhThanhLy_CU frmThem = new frmToTrinhThanhLy_CU();
            if (frmThem.ShowDialog() == DialogResult.OK)
            {
                Load_DanhSachToTrinh();
            }
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn tờ trình thanh lý mà bạn muốn cập nhật!!!");
                return;
            }
            frmToTrinhThanhLy_CU frmSua = new frmToTrinhThanhLy_CU();
            frmSua.iID_ToTrinh = iID_ToTrinh;
            frmSua.isUpdate = true;
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinToTrinh();
            }
        }

        private void LoadThongTinToTrinh()
        {
            Load_DanhSachToTrinh();
            fg.ScrollToRowByID("ID", iID_ToTrinh);
            Load_TrinhDuyet();
            Load_DanhSachTheTaiSan();
        }

        private void btnLoadDL_Click(object sender, EventArgs e)
        {
            Load_DanhSachToTrinh();
            fg_TheTS.ClearRows();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn tờ trình thanh lý mà bạn muốn xoá!!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá tờ trình này???", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_ToTrinhThanhLy thanhly = new clsKho_ToTrinhThanhLy();
                thanhly.Xoa(fg.GetIntValue(fg.Row, "ID"));
                Load_DanhSachToTrinh();
                
                new Alert().ShowWarning("Xóa thành công");
            }
        }

        private void btnXemIn_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                MessageBox.Show("Hãy chọn tờ trình muốn in");
            }
            else
            {
                rptToTrinhThanhLy rpt = new rptToTrinhThanhLy(fg.GetIntValue(fg.Row, "ID"));
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }

        private void btnDongBo_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0 || fg.Rows[fg.Row].IsNode == true)
            {
                MessageBox.Show("Hãy chọn tờ trình thanh lý mà bạn muốn cập nhật!!!");
                return;
            }

            if (MessageBox.Show("Danh sách chi tiết cũ sẽ bị xóa trước khi tổng hợp lại. Đồng ý?", "Đồng bộ từ đề nghị thanh lý đã duyệt", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var idToTrinh = fg.GetIntValue(fg.Row, "ID");
                new clsKho_ToTrinhThanhLy().TongHopChiTietTuDeNghi(idToTrinh);
                new Alert().ShowSuccess("Cập nhật thành công");
                Load_DanhSachTheTaiSan();
            }
        }
        #endregion

        #region phe duyet

        private void LoadButton()
        {
            if (GlobalModuls.Global.glbUName == "Admin")
            {
                return;
            }
            if (fg.Row < fg.Rows.Fixed)
            {
                return;
            }
           
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            DataTable dt = cls.ToTrinhThanhLy_SelectOne(iID_ToTrinh);
            iID_TrangThai = Convert.ToInt32(dt.Rows[0]["iddmTrangThai"]);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
                //nguoi khac hoac da co nguoi duyet
                if (ucPheDuyet1.thuTuDaDuyet > 0
                    || GlobalModuls.Global.glbUName != nguoiTao
                    || iID_TrangThai > 108 && iID_TrangThai <= 245)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    //btnDongBo.Enabled = false;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va chua trinh duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iID_TrangThai == 107)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    //btnDongBo.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
                }
                //nguoi tao va da trinh duyet va chua ai duyet
                if (GlobalModuls.Global.glbUName == nguoiTao
                    && ucPheDuyet1.thuTuDaDuyet <= 0
                    && iID_TrangThai == 108)
                {
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                    //btnDongBo.Enabled = false;
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
                }
            }
        }

        private void Load_TrinhDuyet()
        {
            if (fg.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            ucPheDuyet1.tenBangThongTin = "ToTrinhThanhLySauDeNghi";
            ucPheDuyet1.idThongTin = iID_ToTrinh.ToString();
            ucPheDuyet1.LoadView();
            LoadButton();
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            
            cls.CapNhatTrangThai(iID_ToTrinh, 108);
            LoadThongTinToTrinh();
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            cls.CapNhatTrangThai(iID_ToTrinh, 107);
            LoadThongTinToTrinh();
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 109);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 110);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 112);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 245);
            }
            LoadThongTinToTrinh();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 108);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 109);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 110);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_ToTrinh, 112);
            }
            LoadThongTinToTrinh();
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            cls.CapNhatTrangThai(iID_ToTrinh, 245);
            //Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            cls.CapNhatSauDuyet(iID_ToTrinh, 336);
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của tờ trình");
            LoadThongTinToTrinh();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("ToTrinhThanhLySauDeNghi", iID_ToTrinh.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatSauDuyet(iID_ToTrinh, 311);
            //Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của tờ trình");
            LoadThongTinToTrinh();
        }

        
        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_ToTrinhThanhLy cls = new clsKho_ToTrinhThanhLy();
            if (fg.Row < 0)
            {
                return;
            }
            cls.CapNhatTrangThai(iID_ToTrinh, 107);
            LoadThongTinToTrinh();
        }
        #endregion

        #region the tai san
        private void fg_ChiTiet_DoubleClick(object sender, EventArgs e)
        {
            //if (fg_ChiTiet.Row < 0 || fg_ChiTiet.Rows[fg_ChiTiet.Row].IsNode == true)
            //{
            //    return;
            //}
            //frmDanhSachTheTaiSan frm = new frmDanhSachTheTaiSan();
            //frm.idtotrinh = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "idToTrinh");
            //frm.idChitiet = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "ID");
            //frm.iDchungloai = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "idChungLoai");
            //frm.idkho = fg_ChiTiet.GetIntValue(fg_ChiTiet.Row, "idKho");
            //frm.ShowDialog();
        }

        #endregion

    }
}
