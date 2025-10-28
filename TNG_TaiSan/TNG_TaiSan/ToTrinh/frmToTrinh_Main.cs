using DevExpress.Utils.Menu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.ToTrinh.BoSungTaiSan;

namespace TNG_TaiSan.ToTrinh
{
    public partial class frmToTrinh_Main : Form
    {
        Form frm;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        DataTable m_dtcn = new DataTable();
        DataTable m_dtAllCN = new DataTable();
        DataTable m_dtDonVi = new DataTable();
        int m_iTrangThai = -1, m_iID_ToTrinh = -1;
        byte m_byLoai = 0;

        public frmToTrinh_Main()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(cbbLoaiToTrinh);
            m_oFilter.AddFilterControl(cbbNoiDen);
            m_oFilter.AddFilterControl(txtSoToTrinh);
            m_oFilter.AddFilterControl(cbbNguoiTao);

            var menu = new DXPopupMenu();
            DXMenuItem item;

            item = new DXMenuItem("Bổ sung tài sản");
            item.Tag = 0;
            menu.Items.Add(item);

            item = new DXMenuItem("Mượn tài sản");
            item.Tag = 1;
            menu.Items.Add(item);

            item = new DXMenuItem("Thuê tài sản");
            item.Tag = 2;
            menu.Items.Add(item);

            item = new DXMenuItem("Trả tài sản");
            item.Tag = 3;
            menu.Items.Add(item);

            item = new DXMenuItem("Thanh lý tài sản");
            item.Tag = 4;
            menu.Items.Add(item);

            foreach (DXMenuItem obj in menu.Items) obj.Click += btnTaoToTrinh_Click;
            btnTaoToTrinh.DropDownControl = menu;

            DateTime dtnow = GlobalModuls.Global.NgayLV().Date;
            dtpTuNgay.Value = new DateTime(dtnow.Year, 1, 1);
            dtpTuNgay.Tag = 1;
            dtpDenNgay.Value = dtnow;
        }

        private void frmToTrinh_Main_Load(object sender, EventArgs e)
        {
            var clsht = new clsHeThong_Append();
            m_dtcn = clsht.Get_ListChiNhanhCoQuyen_wUser(GlobalModuls.Global.glbUName);
            cbbNoiDi.Properties.ValueMember = "MaChiNhanh";
            cbbNoiDi.Properties.DisplayMember = "TenChiNhanh";
            cbbNoiDi.Tag = 0;
            cbbNoiDi.Properties.DataSource = m_dtcn;
            cbbNoiDi.Tag = 1;

            var clsdv = new clsDM_DonViNgoai();
            m_dtDonVi = clsdv.SelectAll();

            m_dtAllCN = clsht.GetDanhSach_ChiNhanh();

            LockEdit(true);
        }

