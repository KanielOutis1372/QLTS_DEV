using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_SYSDB;
using TNG_TaiSan.Classes;
using TNG_TaiSan.KeHoach;

namespace TNG_TaiSan.ToTrinh.BoSungTaiSan
{
    public partial class frmTT_BoSung_ChiTiet : Form
    {
        //VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        bool m_bThemMoi = false;
        public int m_iIdToTrinh = -1;
        byte m_byLoai = 0;
        string m_sMaTaiLieu = "", m_sDuongDanFile = "";
        bool m_bCoFileCu = false;

        public frmTT_BoSung_ChiTiet(bool themMoi, int idToTrinh, byte loai, DataTable dtChiNhanh, DataTable dtDonVi)
        {
            InitializeComponent();
            m_bThemMoi = themMoi;
            m_iIdToTrinh = idToTrinh;
            m_byLoai = loai;

            //m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            //m_oFilter.AddFilterControl(txtTaiSan);
            //m_oFilter.AddFilterControl(txtKyHieu);

            cbbChiNhanhDi.Properties.DataSource = dtChiNhanh;
            cbbChiNhanhDen.Properties.DataSource = dtChiNhanh;
            cbbDonViDi.Properties.DataSource = dtDonVi;
            cbbDonViDen.Properties.DataSource = dtDonVi;
        }

        private void frmTT_BoSung_ChiTiet_Load(object sender, EventArgs e)
        {
            fg.AutoSizeRow(0);
            if (m_bThemMoi)
            {
                LockEdit(false);
                cbbLoai.SelectedIndex = m_byLoai;
            }
            else
            {
                LoadToTrinh();
                LoadDanhSach();
                LockEdit(true);
            }
        }

        public void LockEdit(bool block)
        {
            pnChiTiet.Enabled = !block;
            fg.AllowEditing = !block;
            if (m_iIdToTrinh > 0)
            {
                cbbLoai.Enabled = false;
            }
        }

        private void LoadToTrinh()
        {
            if (m_iIdToTrinh > 0)
            {
                var cls = new clsToTrinh();
                cls.iID_ToTrinh = m_iIdToTrinh;
                cls.SelectOne();
                if (cls.sNguoiTao.IsNull == false)
                {
                    cbbLoai.SelectedIndex = Convert.ToInt32(cls.byLoai.Value);
                    dtpNgay.Value = cls.daNgay.Value;
                    txtSoToTrinh.Text = cls.sSoToTrinh.ToString();
                    if (string.IsNullOrWhiteSpace(cls.sMaChiNhanh_Di.ToString()) == false)
                    {
                        cbbChiNhanhDi.EditValue = cls.sMaChiNhanh_Di.ToString();
                    }
                    if (string.IsNullOrWhiteSpace(cls.sMaChiNhanh_Den.ToString()) == false)
                    {
                        cbbChiNhanhDen.EditValue = cls.sMaChiNhanh_Den.ToString();
                    }
                    if (cls.iID_DonVi_Di.IsNull == false)
                    {
                        cbbDonViDi.EditValue = cls.iID_DonVi_Di.Value;
                    }
                    if (cls.iID_DonVi_Den.IsNull == false)
                    {
                        cbbDonViDen.EditValue = cls.iID_DonVi_Den.Value;
                    }
                    txtNoiDung.Text = cls.sNoiDung.ToString();

                    var clsf = new Classes.clsTaiLieuDinhKem_Files();
                    clsf.sMa_TaiLieu = m_iIdToTrinh.ToString();
                    clsf.sMa_LoaiTaiLieu = Common.ChucNang.ToTrinh.ToString();
                    DataTable dt = clsf.Select_By_MaTaiLieu_And_Ma_LoaiTaiLieu();
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        m_sMaTaiLieu = m_iIdToTrinh.ToString();
                        txtFileDanhGia.Text = dt.Rows[0]["TenFile"].ToString();
                        m_sDuongDanFile = dt.Rows[0]["TenThuMuc_ChuyenDoi"].ToString();
                        btnChonFile.Enabled = false;
                        m_bCoFileCu = true;
                    }
                }
            }
        }

        private void LoadDanhSach()
        {
            if (m_iIdToTrinh > 0)
            {
                var cls = new clsToTrinh();
                DataTable dt = cls.GetChiTiet(m_iIdToTrinh);
                fg.SetDataSource(dt, true);
            }
        }

