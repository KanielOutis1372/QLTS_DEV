using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.SuaChua.CapPhuTung
{
    public partial class frmCapPhuTung_ChotSoBoSung : Form
    {
        public DateTime tungay, denngay;
        public string machinhanh;
        public frmCapPhuTung_ChotSoBoSung()
        {
            InitializeComponent();
        }

        private void frmCapPhuTung_ChotSoBoSung_Load(object sender, EventArgs e)
        {
            Load_fg_Capphat();
        }

        private void Load_fg_Capphat() {
            clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
            DataTable dt = cls.ChotSoBoSung(tungay, denngay, machinhanh);
            fgCapPhat.SetDataSource(dt, true);
        }

        //private void btnChot_2_Click(object sender, EventArgs e)
        //{
        //    var rangeDay = (DateTime)tungay - (DateTime)denngay;
        //    if (rangeDay.TotalDays > 31)
        //    {
        //        MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }
        //    clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
        //    for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
        //    {
        //        if (fgCapPhat.GetBoolValue(i, "IsChotSo") == false)
        //        {
        //            cls.Update_ChotSo(fgCapPhat.GetIntValue(i, "ID"), true);
        //        }
        //    }
        //    new Alert().ShowSuccess("Đã chốt sổ");
            
        //    Check_ChotSo2();
        //}

        //private void Check_ChotSo2()
        //{
        //    int demChot = 0;
        //    int demBoChot = 0;
        //    for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
        //    {
        //        if (fgCapPhat.GetBoolValue(i, "IsChotSo") == true)
        //        {
        //            demChot++;
        //        }
        //        if (fgCapPhat.GetBoolValue(i, "IsChotSo") == false)
        //        {
        //            demBoChot++;
        //        }
        //    }

        //    if (demBoChot < demChot)
        //    {
        //        btnChot_2.Enabled = false;
        //        btnBoChot_2.Enabled = true;
        //    }
        //    else
        //    {
        //        btnChot_2.Enabled = true;
        //        btnBoChot_2.Enabled = false;
        //    }

        //}

        //private void btnBoChot_2_Click(object sender, EventArgs e)
        //{
        //    clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
        //    for (int i = fgCapPhat.Rows.Fixed; i < fgCapPhat.Rows.Count; i++)
        //    {
        //        if (fgCapPhat.GetBoolValue(i, "IsChotSo") == true)
        //        {
        //            cls.Update_ChotSo(fgCapPhat.GetIntValue(i, "ID"), false);
        //        }
        //    }
        //    new Alert().ShowWarning("Đã bỏ chốt sổ");
            
        //    Check_ChotSo2();
        //}

        //private void btnChotSo_Click(object sender, EventArgs e)
        //{
        //    var rangeDay = (DateTime)tungay - (DateTime)denngay;
        //    if (rangeDay.TotalDays > 31)
        //    {
        //        MessageBox.Show("Thời gian chốt sổ quá dài. Tối đa 31 ngày!", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }
        //    clsSC_CapPhuTung cls = new clsSC_CapPhuTung();
        //    for (int i = fg_PhuTung.Rows.Fixed; i < fg_PhuTung.Rows.Count; i++)
        //    {
        //        if (fg_PhuTung.GetBoolValue(i, "IsChotSo") == false)
        //        {
        //            cls.Update_ChotSo(true, fg_PhuTung.GetIntValue(i, "ID"));
        //        }
        //    }
        //    new Alert().ShowSuccess("Đã chốt sổ");
            
        //    Check_ChotSo();
        //}

        //private void Check_ChotSo()
        //{
        //    int demChot = 0;
        //    int demBoChot = 0;
        //    for (int i = fg_PhuTung.Rows.Fixed; i < fg_PhuTung.Rows.Count; i++)
        //    {
        //        if (fg_PhuTung.GetBoolValue(i, "IsChotSo") == true)
        //        {
        //            demChot++;
        //        }
        //        if (fg_PhuTung.GetBoolValue(i, "IsChotSo") == false)
        //        {
        //            demBoChot++;
        //        }
        //    }

        //    if (demBoChot < demChot)
        //    {
        //        btnChotSo.Enabled = false;
        //        btnBoChotSo.Enabled = true;
        //    }
        //    else
        //    {
        //        btnChotSo.Enabled = true;
        //        btnBoChotSo.Enabled = false;
        //    }

        //}

        //private void btnBoChotSo_Click(object sender, EventArgs e)
        //{
        //    clsSC_CapPhuTung cls = new clsSC_CapPhuTung();
        //    for (int i = fg_PhuTung.Rows.Fixed; i < fg_PhuTung.Rows.Count; i++)
        //    {
        //        if (fg_PhuTung.GetBoolValue(i, "IsChotSo") == true)
        //        {
        //            cls.Update_ChotSo(false, fg_PhuTung.GetIntValue(i, "ID"));
        //        }
        //    }
        //    new Alert().ShowWarning("Đã bỏ chốt sổ");
            
        //    Check_ChotSo();
        //}

        private void btnTaoPhieuXuat_Click(object sender, EventArgs e)
        {
            clsSC_CapPhatNhanh cls = new clsSC_CapPhatNhanh();
            cls.PhieuXuatSuDung_TuDong_BoSung(machinhanh,
                                       GlobalModuls.Global.glbUName, tungay,
                                       denngay);

            new Alert().ShowSuccess("Tạo phiếu xuất sử dụng thành công");
        }
    }
}
