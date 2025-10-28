using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.DonHang;
using TNG_TaiSan.QuanLyKho.DeNghiCap;

namespace TNG_TaiSan.QuanLyKho.KhoTaiSan
{
    public partial class frmDeNghiCap_ChiTiet : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public string sMaChiNhanh = "";
        public bool isUpdate = false;
        public int iID_DeNghi = 0;
        public frmDeNghiCap_ChiTiet()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
        }

        private void frmDeNghiCap_CU_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            cbbChiNhanh.Properties.DataSource = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            if (sMaChiNhanh != "") cbbChiNhanh.EditValue = sMaChiNhanh;

            //// load loại tài sản
            //clsDM_LoaiTaiSan clsLoai = new clsDM_LoaiTaiSan();
            //DataTable dtLoai = clsLoai.DanhSach();

            //// Lọc chỉ giữ lại các dòng có ID = 9
            //DataTable dtFiltered = dtLoai.AsEnumerable()
            //                             .Where(row => row.Field<int>("ID_LoaiTaiSan") == 9)
            //                             .CopyToDataTable();
            
            if (isUpdate) LoadPhieuDeNghi();
        }

        private void LoadPhieuDeNghi()
        {
            clsDeNghiCap dnc = new clsDeNghiCap();
            var dtDeNghi = dnc.DeNghiCap_SelectOne(iID_DeNghi);
            cbbChiNhanh.EditValue = dtDeNghi.Rows[0]["MaChiNhanh"].ToString();
            txtTenDeNghi.Text = dtDeNghi.Rows[0]["TenDeNghi"].ToString();
            txtNoiDung.Text = dtDeNghi.Rows[0]["NoiDung"].ToString();

            var dtDeNghiCT = new clsDeNghiCap().DeNghiCap_ChiTiet_GetByID_DeNghiCap(iID_DeNghi);
            fg.SetDataSource(dtDeNghiCT, true);
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            int iID_ChungLoaiTS = fg.GetIntValue(e.Row, "ID_ChungLoaiTS");
            if (fg.GetDecimalValue(e.Row, "SoLuong") < 0)
            {
                MessageBox.Show("Số lượng < 0 !!! tại dòng " + fg.GetIntValue(e.Row, "STT"), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fg.SetData(e.Row, "SoLuong", 1);
                return;
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmDanhSachChungLoaiPTVT frm = new frmDanhSachChungLoaiPTVT();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frm.lst)
                {
                    bool isExist = false;
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (item.iID_ChungLoaiTS == fg.GetIntValue(i, "ID_ChungLoaiTS"))
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        int irow = fg.Rows.Count;
                        fg.Rows.Add();
                        fg[irow, "ID_ChungLoaiTS"] = item.iID_ChungLoaiTS;
                        fg[irow, "TenTaiSan"] = item.sTenTaiSan;
                        fg[irow, "KyHieu"] = item.sKyHieu;
                        fg[irow, "DonViTinh"] = item.sDVT;
                        fg[irow, "TenHangSX"] = item.sHangSX;
                        fg[irow, "SoLuong"] = 1;
                    }
                }
                fg.SetSTT();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingSave();
        }

        private void HandlingSave()
        {
            if (cbbChiNhanh.EditValue.ToString() == "")
            {
                MessageBox.Show("Chọn chi nhánh!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (fg.Rows.Count <= fg.Rows.Fixed)
            {
                MessageBox.Show("Danh sách phụ tùng/ vật tư trống!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
                DateTime dNgayDeNghi = dtpNgayDeNghi.Value;
                string sTenDeNghi = txtTenDeNghi.Text.Trim();
                string sNoiDung = txtNoiDung.Text.Trim();
                string sNguoiTao = GlobalModuls.Global.glbUName;
                string sNguoiSua = GlobalModuls.Global.glbUName;

                if (!isUpdate) // thêm mới
                {
                    DataTable dt = new clsDeNghiCap().DeNghiCap_Insert(sMaChiNhanh, 9, sTenDeNghi, sNoiDung, sNguoiTao, dNgayDeNghi);
                    if (dt.Rows.Count > 0)
                    {
                        int iID_DeNghiCap = Convert.ToInt32(dt.Rows[0]["New_ID"].ToString());
                        for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                        {
                            int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                            decimal dSoLuong = fg.GetDecimalValue(i, "SoLuong");
                            string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                            new clsDeNghiCap().DeNghiCap_ChiTiet_Insert(iID_DeNghiCap, iID_ChungLoaiTS, dSoLuong, sGhiChu);
                        }
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    var dt = new clsDeNghiCap().DeNghiCap_Update(iID_DeNghi, sMaChiNhanh, sTenDeNghi, sNoiDung, sNguoiSua);

                    if (dt.Rows.Count > 0)
                    {
                        DataTable dtCT = new DataTable();
                        dtCT.Columns.Add("ID_DeNghiCap", typeof(int));
                        dtCT.Columns.Add("ID_ChungLoaiTS", typeof(int));
                        dtCT.Columns.Add("SoLuong", typeof(int));
                        dtCT.Columns.Add("GhiChu", typeof(string));

                        for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                        {
                            int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                            int iSoLuong = fg.GetIntValue(i, "SoLuong");
                            string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                            dtCT.Rows.Add(iID_DeNghi, iID_ChungLoaiTS, iSoLuong, sGhiChu);
                        }
                        var dtChiTiet = new clsDeNghiCap().DeNghiCapCT_Update(dtCT);
                    }
                    
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                new Alert().ShowError("Đã xảy ra lỗi!!!");
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
        }

        private void xóaChủngLoạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.RemoveItem(fg.RowSel);
            fg.SetSTT();
        }
    }

    public class DeNghiCap_CT
    {
        public int iID_ChungLoaiTS {set; get;}
        public decimal dSoLuong { set; get; }
        public string sGhiChu { set; get; }

        public DeNghiCap_CT(int _iID_ChungLoaiTS, decimal _dSoLuong, string _sGhiChu)
        {
            this.iID_ChungLoaiTS = _iID_ChungLoaiTS;
            this.dSoLuong = _dSoLuong;
            this.sGhiChu = _sGhiChu;
        }
    }
}
