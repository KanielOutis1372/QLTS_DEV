using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.TienIch
{
    public partial class frmDanhMucNoiDungCanSua : Form
    {
        public frmDanhMucNoiDungCanSua()
        {
            InitializeComponent();
        }

        private void frmDanhMucNoiDungCanSua_Load(object sender, EventArgs e)
        {
            Lock_Edit(true);
            Load_Data();
        }
        private void Load_Data()
        {
            var cls = new clsDM_NoiDungCanSua();
            DataTable dt = cls.SelectAll();
            fg.SetDataSource(dt, true);
            fg.SetSTT();
        }

        private void Lock_Edit(bool Block)
        {
            btnCapNhat.Visible = btnLuu.Visible = btnHuy.Visible = btnCapNhat.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;

            btnCapNhat.Visible = btnCapNhat.Enabled = Block;
            btnLuu.Visible = btnLuu.Enabled = btnHuy.Visible = btnHuy.Enabled = fg.AllowEditing = !Block;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            Lock_Edit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var cls = new clsDM_NoiDungCanSua();
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    //Delete row
                    if (fg.GetIntValue(i, "ID") > 0 && fg.GetBoolValue(i, "IsDelete") == true)
                    {
                        cls.iID = fg.GetIntValue(i, "ID");
                        cls.Delete();
                    }
                    //Update row
                    if (fg.GetIntValue(i, "ID") > 0 && fg.GetBoolValue(i, "IsEdit") == true)
                    {
                        cls.iID = fg.GetIntValue(i, "ID");
                        cls.sLoaiNoiDung = fg.GetDataDisplay(i, "LoaiNoiDung");
                        cls.sTenBangLuuTru = fg.GetDataDisplay(i, "BangLuuTru");
                        cls.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        cls.bSuaNguoiTao = fg.GetBoolValue(i, "SuaNguoiTao");
                        cls.bSuaNgayTao = fg.GetBoolValue(i, "SuaNgayTao");
                        cls.bSuaTrangThai = fg.GetBoolValue(i, "SuaTrangThai");
                        cls.Update();
                    }
                    //Add new row
                    if (fg.GetIntValue(i, "ID") < 1 &&
                        !string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "LoaiNoiDung"))
                        && !string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "BangLuuTru")))
                    {
                        cls.sLoaiNoiDung = fg.GetDataDisplay(i, "LoaiNoiDung");
                        cls.sTenBangLuuTru = fg.GetDataDisplay(i, "BangLuuTru");
                        cls.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                        cls.bSuaNguoiTao = fg.GetBoolValue(i, "SuaNguoiTao");
                        cls.bSuaNgayTao = fg.GetBoolValue(i, "SuaNgayTao");
                        cls.bSuaTrangThai = fg.GetBoolValue(i, "SuaTrangThai");
                        cls.Insert();
                    }
                }
                Lock_Edit(true);
                Load_Data();
                new Alert().ShowSuccess("Save changes successed!");
            }
            catch(Exception ex)
            {
                MessageBox.Show(""+ex);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Lock_Edit(true);
            Load_Data();
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
                fg.Row = fg.Rows.Count - 1;
            }
            
            if (e.KeyCode == Keys.Delete)
            {
                if (fg.Row < fg.Rows.Fixed) return;
                fg[fg.Row, "IsDelete"] = true;
                fg.HideSelectedRows();
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed) return;
            fg[fg.Row, "IsEdit"] = true;
        }
    }
}
