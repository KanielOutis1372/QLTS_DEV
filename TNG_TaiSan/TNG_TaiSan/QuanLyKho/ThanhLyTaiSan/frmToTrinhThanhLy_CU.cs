using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.ThanhLyTaiSan
{
    public partial class frmToTrinhThanhLy_CU : Form
    {

        public bool isUpdate = false;
        public int iID_ToTrinh = 0;
        public frmToTrinhThanhLy_CU()
        {
            InitializeComponent();
        }

        private void frmToTrinhThanhLy_CU_Load(object sender, EventArgs e)
        {
            //Chi nhánh
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            cbbChiNhanh.Properties.DataSource = dt;

            if (isUpdate)
            {
                LoadThongTinToTrinh();
            }
        }

        private void LoadThongTinToTrinh()
        {
            var dt = new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_SelectOne(iID_ToTrinh);
            cbbChiNhanh.EditValue = dt.Rows[0]["MaChiNhanh"].ToString();
            dtpNgayTrinh.Value = (DateTime)dt.Rows[0]["NgayTrinh"];
            txtTenToTrinh.Text = dt.Rows[0]["TenToTrinh"].ToString();
            txtNoiDung.Text = dt.Rows[0]["NoiDung"].ToString();

            fg.SetDataSource(dt, true);

            cbbChiNhanh.Enabled = false;
        }

        private void btnChonMMTB_Click(object sender, EventArgs e)
        {
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return;
            }

            frmChonMMTB frmChon = new frmChonMMTB();
            frmChon.sMaChiNhanh_TT = cbbChiNhanh.EditValue.ToString();
            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                foreach (var item in frmChon.lstTaiSanSelected)
                {
                    bool isExist = false;
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (item.iDTaiSan == fg.GetIntValue(i, "ID_TaiSan"))
                        {
                            isExist = true;
                            break;
                        }
                    }

                    if (!isExist)
                    {
                        int irow = fg.Rows.Count;
                        fg.Rows.Add();
                        fg[irow, "ID_TaiSan"] = item.iDTaiSan;
                        fg[irow, "ID_ChungLoaiTS"] = item.iD_ChungLoaiTS;
                        fg[irow, "TenTaiSan"] = item.sTenChungLoai;
                        fg[irow, "TenMay"] = item.sTenMay;
                        fg[irow, "SoThe_TaiSan"] = item.SoTheTaiSan;
                        fg[irow, "SoMay"] = item.sSoMay;
                        fg[irow, "KyHieu"] = item.sKyHieu;
                        fg[irow, "DonViTinh"] = item.sDVT;
                        fg[irow, "TenHangSX"] = item.sTenHangSX;
                        fg[irow, "SoLuong"] = item.iSoLuong;
                        fg[irow, "GhiChu"] = item.GhiChu;
                    }
                }
                fg.SetSTT();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HandlingSaving();
        }

        private void HandlingSaving()
        {
            if (ValidateData())
            {
                /// get thông tin
                string sMaChiNhanh = cbbChiNhanh.EditValue.ToString();
                DateTime daNgayTrinh = dtpNgayTrinh.Value;
                string sTenToTrinh = txtTenToTrinh.Text.Trim();
                string sNoiDung = txtNoiDung.Text.Trim();
                string sNguoiTao = GlobalModuls.Global.glbUName;
                string sNguoiSua = GlobalModuls.Global.glbUName;

                DataTable dtct = new DataTable();
                dtct.Columns.Add("ID_ToTrinh", typeof(int));
                dtct.Columns.Add("ID_TaiSan", typeof(int));
                dtct.Columns.Add("GhiChu", typeof(string));
                
                switch (isUpdate)
                {
                    case true: // cập nhật thanh lý
                        try
                        {
                            var dtUpdate = new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_Update(iID_ToTrinh, daNgayTrinh, sTenToTrinh, sNoiDung, sNguoiSua);

                            if (dtUpdate.Rows.Count > 0)
                            {
                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                    dtct.Rows.Add(iID_ToTrinh, iID_TaiSan, sGhiChu);
                                }

                                new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_ChiTiet_Update(dtct);
                                new Alert().ShowSuccess("Đã cập nhật tờ trình!");
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                        }
                        catch (Exception)
                        {
                            new Alert().ShowError("Đã xảy ra lỗi!!!");
                        }
                        
                        break;
                    case false: // thêm mới thanh lý
                        try
                        {
                            var dtInsert = new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_Insert(sMaChiNhanh, daNgayTrinh, sTenToTrinh, sNoiDung, sNguoiTao);
                            if (dtInsert.Rows.Count > 0)
                            {
                                int _iID_ToTrinh = Convert.ToInt32(dtInsert.Rows[0]["New_ID"]);
                                
                                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                                {
                                    int iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");
                                    string sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                                    dtct.Rows.Add(_iID_ToTrinh, iID_TaiSan, sGhiChu);
                                }

                                new clsKho_ToTrinhThanhLy().ToTrinhThanhLy_ChiTiet_Insert(dtct);
                                new Alert().ShowSuccess("Đã tạo tờ trình!");
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                        }
                        catch (Exception)
                        {
                            new Alert().ShowError("Đã xảy ra lỗi!!!");
                        }
                        
                        break;
                }
            }
        }

        private bool ValidateData()
        {
            if (cbbChiNhanh.EditValue == null)
            {
                MessageBox.Show("Chọn chi nhánh!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return false;
            }

            if (fg.Rows.Count == fg.Rows.Fixed)
            {
                MessageBox.Show("Danh sách tài sản trống!!!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbChiNhanh.Focus();
                return false;
            }
            return true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {

        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                fg.RemoveItem(fg.RowSel);
                fg.SetSTT();
            }
            catch {}
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                fg.DeleteSelectedRows();
                fg.SetSTT();
            }
            catch {}
        }
    }
}
