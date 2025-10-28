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
    public partial class frmCapNhat_PhatKim : Form
    {
        public frmCapNhat_PhatKim()
        {
            InitializeComponent();
        }

        private void frmCapNhat_PhatKim_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;

            dtpNgay.Value = DateTime.Now;
        }

        private void btnChonLoaiKim_Click(object sender, EventArgs e)
        {
            frmChonLoaiKim frm = new frmChonLoaiKim();
            frm.ShowDialog();

            foreach (var item in frm.lstKim)
            {
                int irow = fg.Rows.Count;
                fg.Rows.Add();
                fg[irow, "ID_LoaiKim"] = item.idLoaiKim;
                fg[irow, "TenKim"] = item.tenKim;
                fg[irow, "KyHieu"] = item.kyhieu;
                fg[irow, "KichThuocKim"] = item.kichthuoc;
                fg[irow, "TenHangSX"] = item.hangsx;
                fg[irow, "IsEdit"] = true;
            }

            fg.SetSTT();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbbChiNhanh.Text))
            {
                MessageBox.Show("Thiếu thông tin: @sMachinhanh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbChiNhanh.Focus();
                return;
            }
            clsSC_SoLuongPhatKim phatkim = new clsSC_SoLuongPhatKim();
            phatkim.daNgay = dtpNgay.Value;
            phatkim.sNhanVienPhatKim = GlobalModuls.Global.glbUName;
            phatkim.sMachinhanh = Convert.ToString(cbbChiNhanh.EditValue);
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    phatkim.iID_LoaiKim = fg.GetIntValue(i, "ID_LoaiKim");
                    phatkim.fSoLuong = Convert.ToDouble(fg.GetData(i, "SoLuong"));
                    phatkim.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    phatkim.Insert();
                }
            }

            new Alert().ShowSuccess("Cập nhật thành công");

        }
    }
}
