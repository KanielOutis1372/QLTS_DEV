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
    public partial class frmThemMoiTheTaiSan : Form
    {
        public int NewAssetID { get; private set; }

        public frmThemMoiTheTaiSan()
        {
            InitializeComponent();
        }

        private void frmThemMoiTheTaiSan_Load(object sender, EventArgs e)
        {
            LoadAllCombo();
            //Load_cbbLoaiTS();
            //Load_cbbNhomTS();
            //Load_cbbChungLoaiTS();
        }

        private void LoadAllCombo()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtnhan = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanhTT.Properties.DataSource = dtnhan;
            cbbChiNhanhQL.Properties.DataSource = dtnhan;

            var lts = new clsDM_LoaiTaiSan();
            var ncc = new clsDM_NhaCungCap();
            var dmc = new clsDanhMucChung();
            // Loại tài sản
            DataTable dtLoai = lts.DanhSach();
            cbbLoaiTS.Properties.DataSource = dtLoai;
            cbbLoaiTS.Tag = 1;
            // tình trạng
            DataTable dtttr = dmc.DanhSachTheoNhom("TaiSan_TinhTrang");
            cbbTinhTrang.Properties.DataSource = dtttr;
            //trạng thái
            DataTable dttth = dmc.DanhSachTheoNhom("TaiSan_TrangThai");
            cbbTrangThai.Properties.DataSource = dttth;
            //nguồn gốc
            DataTable dtng = dmc.DanhSachTheoNhom("TaiSan_NguonGoc");
            cbbNguonGoc.Properties.DataSource = dtng;

            //nha cung cap
            DataTable dtncc = ncc.DanhSach();
            cbbDonViChoMuon1.Properties.DataSource = dtncc;
            cbbDonViNgoaiSuDung1.Properties.DataSource = dtncc;
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            var nts = new clsDM_NhomTaiSan();
            DataTable m_dtNhomTS = nts.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            cbbNhomTS.Properties.DataSource = m_dtNhomTS;
        }

        DataTable m_dtChungLoai = new DataTable();

        private void cbbChungLoai_EditValueChanged(object sender, EventArgs e)
        {

            if (cbbChungLoai.EditValue != null && string.IsNullOrWhiteSpace(cbbChungLoai.Text) == false)
            {
                DataRow[] drr = m_dtChungLoai.Select("ID_ChungLoaiTS = " + Convert.ToInt32(cbbChungLoai.EditValue));
                if (drr != null && drr.Count() > 0)
                {
                    txtKyHieu.Text = drr[0]["KyHieu"].ToString();
                    txtHangSx.Text = drr[0]["TenHangSX"].ToString();
                }
            }
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            clsDM_ChungLoaiTS cl = new clsDM_ChungLoaiTS();
            // chủng loại
            m_dtChungLoai = cl.DanhSachTheoNhom(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            cbbChungLoai.Properties.DataSource = m_dtChungLoai;
        }

        private void cbbChiNhanhQL_EditValueChanged(object sender, EventArgs e)
        {
            //Get bộ phận
            if (cbbChiNhanhQL.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanhQL.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSoThe.Text.Trim()))
                {
                    MessageBox.Show("Thiếu thông tin: Số thẻ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoThe.Focus();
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
                if (string.IsNullOrEmpty(cbbChungLoai.Text))
                {
                    MessageBox.Show("Thiếu thông tin:Chủng loại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChungLoai.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtSoMay.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Số máy", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoMay.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(txtNguyenGia.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Nguyên giá", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNguyenGia.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbChiNhanhQL.Text))
                {
                    MessageBox.Show("Thiếu thông tin: chi nhánh quản lý gốc", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanhQL.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbChiNhanhTT.Text))
                {
                    MessageBox.Show("Thiếu thông tin: chi nhánh quản lý hiện tại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanhTT.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbTinhTrang.Text))
                {
                    MessageBox.Show("Thiếu thông tin: tình trạng", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbTinhTrang.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbTrangThai.Text))
                {
                    MessageBox.Show("Thiếu thông tin: trạng thái", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbTrangThai.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(cbbNguonGoc.Text))
                {
                    MessageBox.Show("Thiếu thông tin: nguồn gốc", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbNguonGoc.Focus();
                    return;
                }
                if (Convert.ToInt32(cbbNguonGoc.EditValue) == 122 || Convert.ToInt32(cbbNguonGoc.EditValue) == 164)
                {
                    if (string.IsNullOrEmpty(cbbDonViChoMuon1.Text))
                    {
                        MessageBox.Show("Thiếu thông tin: đơn vị ngoài quản lý", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cbbDonViChoMuon1.Focus();
                        return;
                    }
                }
                clsTaiSan taisan = new clsTaiSan();
                int iID_Kho_QuanLy = Convert.ToInt32(cbbKho.EditValue);
                string sSoKhung = "";
                string sSoMay = txtSoMay.Text;
                int iNamSanXuat = 0;
                if (txtNamSX.Text != "")
                {
                    iNamSanXuat = Convert.ToInt32(txtNamSX.Text);
                }
                decimal dcCongSuat = 0;
                if (txtCongSuat.Text != "")
                {
                    dcCongSuat = Convert.ToDecimal(txtCongSuat.Text);
                }
                decimal dcKhoiLuong = 0;
                if (txtKhoiLuong.Text != "")
                {
                    dcKhoiLuong = Convert.ToDecimal(txtKhoiLuong.Text);
                }
                string sKichThuoc = txtKichThuoc.Text;
                int iIddmNguonGoc = Convert.ToInt32(cbbNguonGoc.EditValue);
                int iIddmTinhTrang = Convert.ToInt32(cbbTinhTrang.EditValue);
                int iIddmTrangThai = Convert.ToInt32(cbbTrangThai.EditValue);
                int idchungloai = Convert.ToInt32(cbbChungLoai.EditValue);
                int iID_DonViNgoai_QL = 0;
                if (Convert.ToInt32(cbbDonViChoMuon1.EditValue) != 0)
                {
                    iID_DonViNgoai_QL = Convert.ToInt32(cbbDonViChoMuon1.EditValue);
                }
                int iID_DonViNgoai_TT = 0;
                if (Convert.ToInt32(cbbDonViNgoaiSuDung1.EditValue) != 0)
                {
                    iID_DonViNgoai_TT = Convert.ToInt32(cbbDonViNgoaiSuDung1.EditValue);
                }
                string sMaChiNhanh_QL = cbbChiNhanhQL.EditValue.ToString();
                string sMaChiNhanh_TT = cbbChiNhanhTT.EditValue.ToString();
                string NguoiTao = GlobalModuls.Global.glbUName;
                DateTime NgayTao = DateTime.Now;
                bool bTonTai = true;
                DateTime dtpNgaySuDung = dtpNgaySD.Value.Date;
                //if (dtpNgaySD.Text != "")
                //{
                //    dtpNgaySD = Convert.ToInt32(dtpNgaySD.Text);
                //}
                Int64 dnguyenGia = Convert.ToInt64(txtNguyenGia.Text);
                int idTaiSan_New = 0;
                DataTable dtCheck = taisan.CheckTrung_IDChungLoai_SoMay(idchungloai, sSoMay);
                if (dtCheck.Rows.Count > 0)
                {
                    MessageBox.Show("Đã có tài sản!!!");
                    return;
                }
                else
                {
                    //DataTable dtInsert = taisan.TaiSan_Insert(iID_Kho_QuanLy, idchungloai, sSoKhung, sSoMay, iNamSanXuat, dcCongSuat,
                    //                                        dcKhoiLuong, sKichThuoc, iIddmNguonGoc, iIddmTinhTrang, iIddmTrangThai,
                    //                                        iID_DonViNgoai_QL, sMaChiNhanh_QL, sMaChiNhanh_TT, NguoiTao, NgayTao,
                    //                                        bTonTai, iNamSuDung);

                    DataTable dtInsert = taisan.TaiSan_Insert_New(txtSoThe.Text.Trim(), iID_Kho_QuanLy, idchungloai
                                                                , sSoKhung, txtTenMay.Text.Trim(), sSoMay, iNamSanXuat, dcCongSuat
                                                                , dcKhoiLuong, sKichThuoc, iIddmNguonGoc
                                                                , iIddmTinhTrang, iIddmTrangThai
                                                                , iID_DonViNgoai_QL, sMaChiNhanh_QL, sMaChiNhanh_TT
                                                                , NguoiTao, NgayTao, bTonTai, dtpNgaySuDung, dnguyenGia);

                    if (dtInsert.Rows.Count > 0)
                    {
                        idTaiSan_New = Convert.ToInt32(dtInsert.Rows[0]["New_ID"]);
                        if (string.IsNullOrEmpty(txtSoThe.Text))
                        {
                            taisan.UpdateSoTheTaiSan(idTaiSan_New);
                        }

                    }
                }

                NewAssetID = idTaiSan_New;
                new Alert().ShowSuccess("Lưu thành công!!!");
                this.DialogResult = DialogResult.OK;
            }
            catch
            {
                new Alert().ShowWarning("Lưu thất bại!!!");
            }

        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbNguonGoc_EditValueChanged(object sender, EventArgs e)
        {
            Lock_ccNguonGoc();
        }

        private void Lock_ccNguonGoc()
        {
            if (Convert.ToInt32(cbbNguonGoc.EditValue) == 122 || Convert.ToInt32(cbbNguonGoc.EditValue) == 164)
            {
                cbbDonViChoMuon1.Enabled = true;
                cbbDonViNgoaiSuDung1.Enabled = false;
            }
            else
            {
                cbbDonViChoMuon1.Enabled = false;
                cbbDonViNgoaiSuDung1.Enabled = true;
            }
        }

        private void btnThemLoaiTS_Click(object sender, EventArgs e)
        {
            var frm = new DanhMuc.frmDM_LoaiTaiSan();
            frm.ShowDialog();
            Load_cbbLoaiTS();
        }

        private void Load_cbbLoaiTS()
        {
            var lts = new clsDM_LoaiTaiSan();
            DataTable dtLoai = lts.DanhSach();
            cbbLoaiTS.Properties.DataSource = dtLoai;
        }

        private void btnThemNhomTS_Click(object sender, EventArgs e)
        {
            var frm = new DanhMuc.frmDM_NhomTaiSan();
            frm.ShowDialog();
            Load_cbbNhomTS();
        }

        private void Load_cbbNhomTS()
        {
            var nts = new clsDM_NhomTaiSan();
            DataTable m_dtNhomTS = nts.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            cbbNhomTS.Properties.DataSource = m_dtNhomTS;
        }

        private void btnChungLoaiTS_Click(object sender, EventArgs e)
        {
            var frm = new DanhMuc.frmDM_ChungLoaiTaiSan();
            frm.ShowDialog();
            Load_cbbChungLoaiTS();
        }

        private void Load_cbbChungLoaiTS()
        {
            clsDM_ChungLoaiTS cl = new clsDM_ChungLoaiTS();
            // chủng loại
            m_dtChungLoai = cl.DanhSachTheoNhom(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            cbbChungLoai.Properties.DataSource = m_dtChungLoai;
        }
    }
}
