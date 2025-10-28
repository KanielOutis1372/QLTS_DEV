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

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_NhomTaiSan : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        List<int> lst = new List<int>();
        public frmDM_NhomTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenNhom);
            fg.AutoSizeRow(0);

            //btnCapNhat.KiemTraChucNang(356);
            //btnLuu.KiemTraChucNang(356);
            //btnHuy.KiemTraChucNang(356);
            //btnXoa.KiemTraChucNang(357);
        }

        private void frmDM_NhomTaiSan_Load(object sender, EventArgs e)
        {
            LoadDataMap_LoaiTS();
            LoadDataMap_DonViTinh();
            LoadDataMap_BoPhan();
            LockEdit(true);
            Load_ccbLoaiTS();
        }

        #region load dữ liệu
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
        }

        private void LoadDataMap_LoaiTS()
        {
            var cls = new clsDM_LoaiTaiSan();
            DataTable dt = cls.DanhSach();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID_LoaiTaiSan", dt, "ID_LoaiTaiSan", "TenLoai", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void LoadDataMap_BoPhan()
        {
            clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
            DataTable dt = cls.SelecALL();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("ID", dt, "ID", "TenBoPhan", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void LoadDataMap_DonViTinh()
        {
            clsDanhMucChung cls = new clsDanhMucChung();
            DataTable dtDVT = cls.DanhSachDonViTinh();
            fg.Tag = 0;
            fg.BeginUpdate();
            fg.LoadDataMap("DonViTinh", dtDVT, "ID", "TenDanhMuc", true);
            fg.EndUpdate();
            fg.Tag = 1;
        }

        private void LoadDanhSach()
        {
            var cls = new clsDM_Append();
            DataTable dt = cls.pr_DM_NhomTaiSan_SelectAll_WID_LoaiTaiSan(Convert.ToInt32(cbbLoaiTS.EditValue));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.Rows.Insert(fg.Rows.Count);
        }

        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.DanhSach();
            DataRow newRow = dtTS.NewRow();
            newRow[0] = 0;
            newRow[1] = "Tất cả";
            dtTS.Rows.InsertAt(newRow, 0);
            cbbLoaiTS.Properties.DataSource = dtTS;
            cbbLoaiTS.EditValue = 0;
        }
        #endregion

        #region button
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDM_NhomTaiSan nhom = new clsDM_NhomTaiSan();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "TenNhomTS")))
                    {
                        MessageBox.Show("Điền tên nhóm tài sản trước khi lưu!!!");
                        return;
                    }
                    if (Convert.ToInt32(fg.GetData(i, "ID_LoaiTaiSan")) == 0)
                    {
                        MessageBox.Show("Chọn loại tài sản trước khi lưu!!!");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "DonViTinh")))
                    {
                        MessageBox.Show("Chọn đơn vị tính trước khi lưu!!!");
                        return;
                    }
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    int iID_NhomTaiSan = fg.GetIntValue(i, "ID_NhomTaiSan");
                    string sTenNhomTS = fg.GetDataDisplay(i, "TenNhomTS");
                    int iID_LoaiTaiSan = Convert.ToInt32(fg.GetData(i, "ID_LoaiTaiSan"));
                    string sDonViTinh =  fg.GetData(i, "DonViTinh").ToString();
                    bool isSuDung = fg.GetBoolValue(i, "IsSuDung");
                    int id_BoPhan = fg.GetIntValue(i, "ID");
                    decimal CongSuat = fg.GetDecimalValue(i, "CongSuat");
                    bool isnenkhi = fg.GetBoolValue(i, "SuDungNenKhi");
                    if (iID_NhomTaiSan == 0)
                    {
                        cls.ThemMoi(sTenNhomTS, iID_LoaiTaiSan, sDonViTinh, isSuDung, id_BoPhan, CongSuat, isnenkhi);
                    }
                    else
                    {
                        cls.CapNhat(iID_NhomTaiSan, sTenNhomTS, iID_LoaiTaiSan, sDonViTinh, isSuDung, id_BoPhan, CongSuat, isnenkhi);
                    }
                }
            }
            new Alert().ShowSuccess("Lưu thành công");
            LoadDanhSach();
            LockEdit(true);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa nhóm tài sản " + fg.GetDataDisplay(fg.Row, "TenNhomTS"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    cls.Xoa(fg.GetIntValue(fg.Row, "ID_NhomTaiSan"));
                }
            }

            LoadDanhSach();
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        #endregion

        #region sự kiện
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            if (fg.GetIntValue(e.Row, "ID_NhomTaiSan") != 0)
            {
                if (fg.Cols[e.Col].Name == "IsSuDung")
                {
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    int id = fg.GetIntValue(e.Row, "ID_NhomTaiSan");
                    bool suDung = fg.GetBoolValue(e.Row, "IsSuDung");
                    cls.Update_SuDung(suDung, id);
                    new Alert().ShowSuccess("Đã lưu");

                }

                if (fg.Cols[e.Col].Name == "ID")
                {
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    int id = fg.GetIntValue(e.Row, "ID_NhomTaiSan");
                    int id_BoPhan = fg.GetIntValue(e.Row, "ID");
                    cls.Update_ID_BoPhan(id_BoPhan, id);
                    new Alert().ShowSuccess("Đã lưu");

                }
                if (fg.Cols[e.Col].Name == "CongSuat")
                {
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    int id = fg.GetIntValue(e.Row, "ID_NhomTaiSan");
                    cls.Update_CongSuat(id, fg.GetDecimalValue(e.Row, "CongSuat"));
                    new Alert().ShowSuccess("Đã lưu");

                }

                if (fg.Cols[e.Col].Name == "SuDungNenKhi")
                {
                    clsDM_NhomTaiSan cls = new clsDM_NhomTaiSan();
                    int id = fg.GetIntValue(e.Row, "ID_NhomTaiSan");
                    cls.Update_SuDungNenKhi(id, fg.GetBoolValue(e.Row, "SuDungNenKhi"));
                    new Alert().ShowSuccess("Đã lưu");

                }
            }
        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            //if (fg.Cols[fg.Col].Name == "SL_TaiSan")
            //{
            //    frmNhomTaiSan_DanhSachTbi frm = new frmNhomTaiSan_DanhSachTbi();
            //    frm.idNhomTS = fg.GetIntValue(fg.Row, "ID_NhomTaiSan");
            //    frm.Show();
            //}
        }

        private void fg_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
