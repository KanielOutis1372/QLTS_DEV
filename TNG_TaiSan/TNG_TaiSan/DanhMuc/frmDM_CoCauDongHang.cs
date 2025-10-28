using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_CoCauDongHang : Form
    {
        public frmDM_CoCauDongHang()
        {
            InitializeComponent();
        }

        private void frmDM_CoCauDongHang_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            clsDM_CoCauDongHang cls = new clsDM_CoCauDongHang();
            DataTable dt = cls.SelectAll();
            fg.SetDataSource(dt, true);
        
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
                fg.Row = fg.Rows.Count - 1;
            }

            //if (e.KeyCode == Keys.Delete)
            //{
            //    clsDM_CoCauDongHang cls = new clsDM_CoCauDongHang();
            //    cls.iID = fg.GetIntValue(fg.Row, "ID");
            //    cls.Delete();
            //    new Alert().ShowWarning("Xoá thành công!!!");

            //    Load_fg();
            //}
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDM_CoCauDongHang cls = new clsDM_CoCauDongHang();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                
                if (fg.GetBoolValue(i,"IsEdit") == true)
                {
                    cls.iID = fg.GetIntValue(i, "ID");
                    DataTable dt = cls.SelectOne();
                    if (dt.Rows.Count < 1)
                    {
                        cls.sTen_DongHang = fg.GetDataDisplay(i, "Ten_DongHang");
                        cls.bIsSuDung = fg.GetBoolValue(i, "IsSuDung");
                        cls.Insert();
                    }
                    else
                    {
                        cls.sTen_DongHang = fg.GetDataDisplay(i, "Ten_DongHang");
                        cls.bIsSuDung = fg.GetBoolValue(i, "IsSuDung");
                        cls.Update();
                    }
                }
            }
            new Alert().ShowSuccess("Lưu thành công!!");
            Load_fg();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Load_fg();
        }
    }
}
