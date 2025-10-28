using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.BaoCao.ThietBi;

namespace TNG_TaiSan.BaoDuong.BaoCao
{
    public partial class frmBaoCaoThoiGian_SD_Tbi : Form
    {
        
        public frmBaoCaoThoiGian_SD_Tbi()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThoiGian_SD_Tbi_Load(object sender, EventArgs e)
        {
            HienThi_TextBox();
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTaiSan.Properties.DataSource = dtTS;
            cbbLoaiTaiSan.EditValue = 3;

            
            XuLyHienThi();
            
        }

        private void Load_fg()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCaoThoiGian_SD_Tbi(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(txtBaoXanh.Text), Convert.ToInt32(txtBaoDo.Text));
            fg.SetDataSource(dt, true);

            fg.AddSummaryRowAuto();
        }

        private void Load_fg_nhom() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCaoThoiGian_SD_Tbi_TheoNhomTS(Convert.ToInt32(cbbLoaiTaiSan.EditValue), Convert.ToInt32(txtBaoXanh.Text), Convert.ToInt32(txtBaoDo.Text));
            fg_nhom.SetDataSource(dt, true);

            fg_nhom.AddSummaryRowAuto();

            fg_nhom.FlexGrid_RemoveZero("Tong_SL", "ChenhLech");
        }

        private void HienThi_TextBox()
        {
            if (GlobalModuls.Global.glbUName == "anhpv" || GlobalModuls.Global.glbUName == "haipm" || GlobalModuls.Global.glbUName == "nhatlam")
            {
                txtBaoDo.Visible = txtBaoXanh.Visible = true;
                lblDo.Visible = lblXanh.Visible = true;
            }
            else
            {
                txtBaoDo.Visible = txtBaoXanh.Visible = false;
                lblDo.Visible = lblXanh.Visible = false;
            }

            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dtXanh = cls.LayGiaTriLuong("GioiHanNam_LuongXanh");
            if (dtXanh.Rows.Count > 0)
            {
                txtBaoXanh.Text = dtXanh.Rows[0]["GiaTri"].ToString();
            }

            DataTable dtDo = cls.LayGiaTriLuong("GioiHanNam_LuongDo");
            if (dtDo.Rows.Count > 0)
            {
                txtBaoDo.Text = dtDo.Rows[0]["GiaTri"].ToString();
            }



        }
        private void fg_Click(object sender, EventArgs e)
        {

        }

        private void cbbLoaiTaiSan_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
            Load_fg_nhom();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            UpDate_GiaTri();
            Load_fg();
            Load_fg_nhom();
            XuLyHienThi();
        }

        private void UpDate_GiaTri() {
            if (GlobalModuls.Global.glbUName == "anhpv" || GlobalModuls.Global.glbUName == "haipm" || GlobalModuls.Global.glbUName == "nhatlam")
            {
                clsCauHinh cls = new clsCauHinh();
                cls.sMaCauHinh = "GioiHanNam_LuongDo";
                cls.SelectOne();
                cls.sGiaTri = txtBaoDo.Text;
                cls.sTenCauHinh = cls.sTenCauHinh.Value;
                cls.Update();


                cls.sMaCauHinh = "GioiHanNam_LuongXanh";
                cls.SelectOne();
                cls.sGiaTri = txtBaoXanh.Text;
                cls.sTenCauHinh = cls.sTenCauHinh.Value;
                cls.Update();
            }
            else
            {
                return;
            }
            

        }

        private void XuLyHienThi() {
            fg.Merge(0, 0, "Tbi_NhoHon", "Tbi_NhoHon", " TGSD < " +txtBaoXanh.Text+ " Năm");
            fg.Merge(0, 0, "Tbi_Tuden", "Tbi_Tuden",  txtBaoXanh.Text + "-" + txtBaoDo.Text + " Năm");
            fg.Merge(0, 0, "Tbi_LonHon", "Tbi_LonHon",  " TGSD >= " +txtBaoDo.Text+ " Năm");

            fg_nhom.Merge(0, 0, "Tbi_NhoHon", "Tbi_NhoHon", " TGSD < " + txtBaoXanh.Text + " Năm");
            fg_nhom.Merge(0, 0, "Tbi_Tuden", "Tbi_Tuden", txtBaoXanh.Text + "-" + txtBaoDo.Text + " Năm");
            fg_nhom.Merge(0, 0, "Tbi_LonHon", "Tbi_LonHon", " TGSD >= " + txtBaoDo.Text + " Năm");
        }

        private void txtBaoVang_EditValueChanged(object sender, EventArgs e)
        {
            //Load_fg();
        }

        private void txtBaoDo_EditValueChanged(object sender, EventArgs e)
        {
           // Load_fg();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            if (fg.Cols[fg.Col].Name == "TenChiNhanh")
            {
                return;
            }
            frmBaoCaoThoiGian_SD_Tbi_ChiTiet frm = new frmBaoCaoThoiGian_SD_Tbi_ChiTiet();
            frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.tunam = Convert.ToInt32(txtBaoXanh.Text);
            frm.dennam = Convert.ToInt32(txtBaoDo.Text);
            if (fg.Cols[fg.Col].Name == "Tong_SL")
            {
                frm.DanhDau = "Tong";
            }
            if (fg.Cols[fg.Col].Name == "Tbi_NhoHon")
            {
                frm.DanhDau = "NhoHon";
            }
            if (fg.Cols[fg.Col].Name == "Tbi_Tuden")
            {
                frm.DanhDau = "TuDen";
            }
            if (fg.Cols[fg.Col].Name == "Tbi_LonHon")
            {
                frm.DanhDau = "LonHon";
            }
            if (fg.Cols[fg.Col].Name == "ChenhLech")
            {
                frm.DanhDau = "ChuaXacDinh";
            }
            frm.Show();
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            fg.Visible = true;
            fg_nhom.Visible = false;
        }

        private void btnXem_Nhom_Click(object sender, EventArgs e)
        {
            fg.Visible = false;
            fg_nhom.Visible = true;
            Load_fg_nhom();
        }

        private void fg_nhom_DoubleClick(object sender, EventArgs e)
        {
            if (fg_nhom.Row < 0)
            {
                return;
            }
            if (fg_nhom.Cols[fg.Col].Name == "TenNhomTS")
            {
                return;
            }
            frmBaoCaoThoiGian_SD_Tbi_ChiTiet frm = new frmBaoCaoThoiGian_SD_Tbi_ChiTiet();
            frm.idLoaiTS = Convert.ToInt32(cbbLoaiTaiSan.EditValue);
            frm.machinhanh = "";
            frm.tunam = Convert.ToInt32(txtBaoXanh.Text);
            frm.dennam = Convert.ToInt32(txtBaoDo.Text);
            frm.idNhomTS = fg_nhom.GetIntValue(fg_nhom.Row, "ID_NhomTaiSan");
            if (fg_nhom.Cols[fg_nhom.Col].Name == "Tong_SL")
            {
                frm.DanhDau = "Tong";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "Tbi_NhoHon")
            {
                frm.DanhDau = "NhoHon";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "Tbi_Tuden")
            {
                frm.DanhDau = "TuDen";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "Tbi_LonHon")
            {
                frm.DanhDau = "LonHon";
            }
            if (fg_nhom.Cols[fg_nhom.Col].Name == "ChenhLech")
            {
                frm.DanhDau = "ChuaXacDinh";
            }
            frm.Show();
        }
    }
}
