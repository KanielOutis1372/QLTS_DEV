using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.CanDoi;

namespace TNG_TaiSan.BangCanDoi.CanDoi
{
    public partial class frmLenh : Form
    {
        public string sMaChiNhanh = "";
        public int iID_DanChuyen = 0, iID_NhomTS = 0, iID_Lenh = 0, iID_NhaCC = 0, iSoLuong = 0;
        public int iID_LoaiPhieu = 0, iID_ChungLoaiTS = 0;
        public DateTime dNgayCC_TuNgay = DateTime.MinValue, dNgayCC_DenNgay = DateTime.MinValue;
        public int typeForm;

        private DataTable m_dtChungLoai;
        public frmLenh()
        {
            InitializeComponent();

        }

        private void frmLenh_Load(object sender, EventArgs e)
        {

            //load cbb Chi nhánh thực hiện
            clsHeThong_Append clsHT = new clsHeThong_Append();
            DataTable dtCN = clsHT.GetDanhSach_ChiNhanh();
            cbbChiNhanh.Properties.DataSource = dtCN;
            if (sMaChiNhanh != "") cbbChiNhanh.EditValue = sMaChiNhanh;

            // load cbb nhà cung cấp
            var dtNCC = new clsDM_NhaCungCap().DanhSach();
            cbbNhaCC.Properties.DataSource = dtNCC;
            if (iID_NhaCC != 0) cbbNhaCC.EditValue = iID_NhaCC;

            // load cbb loại tài sản
            var dtLoaiTS = new clsDM_LoaiTaiSan().DanhSach();
            cbbLoaiTS.Properties.DataSource = dtLoaiTS;

            // load cbb nhóm tài sản
            var nts = new clsDM_NhomTaiSan();
            DataTable m_dtNhomTS = nts.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            cbbNhomTS.Properties.DataSource = m_dtNhomTS;
            if (iID_NhomTS != 0)
            {
                cbbNhomTS.EditValue = iID_NhomTS;
                LoadCbb_ChungLoaiTS();
            }

            // load cbb loại phiếu
            var dtLoaiPhieu = new clsDanhMucChung().DanhSachTheoNhom("Lenh_LoaiPhieu");
            cbbLoaiPhieu.Properties.DataSource = dtLoaiPhieu;
            if (iID_LoaiPhieu != 0) cbbLoaiPhieu.EditValue = iID_LoaiPhieu;

            if (iSoLuong != 0) txtSL.Text = iSoLuong.ToString();

            if (iID_ChungLoaiTS != 0) cbbChungLoaiTS.EditValue = iID_ChungLoaiTS;

            if (dNgayCC_TuNgay != DateTime.MinValue && dNgayCC_DenNgay != DateTime.MinValue)
            {
                dtpCungCap_TuNgay.Value = dNgayCC_TuNgay;
                dtpCungCap_DenNgay.Value = dNgayCC_DenNgay;
            }
        }

        private void LoadCbb_ChungLoaiTS()
        {
            clsDM_ChungLoaiTS cl = new clsDM_ChungLoaiTS();
            // chủng loại
            m_dtChungLoai = cl.DanhSachTheoNhom(3, Convert.ToInt32(cbbNhomTS.EditValue));
            cbbChungLoaiTS.Properties.DataSource = m_dtChungLoai;
        }

        #region LOAD DỮ LIỆU

        #endregion LOAD DỮ LIỆU

        #region BUTTON
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            int iID_NhaCC = Convert.ToInt32(cbbNhaCC.EditValue);
            int iID_ChungLoaiTS = Convert.ToInt32(cbbChungLoaiTS.EditValue);
            int iID_LoaiPhieu = Convert.ToInt32(cbbLoaiPhieu.EditValue);
            int iID_NhomTS = Convert.ToInt32(cbbNhomTS.EditValue);

            if (!System.Text.RegularExpressions.Regex.IsMatch(txtSL.Text.Trim(), @"^-?\d+$"))
            {
                MessageBox.Show("Số lượng không đúng định dạng !!!");
                return;
            }

