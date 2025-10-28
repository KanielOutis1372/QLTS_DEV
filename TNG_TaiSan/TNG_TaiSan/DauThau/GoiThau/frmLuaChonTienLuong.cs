using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.MuaSamThietBi.DauThau
{
    public partial class frmLuaChonTienLuong : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public int idGoiThau = 0;
        public frmLuaChonTienLuong()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_ChungLoaiTS);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);
            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_NhomTS);
            m_oFilter2.AddFilterControl(txtNhomTS);
            fg_NhomTS.AutoSizeRow(0);
            fg_ChungLoaiTS.AutoSizeRow(0);
        }

        private void frmLuaChonTienLuong_Load(object sender, EventArgs e)
        {
            Load_ccbLoaiTS();

            Load_fg_ChungLoaiTS();
        }

        #region//xu ly hien thi
        private void Load_ccbLoaiTS()
        {
            clsDM_LoaiTaiSan taiSan = new clsDM_LoaiTaiSan();
            DataTable dtTS = taiSan.SelectAll();
            cbbLoaiTS.Properties.DataSource = dtTS;

            clsDT_GoiThau goiThau = new clsDT_GoiThau();
            goiThau.iID = idGoiThau;
            goiThau.SelectOne();
            int idloaits = goiThau.iID_LoaiTaiSan.Value;
            cbbLoaiTS.EditValue = idloaits;
        }

        private void Load_fg_NhomTS()
        {
            var goiThau = new clsDT_GoiThau();
            var keHoachDauTu = new clsDT_GoiThau_Append().DanhSachTienLuongKeHoach(Convert.ToInt32(cbbLoaiTS.EditValue));
            fg_NhomTS.SetDataSource(keHoachDauTu, true);
            m_oFilter2.SetDataSource(keHoachDauTu);
            m_oFilter2.Load_AllCombo();
            m_oFilter2.FilterGrid();
            fg_NhomTS.ApplyFilters();
        }

        private void Load_fg_ChungLoaiTS()
        {
            if (fg_NhomTS.Row < 0)
            {
                return;
            }
            if (fg_NhomTS.Rows[fg_NhomTS.Row].IsNode == true)
            {
                return;
            }
            clsDT_GoiThau goiThau = new clsDT_GoiThau();
            goiThau.iID = idGoiThau;
            int iID_NhomTs = fg_NhomTS.GetIntValue(fg_NhomTS.Row, "ID_NhomTaiSan");
            var chungloaits = new clsDT_GoiThau_Append().TienLuongTheoNhom(idGoiThau, iID_NhomTs);
            fg_ChungLoaiTS.SetDataSource(chungloaits, true);

            //clsDM_ChungLoaiTS cl = new clsDM_ChungLoaiTS();
            //DataTable dt = cl.LoadDS();
            //fg_ChungLoaiTS.SetDataSource(dt, true);

            fg_ChungLoaiTS.AutoSizeRows();
        }

        private void fg_NhomTS_Click(object sender, EventArgs e)
        {

            Load_DataMap_ChungLoai();
            Load_fg_ChungLoaiTS();

        }

        private void fg_ChungLoaiTS_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            //try
            //{
            //    fg_ChungLoaiTS[e.Row, "Chon"] = true;
            //    //tu ID chung loai, hien thi ky hieu va don vi tinh
            //    int idCHungLoai = Convert.ToInt32(fg_ChungLoaiTS.GetData(e.Row, "idChungLoaiTaiSan"));
            //    //check trùng loại
            //    if (DemChungLoai(idCHungLoai) > 0)
            //    {
            //        MessageBox.Show("Đã tồn tại chủng loại này");
            //        return;
            //    }
            //    clsDT_GoiThau_Append goiThau = new clsDT_GoiThau_Append();
            //    DataTable dtChungLoai = goiThau.Select_WID_ChungLoaiTS(idCHungLoai);
            //    fg_ChungLoaiTS.SetData(e.Row, "KyHieu", dtChungLoai.Rows[0]["KyHieu"]);
            //    fg_ChungLoaiTS.SetData(e.Row, "DonViTinh", dtChungLoai.Rows[0]["DonViTinh"]);
            //}
            //catch
            //{

            //}


            //float tongConLai = TinhTongConLai();
            //if (tongConLai <= 0)
            //{
            //    MessageBox.Show("Đã đủ số lượng");
            //    return;
            //}
            //fg_ChungLoaiTS.Rows.Insert(fg_ChungLoaiTS.Rows.Count);
            //fg_ChungLoaiTS[e.Row, "SoLuong"] = TinhTongConLai();
            //fg_ChungLoaiTS.SetSTT();

        }

        private void Load_DataMap_ChungLoai()
        {
            //try
            //{
            //    if (fg_NhomTS.Row < 0)
            //    {
            //        return;
            //    }
            //    if (fg_NhomTS.Rows[fg_NhomTS.Row].IsNode == true)
            //    {
            //        return;
            //    }
            //    clsDT_GoiThau_Append goithau = new clsDT_GoiThau_Append();
            //    int iID_NhomTs = fg_NhomTS.GetIntValue(fg_NhomTS.Row, "ID_NhomTaiSan");
            //    DataTable dtchungloai = goithau.DS_ChungLoai(iID_NhomTs);
            //    fg_ChungLoaiTS.Tag = 0;
            //    fg_ChungLoaiTS.BeginUpdate();
            //    fg_ChungLoaiTS.LoadDataMap("idChungLoaiTaiSan", dtchungloai, "idChungLoaiTaiSan", "TenTaiSan", true);
            //    fg_ChungLoaiTS.Tag = 1;
            //    fg_ChungLoaiTS.EndUpdate();
            //}
            //catch (Exception)
            //{

            //    throw;
            //}

        }

        private void fg_ChungLoaiTS_KeyUp(object sender, KeyEventArgs e)
        {
            //try
            //{
            //    if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Insert)
            //    {
            //        float tongConLai = TinhTongConLai();
            //        if (tongConLai <= 0)
            //        {
            //            MessageBox.Show("Đã đủ số lượng");
            //            return;
            //        }
            //        fg_ChungLoaiTS.Rows.Insert(fg_ChungLoaiTS.Rows.Count);
            //        fg_ChungLoaiTS[fg_ChungLoaiTS.Rows.Count - 1, "SoLuong"] = TinhTongConLai();
            //        fg_ChungLoaiTS.SetSTT();

            //    }

            //}
            //catch 
            //{


            //}

        }

        private float DemChungLoai(int idChungLoai)
        {
            int SL_DaCo = 0;
            for (int i = fg_ChungLoaiTS.Rows.Fixed; i < fg_ChungLoaiTS.Rows.Count; i++)
            {
                if (fg_ChungLoaiTS.GetIntValue(i, "idChungLoaiTaiSan") == idChungLoai && fg_ChungLoaiTS.GetBoolValue(fg_ChungLoaiTS.Row, "IsDelete") == false)
                {
                    SL_DaCo++;
                }
            }
            return SL_DaCo - 1;
        }

        private float TinhTongConLai()
        {
            ///tinh so luong chua nhap
            int tongSL_KeHoach = fg_NhomTS.GetIntValue(fg_NhomTS.Row, "SoLuong");
            int tongSL_TienLuong = 0;
            int SL_ChuaCo = 0;
            for (int i = fg_ChungLoaiTS.Rows.Fixed; i < fg_ChungLoaiTS.Rows.Count; i++)
            {
                if (fg_ChungLoaiTS.GetBoolValue(i, "IsDelete") == false)
                {
                    tongSL_TienLuong += fg_ChungLoaiTS.GetIntValue(i, "SoLuong");
                }
            }
            SL_ChuaCo = tongSL_KeHoach - tongSL_TienLuong;
            return SL_ChuaCo;

        }

        private void cbbLoaiTS_EditValueChanged(object sender, EventArgs e)
        {
            Load_fg_NhomTS();
        }

        private void fg_NhomTS_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            e.Cancel = true;

        }

        private void fg_ChungLoaiTS_Click(object sender, EventArgs e)
        {

        }


        //private float Tinh_SL_DaChon() {
        //    //int tong_SL = 0;
        //    //for (int i = fg_ChungLoaiTS.Rows.Fixed; i < fg_ChungLoaiTS.Rows.Count; i++)
        //    //{
        //    //    if (fg_ChungLoaiTS.GetBoolValue(i, "IsDelete") == false) {
        //    //        tong_SL += fg_ChungLoaiTS.GetIntValue(i, "SoLuong");
        //    //    }
        //    //}
        //    //int SL_DaCo = tong_SL;
        //    //return SL_DaCo;
        //    //    //fg_NhomTS[fg_NhomTS.Row, "SL_DaChon"] = SL_DaCo;

        //}
        #endregion

        #region//button
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                #region //luu DT_TienLuong
                clsDT_TienLuong tienluong = new clsDT_TienLuong();
                //float tongConLai = TinhTongConLai();
                //if (tongConLai <= 0)
                //{
                //    MessageBox.Show("Đã đủ số lượng");
                //    return;
                //}
                //fg_ChungLoaiTS.Rows.Insert(fg_ChungLoaiTS.Rows.Count);
                //fg_ChungLoaiTS[fg_ChungLoaiTS.Row, "SoLuong"] = TinhTongConLai();
                //fg_ChungLoaiTS.SetSTT();

                for (int i = fg_ChungLoaiTS.Rows.Fixed; i < fg_ChungLoaiTS.Rows.Count; i++)
                {
                    int iSoLuong = Convert.ToInt32(fg_ChungLoaiTS.GetData(i, "SoLuong"));
                    if (iSoLuong > 0)
                    {
                        tienluong.iIdGoiThau = idGoiThau;
                        tienluong.lID = Convert.ToInt64(fg_ChungLoaiTS.GetData(i, "ID"));
                        tienluong.iIdChungLoaiTaiSan = Convert.ToInt32(fg_ChungLoaiTS.GetData(i, "ID_ChungLoaiTS"));
                        tienluong.fSoLuong = Convert.ToDouble(fg_ChungLoaiTS.GetData(i, "SoLuong"));
                        tienluong.sGhiChu = fg_ChungLoaiTS.GetDataDisplay(i, "GhiChu");
                        if (tienluong.lID > 0)
                        {
                            tienluong.Update();
                        }
                        else
                        {
                            tienluong.Insert();
                        }
                    }

                }
                #endregion

                //Xoa 1 dong
                clsDT_GoiThau_Append goithau = new clsDT_GoiThau_Append();
                for (int i = fg_ChungLoaiTS.Rows.Fixed; i < fg_ChungLoaiTS.Rows.Count; i++)
                {
                    if (fg_ChungLoaiTS.GetBoolValue(i, "IsDelete") == true)
                    {
                        goithau.Delete_WidChungLoaiTaiSan(Convert.ToInt32(fg_ChungLoaiTS.GetData(i, "idChungLoaiTaiSan")));
                    }
                }

                new Alert().ShowSuccess("Lưu thành công!!!");
                Load_fg_NhomTS();
                Load_fg_ChungLoaiTS();
            }
            catch (Exception ex)
            {
                new Alert().ShowWarning("Lưu không thành công!!!");
            }
        }

        private void xoá1DòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá không??", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                fg_ChungLoaiTS[fg_ChungLoaiTS.Row, "IsDelete"] = true;
                fg_ChungLoaiTS.Rows[fg_ChungLoaiTS.Row].Visible = false;

            }
            else
            {
                return;
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn tải lại??", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Load_fg_ChungLoaiTS();
            }
        }

        private void btnXoaTienLuong_Click(object sender, EventArgs e)
        {
            fg_ChungLoaiTS.Cols["IsDelete"].Visible = true;
            fg_ChungLoaiTS.Cols["Chon"].Visible = false;
        }
        #endregion
    }
}