        private void LockEdit(bool block)
        {
            fg.Enabled = block;
            pnLoc.Enabled = block;
            btnLuu.Visible = btnHuy.Enabled = !block;
            btnTaoToTrinh.Enabled = btnCapNhat.Visible = btnXoa.Visible = block;

            btnCapNhat.Enabled = btnXoa.Enabled = btnTrinhDuyet.Enabled = btnHuyTrinhDuyet.Enabled = btnPheDuyet1.Enabled = btnHuyDuyet1.Enabled = btnPheDuyet2.Enabled = btnHuyDuyet2.Enabled
                = btnPheDuyet3.Enabled = btnHuyDuyet3.Enabled = btnPheDuyet4.Enabled = btnHuyDuyet4.Enabled = false;

            btnTrinhDuyet.Visible = btnHuyTrinhDuyet.Visible = btnPheDuyet1.Visible = btnHuyDuyet1.Visible = btnPheDuyet2.Visible = btnHuyDuyet2.Visible
                = btnPheDuyet3.Visible = btnHuyDuyet3.Visible = btnPheDuyet4.Visible = btnHuyDuyet4.Visible = false;

            if (block)
            {
                switch (m_iTrangThai)
                {
                    case 0:
                        btnCapNhat.Enabled = btnXoa.Enabled = btnTrinhDuyet.Enabled = btnTrinhDuyet.Visible = true;

                        btnPheDuyet1.Visible = btnPheDuyet2.Visible = btnPheDuyet3.Visible = btnPheDuyet4.Visible = true;
                        break;
                    case 1:
                    case 3:
                        btnHuyTrinhDuyet.Visible = btnHuyTrinhDuyet.Enabled = true;
                        btnPheDuyet1.Visible = btnPheDuyet1.Enabled = true;

                        btnPheDuyet1.Visible = btnPheDuyet2.Visible = btnPheDuyet3.Visible = btnPheDuyet4.Visible = true;
                        break;
                    case 2:
                    case 5:
                        btnHuyTrinhDuyet.Visible = true;
                        btnPheDuyet2.Visible = btnPheDuyet2.Enabled = true;
                        btnHuyDuyet1.Visible = btnHuyDuyet1.Enabled = true;

                        btnPheDuyet3.Visible = btnPheDuyet4.Visible = true;
                        break;
                    case 4:
                    case 7:
                        btnHuyTrinhDuyet.Visible = btnHuyDuyet1.Visible = true;
                        btnPheDuyet3.Visible = btnPheDuyet3.Enabled = true;
                        btnHuyDuyet2.Visible = btnHuyDuyet2.Enabled = true;

                        btnPheDuyet4.Visible = true;
                        break;
                    case 6:
                    case 9:
                        btnHuyTrinhDuyet.Visible = btnHuyDuyet1.Visible = btnHuyDuyet2.Visible = true;
                        btnHuyDuyet3.Visible = btnHuyDuyet3.Enabled = true;

                        btnPheDuyet4.Visible = btnPheDuyet4.Enabled = true;
                        break;
                    case 8: 
                        btnHuyTrinhDuyet.Visible = btnHuyDuyet1.Visible = btnHuyDuyet2.Visible = btnHuyDuyet3.Visible = true;
                        btnHuyDuyet4.Visible = btnHuyDuyet4.Enabled = true;
                        break;
                }
            }
            
        }

