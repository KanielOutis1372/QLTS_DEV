using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1List;
using TNG_TaiSan.Classes;
using HeThong.Utils;
using TNG_TaiSan.Reports;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using TNG_SYSDB;
using TNG_TaiSan.Enumeration;
using TNG_TaiSan.Reports.TienIch;
using System.IO;
using System.Collections.Specialized;
using System.Data.SqlTypes;
namespace TNG_TaiSan.DonHang.LapDonDatHang
{
    public partial class frmDonDatHang : Form
    {
        public int iThietBi = 0;
        public int iPhuTung = 0;
        private int iID_DonHang = 0, iID_TrangThai = 0, iID_LoaiDonHang = 0;
        private string sMaChiNhanh = "";
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList;
        VSCM.Base.Utils.FlexGridFilterManager m_oLocList2;
        public frmDonDatHang()
        {
            InitializeComponent();
            m_oLocList = new VSCM.Base.Utils.FlexGridFilterManager(fgDonDatHang);
            m_oLocList.AddFilterControl(txtTimKiemSoDon);
            m_oLocList.AddFilterControl(cbbTrangThai);

            m_oLocList2 = new VSCM.Base.Utils.FlexGridFilterManager(fgChiTietDat);

            //btnTaoDon.KiemTraChucNang(72);
            //btnSua.KiemTraChucNang(73);
            //btnXoa.KiemTraChucNang(74);

            fgDonDatHang.AutoSizeRow(0);
            fgChiTietDat.AutoSizeRow(0);
        }

        private void frmLapDonDatHang_Load(object sender, EventArgs e)
        {
            dtpTuNgay1.ValueChanged -= dtpTuNgay1_ValueChanged;
            dtpDenNgay1.ValueChanged -= dtpDenNgay1_ValueChanged;
            cbbChiNhanh.EditValueChanged -= cbbChiNhanh_EditValueChanged;
            cbbLoaiDonHang.EditValueChanged -= cbbLoaiDonHang_EditValueChanged;
            DateTime daTuNgay = new DateTime(GlobalModuls.Global.NgayLV().Year, GlobalModuls.Global.NgayLV().Month, 1);
            DateTime daDenNgay = daTuNgay.AddMonths(1).AddDays(-1);
            //dtpTuNgay1.Value = daTuNgay;
            dtpDenNgay1.Value = daDenNgay;
            dtpTuNgay1.Value = new DateTime(GlobalModuls.Global.NgayLV().Year - 1, GlobalModuls.Global.NgayLV().Month, 1);
            Load_ccbChiNhanh();
            Load_ccbLoaiDonHang();
            Load_fgDonDatHang();
            cbbChiNhanh.EditValueChanged += cbbChiNhanh_EditValueChanged;
            cbbLoaiDonHang.EditValueChanged += cbbLoaiDonHang_EditValueChanged;
            dtpTuNgay1.ValueChanged += dtpTuNgay1_ValueChanged;
            dtpDenNgay1.ValueChanged += dtpDenNgay1_ValueChanged;
        }

        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.EditValue = "";
        }

        #region SET UP
        private void Load_ccbLoaiDonHang()
        {
            clsDanhMucChung danhmuc = new clsDanhMucChung();
            DataTable dt = danhmuc.DanhSachTheoNhom("Loai_DonHang");
            DataRow newRow = dt.NewRow();
            newRow["ID"] = 0;
            newRow["TenDanhMuc"] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbLoaiDonHang.Properties.DataSource = dt;
            cbbLoaiDonHang.EditValue = dt.Rows[0]["ID"];
        }
        private void fgDonDatHang_BeforeEdit(object sender, RowColEventArgs e)
        {
            e.Cancel = true;
        }
        private void fgChiTietDat_BeforeEdit(object sender, RowColEventArgs e) 
        {
            e.Cancel = true;
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_fgDonDatHang();
            fgChiTietDat.ClearRows();
        }

