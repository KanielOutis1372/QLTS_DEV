using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan.DSTheTaiSan;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmCapNhatTinhTrangThietBi : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmCapNhatTinhTrangThietBi()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            m_oFilter.AddFilterControl(txtTenChungLoai);

            fg.AutoSizeRow(0);
        }

        private void frmCapNhatTinhTrangThietBi_Load(object sender, EventArgs e)
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = 3;
            Load_DataMap();

            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.Tag = 0;
            cbbCNQuanLy.Tag = 1;
            cbbCNQuanLy.EditValue = "";

        }

        private void LoadDanhSach()
        {
            var cls = new clsTaiSan();
            DataTable dt = cls.CapNhatTinhTrangTBi(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToString(cbbCNQuanLy.EditValue),
                0, GlobalModuls.Global.glbUName, Convert.ToInt32(cbbNhomTS.EditValue));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
        }

        private void Load_DataMap()
        {
            clsDanhMucChung cls = new clsDanhMucChung();
            DataTable dtTinhTrang = cls.DanhSachTheoNhom("TaiSan_TinhTrang");
            DataTable dtTrangThai = cls.DanhSachTheoNhom("TaiSan_TrangThai");
            DataTable dtNam = cls.Nam();

            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("iddmTinhTrang", dtTinhTrang, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;

            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("iddmTrangThai", dtTrangThai, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;


            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("NamSuDung", dtNam, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;

            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("NamSanXuat", dtNam, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            bool checkQuyen = new clsPQ_PhanQuyen().KiemTraPhanQuyen(GlobalModuls.Global.glbUName, 396);
            if (checkQuyen == false)
            {
                new Alert().ShowWarning("Bạn không có quyền cập nhật");
            }
            else
            {
                clsTaiSan cls = new clsTaiSan();
                if (fg.Cols[e.Col].Name == "NamSanXuat")
                {
                    cls.Update_NamSanXuat(Convert.ToInt32(fg.GetDataDisplay(e.Row, "NamSanXuat")), fg.GetIntValue(e.Row, "ID_TaiSan"));
                    new Alert().ShowSuccess("Đã lưu");
                }
                if (fg.Cols[e.Col].Name == "NamSuDung")
                {
                    cls.UpdateNamSD(Convert.ToInt32(fg.GetDataDisplay(e.Row, "NamSuDung")), fg.GetIntValue(e.Row, "ID_TaiSan"));
                    new Alert().ShowSuccess("Đã lưu");
                }

                if (fg.Cols[e.Col].Name == "iddmTinhTrang")
                {
                    cls.Update_TinhTrang(fg.GetIntValue(e.Row, "iddmTinhTrang"), fg.GetIntValue(e.Row, "ID_TaiSan"));
                    new Alert().ShowSuccess("Đã lưu");
                }

                if (fg.Cols[e.Col].Name == "iddmTrangThai")
                {
                    cls.Update_TrangThai(fg.GetIntValue(e.Row, "iddmTrangThai"), fg.GetIntValue(e.Row, "ID_TaiSan"));
                    new Alert().ShowSuccess("Đã lưu");
                }

                if (fg.Cols[e.Col].Name == "NgayBDCuoi")
                {
                    cls.BD_ThoiGianBaoDuongCuoi_CapNhat(fg.GetIntValue(e.Row, "ID_TaiSan"), Convert.ToDateTime(fg.GetData(e.Row, "NgayBDCuoi")));
                    new Alert().ShowSuccess("Đã lưu");
                }
            }
        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiTaiSan.EditValue != null)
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
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (cbbCNQuanLy.EditValue == "")
            {
                MessageBox.Show("Mời chọn chi nhánh");
                return;
            }
            frmCapNhatMaSoKeToan frm = new frmCapNhatMaSoKeToan();
            frm.machinhanh = Convert.ToString(cbbCNQuanLy.EditValue);
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.Show();
        }

        private void ucButton1_Click(object sender, EventArgs e)
        {
            frmThemMoiTheTaiSan frm = new frmThemMoiTheTaiSan();
            frm.Show();
        }
    }
}
