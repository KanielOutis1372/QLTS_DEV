using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using TNG_TaiSan.Classes.CanDoi;
using TNG_TaiSan.Classes.DanhMuc;

namespace TNG_TaiSan.BangCanDoi.MaHang
{
    public partial class frmMaHang_Them : Form
    {
        public int typeForm = 0;
        public int idMaHang, idTrangThai, idDongHang, idKhachHang, idViTri;
        public string maCN, tenMaHang, sThongTinSP;
        public DateTime ngayVao, ngayRa;
        private List<ListChon> _listChon = new List<ListChon>();

        public frmMaHang_Them()
        {
            InitializeComponent();
            fg.AutoSizeRow(0);

        }

        private void Load_ThongTin_MaHang()
        {
            //load thông tin cho cbb 
            cbbChiNhanh.EditValue = maCN;
            txtMaHang.Text = tenMaHang;
            cbbKhachHang.EditValue = idKhachHang;
            dtpNgayKH_BatDau.Value = ngayVao;
            dtpNgayKH_KetThuc.Value = ngayRa;
            txtThongTinSp.Text = sThongTinSP;
            //cbbTrangThai.EditValue = idTrangThai;
            cbbDongHang.EditValue = idDongHang;

            //load thông tin cho fg
            DataTable dt = new clsMaHang().MaHang_NhomTS_DanhSach(idMaHang);
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.AutoSizeRows();

            foreach (DataRow row in dt.Rows)
            {
                int _iIDNhomMay = Convert.ToInt32(row["ID_NhomTaiSan"]);
                string tenNhomMay = (string)row["TenNhomTaiSan"];
                string mucDich = (string)row["MucDich"];
                string dvt = "";
                int soLuong = Convert.ToInt32(row["SL_NhuCau"]);
                _listChon.Add(new ListChon(_iIDNhomMay, tenNhomMay, dvt, soLuong, mucDich));
            }
        }

        private void frmMaHang_Them_Load(object sender, EventArgs e)
        {
            //load cbb chi nhánh
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtChiNhanh = clsHT.GetDanhSach_ChiNhanh();
            cbbChiNhanh.Properties.DataSource = dtChiNhanh;

            //load cbb trạng thái 
            //clsDanhMucChung clsDMC = new clsDanhMucChung();
            //DataTable dtTrangThaiMaHang = clsDMC.DanhMucChung_DanhSach_TrangThai_MaHang();
            //cbbTrangThai.Properties.DataSource = dtTrangThaiMaHang;

            //load cbb khách hàng 
            clsDM_KhachHang clsKH = new clsDM_KhachHang();
            DataTable dtKhachHang = clsKH.DM_KhachHang_DanhSach();
            cbbKhachHang.Properties.DataSource = dtKhachHang;

            //load cbb dòng hàng
            clsDM_DongHang clsDH = new clsDM_DongHang();
            DataTable dtDongHang = clsDH.DongHang_DanhSach();
            cbbDongHang.Properties.DataSource = dtDongHang;

            if (idMaHang != 0) {
                Load_ThongTin_MaHang();
            } 
        }

        #region FUNCTIONS
        #endregion 
        
        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh(Convert.ToString(cbbChiNhanh.EditValue));
            //cbbViTri.Properties.DataSource = dtViTri;
        }

        private void dtpNgayRa_ValueChanged(object sender, EventArgs e)
        {
            DateTime dateNow = DateTime.Now.Date;
            DateTime _dtpNgayVao = dtpNgayKH_BatDau.Value.Date;
            DateTime _dtpNgayRa = dtpNgayKH_KetThuc.Value.Date;
            if (_dtpNgayVao < dateNow && _dtpNgayRa < dateNow)
            {
                idTrangThai = 359; //trạng thái: kết thúc
            }
            if (_dtpNgayVao > dateNow && _dtpNgayRa > dateNow)
            {
                idTrangThai = 357; //trạng thái: chưa vào
            }
            if (_dtpNgayVao <= dateNow && _dtpNgayRa >= dateNow)
            {
                idTrangThai = 358; //trạng thái: đang vào
            }
        }

        private void dtpNgayVao_ValueChanged(object sender, EventArgs e)
        {
            DateTime dateNow = DateTime.Now.Date;
            DateTime _dtpNgayVao = dtpNgayKH_BatDau.Value.Date;
            DateTime _dtpNgayRa = dtpNgayKH_KetThuc.Value.Date;
            if (_dtpNgayVao < dateNow && _dtpNgayRa < dateNow)
            {
                idTrangThai = 359; //trạng thái: kết thúc
            }
            if (_dtpNgayVao > dateNow && _dtpNgayRa > dateNow)
            {
                idTrangThai = 357; //trạng thái: chưa vào
            }
            if (_dtpNgayVao <= dateNow && _dtpNgayRa >= dateNow)
            {
                idTrangThai = 358; //trạng thái: đang vào
            }
        }
                 
        #endregion EVENT

