using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan.DSTheTaiSan
{
    public partial class frmImport_TaiSan : Form
    {
        public frmImport_TaiSan()
        {
            InitializeComponent();
        }

        private void frmImport_TaiSan_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh.Properties.DataSource = dt;
        }

        private void btnTaiMau_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Mời chọn chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            DataTable excelTable = new DataTable();
            excelTable.Columns.Add("MaChiNhanh_TT", typeof(String));
            excelTable.Columns.Add("TenTaiSan", typeof(String));
            excelTable.Columns.Add("HangSanXuat", typeof(String));
            excelTable.Columns.Add("KyHieu", typeof(String));
            excelTable.Columns.Add("SoMay", typeof(String));
            excelTable.Columns.Add("NamSanXuat", typeof(int));

            string[] selectedColumns = new[] { 
                "MaChiNhanh_TT",
                "TenTaiSan",
                "HangSanXuat",
                "KyHieu",
                "SoMay",
                "NamSanXuat"
            };
            DataTable dt = new DataView(excelTable).ToTable(false, selectedColumns);
            new ExcelPlugin().ExportToExcel(dt, "Import_TaiSan_" + cbbChiNhanh.Text);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            clsTaiSan cls = new clsTaiSan();
            if (cbbChiNhanh.Text == "")
            {
                MessageBox.Show("Mời chọn chi nhánh quản lý!!!");
                return;
            }
            clsDM_ChungLoaiTS clsCL = new clsDM_ChungLoaiTS();
            try
            {
                DataTable dataExcel = new ExcelPlugin().GetDataFromDialog();
                if (dataExcel == null) { return; }
                foreach (DataRow row in dataExcel.Rows)
                {
                    if (row["MaChiNhanh_TT"].ToString() == "")
                    {
                        continue;
                    }
                    string MaChiNhanh_TT = row["MaChiNhanh_TT"].ToString();
                    string TenTaiSan = row["TenTaiSan"].ToString();
                    string TenHangSanXuat = row["HangSanXuat"].ToString();
                    string KyHieu = row["KyHieu"].ToString();
                    string SoMay = row["SoMay"].ToString();
                    string MaChiNhanh_QL = Convert.ToString(cbbChiNhanh.EditValue);
                    int NamSanXuat ;
                    if (row["NamSanXuat"] == "")
                    {
                        NamSanXuat = 0;
                    }
                    else
                    {
                        NamSanXuat = Convert.ToInt32(row["NamSanXuat"]);
                    }
                    string sNguoiTao = GlobalModuls.Global.glbUName;
                    DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                    DataTable dtID_ChungLoai = clsCL.TimID_ChungLoaiTS(TenTaiSan, KyHieu);
                    //// nếu đã có chủng loại import tài sản luôn
                    if (dtID_ChungLoai.Rows.Count > 0)
                    {
                        int ID_ChungLoai = Convert.ToInt32(dtID_ChungLoai.Rows[0]["ID_ChungLoaiTS"]);
                        cls.TaiSan_Import(ID_ChungLoai, MaChiNhanh_QL, MaChiNhanh_TT, SoMay, NamSanXuat, sNguoiTao);
                    }
                    else // nếu chưa có chủng loại, thêm mới chủng loại --> thêm mới tài sản theo chủng loại vừa thêm
                    {
                        DataTable dtInsertCL = clsCL.InSertChungLoaiTaiSan(TenTaiSan, KyHieu, sNguoiTao, daNgayTao, TenHangSanXuat);
                        if (dtInsertCL.Rows.Count > 0)
                        {
                            int ID_ChungLoaiNew = Convert.ToInt32( dtInsertCL.Rows[0]["New_ID"]);
                            cls.TaiSan_Import(ID_ChungLoaiNew, MaChiNhanh_QL, MaChiNhanh_TT, SoMay, NamSanXuat, sNguoiTao);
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
    }
}
