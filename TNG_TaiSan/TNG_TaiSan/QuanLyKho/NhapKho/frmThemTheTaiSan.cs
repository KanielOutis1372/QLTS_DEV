using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmThemTheTaiSan : Form
    {
        public Int64 idchungloai, idkho, idphieunhap_chitiet, idLoaiPhieuNhapKho, idDonVi, SL_ThietBi, iNguyenGia;
        public bool isUpdate = false;
        public string sTenMay;
        public int iID_TaiSan;
        public frmThemTheTaiSan()
        {
            InitializeComponent();
        }

        private void frmThemTheTaiSan_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanh_Goc.Properties.DataSource = dt;
            clsDM_NhaCungCap clsNCC = new clsDM_NhaCungCap();
            cbbDonViChoMuon.Properties.DataSource = clsNCC.DanhSach();
            Load_ThongTinChungLoai();
            CheckSoLuongThe();

            if (isUpdate)
            {
                LoadThongTinMMTB();
            }
        }

        private void LoadThongTinMMTB()
        {
            var dt = new clsKho_PhieuNhap_TaiSan().PhieuNhap_TaiSan_WID(iID_TaiSan);
            txtLoaiTS.Text = dt.Rows[0]["TenLoai"].ToString();
            txtNhomTS.Text = dt.Rows[0]["TenNhomTS"].ToString();
            txtChungLoai.Text = dt.Rows[0]["TenTaiSan"].ToString();
            txtKyHieu.Text = dt.Rows[0]["KyHieu"].ToString();
            txtDVT.Text = dt.Rows[0]["DonViTinh"].ToString();
            txtHangSx.Text = dt.Rows[0]["TenHangSX"].ToString();
            txtSoThe.Text = dt.Rows[0]["SoThe_TaiSan"].ToString();
            txtTenMay.Text = dt.Rows[0]["TenMay"].ToString();
            txtSoMay.Text = dt.Rows[0]["SoMay"].ToString();
            txtNguyenGia.Text = Convert.ToDecimal(dt.Rows[0]["NguyenGia"]).ToString("N0");
            txtSoKhung.Text = dt.Rows[0]["SoKhung"].ToString();
            dtpNamSD.Value = Convert.ToDateTime(dt.Rows[0]["NgaySuDung"].ToString());
            txtCongSuat.Text = dt.Rows[0]["CongSuat"].ToString();
            txtKhoiLuong.Text = dt.Rows[0]["KhoiLuong"].ToString();
            txtKichThuoc.Text = dt.Rows[0]["KichThuoc"].ToString();
            cbbChiNhanh_Goc.EditValue = dt.Rows[0]["MaChiNhanh_QL"].ToString();
            cbbDonViChoMuon.EditValue = Convert.ToInt32(dt.Rows[0]["ID_DonViNgoai_QL"].ToString());
            int iID_LoaiPhieuNhap = (int)dt.Rows[0]["ID_LoaiPhieuNhap"];
            if (iID_LoaiPhieuNhap == 42 || iID_LoaiPhieuNhap == 41)
            {
                cbbDonViChoMuon.Visible = ucLabel17.Visible = ucLabel19.Visible = true;
                ucLabel17.Text = "Đơn vị cho thuê";
                cbbDonViChoMuon.EditValue = idDonVi;
            }
            else
            {
                cbbDonViChoMuon.Visible = ucLabel17.Visible = ucLabel19.Visible = false;
            }
        }

        private void Load_ThongTinChungLoai()
        {
            Classes.clsTaiSan taisan = new Classes.clsTaiSan();
            DataTable dt = taisan.LoadThongTinTheTaiSan(idchungloai);
            if (dt.Rows.Count > 0)
            {
                txtLoaiTS.Text = dt.Rows[0]["TenLoai"].ToString();
                txtNhomTS.Text = dt.Rows[0]["TenNhomTS"].ToString();
                txtChungLoai.Text = dt.Rows[0]["TenTaiSan"].ToString();
                txtTenMay.Text = sTenMay;
                //txtNguyenGia.Text = String.Format("#,##0", iNguyenGia.ToString());
                txtNguyenGia.Text = iNguyenGia.ToString("N0");
                txtKyHieu.Text = dt.Rows[0]["KyHieu"].ToString();
                txtDVT.Text = dt.Rows[0]["DonViTinh"].ToString();
                txtHangSx.Text = dt.Rows[0]["TenHangSX"].ToString();
                if (idLoaiPhieuNhapKho == 42 || idLoaiPhieuNhapKho == 41)
                {
                    cbbDonViChoMuon.Visible = ucLabel17.Visible = ucLabel19.Visible = true;
                    ucLabel17.Text = "Đơn vị cho thuê";
                    cbbDonViChoMuon.EditValue = idDonVi;
                }
                else
                {
                    cbbDonViChoMuon.Visible = ucLabel17.Visible = ucLabel19.Visible = false;
                }
            }

            DataTable dtChinhanh = taisan.MaChiNhanh(idkho);
            if (dtChinhanh.Rows.Count > 0)
            {
                cbbChiNhanh_Goc.EditValue = dtChinhanh.Rows[0]["MaChiNhanh"];
            }
        }

        private bool CheckSoLuongThe() {
            bool check = false;
            clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            DataTable dt = taisan.DanhSachTheTaiSan(idphieunhap_chitiet);
            if (dt.Rows.Count > 0)
            {
                var SLThe = dt.Rows.Count;
                if (SL_ThietBi == SLThe)
                {
                    check = true;
                }
            }
            return check;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsTaiSan taisan = new clsTaiSan();
            if (string.IsNullOrEmpty(txtTenMay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tên máy", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMay.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtSoMay.Text))
            {
                MessageBox.Show("Thiếu thông tin: Số máy", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoMay.Focus();
                return;
            }
            if ((string.IsNullOrEmpty(txtNguyenGia.Text) || Convert.ToDecimal(txtNguyenGia.Text) <= 0) 
                && (idLoaiPhieuNhapKho == 40 || idLoaiPhieuNhapKho == 41))
            {
                MessageBox.Show("Thiếu thông tin: Nguyên giá", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNguyenGia.Focus();
                return;
            }
            //if (string.IsNullOrEmpty(txtSoThe.Text))
            //{
            //    MessageBox.Show("Thiếu thông tin: Số thẻ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtSoThe.Focus();
            //    return;
            //}
            if (idLoaiPhieuNhapKho == 42 || idLoaiPhieuNhapKho == 41)// phiếu nhập mượn || phiếu nhập thuê
            {
                if (string.IsNullOrEmpty(cbbDonViChoMuon.Text))
                {
                    MessageBox.Show("Thiếu thông tin: Đơn vị ngoài", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbDonViChoMuon.Focus();
                    return;
                }
            }
            string sSothe = txtSoThe.Text.Trim();
            Int64 iID_Kho_QuanLy = idkho;
            string sSoKhung = txtSoKhung.Text;
            string sTenMay = txtTenMay.Text.Trim();
            string sSoMay = txtSoMay.Text.Trim();
            int iNamSanXuat = 0;
            decimal dcCongSuat = Convert.ToDecimal(txtCongSuat.Text);
            decimal dcKhoiLuong = Convert.ToDecimal(txtKhoiLuong.Text);
            string sKichThuoc = txtKichThuoc.Text;
            int iIddmNguonGoc = 0;// nguồn gốc được update sau khi phiếu nhập dc duyệt
            int iIddmTinhTrang = 113;
            int iIddmTrangThai = 311; //311: lưu kho / ko sử dụng; 116: đang sử dụng
            int iID_DonViNgoai_QL = Convert.ToInt32(cbbDonViChoMuon.EditValue);
            string sMaChiNhanh_QL = cbbChiNhanh_Goc.EditValue.ToString();
            string sMaChiNhanh_TT = cbbChiNhanh_Goc.EditValue.ToString();
            string NguoiTao = GlobalModuls.Global.glbUName;
            DateTime NgayTao = DateTime.Now;
            bool bTonTai = false;
            DateTime iNamSuDung = dtpNamSD.Value.Date;
            Int64 dNguyenGia = Convert.ToInt64(txtNguyenGia.Text.Replace(".", ""));
            if (!isUpdate)
            {
                DataTable dtCheck = taisan.CheckTrung_IDChungLoai_SoMay(idchungloai, sSoMay);
                if (dtCheck.Rows.Count > 0)
                {
                    MessageBox.Show("Đã có tài sản!!!");
                    return;
                }
                else
                {
                    DataTable dtInsert = taisan.TaiSan_Insert_New(sSothe, idkho, idchungloai, sSoKhung, sTenMay
                                                                    , sSoMay, iNamSanXuat, dcCongSuat, dcKhoiLuong, sKichThuoc, iIddmNguonGoc
                                                                    , iIddmTinhTrang, iIddmTrangThai, iID_DonViNgoai_QL, sMaChiNhanh_QL
                                                                    , sMaChiNhanh_TT, NguoiTao, NgayTao, bTonTai, iNamSuDung, dNguyenGia);
                    if (dtInsert.Rows.Count > 0)
                    {
                        var idTaiSan = Convert.ToInt32(dtInsert.Rows[0]["New_ID"]);
                        if (sSothe == "")
                        {
                            taisan.UpdateSoTheTaiSan(idTaiSan);
                        }

                        #region insert idTaiSan vừa tạo vào phiếu nhập
                        clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
                        cls.ThemMoiChiTiet2(idphieunhap_chitiet, idTaiSan, "");
                        #endregion

                        txtSoThe.Text = "";
                        txtSoMay.Text = "";
                        txtNguyenGia.Text = "";
                        new Alert().ShowSuccess("Lưu thành công!!!");

                        if (CheckSoLuongThe() == true)
                        {
                            btnLuu.Enabled = false;
                            new Alert().ShowSuccess("Đã đủ số lượng thẻ tài sản");
                        }
                    }
                }
            }
            else
            {
                var dt = new clsKho_PhieuNhap_TaiSan().Kho_PhieuNhap_TaiSan_Update_WID(iID_TaiSan, sSothe, sTenMay, sSoMay, iNguyenGia, sSoKhung
                                                                                        , iNamSuDung, dcCongSuat, dcKhoiLuong, sKichThuoc);
                if (dt.Rows.Count > 0)
                {
                    new Alert().ShowSuccess("Cập nhật thông tin thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    new Alert().ShowError("Đã xảy ra lỗi!!!");
                }
            }
        }
    }
}
