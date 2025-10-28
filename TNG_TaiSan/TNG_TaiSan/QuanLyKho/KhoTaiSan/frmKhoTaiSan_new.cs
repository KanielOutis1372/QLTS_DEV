using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.SuaChua.CapPhuTung;

namespace TNG_TaiSan.QuanLyKho.KhoTaiSan
{
    public partial class frmKhoTaiSan_new : Form
    {
        private int iID_LoaiTS = 0;
        private int clickedId = 0;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        
        public frmKhoTaiSan_new()
        {
            InitializeComponent();
            fg_TaiSan.AutoSizeRow(0);
            fg_kiemKe.AutoSizeRow(0);
            fg_LichSuNhap.AutoSizeRow(0);
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_TaiSan);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
        }

        #region LOAD DATA
        private void frmKhoTaiSan_new_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            dtpTuNgay.ValueChanged -= dtpTuNgay_ValueChanged;
            dtpDenNgay.ValueChanged -= dtpDenNgay_ValueChanged;
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;

            DateTime today = DateTime.Today;

            dtpDenNgay.Value = new DateTime(today.Year, today.Month, 1).AddMonths(1).AddDays(-1);
            //tuNgay = tuNgay.AddMonths(-1);
            //DateTime tuNgay = DateTime.Now;
            dtpTuNgay.Value = dtpDenNgay.Value.AddMonths(-2).AddDays(1);
            ////Loại tài sản chỉ lấy phụ tùng và vật tư khác
            //clsDM_LoaiTaiSan loaiTS = new clsDM_LoaiTaiSan();
            //DataTable dtTS = new DataTable();
            //dtTS.Columns.Add("ID_LoaiTaiSan", typeof(int));
            //dtTS.Columns.Add("TenLoai", typeof(string));
            //DataTable dtCheck = loaiTS.DanhSach();
            //foreach (DataRow dr in dtCheck.Rows)
            //{
            //    if (Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 5 || Convert.ToInt32(dr["ID_LoaiTaiSan"]) == 9)
            //    {
            //        DataRow row = dtTS.NewRow();
            //        row["ID_LoaiTaiSan"] = dr["ID_LoaiTaiSan"];
            //        row["TenLoai"] = dr["TenLoai"];
            //        dtTS.Rows.Add(row);
            //    }
            //}
            //cbbLoaiTaiSan.Properties.DataSource = dtTS;
            //cbbLoaiTaiSan.EditValue = 5;

            int startYear = 2022; // Năm bắt đầu
            int nowYear = DateTime.Now.Year;
            int endYear = nowYear + 5 * 1; // Năm kết thúc, cách 5 năm so với năm hiện tại
            int yearCount = endYear - startYear + 1;
            string[] years = new string[yearCount];
            for (int i = 0; i < yearCount; i++)
            {
                if (i == 0)
                {
                    years[i] = "Tất cả";
                }
                else
                {
                    years[i] = (startYear + i).ToString();
                }

            }
            Array.Reverse(years);
            cbbNam.Items.AddRange(years);
            cbbNam.Text = "Tất cả";
            dtpTuNgay.ValueChanged += dtpTuNgay_ValueChanged;
            dtpDenNgay.ValueChanged += dtpDenNgay_ValueChanged;

