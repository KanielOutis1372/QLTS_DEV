using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using VSCM.Base.Controls;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.DonHang.HanMuc
{
    public partial class frmHanMucChiPhiPhuTung : Form
    {
        public decimal tygiadola = 23000;
        public frmHanMucChiPhiPhuTung()
        {
            InitializeComponent();

            btnTaoDon.KiemTraChucNang(60);
            btnSua.KiemTraChucNang(61);
            btnXoa.KiemTraChucNang(62);
            btnCapNhatDoanhSo.KiemTraChucNang(266);
            //btnTaoToTrinh.KiemTraChucNang(63);
        }

        private void frmHanMucChiPhi_Load(object sender, EventArgs e)
        {
            Load_Filter();
            Load_fg_HanMuc();
        }
        private void Load_Filter()
        {
            var dtnow = GlobalModuls.Global.NgayLV();
            cbbNam.Tag = 0;
            cbbNam.Items.Add(dtnow.AddYears(1).Year);
            cbbNam.Items.Add(dtnow.Year);
            for (int i = 1; i < 10; i++)
            {
                cbbNam.Items.Add(dtnow.AddYears(-i).Year);
            }
            cbbNam.Tag = 1;
            cbbNam.SelectedIndex = 1;

            for (int i = 1; i <= 12; i++)
            {
                cboThang.Items.Add(i);
            }
            cboThang.Tag = 0;
            cboThang.SelectedText = dtnow.Month.ToString();
        }

        private void Load_fg_HanMuc()
        {
            if (cbbNam.Text != "" && cboThang.Text != "")
            {
                clsPT_HanMucChiPhi hanmuc = new clsPT_HanMucChiPhi();
                //DataTable dtHanMuc = hanmuc.DanhSachHanMuc(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cboThang.Text));
                //DataTable dtHanMuc = hanmuc.HanMucChiPhi_PhuTung(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cboThang.Text));
                DataTable dtHanMuc = hanmuc.HanMucChiPhi_PhuTung_New2907(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cboThang.Text));

                
                fg_HanMuc.SetDataSource(dtHanMuc, true);
            }
            for (int i = fg_HanMuc.Rows.Fixed; i < fg_HanMuc.Rows.Count; i++) 
            {
                if (!fg_HanMuc.Rows[i].IsNode && !string.IsNullOrEmpty(fg_HanMuc.GetDataDisplay(i, "ConLai").ToString()))
                {
                    if (Convert.ToDouble(fg_HanMuc.GetData(i, "ConLai")) <= 0)
                    {
                        fg_HanMuc.Rows[i].Style = fg_HanMuc.Styles["CustomStyle1"];
                    }
                }
            }
            fg_HanMuc.FlexGrid_AddGrandTotalRow("TenChiNhanh", "Tổng:");
        }

        private void Load_fg_ToTrinh(int idHanMuc)
        {
            clsPT_HanMucChiPhi hanmuc = new clsPT_HanMucChiPhi();
            DataTable dtHanMuc = hanmuc.DanhSachToTrinhTheoHanMuc(idHanMuc);
            fg_ToTrinh.SetDataSource(dtHanMuc, true);
            fg_ToTrinh.FlexGrid_AddGrandTotalRow("SoToTrinh", "Tổng:");
        }

        private void Load_fg_DonDatHang(int idHanMuc)
        {
            clsPT_HanMucChiPhi hanmuc = new clsPT_HanMucChiPhi();
            DataTable dtHanMuc = hanmuc.DanhSachDonHangTheoHanMuc(idHanMuc);
            fg_DonDatHang.SetDataSource(dtHanMuc, true);
            fg_DonDatHang.FlexGrid_AddGrandTotalRow("So_DonDatHang", "Tổng:");
        }

        private void TinhTong()
        {
            double tongToTrinh = 0;
            double tongDonHang = 0;
            for (int i = fg_ToTrinh.Rows.Fixed; i < fg_ToTrinh.Rows.Count; i++)
            {
                if (!fg_ToTrinh.Rows[i].IsNode)
                {
                    tongToTrinh += Convert.ToDouble(fg_ToTrinh.GetData(i, "TongTien"));
                }
            }
            for (int i = fg_DonDatHang.Rows.Fixed; i < fg_DonDatHang.Rows.Count; i++)
            {
                if (!fg_DonDatHang.Rows[i].IsNode)
                {
                    tongDonHang += Convert.ToDouble(fg_DonDatHang.GetData(i, "TongTien"));
                }
            }
            var col = fg_HanMuc.GetCellRange(fg_HanMuc.Row, fg_HanMuc.Cols["HanMucChiPhi"].Index, fg_HanMuc.Row, fg_HanMuc.Cols["HanMucChiPhi"].Index);
            if (tongToTrinh > Convert.ToDouble(fg_HanMuc.GetData(fg_HanMuc.Row, "HanMucChiPhi")))
            {
                CellStyle style = fg_HanMuc.Styles.Add("red");
                style.BackColor = Color.Red;
            }
            if (tongDonHang > Convert.ToDouble(fg_HanMuc.GetData(fg_HanMuc.Row, "HanMucChiPhi")))
            {
                CellStyle style = fg_HanMuc.Styles.Add("red");
                style.BackColor = Color.Red;
            }
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg_HanMuc();
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg_HanMuc();
        }

        private void fg_HanMuc_Click(object sender, EventArgs e)
        {
            if (fg_HanMuc.Row < 0)
            {
                return;
            }
            int ihanMuc = Convert.ToInt32(fg_HanMuc.GetIntValue(fg_HanMuc.Row, "ID"));
            Load_fg_ToTrinh(ihanMuc);
            Load_fg_DonDatHang(ihanMuc);
            //TinhTong();
        }

        private void btnTaoDon_Click(object sender, EventArgs e)
        {
            frmHanMucChiPhiPhuTung_Them frmThem = new frmHanMucChiPhiPhuTung_Them();
            frmThem.ShowDialog();
            Load_fg_HanMuc();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (fg_HanMuc.Row < 0)
            {
                MessageBox.Show("Chọn hạn mức muốn sửa!!!!");
                return;
            }
            if (fg_HanMuc.Rows[fg_HanMuc.Row].IsNode == true)
            {
                return;
            }
            int ihanMuc = Convert.ToInt32(fg_HanMuc.GetIntValue(fg_HanMuc.Row, "ID"));
            frmHanMucChiPhiPhuTung_CapNhat frmSua = new frmHanMucChiPhiPhuTung_CapNhat();
            frmSua.iHanMuc = ihanMuc;
            frmSua.ShowDialog();
            Load_fg_HanMuc();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg_HanMuc.Row < 0)
            {
                MessageBox.Show("Chọn hạn mức muốn xoá!!!!");
                return;
            }
            if (fg_HanMuc.Rows[fg_HanMuc.Row].IsNode == true)
            {
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá hạn mức nay???", "Cảnh bảo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsPT_HanMucChiPhi hanMuc = new clsPT_HanMucChiPhi();
                hanMuc.iID = fg_HanMuc.GetIntValue(fg_HanMuc.Row, "ID");
                hanMuc.Delete();
                Load_fg_HanMuc();
            }
        }

        private void btnReLoad_Click(object sender, EventArgs e)
        {
            Load_fg_HanMuc();
            Functions.Fg_ClearAll(fg_ToTrinh);
            Functions.Fg_ClearAll(fg_DonDatHang);
        }

        private void btnCapNhatDoanhSo_Click(object sender, EventArgs e)
        {
            var frm = new frmTyGiaDoLa();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var cls = new clsPT_HanMucChiPhi();
                for (int i = fg_HanMuc.Rows.Fixed; i < fg_HanMuc.Rows.Count; i++)
                {
                    if (fg_HanMuc.Rows[i].IsNode)
                        continue;
                    //Cập nhật doanh số và định mức.
                    cls.UpdateDoanhSo(Convert.ToInt32(cboThang.Text), Convert.ToInt32(cbbNam.Text), fg_HanMuc.GetData(i, "MaChiNhanh").ToString(), tygiadola);
                    cls.UpdateHanMuc(Convert.ToInt32(cboThang.Text), Convert.ToInt32(cbbNam.Text), fg_HanMuc.GetData(i, "MaChiNhanh").ToString());
                }

                //Tạo bảng định mức auto
                if (Convert.ToInt32(cboThang.Text) == 12)
                {
                    clsPT_HanMucChiPhi clsHM = new clsPT_HanMucChiPhi();
                    DataTable dt = clsHM.CheckTonTai(1, Convert.ToInt32(cbbNam.Text) + 1);
                    if (Convert.ToInt32(dt.Rows[0]["SoLuong"]) > 0)
                    {
                        return;
                    }
                    else
                    {
                        DataTable dtCN = clsHM.DS_ChiNhanhMay();
                        foreach (DataRow dr in dtCN.Rows)
                        {
                            clsHM.sMaChiNhanh = Convert.ToString(dr["MaChiNhanh"]);
                            clsHM.iThang = Convert.ToInt32(1);
                            clsHM.iNam = Convert.ToInt32(cbbNam.Text) + 1;
                            clsHM.fDoanhSo = 0;
                            clsHM.fTyLe = 0.32;
                            clsHM.fHanMucChiPhi = 0;
                            clsHM.Insert();
                        }
                    }
                }
                else
                {
                    clsPT_HanMucChiPhi clsHM = new clsPT_HanMucChiPhi();
                    DataTable dt = clsHM.CheckTonTai(Convert.ToInt32(cboThang.Text) + 1, Convert.ToInt32(cbbNam.Text));
                    if (Convert.ToInt32(dt.Rows[0]["SoLuong"]) > 0)
                    {
                        return;
                    }
                    else
                    {
                        DataTable dtCN = clsHM.DS_ChiNhanhMay();
                        foreach (DataRow dr in dtCN.Rows)
                        {
                            clsHM.sMaChiNhanh = Convert.ToString(dr["MaChiNhanh"]);
                            clsHM.iThang = Convert.ToInt32(cboThang.Text) + 1;
                            clsHM.iNam = Convert.ToInt32(cbbNam.Text);
                            clsHM.fDoanhSo = 0;
                            clsHM.fTyLe = 0.32;
                            clsHM.fHanMucChiPhi = 0;
                            clsHM.Insert();
                        }
                    }
                }

                Load_fg_HanMuc();
                Functions.Fg_ClearAll(fg_ToTrinh);
                Functions.Fg_ClearAll(fg_DonDatHang);
            }
        }
    }
}