        private void btnBoSung_Click(object sender, EventArgs e)
        {
            if (cbbLoai.SelectedIndex == 0)
            {
                var frm = new frmLuaChonChungLoaiTS(GlobalModuls.Global.NgayLV().Year, 0, true, -1);
                frm.ShowDialog();
                DataTable dt = fg.ToDataTable();
                foreach (var item in frm.lstChon)
                {
                    DataRow[] dr = dt.Select("ID_ChungLoai = '" + item.idChungLoai + "'");
                    if (dr == null || dr.Count() < 1)
                    {
                        fg.Rows.Insert(fg.Rows.Count);
                        fg[fg.Rows.Count - 1, "ID_ChungLoai"] = item.idChungLoai;
                        fg[fg.Rows.Count - 1, "TenTaiSan"] = item.tenTaiSan;
                        fg[fg.Rows.Count - 1, "KyHieu"] = item.kyHieu;
                        //fg[fg.Rows.Count - 1, "TenHangSX"] = item.hangSX;
                        fg[fg.Rows.Count - 1, "DonViTinh"] = item.donViTinh;
                        fg[fg.Rows.Count - 1, "SL_DuocBoSung"] = item.sl_DuocBoSung;
                        //fg[fg.Rows.Count - 1, "ID_NhomTaiSan"] = item.idNhomTS;
                        //fg[fg.Rows.Count - 1, "TenNhomTS"] = item.tenNhomTS;
                    }
                }
            }
            else
            {
                var frm = new DanhSachTaiSan.frmDanhSachTaiSan_Main(true);
                frm.ShowDialog();
                DataTable dt = fg.ToDataTable();
                foreach (var item in frm.lstChon)
                {
                    DataRow[] dr = dt.Select("ID_ChungLoai = '" + item.idChungLoai + "'");
                    if (dr == null || dr.Count() < 1)
                    {
                        fg.Rows.Insert(fg.Rows.Count);
                        fg[fg.Rows.Count - 1, "ID_TaiSan"] = item.idTaiSan;
                        fg[fg.Rows.Count - 1, "ID_ChungLoai"] = item.idChungLoai;
                        fg[fg.Rows.Count - 1, "TenTaiSan"] = item.tenTaiSan;
                        fg[fg.Rows.Count - 1, "KyHieu"] = item.kyHieu;
                        //fg[fg.Rows.Count - 1, "TenHangSX"] = item.hangSX;
                        fg[fg.Rows.Count - 1, "DonViTinh"] = item.donViTinh;
                        fg[fg.Rows.Count - 1, "SoMay"] = item.soMay;
                        //fg[fg.Rows.Count - 1, "ID_NhomTaiSan"] = item.idNhomTS;
                        //fg[fg.Rows.Count - 1, "TenNhomTS"] = item.tenNhomTS;
                    }
                }
            }
            fg.SetSTT();
        }