        private void LoadDanhSach()
        {
            var cls = new clsToTrinh();
            DataTable dt = cls.GetALL(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
        }

        private void CallForm(bool themMoi, byte loai, int idToTrinh = -1)
        {
            if (true)
            {

            }
            frm = new frmTT_BoSung_ChiTiet(themMoi, idToTrinh, loai, m_dtAllCN, m_dtDonVi);

            if (frm == null)
            {
                MessageBox.Show("Vui lòng chọn lại");
            }
            else
            {
                frm.TopLevel = false;
                frm.Visible = true;
                frm.FormBorderStyle = FormBorderStyle.None;
                frm.Dock = DockStyle.Fill;
                pnChiTiet.Controls.Clear();
                pnChiTiet.Controls.Add(frm);
            }
        }

        private void btnTaoToTrinh_Click(object sender, EventArgs e)
        {
            m_iID_ToTrinh = -1;
            m_byLoai = Byte.Parse(((DXMenuItem)sender).Tag.ToString());
            CallForm(true, m_byLoai);
            LockEdit(false);
            this.SendToBack();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (frm != null && fg.Row > 0 && fg.GetIntValue(fg.Row, "ID_ToTrinh") > 0)
            {
                switch (m_byLoai)
                {
                    case 0:
                    case 1: // Mượn
                    case 2: // Thuê
                        (frm as frmTT_BoSung_ChiTiet).LockEdit(false);
                        break;
                    case 3: // Trả
                        break;
                    case 4: // thanh lý
                        break;
                }
                LockEdit(false);

            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
            pnChiTiet.Controls.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > 0)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa tờ trình "+fg.GetDataDisplay(fg.Row, "SoToTrinh"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    var cls = new clsToTrinh();
                    cls.iID_ToTrinh = fg.GetIntValue(fg.Row, "ID_ToTrinh");
                    cls.SelectOne();
                    if (cls.sNguoiTao.IsNull == false)
                    {
                        cls.sNguoiSua = GlobalModuls.Global.glbUName;
                        cls.daNgaySua = GlobalModuls.Global.NgayLV();
                        cls.bTonTai = false;
                        cls.Update();
                    }
                }
            }
            LoadDanhSach();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTuNgay.Tag.ToString() == "1")
            {
                LoadDanhSach();
            }
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void fg_RowColChange(object sender, EventArgs e)
        {
            m_iTrangThai = -1;
            m_iID_ToTrinh = -1;
            m_byLoai = 20;
            pnChiTiet.Controls.Clear();
            if (fg.Row > 0)
            {
                m_iTrangThai = fg.GetIntValue(fg.Row, "TrangThai");
                m_iID_ToTrinh = fg.GetIntValue(fg.Row, "ID_ToTrinh");
                m_byLoai = fg.GetByteValue(fg.Row, "Loai");

                CallForm(false, m_byLoai, m_iID_ToTrinh);
            }
            LockEdit(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (frm != null)
            {
                int id = -1;
                switch (m_byLoai)
                {
                    case 0:
                    case 1: // Mượn
                    case 2: // Thuê
                        id = (frm as frmTT_BoSung_ChiTiet).LuuDuLieu();
                        break;
                    case 3: // Trả
                        break;
                    case 4: // thanh lý
                        break;
                }
                if (id > 0)
                {
                    LockEdit(true);
                    LoadDanhSach();
                    int viTri = fg.FindRow(id, 1, fg.Cols["ID_ToTrinh"].Index, true);
                    if (viTri != null && viTri > 0)
                    {
                        fg.Row = viTri;
                    }
                }
            }
        }

        #region // phê duyệt
        private void btnTrinhDuyet_Click(object sender, EventArgs e)
        {
            if (m_iID_ToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iID_ToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cls.byTrangThai = (byte)Common.TrangThai.TrinhDuyet;
                    if (cls.Update())
                    {
                        m_iTrangThai = (byte)Common.TrangThai.TrinhDuyet;
                        fg[fg.Row, "TrangThai"] = m_iTrangThai;
                    }
                    LockEdit(true);
                }
            }
        }

        private void btnHuyTrinhDuyet_Click(object sender, EventArgs e)
        {
            var cls = new clsToTrinh();
            cls.iID_ToTrinh = m_iID_ToTrinh;
            cls.SelectOne();
            if (cls.sNguoiTao.IsNull == false)
            {
                cls.byTrangThai = (byte)Common.TrangThai.DangLap;
                if (cls.Update())
                {
                    m_iTrangThai = (byte)Common.TrangThai.DangLap;
                    fg[fg.Row, "TrangThai"] = m_iTrangThai;
                }
                LockEdit(true);
            }
        }

        private void btnPheDuyet1_Click(object sender, EventArgs e)
        {
            if (m_iID_ToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iID_ToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cls.byTrangThai = (byte)Common.TrangThai.PheDuyet1;
                    cls.sNguoiPheDuyet1 = GlobalModuls.Global.glbUName;
                    cls.daNgayPheDuyet1 = GlobalModuls.Global.NgayLV();
                    if (cls.Update())
                    {
                        m_iTrangThai = (byte)Common.TrangThai.PheDuyet1;
                        fg[fg.Row, "TrangThai"] = m_iTrangThai;
                        fg[fg.Row, "NguoiPheDuyet1"] = Common.HoTen;
                    }
                    LockEdit(true);
                }
            }
        }

        private void btnHuyDuyet1_Click(object sender, EventArgs e)
        {
            var cls = new clsToTrinh();
            cls.iID_ToTrinh = m_iID_ToTrinh;
            cls.SelectOne();
            if (cls.sNguoiTao.IsNull == false)
            {
                cls.byTrangThai = (byte)Common.TrangThai.TrinhDuyet;
                cls.sNguoiPheDuyet1 = "";
                cls.daNgayPheDuyet1 = GlobalModuls.Global.NgayLV();
                if (cls.Update())
                {
                    m_iTrangThai = (byte)Common.TrangThai.TrinhDuyet;
                    fg[fg.Row, "TrangThai"] = m_iTrangThai;
                    fg[fg.Row, "NguoiPheDuyet1"] = "";
                }
                LockEdit(true);
            }
        }

        private void btnPheDuyet2_Click(object sender, EventArgs e)
        {
            if (m_iID_ToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iID_ToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cls.byTrangThai = (byte)Common.TrangThai.PheDuyet2;
                    cls.sNguoiPheDuyet2 = GlobalModuls.Global.glbUName;
                    cls.daNgayPheDuyet2 = GlobalModuls.Global.NgayLV();
                    if (cls.Update())
                    {
                        m_iTrangThai = (byte)Common.TrangThai.PheDuyet2;
                        fg[fg.Row, "TrangThai"] = m_iTrangThai;
                        fg[fg.Row, "NguoiPheDuyet2"] = Common.HoTen;
                    }
                    LockEdit(true);
                }
            }
        }

        private void btnHuyDuyet2_Click(object sender, EventArgs e)
        {
            var cls = new clsToTrinh();
            cls.iID_ToTrinh = m_iID_ToTrinh;
            cls.SelectOne();
            if (cls.sNguoiTao.IsNull == false)
            {
                cls.byTrangThai = (byte)Common.TrangThai.HuyDuyet2;
                cls.sNguoiPheDuyet2 = "";
                cls.daNgayPheDuyet2 = GlobalModuls.Global.NgayLV();
                if (cls.Update())
                {
                    m_iTrangThai = (byte)Common.TrangThai.HuyDuyet2;
                    fg[fg.Row, "TrangThai"] = m_iTrangThai;
                    fg[fg.Row, "NguoiPheDuyet2"] = "";
                }
                LockEdit(true);
            }
        }

        private void btnPheDuyet3_Click(object sender, EventArgs e)
        {
            if (m_iID_ToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iID_ToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cls.byTrangThai = (byte)Common.TrangThai.PheDuyet3;
                    cls.sNguoiPheDuyet3 = GlobalModuls.Global.glbUName;
                    cls.daNgayPheDuyet3 = GlobalModuls.Global.NgayLV();
                    if (cls.Update())
                    {
                        m_iTrangThai = (byte)Common.TrangThai.PheDuyet3;
                        fg[fg.Row, "TrangThai"] = m_iTrangThai;
                        fg[fg.Row, "NguoiPheDuyet3"] = Common.HoTen;
                    }
                    LockEdit(true);
                }
            }
        }

        private void btnHuyDuyet3_Click(object sender, EventArgs e)
        {
            var cls = new clsToTrinh();
            cls.iID_ToTrinh = m_iID_ToTrinh;
            cls.SelectOne();
            if (cls.sNguoiTao.IsNull == false)
            {
                cls.byTrangThai = (byte)Common.TrangThai.HuyDuyet3;
                cls.sNguoiPheDuyet3 = "";
                cls.daNgayPheDuyet3 = GlobalModuls.Global.NgayLV();
                if (cls.Update())
                {
                    m_iTrangThai = (byte)Common.TrangThai.HuyDuyet3;
                    fg[fg.Row, "TrangThai"] = m_iTrangThai;
                    fg[fg.Row, "NguoiPheDuyet3"] = "";
                }
                LockEdit(true);
            }
        }

        private void btnPheDuyet4_Click(object sender, EventArgs e)
        {
            if (m_iID_ToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iID_ToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cls.byTrangThai = (byte)Common.TrangThai.PheDuyet4;
                    cls.sNguoiPheDuyet4 = GlobalModuls.Global.glbUName;
                    cls.daNgayPheDuyet4 = GlobalModuls.Global.NgayLV();
                    if (cls.Update())
                    {
                        m_iTrangThai = (byte)Common.TrangThai.PheDuyet4;
                        fg[fg.Row, "TrangThai"] = m_iTrangThai;
                        fg[fg.Row, "NguoiPheDuyet4"] = Common.HoTen;
                    }
                    LockEdit(true);
                }
            }
        }

        private void btnHuyDuyet4_Click(object sender, EventArgs e)
        {
            var cls = new clsToTrinh();
            cls.iID_ToTrinh = m_iID_ToTrinh;
            cls.SelectOne();
            if (cls.sNguoiTao.IsNull == false)
            {
                cls.byTrangThai = (byte)Common.TrangThai.HuyDuyet4;
                cls.sNguoiPheDuyet4 = "";
                cls.daNgayPheDuyet4 = GlobalModuls.Global.NgayLV();
                if (cls.Update())
                {
                    m_iTrangThai = (byte)Common.TrangThai.HuyDuyet4;
                    fg[fg.Row, "TrangThai"] = m_iTrangThai;
                    fg[fg.Row, "NguoiPheDuyet4"] = "";
                }
                LockEdit(true);
            }
        }
        #endregion
    }
}