        #region BUTTON
        private void btnLuu_Click(object sender, EventArgs e)
        {
            //check null
            if (cbbChiNhanh.EditValue == null || cbbChiNhanh.EditValue.ToString() == "")
            {
                MessageBox.Show("Hãy chọn chi nhánh!");
                return;
            }
            if (txtMaHang.Text == "")
            {
                MessageBox.Show("Hãy điền mã hàng !");
                return;
            }
            var t = cbbKhachHang.EditValue;
            if (Convert.ToInt32(cbbKhachHang.EditValue) == 0)
            {
                MessageBox.Show("Hãy chọn khách hàng !");
                return;
            }
            if (cbbDongHang.EditValue == null || cbbDongHang.EditValue.ToString() == "")
            {
                MessageBox.Show("Hãy chọn dòng hàng !");
                return;
            }
            if (dtpNgayKH_BatDau.Value.Date >= dtpNgayKH_KetThuc.Value.Date)
            {
                MessageBox.Show("Hãy chọn ngày vào ra !");
                return;
            }
            
            string sMaCN = Convert.ToString(cbbChiNhanh.EditValue); // cbbChiNhanh
            //int iDVitri = Convert.ToInt32(cbbViTri.EditValue); // cbbVitri
            string sThongTinSP = txtThongTinSp.Text.Trim();
            int iID_KhachHang = Convert.ToInt32(cbbKhachHang.EditValue); // cbbKhachHang
            string sMaHang = txtMaHang.Text;
            DateTime dNgayKH_BatDau = dtpNgayKH_BatDau.Value;
            DateTime dNgayKH_KetThuc = dtpNgayKH_KetThuc.Value;
            int iID_TrangThai = 339;
            int iID_DongHang = Convert.ToInt32(cbbDongHang.EditValue);
            //check type form
            switch (typeForm)
            {
                case 1: //typeForm = 1 -> create and insert new MaHang
                case 3: //typeForm = 3 -> coppy and insert new MaHang 
                    string sNguoiTao = GlobalModuls.Global.glbUName;
                    DataTable dtMaHangInsert = new clsMaHang().MaHang_Them(sMaCN, sMaHang, sThongTinSP, dNgayKH_BatDau, dNgayKH_KetThuc, iID_DongHang, iID_KhachHang, iID_TrangThai, sNguoiTao);
                    DataTable dt = new DataTable();
                    if (dtMaHangInsert.Rows.Count > 0)
                    {
                        int _idMaHang = Convert.ToInt32(dtMaHangInsert.Rows[0]["New_ID"]);

                        //insert các thiết bị vào bảng MaHang_NhomMayCN
                        if (fg.Rows.Count > 1)
                        {
                            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                            {
                                if (i == 0 || i == 1) continue;
                                int iID_NhomTaiSan = fg.GetIntValue(i, "ID_NhomTaiSan");
                                int iSL_NhuCau = fg.GetIntValue(i, "SL_NhuCau");
                                string mucDich = fg.GetDataDisplay(i, "MucDich");
                                //insert
                                dt = new clsMaHang().MaHang_NhomTaiSan_Them(iID_NhomTaiSan, _idMaHang, iSL_NhuCau, mucDich);
                            }
                        }
                        new Alert().ShowSuccess("Thêm mới mã hàng thành công.");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    break;

                case 2: //typeForm = 2 -> update new
                    string sNguoiSua = GlobalModuls.Global.glbUName;
                    DataTable dtMaHangUpdate = new clsMaHang().MaHang_CapNhat(idMaHang, sMaCN, sMaHang, sThongTinSP
                                                                , dNgayKH_BatDau, dNgayKH_KetThuc, iID_DongHang,
                                                                iID_KhachHang, iID_TrangThai, sNguoiSua);
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (i == 0 || i == 1) continue;
                        int iID_NhomTaiSan = fg.GetIntValue(i, "ID_NhomTaiSan");
                        int iSL_KeHoach = fg.GetIntValue(i, "SL_NhuCau");
                        string mucDich = fg.GetDataDisplay(i, "MucDich");
                        new clsMaHang().MaHang_NhomTaiSan_Them(iID_NhomTaiSan, idMaHang, iSL_KeHoach, mucDich);
                    }
                    new Alert().ShowSuccess("Cập nhật mã hàng thành công.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    break;
                default:
                    break;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        

        private void btnChonNhomMayCN_Click(object sender, EventArgs e)
        {
            frmChonNhomTaiSan frm = new frmChonNhomTaiSan();

            if (_listChon.Count > 0)
            {
                _listChon.Clear();
            }
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (i == 0 || i ==1) continue;
                int iID_NhomTaiSan = fg.GetIntValue(i, "ID_NhomTaiSan");
                string sTenNhomTaiSan = fg.GetDataDisplay(i, "TenNhomTaiSan");
                string mucDich = fg.GetDataDisplay(i, "MucDich");
                string dvt = fg.GetDataDisplay(i, "DonViTinh");
                int iSL_KeHoach = fg.GetIntValue(i, "SL_NhuCau");
                _listChon.Add(new ListChon(iID_NhomTaiSan, sTenNhomTaiSan, dvt, iSL_KeHoach, mucDich));
            }
            frm.lstNhomMayCNSelected.Clear();
            frm.lstNhomMayCNSelected.AddRange(_listChon);

            frm.ShowDialog();

            fg.ClearRows();
            _listChon.Clear();
            _listChon.AddRange(frm.lstNhomMayCNSelected);
            foreach (var item in _listChon)
            {
                int irow = fg.Rows.Count;
                fg.Rows.Add();
                fg[irow, "ID_NhomTaiSan"] = item.iID_NhomTaiSan;
                fg[irow, "TenNhomTaiSan"] = item.sTenNhomTaiSan;
                fg[irow, "DonViTinh"] = item.sDVT;
                fg[irow, "SL_NhuCau"] = item.iSoLuongSD;
                fg[irow, "MucDich"] = item.sMucDich;
            }
            fg.SetSTT();
            fg.AddSummaryRowAuto();
        }

        #endregion BUTTON
    }
}