        private void cbbLoaiDonHang_EditValueChanged(object sender, EventArgs e)
        {
            if (cbbLoaiDonHang.EditValue == null)
            {
                MessageBox.Show("Chọn loại đơn hàng!!!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Functions.Fg_ClearAll(fgDonDatHang);
                Functions.Fg_ClearAll(fgChiTietDat);
                return;
            }
            Load_fgDonDatHang();
        }
        #endregion

        #region TẢI DỮ LIỆU

        private void Load_fgDonDatHang()
        {
            clsDonDatHang cls = new clsDonDatHang();
            DataTable dt = cls.Select_WID_DonDatHang(DateTime.Parse(dtpTuNgay1.Text), DateTime.Parse(dtpDenNgay1.Text)
                                                    , Convert.ToInt32(cbbLoaiDonHang.EditValue), cbbChiNhanh.EditValue.ToString());
            fgDonDatHang.SetDataSource(dt, true);
            fgDonDatHang.AutoSizeRows();
            m_oLocList.SetDataSource(dt);
            m_oLocList.Load_AllCombo();
            m_oLocList.FilterGrid();
            fgDonDatHang.ApplyFilters();
            fgDonDatHang.ChangeColorStatus("", "TrangThai", "MauNen", "MauChu");
            Functions.Fg_ClearAll(fgChiTietDat);
            //Load_TrinhDuyet();

            for (int i = fgDonDatHang.Rows.Fixed; i < fgDonDatHang.Rows.Count; i++)
            {
                if (fgDonDatHang.Rows[i].IsNode) continue;
                int idDonHang = fgDonDatHang.GetIntValue(i, "ID_DonDatHang");
                if (iID_DonHang == idDonHang)
                {
                    iID_TrangThai = fgDonDatHang.GetIntValue(i, "iddmTrangThai");
                    break;
                }
            }
            VSCM.Base.Forms.WaitForm.CloseForm();
        }

        private void Load_fgChiTietDat()
        {
            int iIDLoaiDonHang = 0;
            for (int i = fgDonDatHang.Rows.Fixed; i < fgDonDatHang.Rows.Count; i++)
            {
                if (fgDonDatHang.Rows[i].IsNode) continue;
                int idDonHang = fgDonDatHang.GetIntValue(i, "ID_DonDatHang");
                if (iID_DonHang == idDonHang)
                {
                    iIDLoaiDonHang = fgDonDatHang.GetIntValue(i, "iddmLoaiDonHang");
                    break;
                }
            }
            switch (iIDLoaiDonHang)
            {
                case 13:
                case 395:
                    fgChiTietDat.Cols["ThoiGianThue"].Visible = false;
                    fgChiTietDat.Cols["ThueTuNgay"].Visible = false;
                    fgChiTietDat.Cols["ThueDenNgay"].Visible = false;
                    break;
                case 14:
                    fgChiTietDat.Cols["ThoiGianThue"].Visible = true;
                    fgChiTietDat.Cols["ThueTuNgay"].Visible = true;
                    fgChiTietDat.Cols["ThueDenNgay"].Visible = true;
                    break;
            }
            DataTable dt = new clsDonDatHang().DonDatHang_ChiTiet(iID_DonHang);
            fgChiTietDat.SetDataSource(dt, true);
            fgChiTietDat.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenLoai", 3);
            m_oLocList2.SetDataSource(dt);
            m_oLocList2.Load_AllCombo();
            m_oLocList2.FilterGrid();
            fgDonDatHang.ApplyFilters();
        }

        private void GroupAndSum_fg_ChiTietDat()
        {
            fgChiTietDat.Tree.Column = fgChiTietDat.Cols["TenTaiSan"].Index;
            fgChiTietDat.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgChiTietDat.Tree.Show(1);
            fgChiTietDat.Subtotal(AggregateEnum.Clear);

            //Lấy danh sách các cột kiểu int hoặc decimal
            List<string> cols = new List<string>();
            for (int i = 0; i < fgChiTietDat.Cols.Count; i++)
            {
                if (fgChiTietDat.Cols[i].Name == "DonGia")
                    continue;
                //bỏ qua cột ẩn
                //if (fg_ChiTiet.Cols[i].Visible == false) continue;
                if (fgChiTietDat.Cols[i].DataType == typeof(int) || fgChiTietDat.Cols[i].DataType == typeof(decimal))
                    cols.Add(fgChiTietDat.Cols[i].Name);
            }
            //thêm dòng tổng cho tất cả các cột trên
            foreach (string col in cols)
            {
                fgChiTietDat.Subtotal(AggregateEnum.Sum, 0, -1, fgChiTietDat.Cols[col].Index, "Tổng tất cả");
                //fgChiTietDat.Subtotal(AggregateEnum.Sum, 1, 1, fgChiTietDat.Cols[col].Index, "{0}");
            }

            //fgChiTietDat.Subtotal(AggregateEnum.Average, 1, 1, fgChiTietDat.Cols["DonGia"].Index, "{0}");

            fgChiTietDat.AutoSizeRows();
        }

        private void dtpTuNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fgDonDatHang();
        }

