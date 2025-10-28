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
    public partial class frmDM_NoiDungSuaChua : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        List<int> lst = new List<int>();
        private bool viewAll;
        public frmDM_NoiDungSuaChua()
        {
            InitializeComponent();

            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenCongViec);
            m_oFilter.AddFilterControl(txtMoTa);

            //btnCapNhat.KiemTraChucNang(389);
            //btnXoa.KiemTraChucNang(390);
            //btnXemTatCa.KiemTraChucNang(389);
            btnXoaVinhVien.Visible = btnXemTatCa.Visible = false;
            if (btnXemTatCa.Enabled) 
            {
                btnXoaVinhVien.Visible = btnXemTatCa.Visible = true;
            }
        }

        private void frmDM_NoiDungSuaChua_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
            viewAll = false;
        }

        #region load dữ liệu
        private void LoadDanhSach()
        {
            var cls = new clsSC_DanhMucNoiDung_Append();
            DataTable dt = cls.GetAll(true);
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            fg.Cols["SuDung"].Visible = false;
            LockEdit(true);
        }

        private void LockEdit(bool block)
        {
            fg.AllowEditing = false;
            btnCapNhat.Visible = btnXoa.Visible = btnDongBo.Visible = btnLuu.Visible = btnHuy.Visible = false;
            btnCapNhat.Enabled = btnXoa.Enabled = btnDongBo.Enabled = btnLuu.Enabled = btnHuy.Enabled = false;
            btnCapNhat.Visible = btnCapNhat.Enabled = block;
            btnLuu.Visible = btnLuu.Enabled = btnHuy.Visible = btnHuy.Enabled = btnXoa.Visible = btnXoa.Enabled = 
                btnDongBo.Visible = btnDongBo.Enabled = !block;
            fg.AllowEditing = !block;
        }

        private void LoadDanhSachFull()
        {
            var cls = new clsSC_DanhMucNoiDung_Append();
            DataTable dt = cls.GetAll(true);
            DataTable dt2 = cls.GetAll(false);
            fg.Cols["SuDung"].Visible = true;
            dt.Merge(dt2);
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
        }
        #endregion

        #region sự kiện
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
                fg.Row = fg.Rows.Count - 1;
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Row > -1)
            {
                lst.Add(fg.Row);
            }
        }

        private void fg_CellChecked(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (fg.Row > -1)
            {
                lst.Add(fg.Row);
            }
        }
        #endregion

        #region button
        private void btnXemTatCa_Click(object sender, EventArgs e)
        {
            if (!viewAll)
            {
                LoadDanhSachFull();
                viewAll = !viewAll;
                LockEdit(true);
                btnXoaVinhVien.Visible = btnXoaVinhVien.Enabled = true;
            }
            else
            {
                LoadDanhSach();
                viewAll = !viewAll;
                btnXoaVinhVien.Visible = btnXoaVinhVien.Enabled = false;
            }
        }

        private void btnXoaVinhVien_Click(object sender, EventArgs e)
        {
            if (fg.Row < fg.Rows.Fixed)
            {
                return;
            }
            DialogResult rs = MessageBox.Show("Xác nhận xóa vĩnh viễn nội dung: \n" + fg.GetDataDisplay(fg.Row, "TenCongViec"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.Yes)
            {
                var cls = new clsSC_DanhMucNoiDung();
                cls.lID = Convert.ToInt64(fg.GetIntValue(fg.Row, "ID"));
                cls.Delete();
                LoadDanhSachFull();
            }
        }

        private void btnDongBo_Click(object sender, EventArgs e)
        {
            var cls = new clsSC_DanhMucNoiDung_Append();
            DataTable dt = cls.Update_DanhSach_NoiDung_SuaChua();
            LoadDanhSach();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa nội dung: \n" + fg.GetDataDisplay(fg.Row, "TenCongViec"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    fg.HideSelectedRows();
                    var cls = new clsSC_DanhMucNoiDung_Append();
                    cls.Update_UnUsed(fg.GetIntValue(fg.Row, "ID"));
                    LoadDanhSach();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            lst = lst.Select(_ => _).Distinct().ToList();
            foreach (int i in lst)
            {
                if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "TenCongViec")))
                {
                    continue;
                }
                clsSC_DanhMucNoiDung_Append cls = new clsSC_DanhMucNoiDung_Append();
                int ID = Convert.ToInt32(fg.GetIntValue(i, "ID"));
                string sTenCongViec = fg.GetDataDisplay(i, "TenCongViec").Trim();
                string sMoTa = fg.GetDataDisplay(i, "MoTa");
                int iThuTuHienThi = fg.GetIntValue(i, "ThuTuHienThi");
                if (ID > 0)
                {
                    bool bSuDung = fg.GetBoolValue(i, "SuDung");
                    cls.SC_DanhMucNoiDung_Update(ID, sTenCongViec, sMoTa, bSuDung, iThuTuHienThi);
                }
                else
                {
                    bool bSuDung = true;
                    cls.SC_DanhMucNoiDung_Insert(sTenCongViec, sMoTa, bSuDung, iThuTuHienThi);
                }
            }
            lst = new List<int>();
            new Alert().ShowSuccess("Cập nhật thành công");
            LoadDanhSach();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            lst = new List<int>();
            LoadDanhSach();
        }
        #endregion
    }
}
