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
    public partial class frmCapNhat_QuyetDinhDieuChuyen : Form
    {
        public int idDieuChuyen;
        private List<LuaChon_TaiSanChiNhanh> ListTheTaiSan = new List<LuaChon_TaiSanChiNhanh>();
        public frmCapNhat_QuyetDinhDieuChuyen()
        {
            InitializeComponent();
        }
        private void frmThemMoi_QuyetDinhDieuChuyen_Load(object sender, EventArgs e)
        {
            //Chi nhánh gửi
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanhGui.Properties.DataSource = dt;
            cbbChiNhanhGui.Tag = 0;
            cbbChiNhanhGui.Tag = 1;
            cbbChiNhanhGui.EditValue = null;

            DataTable dt2 = cls.GetDanhSach_ChiNhanh();
            cbbChiNhanhNhan.Properties.DataSource = dt2;
            cbbChiNhanhNhan.Tag = 0;
            cbbChiNhanhNhan.Tag = 1;
            cbbChiNhanhNhan.EditValue = null;

            //loai dieu chuyen
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dtLoai = danhmuc.LoaiPhieu_DieuChuyen();
            cbbLoai.Properties.DataSource = dtLoai;

            //don vi ngoài
            clsDM_NhaCungCap ncc = new clsDM_NhaCungCap();
            cbbDVMuon.Properties.DataSource = ncc.SelectAll();

            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            cbbLoai.Enabled = false; cbbDVMuon.Enabled = false;
            var quyetDinh = new clsKho_QuyetDinhDieuChuyen();
            quyetDinh.iID = idDieuChuyen;
            quyetDinh.SelectOne();

            txtSoPhieu.Text = quyetDinh.sSoQuyetDinh.Value;

            txttieuDe.Text = quyetDinh.sTieuDe.Value;
            dateNgayLap.EditValue = quyetDinh.daNgayLap.Value;
            cbbLoai.EditValue = quyetDinh.iIddmLoaiDieuChuyen.Value;
            cbbChiNhanhGui.EditValue = quyetDinh.sMaCN_Gui.Value;
            cbbKhoGui.EditValue = quyetDinh.iID_Kho_Gui.Value;
            if (quyetDinh.iIddmLoaiDieuChuyen.Value == 169 || quyetDinh.iIddmLoaiDieuChuyen.Value == 251)
            {
                cbbChiNhanhNhan.Enabled = false;
                cbbDVMuon.EditValue = quyetDinh.iID_DonViNgoai.Value;
                btnThueMuon.Enabled = true;
                btnChonTaiSan.Enabled = false;
            }
            else
            {
                cbbChiNhanhNhan.Enabled = true; cbbDVMuon.Enabled = false;
                cbbChiNhanhNhan.EditValue = quyetDinh.sMaCN_Nhan.Value;
                btnThueMuon.Enabled = false;
                btnChonTaiSan.Enabled = true;
            }
            
            //Load chi tiết 
            DataTable listChiTiet = new clsKho_QuyetDinhDieuChuyen().DanhSachTheTaiSanDieuChuyen(idDieuChuyen);
            fg.SetDataSource(listChiTiet, true);
        }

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
                cbbKhoGui.EditValue = dt.Rows[0]["ID_DMKhoTS"];
                fg.DataSource = null;
            }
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
                fg.HideAllRows();
                ListTheTaiSan.Clear();
            }
        }

        private void btnChonTaiSan_Click(object sender, EventArgs e)
        {
            //if (cbbKhoGui.EditValue == null)
            //{
            //    MessageBox.Show("Hãy chọn kho gửi!");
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
            //        fg[irow, "ID"] = null;
            //        fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
            //        fg[irow, "TenTaiSan"] = item.TenChungLoai;
            //        fg[irow, "KyHieu"] = item.KyHieu;
            //        fg[irow, "DonViTinh"] = item.DonViTinh;
            //        fg[irow, "SoLuong"] = item.SoLuong;
            //        fg[irow, "GhiChu"] = "";
            //        fg[irow, "IsEdit"] = true;
            //    }
            //    fg.SetSTT();
            //}
        }
        private void btnChonTaiSanChiNhanh_Click(object sender, EventArgs e)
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
            if ((int)cbbLoai.EditValue == 167 || (int)cbbLoai.EditValue == 280)
            {
                fLuaChonTaiSan.maChiNhanhQL = cbbChiNhanhGui.EditValue.ToString();
            }
            else
            {
                fLuaChonTaiSan.maChiNhanhQL = cbbChiNhanhNhan.EditValue.ToString();
            }
            if (fLuaChonTaiSan.ShowDialog() == DialogResult.OK)
            {  
                foreach (var item in fLuaChonTaiSan.lstTaiSan)
                {
                    //var checkExist = false;
                    //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    //{
                    //    if (fg.GetIntValue(i, "ID_TaiSan") == item.idTaiSan)
                    //    {
                    //        checkExist = true;
                    //        fg[i, "IsDelete"] = false;
                    //        fg.Rows[i].Visible = true;
                    //        continue;
                    //    }
                    //}
                    //if (checkExist == false)
                    //{
                    //    int irow = fg.Rows.Count;
                    //    fg.Rows.Add();
                    //    fg[irow, "ID_ChungLoaiTS"] = item.ID_ChungLoaiTS;
                    //    fg[irow, "ID_TaiSan"] = item.idTaiSan;
                    //    fg[irow, "TenTaiSan"] = item.TenChungLoai;
                    //    fg[irow, "KyHieu"] = item.KyHieu;
                    //    fg[irow, "SoMay"] = item.SoMay;
                    //    fg[irow, "GhiChu"] = "";
                    //    fg[irow, "IsEdit"] = true;
                    //}
                }
                fg.SetSTT();
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSoPhieu.Text))
            {
                MessageBox.Show("Thiếu thông tin: Tiêu đề", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoPhieu.Focus();
                return;
            }
            if (string.IsNullOrEmpty(dateNgayLap.Text))
            {
                MessageBox.Show("Thiếu thông tin: Ngày lập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateNgayLap.Focus();
                return;
            }
            if (cbbKhoGui.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Kho xuất", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateNgayLap.Focus();
                return;
            }
            if ((int)cbbLoai.EditValue == 169)
            {
                if (cbbDVMuon.EditValue == null)
                {
                    MessageBox.Show("Thiếu thông tin: Đơn vị ngoài", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbDVMuon.Focus();
                    return;
                }
            }
            else
            {
                if (cbbChiNhanhNhan.EditValue == null)
                {
                    MessageBox.Show("Thiếu thông tin: Chi nhánh nhập", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbbChiNhanhNhan.Focus();
                    return;
                }
            }
            if (cbbLoai.EditValue == null)
            {
                MessageBox.Show("Thiếu thông tin: Loại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbLoai.Focus();
                return;
            }
             

            clsKho_QuyetDinhDieuChuyen quyetDinh = new clsKho_QuyetDinhDieuChuyen();
            quyetDinh.iID = idDieuChuyen;
            DataTable dt = quyetDinh.SelectOne();
            if (dt.Rows.Count > 0)
            {
                quyetDinh.sTieuDe = txttieuDe.Text;
                quyetDinh.daNgayLap = Convert.ToDateTime(dateNgayLap.EditValue);
                quyetDinh.sMaCN_Gui = cbbChiNhanhGui.EditValue.ToString();
                quyetDinh.iID_Kho_Gui = Convert.ToInt32(cbbKhoGui.EditValue);
                quyetDinh.iIddmLoaiDieuChuyen = Convert.ToInt32(cbbLoai.EditValue);
                if ((int)cbbLoai.EditValue == 169 || (int)cbbLoai.EditValue == 251)
                {
                    quyetDinh.iID_DonViNgoai = Convert.ToInt32(cbbDVMuon.EditValue);
                }
                else
                {
                    quyetDinh.sMaCN_Nhan = cbbChiNhanhNhan.EditValue.ToString();
                }
                quyetDinh.Update();
            }
            // Xóa toàn bộ chi tiết để cập nhật lại
            new clsKho_QuyetDinhDieuChuyen().XoaToanBoChiTietDieuChuyen(idDieuChuyen);
            // Lấy danh sách toàn bộ tài sản
            ListTheTaiSan.Clear();
            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetBoolValue(i, "IsDelete") == false)
            //    {
            //        var ts = new LuaChon_TaiSanChiNhanh();
            //        ts.ID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        ts.idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
            //        ts.GhiChu = fg.GetDataDisplay(i, "GhiChu");
            //        ListTheTaiSan.Add(ts);
            //    }
            //} 
            //// Lấy danh sách chủng loại
            //List<int> listID_ChungLoai = ListTheTaiSan.Select(m => m.ID_ChungLoaiTS).Distinct().ToList();
            //// Thêm chi tiết và tài sản điều chuyển
            //foreach (var idChungLoai in listID_ChungLoai)
            //{
            //    clsKho_QuyetDinhDieuChuyen_ChiTiet chiTiet = new clsKho_QuyetDinhDieuChuyen_ChiTiet();
            //    chiTiet.iID_QuyetDinh = quyetDinh.iID.Value;
            //    chiTiet.iID_ChungLoaiTS = idChungLoai;
            //    chiTiet.fSoLuong = ListTheTaiSan.Count(m => m.ID_ChungLoaiTS == idChungLoai);
            //    chiTiet.sGhiChu = "";
            //    chiTiet.Insert();
            //    // Lưu chi tiết - Tài sản nếu có : ListTheTaiSan 
            //    if (chiTiet.iID.Value > 0)
            //    {
            //        var theTaiSan = ListTheTaiSan.Where(m => m.ID_ChungLoaiTS == idChungLoai).ToList();
            //        foreach (var item in theTaiSan)
            //        {
            //            clsKho_QuyetDinhDieuChuyen_TaiSan taiSan = new clsKho_QuyetDinhDieuChuyen_TaiSan();
            //            taiSan.iIdChiTietQuyetDinh = chiTiet.iID.Value;
            //            taiSan.iIdTheTaiSan = item.idTaiSan;
            //            taiSan.sGhiChu = item.GhiChu;
            //            taiSan.Insert();
            //        } 
            //    }
            //} 
            //this.DialogResult = DialogResult.OK;
            //new Alert().ShowSuccess("Cập nhật thành công");
            //this.Close();
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Delete)
            //{
            //    fg.HideSelectedRows();
            //    //Xóa thẻ tài sản
            //    var newListTS = new List<LuaChon_TaiSanChiNhanh>();
            //    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //    {
            //        if (fg.GetBoolValue(i, "IsDelete") == true)
            //        {
            //            continue;
            //        }
            //        int iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        var theTaiSan = ListTheTaiSan.Where(m => m.ID_ChungLoaiTS == iID_ChungLoaiTS).ToList();
            //        newListTS.AddRange(theTaiSan);
            //    }
            //    ListTheTaiSan = newListTS;
            //}
        }
        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg.Rows[fg.Row]["IsEdit"] = true;
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Hủy thông tin đã sửa?") == DialogResult.OK)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void cbbLoai_EditValueChanged(object sender, EventArgs e)
        {
            //fg.HideAllRows();
            //ListTheTaiSan.Clear();
            
            
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.HideSelectedRows();
            fg.SetSTT();
        }




    }
}
