using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DauThau.DonGiaTaiSan
{
    public partial class frmImport_DonGia : Form
    {
        public frmImport_DonGia()
        {
            InitializeComponent();
        }

        private void frmImport_DonGia_Load(object sender, EventArgs e)
        {
            //nha cung cap
            Classes.clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            DataTable dtncc = ncc.DanhSach();
            cbbDonViChoMuon.Properties.DataSource = dtncc;

            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            cbbLoaiTS.Properties.DataSource = dtTS;
        }

        private void btnTaiMau_Click(object sender, EventArgs e)
        {
            DataTable excelTable = new DataTable();
            excelTable.Columns.Add("TenTaiSan", typeof(String));
            excelTable.Columns.Add("KyHieu", typeof(String));
            excelTable.Columns.Add("DonViTinh", typeof(String));
            excelTable.Columns.Add("DonGia", typeof(float));

            string[] selectedColumns = new[] { 
                "TenTaiSan",
                "KyHieu",
                "DonViTinh",
                "DonGia"
            };
            var dtChungLoai = new clsDM_ChungLoaiTS().DBDanhSachChungLoai(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            List<ChungLoaiTaiSan> lst = new List<ChungLoaiTaiSan>();
            foreach (DataRow row in dtChungLoai.Rows)
            {
                  lst.Add(new ChungLoaiTaiSan
                        {
                            ID_ChungLoaiTS = Convert.ToInt32(row["ID_ChungLoaiTS"]),
                            TenTaiSan = row["TenTaiSan"].ToString()
                        });
            }

            DataTable dt = new DataView(excelTable).ToTable(false, selectedColumns);
            new ExcelPlugin().ExportToExcel(dt, "Import_DonGiaChungLoai_" + cbbDonViChoMuon.Text, lst);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dtpTuNgay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Áp dụng từ ngày", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTuNgay.Focus();
                return;
            }
            if (string.IsNullOrEmpty(dtpDenNgay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Áp dụng đến ngày", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDenNgay.Focus();
                return;
            } 
            if (string.IsNullOrEmpty(cbbDonViChoMuon.Text))
            {
                MessageBox.Show("Thiếu thông tin: Nhà cung cấp", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbDonViChoMuon.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbLoaiTS.Text))
            {
                MessageBox.Show("Thiếu thông tin: Loại tài sản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbLoaiTS.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbNhomTS.Text))
            {
                MessageBox.Show("Thiếu thông tin: Nhóm tài sản", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbNhomTS.Focus();
                return;
            }
            DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
            if (dataExcel == null) { return; }
            try
            {
                foreach (DataRow row in dataExcel.Rows)
                {
                    if (row["TenTaiSan"].ToString() == "")
                    {
                        continue;
                    }
                    string KyHieu = row["KyHieu"].ToString();
                    string TenTaiSan = row["TenTaiSan"].ToString();
                    string DVT = row["DonViTinh"].ToString();
                    double DonGia = Convert.ToDouble(row["DonGia"]);
                    clsDM_ChungLoaiTS cls = new clsDM_ChungLoaiTS();
                    DataTable dtID_ChungLoai = cls.TimID_ChungLoaiTS(TenTaiSan, KyHieu);// ktra xem đã có chủng loại chưa
                    if (dtID_ChungLoai.Rows.Count > 0)// đã có chủng loại --> import vào bảng đơn giá áp dụng
                    {
                        int ID_ChungLoai = Convert.ToInt32(dtID_ChungLoai.Rows[0]["ID_ChungLoaiTS"]);
                        cls.DonGiaApDung_Import(Convert.ToDateTime(dtpTuNgay.EditValue), Convert.ToDateTime(dtpDenNgay.EditValue),
                                                ID_ChungLoai, Convert.ToInt32(cbbDonViChoMuon.EditValue), DonGia, "Import"
                               );
                    }
                    else // chưa có chủng loại --> thêm mới chủng loại --> import vào bảng đơn giá áp dụng
                    {
                        bool bTonTai = true;
                        int iID_NhomTaiSan = Convert.ToInt32(cbbNhomTS.EditValue);
                        string sNguoiTao = GlobalModuls.Global.glbUName;
                        DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                        DataTable dtInsert = cls.ImportThemChungLoaiMoi(iID_NhomTaiSan, KyHieu, TenTaiSan, DVT, sNguoiTao, daNgayTao, bTonTai);
                        if (dtInsert.Rows.Count > 0)
                        {
                            int ID_ChungLoai = Convert.ToInt32(dtID_ChungLoai.Rows[0]["ID_ChungLoaiTS"]);
                            cls.DonGiaApDung_Import(Convert.ToDateTime(dtpTuNgay.EditValue), Convert.ToDateTime(dtpDenNgay.EditValue),
                                                    ID_ChungLoai, Convert.ToInt32(cbbDonViChoMuon.EditValue), DonGia, "Import"
                                   );
                        }
                    }
                }
                new Alert().ShowSuccess("Import thành công!!!");
            }
            catch
            {
                new Alert().ShowWarning("Import thất bại!!!");
            }
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
            DataTable dt = nhom.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            DataRow row = dt.NewRow();
            row[0] = 0;
            row[1] = "Tất cả";
            dt.Rows.InsertAt(row, 0);
            cbbNhomTS.Properties.DataSource = dt;
        }
    }
}
