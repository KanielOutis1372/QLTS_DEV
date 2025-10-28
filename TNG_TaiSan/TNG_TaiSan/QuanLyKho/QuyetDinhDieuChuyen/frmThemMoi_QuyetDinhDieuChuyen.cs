using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.KhoTaiSan;
namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmThemMoi_QuyetDinhDieuChuyen : Form
    {
        public string maChiNhanh { set; get; }
        public int loaits;
        private List<LuaChon_TaiSanChiNhanh> ListTheTaiSan = new List<LuaChon_TaiSanChiNhanh>();

        public frmThemMoi_QuyetDinhDieuChuyen()
        {
            InitializeComponent();
        }

        private void frmThemMoi_QuyetDinhDieuChuyen_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            //Chi nhánh gửi 
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhGui.Properties.DataSource = dt;
            cbbChiNhanhGui.Tag = 0;
            cbbChiNhanhGui.Tag = 1;
            cbbChiNhanhGui.EditValue = maChiNhanh;

            DataTable dt2 = cls.Get_DanhSach_ChiNhanh_May();
            cbbChiNhanhNhan.Properties.DataSource = dt2;
            cbbChiNhanhNhan.Tag = 0;
            cbbChiNhanhNhan.Tag = 1;
            cbbChiNhanhNhan.EditValue = null;

            dateNgayLap.EditValue = DateTime.Now;

            //Load số phiếu
            txtSoPhieu.Text = new clsHeThong_Append().TaoMaSoMacDinh("DieuChuyen", "");

            //loai dieu chuyen
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dtLoai = danhmuc.LoaiPhieu_DieuChuyen();
            cbbLoai.Properties.DataSource = dtLoai;
            cbbLoai.EditValue = 167;

            //don vi ngoài
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            cbbDVMuon.Properties.DataSource = ncc.SelectAll();
        }

        #region Sự kiện
        private void cbbChiNhanhGui_EditValueChanged(object sender, EventArgs e)
        {
            //Get bộ phận
            if (cbbChiNhanhGui.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanhGui.EditValue.ToString());
            cbbKhoGui.Properties.DataSource = dt;
            cbbKhoGui.Tag = 0;
            cbbKhoGui.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKhoGui.EditValue = dt.Rows[dt.Rows.Count - 1]["ID_DMKhoTS"];
                fg.DataSource = null;
            }

            //if ((int)cbbLoai.EditValue == 169 || (int)cbbLoai.EditValue == 251) // xuất trả thuê, mượn đơn vị ngoài
            //{
            //    cbbDVMuon.EditValue = null;
            //}

        }

        private void cbbChiNhanhNhan_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChiNhanhNhan.EditValue == null) return;
            if (cbbChiNhanhNhan.EditValue.ToString() == cbbChiNhanhGui.EditValue.ToString())
            {
                cbbChiNhanhNhan.EditValue = null;
            }
            if ((int)cbbLoai.EditValue == 168)
            {
                fg.DeleteAllRows();
                ListTheTaiSan.Clear();
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    fg.DeleteSelectedRows();
            //    //Xóa thẻ tài sản
            //    var newListTS = new List<LuaChon_TaiSanChiNhanh>();
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        var theTaiSan = ListTheTaiSan.Where(m => m.ID_ChungLoaiTS == iID_ChungLoaiTS).ToList();
            //        newListTS.AddRange(theTaiSan);
            //    }
            //    ListTheTaiSan = newListTS;
            //}
        }

        private void cbbLoai_EditValueChanged(object sender, EventArgs e)
        {
            fg.DeleteAllRows();
            ListTheTaiSan.Clear();

            if ((int)cbbLoai.EditValue == 169 || (int)cbbLoai.EditValue == 251) // xuất trả thuê, mượn đơn vị ngoài
            {
                cbbChiNhanhNhan.Enabled = false;
                cbbDVMuon.Enabled = true;
                btnChonTaiSan.Enabled = false;
                btnChonChungLoaiTrongKho.Enabled = false;
            }
            else if ((int)cbbLoai.EditValue == 235) // xuất hoàn trả kho thanh lý
            {
                if (cbbChiNhanhGui.EditValue == "")
                {
                    MessageBox.Show("Mời chọn chi nhánh xuất");
                    cbbLoai.EditValue = 0;
                    return;
                }
                cbbChiNhanhNhan.Enabled = true;
                cbbChiNhanhNhan.EditValue = "17";
                cbbDVMuon.Enabled = false;
                btnChonTaiSan.Enabled = false;
                btnChonChungLoaiTrongKho.Enabled = false;
                clsTL_BienBanTiepNhan cls = new clsTL_BienBanTiepNhan();
                DataTable dt = cls.DanhSachTaiSanCanTiepNhan(Convert.ToString(cbbChiNhanhGui.EditValue));
                fg.SetDataSource(dt, true);

            }
            else
            {
                cbbChiNhanhNhan.Enabled = true;
                cbbDVMuon.Enabled = false;
                btnChonTaiSan.Enabled = true;
                btnChonChungLoaiTrongKho.Enabled = true;
            }
            if ((int)cbbLoai.EditValue == 167)// hoàn trả thuê mượn ngoài
            {
                dtpNgayYCTra.Enabled = true;
            }
            else {
                dtpNgayYCTra.Enabled = false;
            }
        }

        private void cbbDVMuon_EditValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanhGui.Text))
            {
                cbbDVMuon.EditValue = null;
                MessageBox.Show("Thiếu thông tin: chi nhánh xuất", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanhGui.Focus();
                return;
            }
            frmThueMuon_QuyetDinhDieuChuyen frm = new frmThueMuon_QuyetDinhDieuChuyen();
            frm.machinhanh = Convert.ToString(cbbChiNhanhGui.EditValue);
            frm.idDonViNgoai = Convert.ToInt32(cbbDVMuon.EditValue);
            frm.LoaiDieuChuyen = Convert.ToInt32(cbbLoai.EditValue);
            frm.ShowDialog();
            foreach (var item in frm.lstTaiSan)
            {
                int irow = fg.Rows.Count;
                fg.Rows.Add();
                fg[irow, "ID_TaiSan"] = item.idTaiSan;
                fg[irow, "TenTaiSan"] = item.TenChungLoai;
                fg[irow, "KyHieu"] = item.KyHieu;
                fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
                fg[irow, "SoMay"] = item.SoMay;
                fg[irow, "IsEdit"] = true;

            }
            fg.SetSTT();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }
        #endregion

        #region button
        private void btnChonChungLoai_Click(object sender, EventArgs e)
        {
            //NhapKho.frm_LuaChonChungLoaiTrongKho frm = new NhapKho.frm_LuaChonChungLoaiTrongKho();
            //frm.ShowDialog();
            //foreach (var item in frm.lst)
            //{
            //    int irow = fg.Rows.Count;
            //    fg.Rows.Add();
            //    fg[irow, "ID_TaiSan"] = item.iDTaiSan;
            //    fg[irow, "TenTaiSan"] = item.sTenChungLoai;
            //    fg[irow, "KyHieu"] = item.sKyHieu;
            //    fg[irow, "DonViTinh"] = item.sDVT;
            //    fg[irow, "TenHangSX"] = item.sHangSX;
            //    fg[irow, "ID_ChungLoaiTS"] = item.iID_ChungLoai;
            //    fg[irow, "SoMay"] = item.sSoMay;
            //    fg[irow, "TenNhaCC"] = item.sTenNCC;
            //    fg[irow, "IsEdit"] = true;

            //}
            //fg.SetSTT();
        }
        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanhGui.EditValue == null | cbbChiNhanhGui.EditValue.ToString() == "")
            {
                MessageBox.Show("Hãy chọn chi nhánh xuất!");
                return;
            }
            if (cbbLoai.EditValue == null)
            {
                MessageBox.Show("Hãy chọn loại điều chuyển: Cho mượn hay hoàn trả!");
                return;
            }
            if ((int)cbbLoai.EditValue == 168 & cbbChiNhanhNhan.EditValue == null)
            {
                MessageBox.Show("Hãy chọn chi nhánh cần trả!");
                return;
            }

            var fLuaChonTaiSan = new frmChonTaiSanChiNhanh();
            fLuaChonTaiSan.maChiNhanhSD = cbbChiNhanhGui.EditValue.ToString();
            fLuaChonTaiSan.tenChiNhanh = cbbChiNhanhGui.Text;
            if ((int)cbbLoai.EditValue == 167 || (int)cbbLoai.EditValue == 280)// hoàn trả, điều chuyển đơn vị quản lý
            {
                fLuaChonTaiSan.maChiNhanhQL = cbbChiNhanhGui.EditValue.ToString();
            }
            else
            {
                fLuaChonTaiSan.maChiNhanhQL = cbbChiNhanhNhan.EditValue.ToString();
            }

            if (fLuaChonTaiSan.ShowDialog() == DialogResult.OK)
            {
                //foreach (var item in fLuaChonTaiSan.lstTaiSan)
                //{
                //    var checkExist = false;
                //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                //    {
                //        if (fg.GetIntValue(i, "ID_TaiSan") == item.idTaiSan)
                //        {
                //            checkExist = true;
                //            fg[i, "IsDelete"] = false;
                //            fg.Rows[i].Visible = true;
                //            continue;
                //        }
                //    }
                //    if (checkExist == false)
                //    {
                //        int irow = fg.Rows.Count;
                //        fg.Rows.Add();
                //        fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
                //        fg[irow, "ID_TaiSan"] = item.idTaiSan;
                //        fg[irow, "TenTaiSan"] = item.TenChungLoai;
                //        fg[irow, "KyHieu"] = item.KyHieu;
                //        fg[irow, "SoMay"] = item.SoMay;
                //        fg[irow, "GhiChu"] = "";
                //        fg[irow, "IsEdit"] = true;
                //    }
                //}
                //fg.SetSTT();
                //fg.Cols["SoLuong"].Visible = false;
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrEmpty(txtSoPhieu.Text))
            //{
            //    MessageBox.Show("Thiếu thông tin: Nội dung", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtSoPhieu.Focus();
            //    return;
            //}
            //if (string.IsNullOrEmpty(dateNgayLap.Text))
            //{
            //    MessageBox.Show("Thiếu thông tin: Ngày lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    dateNgayLap.Focus();
            //    return;
            //}
            //if (cbbKhoGui.EditValue == null)
            //{
            //    MessageBox.Show("Thiếu thông tin: Kho xuất", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    dateNgayLap.Focus();
            //    return;
            //}
            //if ((int)cbbLoai.EditValue == 169 || (int)cbbLoai.EditValue == 251)// trả thuê mượn ngoài
            //{
            //    if (cbbDVMuon.EditValue == null)
            //    {
            //        MessageBox.Show("Thiếu thông tin: Đơn vị ngoài", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        cbbDVMuon.Focus();
            //        return;
            //    }
            //}
            //else
            //{
            //    if (cbbChiNhanhNhan.EditValue == null)
            //    {
            //        MessageBox.Show("Thiếu thông tin: Chi nhánh nhập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        cbbChiNhanhNhan.Focus();
            //        return;
            //    }
            //}

            //if (cbbLoai.EditValue == null)
            //{
            //    MessageBox.Show("Thiếu thông tin: Loại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    cbbLoai.Focus();
            //    return;
            //}
            //if ((int)cbbLoai.EditValue == 167)
            //{
            //    if (dtpNgayYCTra.EditValue == null)
            //    {
            //        MessageBox.Show("Thiếu thông tin: Ngày yêu cầu trả", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        dtpNgayYCTra.Focus();
            //        return;
            //    }
            //}
            //clsKho_QuyetDinhDieuChuyen quyetDinh = new clsKho_QuyetDinhDieuChuyen();
            //string sSoQuyetDinh = new clsHeThong_Append().TaoMaSoMacDinh("DieuChuyen", "");
            //string sTieuDe = txttieuDe.Text;
            //DateTime daNgayLap = Convert.ToDateTime(dateNgayLap.EditValue);
            //int iID_Kho_Gui = Convert.ToInt32(cbbKhoGui.EditValue);
            //string sMaCN_Gui = cbbChiNhanhGui.EditValue.ToString();
            //int iID_DonViNgoai = 0;
            //string sMaCN_Nhan = "";
            //if ((int)cbbLoai.EditValue == 169 || (int)cbbLoai.EditValue == 251)// hoàn trả thuê mượn ngoài
            //{
            //    iID_DonViNgoai = Convert.ToInt32(cbbDVMuon.EditValue);
            //}
            //else
            //{
            //    sMaCN_Nhan = Convert.ToString(cbbChiNhanhNhan.EditValue);
            //}
            //string sNguoiTao = GlobalModuls.Global.glbUName;
            //DateTime daNgayTao = GlobalModuls.Global.NgayLV();
            //int iIddmTrangThai = 48;
            //int iIddmLoaiDieuChuyen = Convert.ToInt32(cbbLoai.EditValue);
            //bool bTonTai = true;
            //DataTable dt = quyetDinh.ThemMoi(sSoQuyetDinh, sTieuDe, daNgayLap, iID_Kho_Gui, sMaCN_Gui, iID_DonViNgoai, sMaCN_Nhan
            //                                , sNguoiTao, daNgayTao, iIddmTrangThai, iIddmLoaiDieuChuyen, bTonTai);
            //int ID_DuyetDinh = 0;
            //if (dt.Rows.Count > 0)
            //{
            //    ID_DuyetDinh = Convert.ToInt32(dt.Rows[0]["ID_QuyetDinh"]);
            //}
            //if ((int)cbbLoai.EditValue == 167 )// hoàn trả thuê mượn ngoài
            //{
            //    quyetDinh.UpDateNgayYeuCauTra(ID_DuyetDinh, Convert.ToDateTime(dtpNgayYCTra.EditValue));
            //}

            //if (loaits == 6)
            //{
            //    clsKho_QuyetDinhDieuChuyen_ChiTiet chitiet = new clsKho_QuyetDinhDieuChuyen_ChiTiet();
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        if (fg.GetBoolValue(i, "IsEdit") == true)
            //        {
            //            chitiet.iID_QuyetDinh = ID_DuyetDinh;
            //            chitiet.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //            chitiet.fSoLuong = Convert.ToDouble(fg.GetData(i, "SoLuong"));
            //            chitiet.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
            //            chitiet.Insert();
            //        }
            //    }
            //}
            //else
            //{
            //    //Lấy danh sách chủng loại
            //    ListTheTaiSan.Clear();
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        var ts = new LuaChon_TaiSanChiNhanh();
            //        ts.ID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        ts.idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
            //        ts.GhiChu = fg.GetDataDisplay(i, "GhiChu");
            //        ListTheTaiSan.Add(ts);
            //    }
            //    List<int> listID_ChungLoai = ListTheTaiSan.Select(m => m.ID_ChungLoaiTS).Distinct().ToList();
            //    //Thêm chi tiết và tài sản điều chuyển
            //    foreach (var idChungLoai in listID_ChungLoai)
            //    {
            //        clsKho_QuyetDinhDieuChuyen_ChiTiet chiTiet = new clsKho_QuyetDinhDieuChuyen_ChiTiet();
            //        chiTiet.iID_QuyetDinh = ID_DuyetDinh;
            //        chiTiet.iID_ChungLoaiTS = idChungLoai;
            //        chiTiet.fSoLuong = ListTheTaiSan.Count(m => m.ID_ChungLoaiTS == idChungLoai);
            //        chiTiet.sGhiChu = "";
            //        chiTiet.Insert();
            //        /// Lưu chi tiết - Tài sản nếu có : ListTheTaiSan 
            //        if (chiTiet.iID.Value > 0)
            //        {
            //            var theTaiSan = ListTheTaiSan.Where(m => m.ID_ChungLoaiTS == idChungLoai).ToList();
            //            foreach (var item in theTaiSan)
            //            {
            //                clsKho_QuyetDinhDieuChuyen_TaiSan taiSan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            //                taiSan.iIdChiTietQuyetDinh = chiTiet.iID.Value;
            //                taiSan.iIdTheTaiSan = item.idTaiSan;
            //                taiSan.sGhiChu = item.GhiChu;
            //                taiSan.Insert();
            //            }
            //        }
            //    }
            //}
            //new Alert().ShowSuccess("Thêm mới thành công");
            //this.DialogResult = DialogResult.OK;
            //this.Close();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Hủy quyết định đang tạo?") == DialogResult.OK)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
        }
        #endregion

        #region CHƯA SỬ DỤNG
        private void btnChonChungLoaiTrongKho_Click(object sender, EventArgs e)
        {
            //if (cbbKhoGui.EditValue == null)
            //{
            //    MessageBox.Show("Hãy chọn kho xuất!");
            //    return;
            //}
            //var fLuaChonTaiSan = new frmLuaChonTaiSan_TrongKho();
            //fLuaChonTaiSan.idKho = Convert.ToInt32(cbbKhoGui.EditValue);
            //if (fLuaChonTaiSan.ShowDialog() == DialogResult.OK)
            //{
            //    foreach (var item in fLuaChonTaiSan.lstTaiSan)
            //    {
            //        int irow = fg.Rows.Count;
            //        fg.Rows.Add();
            //        fg[irow, "ID"] = item.ID;
            //        fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
            //        fg[irow, "TenTaiSan"] = item.TenChungLoai;
            //        //fg[irow, "KyHieu"] = item.KyHieu;
            //        //fg[irow, "DonViTinh"] = item.DonViTinh;
            //        //fg[irow, "SoLuong"] = item.SoLuong;
            //        //fg[irow, "GhiChu"] = "";
            //        fg[irow, "IsEdit"] = true;
            //        loaits = item.loaits;
            //    }
            //    fg.SetSTT();
            //}
            //fg.Cols["SoLuong"].Visible = true;
        }
        #endregion
    }
}