        private void cbbLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            XacDinhHienThi();
        }

        private void XacDinhHienThi() {
            btnBoSung.Text = "Lựa chọn tài sản";
            cbbChiNhanhDi.Enabled = cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = true;
            fg.Cols["SL_DuocBoSung"].Visible = false;
            fg.Cols["SoMay"].Visible = false;
            fg.Cols["SoLuong"].Visible = false;
            fg.Cols["NgayTra"].Visible = false;
            switch (cbbLoai.SelectedIndex)
            {
                case 0: // bổ  sung
                    fg.Cols["SL_DuocBoSung"].Visible = true;
                    fg.Cols["SoLuong"].Visible = true;
                    cbbChiNhanhDi.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                    btnBoSung.Text = "Lựa chọn chủng loại tài sản";
                    break;
                case 1: // Mượn
                case 2: // Thuê
                    fg.Cols["NgayTra"].Visible = true;
                    fg.Cols["SoLuong"].Visible = true;
                    cbbDonViDen.Enabled = false;
                    break;
                case 3: // Trả
                    fg.Cols["SoLuong"].Visible = true;
                    cbbDonViDi.Enabled = false;
                    break;
                case 4: // thanh lý
                    fg.Cols["SoMay"].Visible = true;
                    cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                    break;

                default:
                    break;
            }
        }

        public int LuuDuLieu()
        {
            int stt = 0;
            var oConn = new clsConnectionProviderTaiSan(); 
            oConn.OpenConnection();
            var cls = new clsToTrinh();
            cls.cpMainConnectionProvider = oConn;
            var clsct = new clsToTrinh_ChiTiet();
            clsct.cpMainConnectionProvider = oConn;
            oConn.BeginTransaction("Save");
            try
            {
                #region // lưu tờ trình

                if (m_bThemMoi == false)
                {
                    cls.iID_ToTrinh = m_iIdToTrinh;
                    cls.SelectOne();
                }
                cls.sSoToTrinh = txtSoToTrinh.Text.Trim();
                cls.daNgay = dtpNgay.Value.Date;

                if (cbbChiNhanhDi.Enabled)
                {
                    cls.sMaChiNhanh_Di = cbbChiNhanhDi.EditValue.ToString();
                }
                else
                {
                    cls.sMaChiNhanh_Di = "";
                }

                if (cbbChiNhanhDen.Enabled)
                {
                    cls.sMaChiNhanh_Den = cbbChiNhanhDen.EditValue.ToString();
                }
                else
                {
                    cls.sMaChiNhanh_Den = "";
                }

                if (cbbDonViDi.Enabled)
                {
                    cls.iID_DonVi_Di = Convert.ToInt32(cbbDonViDi.EditValue);
                }
                else
                {
                    cls.iID_DonVi_Di = -1;
                }

                if (cbbDonViDen.Enabled)
                {
                    cls.iID_DonVi_Den = Convert.ToInt32(cbbDonViDen.EditValue);
                }
                else
                {
                    cls.iID_DonVi_Den = -1;
                }
                cls.byLoai = (byte)cbbLoai.SelectedIndex;
                cls.sNoiDung = txtNoiDung.Text.Trim();
                cls.byTrangThai = 0;
                cls.bTonTai = true;
                if (cls.sNguoiTao.IsNull)
                {
                    cls.sNguoiTao = GlobalModuls.Global.glbUName;
                    cls.daNgayTao = GlobalModuls.Global.NgayLV();
                    cls.Insert();

                }
                else
                {
                    cls.sNguoiSua = GlobalModuls.Global.glbUName;
                    cls.daNgaySua = GlobalModuls.Global.NgayLV();
                    cls.Update();
                }
                m_iIdToTrinh = cls.iID_ToTrinh.Value;
                #endregion

                #region // lưu chi tiết tờ trình

                clsct.iID_ToTrinh = cls.iID_ToTrinh;
                clsct.DeleteWID_ToTrinhLogic();
                //SqlDateTime? newdate = null;
                for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                {
                    clsct = new clsToTrinh_ChiTiet();
                    clsct.cpMainConnectionProvider = oConn;
                    clsct.iID_ToTrinh = cls.iID_ToTrinh;
                    if (fg.Rows[i].IsNode)
                    {
                        continue;
                    }
                    clsct.iID_ChungLoai = fg.GetIntValue(i, "ID_ChungLoai");
                    clsct.iID_TaiSan = fg.GetIntValue(i, "ID_TaiSan");

                    clsct.iSoLuong = fg.GetIntValue(i, "SoLuong");
                    if (string.IsNullOrWhiteSpace(fg.GetDataDisplay(i, "NgayTra")) == false)
                    {
                        clsct.daNgayTra = DateTime.Parse(fg.GetData(i, "NgayTra").ToString());
                    }

                    clsct.sGhiChu = fg.GetDataDisplay(i, "GhiChu");
                    clsct.Insert();
                }
                #endregion

                #region // Upload file
                if (string.IsNullOrWhiteSpace(txtFileDanhGia.Text) && m_bCoFileCu)
                {
                    Functions.Delete_TaiLieu(cls.iID_ToTrinh.Value.ToString(), Common.ChucNang.ToTrinh.ToString(), txtFileDanhGia.Text, m_sDuongDanFile);
                }
                else if(string.IsNullOrWhiteSpace(txtFileDanhGia.Text) == false)
                {
                    Functions.UpLoad_TaiLieu(cls.iID_ToTrinh.Value.ToString(), Common.ChucNang.ToTrinh.ToString(), m_sDuongDanFile, txtFileDanhGia.Text);
                }
                #endregion
                stt = 1;
                oConn.CommitTransaction();
             }
            catch(Exception ex)
            {
                oConn.RollbackTransaction("Save");
                MessageBox.Show("Lưu thất bại \n"+ex.Message);
            }
            finally
            {
                oConn.CloseConnection(false);
            }
            if (stt ==1)
            {
                return m_iIdToTrinh;
            }
            else
            {
                return 0;
            }
        }

        private void cbbChiNhanhDi_EditValueChanged(object sender, EventArgs e)
        {
            //XacDinhHienThi();
            if (string.IsNullOrWhiteSpace(cbbChiNhanhDi.Text) == false)
            {
                cbbDonViDi.Enabled = false;
            }
            else
            {
                cbbDonViDi.Enabled = true;
                switch (cbbLoai.SelectedIndex)
                {
                    case 0: // bổ sung
                        cbbChiNhanhDi.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                    case 1: // Mượn
                    case 2: // Thuê
                        cbbDonViDen.Enabled = false;
                        break;
                    case 3: // Trả
                        cbbDonViDi.Enabled = false;
                        break;
                    case 4: // thanh lý
                        cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                }
            }
        }

        private void cbbDonViDi_EditValueChanged(object sender, EventArgs e)
        {
            //XacDinhHienThi();
            if (string.IsNullOrWhiteSpace(cbbDonViDi.Text) == false)
            {
                cbbChiNhanhDi.Enabled = false;
            }
            else
            {
                cbbChiNhanhDi.Enabled = true;
                switch (cbbLoai.SelectedIndex)
                {
                    case 0: // bổ sung
                        cbbChiNhanhDi.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                    case 1: // Mượn
                    case 2: // Thuê
                        cbbDonViDen.Enabled = false;
                        break;
                    case 3: // Trả
                        cbbDonViDi.Enabled = false;
                        break;
                    case 4: // thanh lý
                        cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                }
            }
        }

        private void cbbChiNhanhDen_EditValueChanged(object sender, EventArgs e)
        {
            //XacDinhHienThi();
            if (string.IsNullOrWhiteSpace(cbbChiNhanhDen.Text) == false)
            {
                cbbDonViDen.Enabled = false;
            }
            else
            {
                cbbDonViDen.Enabled = true;
                switch (cbbLoai.SelectedIndex)
                {
                    case 0: // bổ sung
                        cbbChiNhanhDi.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                    case 1: // Mượn
                    case 2: // Thuê
                        cbbDonViDen.Enabled = false;
                        break;
                    case 3: // Trả
                        cbbDonViDi.Enabled = false;
                        break;
                    case 4: // thanh lý
                        cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                }
            }
        }

        private void cbbDonViDen_EditValueChanged(object sender, EventArgs e)
        {
            //XacDinhHienThi();
            if (string.IsNullOrWhiteSpace(cbbDonViDen.Text) == false)
            {
                cbbChiNhanhDen.Enabled = false;
            }
            else
            {
                cbbChiNhanhDen.Enabled = true;
                switch (cbbLoai.SelectedIndex)
                {
                    case 0: // bổ sung
                        cbbChiNhanhDi.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                    case 1: // Mượn
                    case 2: // Thuê
                        cbbDonViDen.Enabled = false;
                        break;
                    case 3: // Trả
                        cbbDonViDi.Enabled = false;
                        break;
                    case 4: // thanh lý
                        cbbChiNhanhDen.Enabled = cbbDonViDi.Enabled = cbbDonViDen.Enabled = false;
                        break;
                }
            }
        }

        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (fg.Row > 0 && e.KeyCode == Keys.Delete)
            {
                fg.Rows.Remove(fg.Row);
            }
        }
        
        #region // xử lý file 
        private void btnChonFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "all files|*.*";
            DialogResult res = openFileDialog1.ShowDialog();
            if (res == DialogResult.OK && string.IsNullOrWhiteSpace(openFileDialog1.FileName) == false)
            {
                string filePath = openFileDialog1.FileName;
                var duongDan = filePath.Split('\\');

                txtFileDanhGia.Text = duongDan[duongDan.Length - 1];
                m_sDuongDanFile = filePath;
            }
        }

        private void btnXoaFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFileDanhGia.Text) == false)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa file đánh giá?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    txtFileDanhGia.Text = "";
                    m_sMaTaiLieu = m_sDuongDanFile = "";
                }
            }
        }

        private void txtFileDanhGia_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFileDanhGia.Text) == false)
            {
                if (string.IsNullOrWhiteSpace(m_sMaTaiLieu))
                {
                    Process fileopener = new Process();

                    fileopener.StartInfo.FileName = "explorer";
                    fileopener.StartInfo.Arguments = "\"" + m_sDuongDanFile + "\"";
                    fileopener.Start();
                }
                else
                {
                    try
                    {
                        Functions.Download_TaiLieu(m_sDuongDanFile, txtFileDanhGia.Text, true);
                    }
                    catch (Exception ff)
                    {
                        MessageBox.Show("Không thể mở file này \n" + ff.Message);
                    }
                }
            }
        }
        #endregion
    }
}