        private void dtpDenNgay1_ValueChanged(object sender, EventArgs e)
        {
            Load_fgDonDatHang();
        }

        private void fgDonDatHang_Click(object sender, EventArgs e)
        {
            try
            {
                iID_DonHang = fgDonDatHang.GetIntValue(fgDonDatHang.RowSel, "ID_DonDatHang");
                iID_TrangThai = fgDonDatHang.GetIntValue(fgDonDatHang.RowSel, "iddmTrangThai");
                iID_LoaiDonHang = fgDonDatHang.GetIntValue(fgDonDatHang.RowSel, "iddmLoaiDonHang");
                sMaChiNhanh = fgDonDatHang.GetDataDisplay(fgDonDatHang.RowSel, "MaChiNhanh_Lap");
                Load_fgChiTietDat();
                Load_TrinhDuyet();
            }
            catch
            {
                Functions.Fg_ClearAll(fgChiTietDat);
                return;
            }
        }

        private void LoadThongTinDonHang()
        {
            Load_fgDonDatHang();
            fgDonDatHang.ScrollToRowByID("ID_DonDatHang", iID_DonHang);
            Load_TrinhDuyet();
            Load_fgChiTietDat();
        }
        #endregion

        #region NÚT CHỨC NĂNG
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Load_fgDonDatHang();
        }

        private void btnTaoDon_Click_1(object sender, EventArgs e)
        {
            frmDonDatHang_ThemMoi frmChon = new frmDonDatHang_ThemMoi();
            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                Load_fgDonDatHang();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CapNhatDonHang();
        }

        private void fgDonDatHang_DoubleClick(object sender, EventArgs e)
        {
            //frmDonDatHang_ThongTin frmThonTin = new frmDonDatHang_ThongTin();
            //frmThonTin.iDonHang = iID_DonHang;
            //if (frmThonTin.ShowDialog() == DialogResult.OK)
            //{
            //    Load_fgDonDatHang();
            //    Functions.Fg_ClearAll(fgChiTietDat);
            //}
        }

        private void CapNhatDonHang()
        {
            if (fgDonDatHang.Row < 0)
            {
                MessageBox.Show("Hãy chọn đơn đặt hàng muốn sửa!!");
                return;
            }
            frmDonDatHang_Sua frmSua = new frmDonDatHang_Sua();
            frmSua.iDonHang = fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang");
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                Load_fgChiTietDat();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fgDonDatHang.Row < 0)
            {
                MessageBox.Show("Hãy chọn đơn đặt hàng muốn xoá!!!");
            }
            else
            {
                if ((MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes))
                {

                    clsDonDatHang cls = new clsDonDatHang();
                    int iID_DonDatHang = fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang");
                    cls.DonDatHang_Xoa(iID_DonDatHang);
                    Load_fgDonDatHang();
                    Functions.Fg_ClearAll(fgChiTietDat);
                }
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (fgDonDatHang.RowSel < 0)
            {
                MessageBox.Show("Hãy chọn đơn đặt hàng muốn Xem/In!!!");
            }
            else
            {
                switch (fgDonDatHang.GetIntValue(fgDonDatHang.RowSel, "iddmLoaiDonHang"))
                {
                    case 13:
                    case 395:
                        rptDonHangMua rpt = new rptDonHangMua(iID_DonHang);
                        TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                        rpt.Run(true);
                        frm.Show();
                        break;
                    case 14:
                        rptDonHangThue rptThue = new rptDonHangThue(iID_DonHang);
                        TienIch.PreviewForm frmThue = new TienIch.PreviewForm(rptThue.Document, this);
                        rptThue.Run(true);
                        frmThue.Show();
                        break;
                }
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
            //var oConn = new clsConnectionProviderTaiSan();
            //oConn.OpenConnection();
            //clsDonDatHang cls = new clsDonDatHang();
            //clsDonDatHang_ChiTiet clsct = new clsDonDatHang_ChiTiet();
            //cls.cpMainConnectionProvider = oConn;
            //clsct.cpMainConnectionProvider = oConn;
            //oConn.BeginTransaction("Save");
            ////if (m_bAdd == true && m_bEdit == true)
            ////{

            //    if (txtSoDon.Text.Trim() == "" || cbbNhaCC.Text.Trim() == "" )
            //    {
            //        if (txtSoDon.Text.Trim() == "")
            //        {
            //            MessageBox.Show("Nhập số đơn đặt hàng!!!!");
            //        }
            //        else if (cbbNhaCC.Text.Trim() == "")
            //        {
            //            MessageBox.Show("Nhập tên nhà cung cấp!!!!");
            //        }
            //    }
            //    else
            //    {
            //        try
            //        {
            //            if (m_bAdd)
            //            {

            //                #region //xu ly don dat hang
            //                cls.sSo_DonDatHang = txtSoDon.Text;
            //                cls.daNgayDatHang = dtpNgayDat.Value;
            //                cls.iID_NhaCC = Convert.ToInt32(cbbNhaCC.EditValue);
            //                cls.sNguoiTao = GlobalModuls.Global.glbUName;
            //                cls.daNgayTao = GlobalModuls.Global.NgayLV();
            //                cls.byTrangThai = 0;
            //                cls.bTonTai = true;
            //                cls.byLoai = 0;
            //                cls.Insert();
            //                #endregion
            //                #region //Xu ly chi tiet dat hang
            //                for (int i = fgChiTietDat.Rows.Fixed; i < fgChiTietDat.Rows.Count; i++)
            //                {
            //                    if (fgChiTietDat.GetBoolValue(i, "IsEdit") == true && fgChiTietDat.GetBoolValue(i, "IsDelete") == false)
            //                    {
            //                        clsct.iID_DonDatHang = cls.iID_DonDatHang;
            //                        clsct.iID_ChungLoaiTS = fgChiTietDat.GetIntValue(i, "ID_ChungLoaiTS");
            //                        clsct.Delete_WID_DonDatHang_ID_ChungLoaiTS();
            //                        clsct.sMaChiNhanh = Convert.ToString(fgChiTietDat.GetData(i, "MaChiNhanh"));
            //                        clsct.daNgayYCCap = dtpNgayYC.Value;
            //                        clsct.iSoLuong = fgChiTietDat.GetIntValue(i, "SoLuong");
            //                        clsct.sGhiChu = txtGhiChu.Text;
            //                        clsct.Insert();
            //                    }
            //                }
            //                #endregion
            //            }
            //            else if (m_bEdit)
            //            {
            //                #region //Xu ly don dat hang
            //                cls.iID_DonDatHang = fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang");
            //                DataTable dt = cls.SelectOne();
            //                if (dt.Rows.Count > 0)
            //                {
            //                    cls.sNguoiSua = GlobalModuls.Global.glbUName;
            //                    cls.daNgaySua = GlobalModuls.Global.NgayLV();
            //                    cls.sSo_DonDatHang = txtSoDon.Text;
            //                    cls.daNgayDatHang = dtpNgayDat.Value;
            //                    cls.iID_NhaCC = Convert.ToInt32(cbbNhaCC.EditValue);
            //                    cls.Update();
            //                }
            //                #endregion
            //                #region //xu ly chi tiet dat hang
            //                for (int i = fgChiTietDat.Rows.Fixed; i < fgChiTietDat.Rows.Count; i++)
            //                {
            //                    if (fgChiTietDat.GetBoolValue(i, "IsEdit") == true && fgChiTietDat.GetBoolValue(i, "IsDelete") == false)
            //                    {
            //                        clsct.iID_DonDatHang = cls.iID_DonDatHang;
            //                        clsct.iID_ChungLoaiTS = fgChiTietDat.GetIntValue(i, "ID_ChungLoaiTS");
            //                        clsct.Delete_WID_DonDatHang_ID_ChungLoaiTS();
            //                        clsct.sMaChiNhanh = Convert.ToString(fgChiTietDat.GetData(i, "MaChiNhanh"));
            //                        clsct.daNgayYCCap = dtpNgayYC.Value;
            //                        clsct.iSoLuong = fgChiTietDat.GetIntValue(i, "SoLuong");
            //                        clsct.sGhiChu = txtGhiChu.Text;
            //                        clsct.Insert();
            //                    }
            //                }
            //                #endregion
            //                #region //Xoa 1 dong
            //                for (int i = fgChiTietDat.Rows.Fixed; i < fgChiTietDat.Rows.Count; i++)
            //                {
            //                    if (fgChiTietDat.GetBoolValue(i, "IsDelete") == true)
            //                    {
            //                        clsct.iID_DonDatHang = cls.iID_DonDatHang;
            //                        DataTable dtdelete = cls.SelectOne();
            //                        if (dtdelete.Rows.Count > 0)
            //                        {
            //                            cls.sNguoiSua = GlobalModuls.Global.glbUName;
            //                            cls.daNgaySua = GlobalModuls.Global.NgayLV();
            //                            cls.Update();
            //                        }
            //                        clsct.iID_ChungLoaiTS = fgChiTietDat.GetIntValue(i, "ID_ChungLoaiTS");
            //                        clsct.DeleteWID_ChungLoaiTSLogic();
            //                    }
            //                }
            //                #endregion
            //            }
            //            oConn.CommitTransaction();
            //        }
            //        catch (Exception ex)
            //        {
            //            oConn.RollbackTransaction("Save");
            //            MessageBox.Show("Lưu định mức thất bại \n" + ex.Message);
            //        }
            //        finally
            //        {
            //            oConn.CloseConnection(false);
            //        }
            //        MessageBox.Show("Lưu thành công!!!");
            //        LockEdit(true);
            //        Load_fgDonDatHang();
            //        m_bAdd = false; m_bEdit = false;
            // }
            //}
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("Bạn có chắc chắn muốn xoá????", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
            //{ return; }
            //fgChiTietDat.Tag = 0;
            //fgChiTietDat.BeginUpdate();
            //fgChiTietDat[fgChiTietDat.Row, "IsDelete"] = true;
            //fgChiTietDat.Rows[fgChiTietDat.Row].Visible = false;
            //for (int i = fgChiTietDat.Rows.Fixed; i < fgChiTietDat.Rows.Count; i++)
            //{
            //    if (fgChiTietDat.Rows[i].Visible == false) continue;
            //}
            //fgChiTietDat.SetSTT();
            //fgChiTietDat.EndUpdate();
            //fgChiTietDat.Tag = 1;
        }
        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet()
        {
            if (fgDonDatHang.Row < 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            else
            {
                //int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
                //int iddmTrangThai = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "iddmTrangThai"));
                ucPheDuyet1.tenBangThongTin = "DonHang";
                ucPheDuyet1.idThongTin = iID_DonHang.ToString();
                ucPheDuyet1.iID_LoaiToTrinh = iID_LoaiDonHang;
                ucPheDuyet1.sMaChiNhanh_Lap = sMaChiNhanh;
                //ucPheDuyet1.id
                ucPheDuyet1.LoadView();
                LoadButton(iID_TrangThai);
            }
        }
        private void LoadButton(int iddmTrangThai)
        {
            //if (GlobalModuls.Global.glbUName == "Admin")
            //{
            //    return;
            //}
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            clsDonDatHang cls = new clsDonDatHang();
            DataTable dt = cls.DonDatHang_SelectOne(iID_DonHang);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
               
                /// chưa trình duyệt, user đăng nhập = người tạo => sửa + xóa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 82)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// trình duyệt, nếu là duyệt 1:
                /// người trình: bật: hủy trình + sửa, tắt xóa
                /// người trong bước duyệt: bật sửa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 83)
                {
                    if (QuyenSua(iddmTrangThai))
                    {
                        btnSua.Enabled = true;
                        ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                        return;
                    }
                    else
                    {
                        ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                        return;
                    }
                }

                /// user khác người tạo, từ duyệt 2 đến duyệt 4, có trong list duyệt => bật sửa
                if (iddmTrangThai >= 83 && iddmTrangThai <= 86 && QuyenSua(iddmTrangThai))
                {
                    btnSua.Enabled = true;
                    return;
                }
            }
        }
        private bool QuyenSua(int iddmTrangThai)
        {
            //lần duyệt nào cũng có thể sửa 
            string sBangThongTin = "DonHang";
            string sMaChiNhanh = "";
            string sMaBoPhan = "";
            int iID_LoaiToTrinh = 0;
            int iThuTuDuyet = 0;
            switch (iddmTrangThai)
            {
                case 83:
                    iThuTuDuyet = 1;
                    break;
                case 84:
                    iThuTuDuyet = 2;
                    break;
                case 85:
                    iThuTuDuyet = 3;
                    break;
                case 86:
                    iThuTuDuyet = 4;
                    break;
            }
            var listDuyet = new clsPheDuyet().PD_ListNguoiDuyet_TheoThuTu(sBangThongTin, sMaChiNhanh, iThuTuDuyet, sMaBoPhan, iID_LoaiToTrinh);
            bool exist = listDuyet.AsEnumerable().Any(row => row["MaNhanVien"].ToString() == GlobalModuls.Global.glbUName);
            return exist;
        }
        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("DonHang", idQuyetDinh.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cls.CapNhatTrangThai(idQuyetDinh, 83);
            LoadThongTinDonHang();
        }
        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            cls.CapNhatTrangThai(idQuyetDinh, 82);
            LoadThongTinDonHang();
        }
        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 84);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 85);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 86);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 87);
            }
            LoadThongTinDonHang();
        }
        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            cls.CapNhatTrangThai(idQuyetDinh, 82);
            LoadButton(82);
            Load_fgDonDatHang();
            LoadThongTinDonHang();
        }
        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 83);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 84);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 85);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(idQuyetDinh, 86);
            }

            LoadThongTinDonHang();

        }
        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {
            clsDonDatHang cls = new clsDonDatHang();
            if (fgDonDatHang.Row < 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(fgDonDatHang.GetIntValue(fgDonDatHang.Row, "ID_DonDatHang"));
            cls.CapNhatTrangThai(idQuyetDinh, 87);
            LoadThongTinDonHang();
        }

        #endregion

    }
}