            fg_TaiSan.Cols.Frozen = fg_TaiSan.Cols["SoLuong"].Index + 1;
            HienThi_fg_TaiSan();
        }
        private void LoadDataMap_ViTri()
        {
            var dt = new clsViTri().DanhSachViTri_TheoChinhanh_v2(cbbChiNhanh.EditValue.ToString());
            fg_TaiSan.Tag = 0;
            fg_TaiSan.BeginUpdate();
            fg_TaiSan.LoadDataMap("TenViTri", dt, "ID", "TenViTri", true);
            fg_TaiSan.EndUpdate();
            fg_TaiSan.Tag = 1;
        }
        private void Load_fg(int idLoaiTaiSan)
        {
            VSCM.Base.Forms.WaitForm.ShowSplashScreen();
            clsKho_TaiSan taiSan = new clsKho_TaiSan();
            DataTable data = new DataTable();
            if (cbbNam.Text == "Tất cả")
            {
                data = taiSan.DanhSach_v3(Convert.ToInt32(cbbKho.EditValue), idLoaiTaiSan, dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
            }
            else
            {
                data = taiSan.DanhSach_v2(Convert.ToInt32(cbbNam.Text), Convert.ToInt32(cbbKho.EditValue), idLoaiTaiSan, dtpDenNgay.Value.Date, dtpDenNgay.Value.Date);
            }
            fg_TaiSan.SetDataSource(data, true);
            fg_TaiSan.AddSummaryRowAuto();
            fg_TaiSan.Tree.Show(3);

            ///Load cột
            ///Loại trừ VPT: ko cho cấp phát nhanh -> bắt buộc làm phiếu xuất điều chuyển
            if (cbbChiNhanh.EditValue.ToString() == "02" 
                || cbbChiNhanh.EditValue.ToString() == "03" 
                || cbbChiNhanh.EditValue.ToString() == "10" )
            {
                fg_TaiSan.Cols["Nhap_SL_Xuat"].Visible = false;
                fg_TaiSan.Cols["TenViTri"].Visible = false;
                fg_TaiSan.Cols["GhiChu"].Visible = false;
            }
            else
            {
                if (idLoaiTaiSan == 9 || idLoaiTaiSan == 11 || idLoaiTaiSan == 12 || idLoaiTaiSan == 13 || idLoaiTaiSan == 15)
                {
                    fg_TaiSan.Cols["Nhap_SL_Xuat"].Visible = true;
                    fg_TaiSan.Cols["TenViTri"].Visible = true;
                    fg_TaiSan.Cols["GhiChu"].Visible = true;
                }
                else
                {
                    fg_TaiSan.Cols["Nhap_SL_Xuat"].Visible = false;
                    fg_TaiSan.Cols["TenViTri"].Visible = false;
                    fg_TaiSan.Cols["GhiChu"].Visible = false;
                }
            }

            VSCM.Base.Forms.WaitForm.CloseForm();
        }
        private void Load_fgLichSuNhap()
        {
            if (fg_TaiSan.Row < 0 || fg_TaiSan.Rows[fg_TaiSan.Row].IsNode == true)
            {
                return;
            }
            clsKho_TaiSan khots = new clsKho_TaiSan();
            DataTable dt = new DataTable();
            if (cbbNam.Text == "Tất cả")
            {
                dt = khots.LichSuNhap(fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_ChungLoaiTS"), Convert.ToInt32(cbbKho.EditValue));
            }
            else
            {
                dt = khots.LichSuNhap_v2(Convert.ToInt32(cbbNam.Text), fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_ChungLoaiTS"), Convert.ToInt32(cbbKho.EditValue));
            }
            fg_LichSuNhap.SetDataSource(dt, true);
            fg_LichSuNhap.AddSummaryRowAuto();
        }
        private void Load_fg_LichSuXuat()
        {

            if (fg_TaiSan.Row < 0 || fg_TaiSan.Rows[fg_TaiSan.Row].IsNode == true)
            {
                return;
            }
            clsKho_TaiSan khots = new clsKho_TaiSan();
            DataTable dt = new DataTable();
            if (cbbNam.Text == "Tất cả")
            {
                dt = khots.LichSuXuat(fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_ChungLoaiTS"), Convert.ToInt32(cbbKho.EditValue));
            }
            else
            {
                dt = khots.LichSuXuat_v2(Convert.ToInt32(cbbNam.Text), fg_TaiSan.GetIntValue(fg_TaiSan.Row, "ID_ChungLoaiTS"), Convert.ToInt32(cbbKho.EditValue));
            }
            fg_LichSuXuat.SetDataSource(dt, true);
            fg_LichSuXuat.AddSummaryRowAuto();
        }
        private void Load_fg_kiemKe()
        {
            if (fg_TaiSan.Row < 0 || fg_TaiSan.Rows[fg_TaiSan.Row].IsNode == true)
            {
                return;
            }
            clsKho_TaiSan khots = new clsKho_TaiSan();
            int ID_TaiSan = fg_TaiSan.GetIntValue(fg_TaiSan.RowSel, "ID_TaiSan");
            int ID_ChungLoaiTS = fg_TaiSan.GetIntValue(fg_TaiSan.RowSel, "ID_ChungLoaiTS");
            DataTable dt = khots.LichSuKiemKe(ID_TaiSan, ID_ChungLoaiTS);
            fg_kiemKe.SetDataSource(dt, true);
            fg_kiemKe.AddSummaryRowAuto();

        }
        private void Load_TreeChiNhanh()
        {
            treeView1.Nodes.Clear();
            clsKho_TaiSan cls = new clsKho_TaiSan();
            DataTable dtTreeCat = cls.TongSoLuongTheoLoaiTS(Convert.ToInt32(cbbKho.EditValue));
            foreach (DataRow row in dtTreeCat.Rows)
            {
                TreeNode node = new TreeNode();
                node.Text = row["TenLoai"].ToString() + " (" + Convert.ToDecimal(row["Tong"]).ToString("#,##0") + ")";
                node.Tag = row["ID_LoaiTaiSan"].ToString();
                treeView1.Nodes.Add(node);
            }
            Functions.Fg_ClearAll(fg_TaiSan);
            Functions.Fg_ClearAll(fg_LichSuNhap);
            Functions.Fg_ClearAll(fg_LichSuXuat);
        }
        #endregion

        #region BUTTON
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                Load_TreeChiNhanh();
            }
            catch
            {
                new Alert().ShowWarning("Chọn đầy đủ thông tin bộ lọc !!!");
            }
        }
        private void btnCapPhatNhanh_Click(object sender, EventArgs e)
        {
            frmSC_CapPhatNhanh frm = new frmSC_CapPhatNhanh();
            frm.ShowDialog();
        }
        private void btnThongKeSL_Click(object sender, EventArgs e)
        {
            //if (cbbChiNhanh.EditValue.ToString() == "" | Convert.ToInt32(cbbKho.EditValue.ToString()) == 0)
            //{
            //    MessageBox.Show("Chọn chi nhánh và kho!!!");
            //    return;
            //}
            
            var frm = new frmThongKeSoLuongPhuTung();
            frm.sMaChiNhanh = cbbChiNhanh.EditValue.ToString() ?? "";
            frm.iID_Kho = Convert.ToInt32(cbbKho.EditValue.ToString()) == 0 ? 0 : Convert.ToInt32(cbbKho.EditValue.ToString());
            frm.iID_LoaiTaiSan = iID_LoaiTS;
            //frm.daTuNgay = (DateTime)dtpTuNgay2.Value;
            //frm.daDenNgay = (DateTime)dtpDenNgay2.Value;
            frm.Show();
        }
        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                bool isCheckChon = false;
                clsSC_CapPhatNhanh capphat = new clsSC_CapPhatNhanh();
                string sMaChiNhanh = Convert.ToString(cbbChiNhanh.EditValue);
                DateTime daNgayCapPhat = DateTime.Now;
                string sNguoiTao = GlobalModuls.Global.glbUName;
                DateTime daNgayTao = GlobalModuls.Global.NgayLV();
                int iID_Kho = Convert.ToInt32(cbbKho.EditValue.ToString());
                for (int i = fg_TaiSan.Rows.Fixed; i < fg_TaiSan.Rows.Count; i++)
                {
                    if (fg_TaiSan.GetBoolValue(i, "Chon"))
                    {
                        isCheckChon = true;
                        int iIdViTri = fg_TaiSan.GetIntValue(i, "TenViTri");
                        string sGhiChu = fg_TaiSan.GetDataDisplay(i, "GhiChu");
                        int iID_ChungLoaiTS = fg_TaiSan.GetIntValue(i, "ID_ChungLoaiTS");
                        double fSoLuong = Convert.ToDouble(fg_TaiSan.GetDecimalValue(i, "Nhap_SL_Xuat"));
                        capphat.SC_CapPhatNhanh_Insert(sMaChiNhanh, daNgayCapPhat, sGhiChu, fSoLuong, iID_ChungLoaiTS, iIdViTri, sNguoiTao, daNgayTao, false, 0, iID_Kho);
                    }
                }
                if (!isCheckChon) { MessageBox.Show("Chưa chọn PT/ VTK cấp phát!", "Lỗi trống", MessageBoxButtons.OK, MessageBoxIcon.Stop); return; }
                else
                {
                    new Alert().ShowSuccess("Cấp phát thành công!");
                    Load_fg(clickedId);
                }
            }
            catch
            {
                new Alert().ShowError("Có lỗi xảy ra!");
            }
        }
        #endregion

        #region EVENT
        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            //Chọn Kho
            if (cbbChiNhanh.EditValue == null) return;
            clsDM_KhoTaiSan cls = new clsDM_KhoTaiSan();
            DataTable dt = cls.pr_DM_KhoTaiSan_ChiNhanh(cbbChiNhanh.EditValue.ToString());
            cbbKho.Properties.DataSource = dt;
            cbbKho.Tag = 0;
            cbbKho.Tag = 1;
            if (dt.Rows.Count > 0)
            {
                cbbKho.EditValue = dt.Rows[0]["ID_DMKhoTS"];
            }
        }
        private void cbbKho_EditValueChanged(object sender, EventArgs e)
        {
            Load_TreeChiNhanh();
        }
        private void fg_TaiSan_Click(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_LichSuNhap);
            Functions.Fg_ClearAll(fg_LichSuXuat);
            Functions.Fg_ClearAll(fg_kiemKe);
            Load_fgLichSuNhap();
            Load_fg_LichSuXuat();
            Load_fg_kiemKe();
        }
        private void fg_LichSuXuat_Click(object sender, EventArgs e)
        {

        }
        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Functions.Fg_ClearAll(fg_TaiSan);
            Functions.Fg_ClearAll(fg_LichSuNhap);
            Functions.Fg_ClearAll(fg_LichSuXuat);
        }
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var tag = e.Node.Tag.ToString().Split('-');
            if (tag.Count() == 1)
            {
                clickedId = Convert.ToInt32(tag[0]);
                iID_LoaiTS = clickedId;
                Load_fg(clickedId);
                LoadDataMap_ViTri();
            }
        }
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            ClearBackColor();
            e.Node.BackColor = Color.Yellow;
        }
        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg(iID_LoaiTS);
        }
        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg(iID_LoaiTS);

        }
        private void fg_TaiSan_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            decimal dLuongXuat = fg_TaiSan.GetDecimalValue(e.Row, "Nhap_SL_Xuat");
            decimal dSL_Ton = fg_TaiSan.GetDecimalValue(e.Row, "SoLuong");
            if (dLuongXuat == 0)
            {
                fg_TaiSan.SetData(e.Row, "Chon", false);
            }

            if (dLuongXuat < 0)
            {
                MessageBox.Show("Lượng xuất < 0", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fg_TaiSan.SetData(e.Row, "Nhap_SL_Xuat", 0);
                fg_TaiSan.SetData(e.Row, "Chon", false);
                return;
            }

            if (dLuongXuat > dSL_Ton)
            {
                MessageBox.Show("Lượng xuất > lượng tồn", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fg_TaiSan.SetData(e.Row, "Nhap_SL_Xuat", 0);
                fg_TaiSan.SetData(e.Row, "Chon", false);
                return;
            }

            if (dLuongXuat > 0)
            {
                fg_TaiSan.SetData(e.Row, "Chon", true);
            } 
        }
        #endregion

        #region XỬ LÝ HIỂN THỊ
        private void ClearBackColor()
        {
            TreeNodeCollection nodes = treeView1.Nodes;
            foreach (TreeNode n in nodes)
            {
                n.BackColor = Color.White;
                n.ForeColor = Color.Black;
            }
        }

        private void HienThi_fg_TaiSan()
        {
            fg_TaiSan.Merge(0, 1, "ID_NhomTaiSan", "ID_NhomTaiSan", "ID_NhomTaiSan");
            fg_TaiSan.Merge(0, 1, "TenNhomTS", "TenNhomTS", "TenNhomTS");
            fg_TaiSan.Merge(0, 1, "ID", "ID", "ID");
            fg_TaiSan.Merge(0, 1, "ID_ChungLoaiTS", "ID_ChungLoaiTS", "ID_ChungLoaiTS");
            fg_TaiSan.Merge(0, 1, "Chon", "Chon", "Chọn");
            fg_TaiSan.Merge(0, 1, "STT", "STT", "STT");
            fg_TaiSan.Merge(0, 1, "TenTaiSan", "TenTaiSan", "Tên chủng loại");
            fg_TaiSan.Merge(0, 1, "KyHieu", "KyHieu", "Ký hiệu");
            fg_TaiSan.Merge(0, 1, "TenHangSX", "TenHangSX", "Hãng sản xuất");
            fg_TaiSan.Merge(0, 1, "DonViTinh", "DonViTinh", "ĐVT");
            fg_TaiSan.Merge(1, 1, "SL_Nhap", "SL_Nhap", "Nhập");
            fg_TaiSan.Merge(1, 1, "SL_Xuat", "SL_Xuat", "Xuất");
            fg_TaiSan.Merge(1, 1, "SoLuong", "SoLuong", "Tồn dự kiến");
            fg_TaiSan.Merge(1, 1, "TonThuTe", "TonThuTe", "Tồn thực tế");
            fg_TaiSan.Merge(0, 0, "SL_Nhap", "SoLuong", "Số lượng");
            fg_TaiSan.Merge(0, 1, "Nhap_SL_Xuat", "Nhap_SL_Xuat", "Nhập lượng xuất");
            fg_TaiSan.Merge(0, 1, "TenViTri", "TenViTri", "Xuất cho vị trí");
            fg_TaiSan.Merge(0, 1, "GhiChu", "GhiChu", "Ghi chú");
        }
        #endregion
        
    }
}
