using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_BoPhancs : HeThong.FormBaseTNG
    {
        public frmDM_BoPhancs()
        {
            InitializeComponent();
            btnCapNhat.KiemTraChucNang(339);
            btnLuu.KiemTraChucNang(339);
            btnHuy.KiemTraChucNang(339);
            btnXoa.KiemTraChucNang(340);
        }

        private void frmDM_BoPhancs_Load(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dt = cls.DanhSach();
            cbbChiNhanh.Properties.DataSource = dt;

            LockEdit(true);
        }

        #region Load dữ liệu
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void Load_fg()
        {
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            DataTable dt = cls.DanhSachBoPhan_TheoChiNhanh(Convert.ToString(cbbChiNhanh.EditValue));
            fg.SetDataSource(dt, true);
            fg.Rows.Insert(fg.Rows.Count);
        }
        #endregion

        #region button
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                return;
            }
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(cbbChiNhanh.EditValue) == "")
            {
                MessageBox.Show("Mời chọn chi nhánh!!!");
                return;
            }
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    string MaBoPhan = fg.GetDataDisplay(i, "MaBoPhan");
                    string MaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                    string TenBoPhan = fg.GetDataDisplay(i, "TenBoPhan");
                    bool TonTai = true;
                    cls.ThemSua(MaBoPhan, MaChiNhanh, TenBoPhan, TonTai);
                }
            }
            new Alert().ShowSuccess("Cập nhật thành công");
            Load_fg();
            LockEdit(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            Load_fg();
            LockEdit(true);
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                MessageBox.Show("Mời chọn bộ phận muốn xóa!!!!");
                return;
            }
            clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
            cls.Xoa(fg.GetDataDisplay(fg.Row, "MaBoPhan"));
            new Alert().ShowWarning("Xóa thành công");
            Load_fg();
        }
        #endregion

        #region sự kiện
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnCapNhat.Visible == false)
            {
                if (e.KeyCode == Keys.Insert)
                {
                    fg.Rows.Insert(fg.Rows.Count);
                }
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            //check mã bộ phận đã có chưa, đã có thì k cho điền 
            if (fg.Cols[fg.Col].Name == "MaBoPhan")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("MaBoPhan", typeof(string));
                clsDM_BoPhan_Append cls = new clsDM_BoPhan_Append();
                DataTable dtCN = cls.DanhSachBoPhan_TheoChiNhanh("");
                foreach (DataRow dr in dtCN.Rows)
                {
                    if (dr["MaBoPhan"].ToString() == fg.GetDataDisplay(fg.Row, "MaBoPhan"))
                    {
                        DataRow newRow = dt.NewRow();
                        newRow["MaBoPhan"] = dr["MaBoPhan"].ToString();
                        dt.Rows.Add(newRow);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã bộ phận đã có, mời điền mã bộ phận khác!!!");
                    fg.SetData(fg.Row, "MaBoPhan", "");
                }
            }
        }

        private void fg_MouseClick(object sender, MouseEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            // k dc phép sửa mã bộ phận
            if (btnCapNhat.Visible == false)
            {
                if (fg.GetDataDisplay(fg.Row, "MaBoPhan") != "" && fg.GetDataDisplay(fg.Row, "STT") != "")
                {
                    fg.Cols["MaBoPhan"].AllowEditing = false;
                }
                else
                {
                    fg.Cols["MaBoPhan"].AllowEditing = true;
                }
            }
        }

        #endregion

        
    }
}