            int iSoLuong = Convert.ToInt32(txtSL.Text);
            DateTime dNgayCC_TuNgay = dtpCungCap_TuNgay.Value.Date;
            DateTime dNgayCC_DenNgay = dtpCungCap_DenNgay.Value.Date;

            if (sMaChiNhanh == "")
            {
                MessageBox.Show("Chưa chọn chi nhánh !!!");
                return;
            }

            if (iID_NhaCC == 0) 
            {
                MessageBox.Show("Chưa chọn nhà cung cấp !!!");
                return;
            }

            if (iID_NhomTS == 0)
            {
                MessageBox.Show("Chưa chọn nhóm máy !!!");
                return;
            }

            if (iSoLuong == 0)
            {
                MessageBox.Show("Chưa điền số lượng !!!");
                return;
            }

            if (iID_LoaiPhieu == 0)
            {
                MessageBox.Show("Chưa chọn loại phiếu !!!");
                return;
            }

            if (iID_ChungLoaiTS == 0)
            {
                MessageBox.Show("Chưa chọn chủng loại !!!");
                return;
            }

            if (dNgayCC_TuNgay > dNgayCC_DenNgay)
            {
                MessageBox.Show("Ngày không hợp lệ !!!");
                return;
            }

            switch (typeForm)
            {
                case 1: // insert
                    //for (int i = 1; i <= iSoLuong; i++)
                    //{
                    new clsMaHang().Lenh_Insert(iID_DanChuyen, sMaChiNhanh, iID_NhaCC, iID_LoaiPhieu,
                                                iID_ChungLoaiTS, iSoLuong, dNgayCC_TuNgay, dNgayCC_DenNgay);
                    //}
                    new Alert().ShowSuccess("Thêm lệnh thành công !!!");
                    break;
                case 2: // update
                    //if (iSoLuong > 1)
                    //{
                    //    new clsMaHang().Lenh_Xoa(iID_Lenh);
                    //    for (int i = 1; i <= iSoLuong; i++)
                    //    {
                    //new clsMaHang().Lenh_Insert(iID_DanChuyen, sMaChiNhanh, iID_NhaCC, iID_LoaiPhieu,
                    //                            iID_ChungLoaiTS, iSoLuong, dNgayCC_TuNgay, dNgayCC_DenNgay);
                    //    }
                    //}
                    //else {
                    new clsMaHang().Lenh_Update(iID_Lenh, sMaChiNhanh, iID_NhaCC, iID_ChungLoaiTS,
                                                iID_LoaiPhieu, iSoLuong, dNgayCC_TuNgay, dNgayCC_DenNgay);
                    //}
                    new Alert().ShowSuccess("Cập nhật lệnh thành công !!!");
                    break;
                default:
                    break;
            }

            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion BUTTON

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        #region XỬ LÝ EVENT

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            var nts = new clsDM_NhomTaiSan();
            DataTable m_dtNhomTS = nts.DanhSachTheoLoaiTS(Convert.ToInt32(cbbLoaiTS.EditValue));
            cbbNhomTS.Properties.DataSource = m_dtNhomTS;
        }
        private void cbbNhomTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadCbb_ChungLoaiTS();
        }

        private void cbbChungLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbChungLoaiTS.EditValue != null && string.IsNullOrWhiteSpace(cbbChungLoaiTS.Text) == false)
            {
                DataRow[] drr = m_dtChungLoai.Select("ID_ChungLoaiTS = " + Convert.ToInt32(cbbChungLoaiTS.EditValue));
                if (drr != null && drr.Count() > 0)
                {
                    txtKyHieu.Text = drr[0]["KyHieu"].ToString();
                    txtHangSX.Text = drr[0]["TenHangSX"].ToString();
                }
            }
        }

        private void CheckNumber() {
            string input = txtSL.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(input, @"^-?\d+$"))
            {
                errorProvider1.SetError(txtSL, "Vui lòng nhập một số hợp lệ.");
            }
            else
            {
                errorProvider1.SetError(txtSL, "");
            }
        }

        private void txtSL_TextChanged(object sender, EventArgs e)
        {
            CheckNumber();
        }

        #endregion XỬ LY EVENT

    }
}
