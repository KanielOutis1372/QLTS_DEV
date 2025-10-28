using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using System.Data.SqlTypes;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmChiTietTaiSan : Form
    {
        private bool isEdit;
        public bool isOnlyView = false;
        DataTable m_dtNhomTS = new DataTable();
        DataTable m_dtChungLoai = new DataTable();
        int m_iID_TaiSan = -1;
        public frmChiTietTaiSan(int id = -1)
        {
            InitializeComponent();
            m_iID_TaiSan = id;
            //btnCapNhat.KiemTraChucNang(396);
        }

        private void frmChiTietTaiSan_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtnhan = cls.DanhSachChiNhanhTheoHeThong();
            cbbChiNhanhNhan.Properties.DataSource = dtnhan;
            cbbChiNhanhQL.Properties.DataSource = dtnhan;


            isEdit = false;
            LoadAllCombo();

            if (m_iID_TaiSan > 0)
            {
                LockEdit(true);
                LoadTaiSan();
            }
            else
            {
                LockEdit(false);
            }
            if (isOnlyView == true)
            {
                btnCapNhat.Visible = false;
                btnHuy.Visible = false;
            }

        }

        private void LoadTaiSan()
        {
            if (m_iID_TaiSan > 0)
            {
                var cls = new clsTaiSan();
                //cls.iID_TaiSan = m_iID_TaiSan;
                //DataTable dt = cls.SelectOne();

                DataTable dt = cls.GetAll_v2(m_iID_TaiSan);
                if (dt != null && dt.Rows.Count == 1)
                {
                    txtSoThe.Text = dt.Rows[0]["SoThe_TaiSan"].ToString();
                    txtMSKT.Text = dt.Rows[0]["MaSoKeToan"].ToString();
                    cbbLoaiTS.EditValue = dt.Rows[0]["ID_LoaiTaiSan"];
                    cbbNhomTS.EditValue = dt.Rows[0]["ID_NhomTaiSan"];
                    cbbChungLoai.EditValue = dt.Rows[0]["ID_ChungLoaiTS"];
                    cbbChiNhanhQL.EditValue = dt.Rows[0]["MaChiNhanh_QL"];
                    cbbChiNhanhNhan.EditValue = dt.Rows[0]["MaChiNhanhSD"];
                    txtKhoQL.Text = dt.Rows[0]["TenKho"].ToString();
                    cbbTinhTrang.EditValue = dt.Rows[0]["MaTinhTrang"];
                    cbbTrangThai.EditValue = dt.Rows[0]["MaTrangThai"];
                    cbbNguonGoc.EditValue = dt.Rows[0]["MaNguonGoc"];
                    ckSuDung.Checked = Convert.ToBoolean(dt.Rows[0]["TonTai"]);
                    cbbDonViChoMuon.EditValue = dt.Rows[0]["ID_DonViNgoai_QL"].ToString();
                    txtDonViNgoaiTT.Text = dt.Rows[0]["DonViNgoai_TT"].ToString();
                    txtTenMay.Text = dt.Rows[0]["TenMay"].ToString();
                    if (dt.Rows[0]["CongSuat"] != DBNull.Value)
                    {
                        txtCongSuat.Text = Convert.ToDouble(dt.Rows[0]["CongSuat"]).ToString();
                    }
                    if (dt.Rows[0]["KhoiLuong"] != DBNull.Value)
                    {
                        txtKhoiLuong.Text = Convert.ToDouble(dt.Rows[0]["KhoiLuong"]).ToString();
                    }
                    if (dt.Rows[0]["KichThuoc"] != DBNull.Value)
                    {
                        txtKichThuoc.Text = dt.Rows[0]["KichThuoc"].ToString();
                    }

                    if (dt.Rows[0]["ID_NhaCC"] != DBNull.Value)
                    {
                        cbbNhaCungCap.EditValue = dt.Rows[0]["ID_NhaCC"];
                    }
                    if (dt.Rows[0]["SoMay"] != DBNull.Value)
                    {
                        txtSoMay.Text = dt.Rows[0]["SoMay"].ToString();
                    }
                    if (dt.Rows[0]["NamSanXuat"] != DBNull.Value)
                    {
                        //dtpNamSX.CustomFormat = "yyyy";
                        //dtpNamSX.Value = new DateTime(Convert.ToInt32(dt.Rows[0]["NamSanXuat"]), 1, 1);
                        txtNamSX.Text = dt.Rows[0]["NamSanXuat"].ToString();
                    }
                    else
                    {
                        dtpNamSX.Format = DateTimePickerFormat.Short;
                    }

                    if (dt.Rows[0]["NamSuDung"] != DBNull.Value)
                    {
                        //dtpNamSD.CustomFormat = "yyyy";
                        //dtpNamSD.Value = new DateTime(Convert.ToInt32(dt.Rows[0]["NamSuDung"]), 1, 1);
                        txtNamSD.Text = dt.Rows[0]["NamSuDung"].ToString();
                    }
                    else
                    {
                        dtpNamSX.Format = DateTimePickerFormat.Short;
                    }

                    if (dt.Rows[0]["HanBaoHanh"] != DBNull.Value)
                    {
                        dtpHanBaoHanh.CustomFormat = "dd/MM/yyyy";
                        dtpHanBaoHanh.Value = DateTime.Parse(dt.Rows[0]["HanBaoHanh"].ToString());
                        dtpHanBaoHanh.Value = DateTime.Parse(dt.Rows[0]["HanBaoHanh"].ToString());
                    }
                    else
                    {
                        dtpHanBaoHanh.Value = null;
                        //dtpHanBaoHanh.Value = DBNull.Value;
                    }
                    if (dt.Rows[0]["NienHanSuDung"] != DBNull.Value)
                    {
                        txtNienHan.Text = dt.Rows[0]["NienHanSuDung"].ToString();
                    }
                    else
                    {
                        txtNienHan.Text = "";
                    }

                }

            }
        }

        private void LoadAllCombo()
        {
            var ht = new clsHeThong_Append();

            var lts = new clsDM_LoaiTaiSan();

            var ncc = new clsDM_NhaCungCap();
            var dmc = new clsDanhMucChung();

            // Loại tài sản
            DataTable dtLoai = lts.DanhSach();
            cbbLoaiTS.Properties.DataSource = dtLoai;
            cbbLoaiTS.Tag = 1;
            // nhóm tài sản


            // nhà cung cấp
            DataTable dtncc = ncc.DanhSach();
            cbbNhaCungCap.Properties.DataSource = dtncc;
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

            cbbDonViChoMuon.Properties.DataSource = dtncc;
        }

        private void LockEdit(bool block)
        {
            isEdit = !block;
            //dtpNamSX.Visible = dtpHanBaoHanh.Visible = true;
            txtKyHieu.ReadOnly = txtHangSx.ReadOnly = true;
            //pn1.Enabled = pn2.Enabled = pn3.Enabled = pn4.Enabled = !block;

            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = block;
            cbbLoaiTS.Enabled = cbbNhomTS.Enabled = cbbChungLoai.Enabled = cbbNguonGoc.Enabled =
                cbbTinhTrang.Enabled = cbbTrangThai.Enabled = ckSuDung.Enabled = txtMSKT.Enabled = btnThemLoaiTS.Enabled = 
                btnThemNhomTS.Enabled = btnThemChungLoaiTS.Enabled = txtNamSD.Enabled = txtNamSX.Enabled = !block;
            txtSoMay.Enabled = txtCongSuat.Enabled = txtKhoiLuong.Enabled = txtKichThuoc.Enabled =
                dtpNamSX.Enabled = dtpHanBaoHanh.Enabled = txtNienHan.Enabled = cbbNhaCungCap.Enabled
                = cbbChiNhanhNhan.Enabled = cbbChiNhanhQL.Enabled = cbbDonViChoMuon.Enabled = txtTenMay.Enabled = txtSoThe.Enabled = !block;
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            //cbbNhomTS.Tag = 0;
            ////if (isEdit)
            ////{
            //    if (cbbLoaiTS.Tag.ToString() == "1" && cbbLoaiTS.EditValue != null && string.IsNullOrWhiteSpace(cbbLoaiTS.Text) == false)
            //    {
            //        DataRow[] drr = m_dtNhomTS.Select("ID_LoaiTaiSan ='" + Convert.ToInt32(cbbLoaiTS.EditValue) + "'");
            //        if (drr != null && drr.Count() > 0)
            //        {
            //            cbbNhomTS.Properties.DataSource = drr.CopyToDataTable();
            //            cbbNhomTS.Tag = 1;
            //        }
            //    }
            ////}
            var nts = new clsDM_NhomTaiSan();
            int iID_LTS = Convert.ToInt32(cbbLoaiTS.EditValue);
            m_dtNhomTS = nts.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            cbbNhomTS.Properties.DataSource = m_dtNhomTS;
        }

        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            //cbbChungLoai.Tag = 0;
            ////if (isEdit)
            ////{
            //    if (cbbNhomTS.Tag.ToString() == "1" && cbbNhomTS.EditValue != null && string.IsNullOrWhiteSpace(cbbNhomTS.Text) == false)
            //    {
            //        DataRow[] drr = m_dtChungLoai.Select("ID_NhomTaiSan ='" + Convert.ToInt32(cbbNhomTS.EditValue) + "'");
            //        if (drr != null && drr.Count() > 0)
            //        {
            //            cbbChungLoai.Properties.DataSource = drr.CopyToDataTable();
            //            cbbChungLoai.Tag = 1;
            //        }
            //    }
            ////}

            clsDM_ChungLoaiTS cl = new clsDM_ChungLoaiTS();
            // chủng loại
            m_dtChungLoai = cl.DanhSachTheoNhom(Convert.ToInt32(cbbLoaiTS.EditValue), Convert.ToInt32(cbbNhomTS.EditValue));
            cbbChungLoai.Properties.DataSource = m_dtChungLoai;
        }

        private void cbbChungLoai_EditValueChanged(object sender, EventArgs e)
        {
            //txtKyHieu.Text = txtHangSx.Text = "";
            //cbbChungLoai.Tag.ToString() == "1" && 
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

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
            LoadTaiSan();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int kq = 0;
            if (string.IsNullOrWhiteSpace(txtSoThe.Text.Trim()) || string.IsNullOrWhiteSpace(cbbLoaiTS.Text) || string.IsNullOrWhiteSpace(cbbNhomTS.Text) || string.IsNullOrWhiteSpace(cbbChungLoai.Text)
                || string.IsNullOrWhiteSpace(cbbChiNhanhQL.Text) || string.IsNullOrWhiteSpace(txtSoMay.Text) || txtSoThe.Text.Trim() == "")
            {
                kq++;
                MessageBox.Show("Hãy điền đầy đủ các thông tin có dấu *", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            if (kq == 0)
            {
                try
                {
                    clsTaiSan cls = new clsTaiSan();
                    int iID_ChungLoaiTS = Convert.ToInt32(cbbChungLoai.EditValue);
                    int iID_NhaCC = -1;
                    if (cbbNhaCungCap.EditValue != null)
                    {
                        iID_NhaCC = Convert.ToInt32(cbbNhaCungCap.EditValue);
                    }
                    string sSoMay = txtSoMay.Text.Trim();
                    int iNamSanXuat = string.IsNullOrWhiteSpace(txtNamSX.Text) ? 0 : Convert.ToInt32(txtNamSX.Text);
                    decimal dcCongSuat = string.IsNullOrWhiteSpace(txtCongSuat.Text) ? 0 : Convert.ToDecimal(txtCongSuat.Text);
                    decimal dcKhoiLuong = string.IsNullOrWhiteSpace(txtKhoiLuong.Text) ? 0 : Convert.ToDecimal(txtKhoiLuong.Text);
                    string sKichThuoc = txtKichThuoc.Text.Trim();
                    //DateTime daHanBaoHanh = new DateTime();
                    //if (dtpHanBaoHanh.Text != "")
                    //{
                    //    daHanBaoHanh = (DateTime)dtpHanBaoHanh.Value;
                    //}
                    //else
                    //{
                    //    daHanBaoHanh = Convert.ToDateTime(SqlDateTime.Null);
                    //}
                    int iNienHanSuDung = string.IsNullOrWhiteSpace(txtNienHan.Text) ? 0 : Convert.ToInt32(txtNienHan.Text);
                    int iIddmNguonGoc = cbbNguonGoc.EditValue == DBNull.Value ? 0 : Convert.ToInt32(cbbNguonGoc.EditValue);
                    int iIddmTinhTrang = cbbTinhTrang.EditValue == DBNull.Value ? 0 : Convert.ToInt32(cbbTinhTrang.EditValue);
                    int iIddmTrangThai = cbbTrangThai.EditValue == DBNull.Value ? 0 : Convert.ToInt32(cbbTrangThai.EditValue);
                    int idDonViNgoai_QL = 0;
                    if (cbbDonViChoMuon.EditValue == "")
                    {
                        idDonViNgoai_QL = 0;
                    }
                    else
                    {
                        idDonViNgoai_QL = Convert.ToInt32(cbbDonViChoMuon.EditValue);
                    }
                    string sMaChiNhanh_QL = Convert.ToString(cbbChiNhanhQL.EditValue);
                    string sMaChiNhanh_TT = Convert.ToString(cbbChiNhanhNhan.EditValue);
                    string sNguoiSua = GlobalModuls.Global.glbUName;
                    DateTime daNgaySua = GlobalModuls.Global.NgayLV();
                    //int iNamSuDung = Convert.ToInt32( txtNamSD.Text);
                    int iNamSuDung = string.IsNullOrWhiteSpace(txtNamSD.Text) ? 0 : Convert.ToInt32(txtNamSD.Text);
                    cls.Update_v2(txtSoThe.Text.Trim(),txtMSKT.Text.Trim(), m_iID_TaiSan, iID_ChungLoaiTS, iID_NhaCC, sSoMay, iNamSanXuat, dcCongSuat, dcKhoiLuong, sKichThuoc, 
                               iNienHanSuDung, iIddmNguonGoc, iIddmTinhTrang, iIddmTrangThai, idDonViNgoai_QL, sMaChiNhanh_QL, sMaChiNhanh_TT, sNguoiSua, daNgaySua, iNamSuDung, txtTenMay.Text.Trim());
                    new Alert().ShowSuccess("Đã cập nhật thông tin thành công.");
                }
                catch
                {
                    new Alert().ShowError("Đã xảy ra lỗi, không thể cập nhật thông tin");
                }
                LockEdit(true);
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

        private void btnThemChungLoaiTS_Click(object sender, EventArgs e)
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

        //private void btnXoa_Click(object sender, EventArgs e)
        //{
        //    if (m_iID_TaiSan > 0)
        //    {
        //        DialogResult rs = MessageBox.Show("Xác nhận xóa tài sản này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        //        if (rs == DialogResult.Yes)
        //        {
        //            var cls = new clsTaiSan();
        //            cls.iID_TaiSan = m_iID_TaiSan;
        //            cls.SelectOne();
        //            cls.sNguoiSua = GlobalModuls.Global.glbUName;
        //            cls.daNgaySua = GlobalModuls.Global.NgayLV();
        //            cls.bTonTai = false;
        //            if (cls.Update())
        //            {
        //                this.Close();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Xóa thất bại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            }
        //        }
        //    }
        //}
    }
    class TinhTrang
    {
        public int ID_TinhTrang { get; set; }
        public string TenTinhTrang { get; set; }
    }
}
