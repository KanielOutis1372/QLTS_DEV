using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmSC_CapPhatNhanh : Form
    {
        public frmSC_CapPhatNhanh()
        {
            InitializeComponent();
        }

        private void frmSC_CapPhatNhanh_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            
            //ngay cap
            dtpNgay.Value = DateTime.Now;

            
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            clsViTri vitri = new clsViTri();
            DataTable dtViTri = vitri.DanhSachViTri_TheoChinhanh(Convert.ToString(cbbChiNhanh.EditValue));
            cbbViTri.Properties.DataSource = dtViTri;
        }

        private List<listPhuTung> GetListSelected()
        {
            List<listPhuTung> listSelected = new List<listPhuTung>();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                listSelected.Add(new listPhuTung(fg.GetIntValue(i, "ID_ChungLoaiTS"), fg.GetDecimalValue(i, "SoLuong")));
            }
            return listSelected;
        }

        private void btnThemMoi_PhuTung_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Mời chọn chi nhánh!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmLuaChonPhuTung_TheoChiNhanh frm = new frmLuaChonPhuTung_TheoChiNhanh();
            var lst = GetListSelected();
            frm.lstPhuTungSelected.AddRange(lst);
            frm.machinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            frm.ShowDialog();
            if (frm.DialogResult == DialogResult.OK) fg.ClearRows();
            
            foreach (var item in frm.lstPhuTung)
            {
                int irow = fg.Rows.Count;
                fg.Rows.Add();
                fg[irow, "ID_ChungLoaiTS"] = item.idChungLoai;
                fg[irow, "TenTaiSan"] = item.tenPhuTung;
                fg[irow, "KyHieu"] = item.kyHieu;
                fg[irow, "DonViTinh"] = item.donViTinh;
                fg[irow, "SoLuong"] = item.soLuong;
                fg[irow, "ID_Kho"] = item.iID_Kho;
                fg[irow, "IsEdit"] = true;
            }
            fg.SetSTT();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: Chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            if (string.IsNullOrEmpty(cbbViTri.Text))
            {
                MessageBox.Show("Thiếu thông tin: Vị trí", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbViTri.Focus();
                return;
            }
            //if (string.IsNullOrEmpty(txtGhiChu.Text))
            //{
            //    MessageBox.Show("Thiếu thông tin: Điền nội dung lần cấp phát, cho ", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtGhiChu.Focus();
            //    return;
            //}
            clsSC_CapPhatNhanh capphat = new clsSC_CapPhatNhanh();
            var sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            var daNgayCapPhat = dtpNgay.Value;
            var sGhiChu = txtGhiChu.Text;
            var iIdViTri = Convert.ToInt32(cbbViTri.EditValue);
            var sNguoiTao = GlobalModuls.Global.glbUName;
            var daNgayTao = GlobalModuls.Global.NgayLV();
            var iID_Kho = fg.GetIntValue(1, "ID_Kho");
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    var iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    double fSoLuong = Convert.ToDouble(fg.GetData(i, "SoLuong"));
                    capphat.SC_CapPhatNhanh_Insert(sMaChiNhanh, daNgayCapPhat, sGhiChu, fSoLuong, iID_ChungLoaiTS, iIdViTri, sNguoiTao, daNgayTao, false, 0, iID_Kho);
                }
            }

            //capphat.sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
            //capphat.daNgayCapPhat = dtpNgay.Value;
            //capphat.sGhiChu = txtGhiChu.Text;
            //capphat.iIdViTri = Convert.ToInt32(cbbViTri.EditValue);
            //capphat.sNguoiTao = GlobalModuls.Global.glbUName;
            //capphat.daNgayTao = GlobalModuls.Global.NgayLV();
            //capphat.iID_Kho = fg.GetIntValue(1, "ID_Kho");
            //for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            //{
            //    if (fg.GetBoolValue(i, "IsEdit") == true)
            //    {
            //        capphat.iID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
            //        capphat.fSoLuong = Convert.ToDouble(fg.GetData(i, "SoLuong"));
            //        capphat.Insert();
            //    }
            //}

            new Alert().ShowSuccess("Cấp phát thành công!!");

        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                fg.DeleteSelectedRows();
            }
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fg.DeleteSelectedRows();
            fg.SetSTT();
        }

    }
}
