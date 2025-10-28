using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_SYSDB;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_DonViNgoai : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        private bool m_bEdit = false;
        public frmDM_DonViNgoai()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenDV);

            btnCapNhat.KiemTraChucNang(198);
            btnXoa.KiemTraChucNang(199);
        }
        private void frmDM_DonViNgoai_Load(object sender, EventArgs e)
        {
            Load_fg();
            LockEdit(true);
            m_bEdit = false;
        }
        private void Load_fg()
        {
            clsDM_DonViNgoai cls = new clsDM_DonViNgoai();
            DataTable dt = cls.SelectAll();
            fg.SetDataSource(dt, true);
            m_oFilter.SetDataSource(dt);
            m_oFilter.Load_AllCombo();
            m_oFilter.FilterGrid();
            fg.ApplyFilters();
            fg.SetSTT();
        }
        private void LockEdit(bool b)
        {
            btnCapNhat.Visible = b;
            btnXoa.Visible = b;
            btnGhi.Visible = !b;
            btnHuy.Visible = !b;
        }
        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            m_bEdit = true;
            LockEdit(false);
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            LockEdit(true);
            Load_fg();
        }
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnCapNhat.Visible)
            {
                return;
            }
            if (e.KeyCode == Keys.Insert)
            {
                fg.Rows.Insert(fg.Rows.Count);
            }
        }
        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (m_bEdit == true)
            {
                fg[e.Row, "IsEdit"] = true;
            }
        }
        private void fg_BeforeEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            if (m_bEdit == false)
            {
                e.Cancel = true;
                return;
            }
        }
        private void btnGhi_Click(object sender, EventArgs e)
        {
            fg.Tag = 0;
            fg.BeginUpdate();
            var oConn = new clsConnectionProviderTaiSan();
            oConn.OpenConnection();
            clsDM_DonViNgoai cls = new clsDM_DonViNgoai();
            cls.cpMainConnectionProvider = oConn;
            oConn.BeginTransaction("Save");
            try
            {
                if (m_bEdit)
                {
                    for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
                    {
                        if (fg.GetBoolValue(i, "IsEdit") == true)
                        {
                            cls.iID_DonViNgoai =fg.GetIntValue(i, "ID_DonViNgoai");
                            DataTable dt = cls.SelectOne();
                            if ( dt.Rows.Count > 0 )
                            {
                                cls.sTen_DonViNgoai = fg.GetDataDisplay(i, "Ten_DonViNgoai").Trim();
                                cls.sDiaChi = fg.GetDataDisplay(i, "DiaChi").Trim();
                                cls.sGhiChu = fg.GetDataDisplay(i, "GhiChu").Trim();
                                cls.Update();
                            }
                            else
                            {
                                cls.sTen_DonViNgoai = fg.GetDataDisplay(i, "Ten_DonViNgoai").Trim();
                                cls.sDiaChi = fg.GetDataDisplay(i, "DiaChi").Trim();
                                cls.sGhiChu = fg.GetDataDisplay(i, "GhiChu").Trim();
                                cls.Insert();
                            }
                        }
                    }
                }
                oConn.CommitTransaction();
            }
            catch (Exception ex)
            {
                oConn.RollbackTransaction("Save");
                MessageBox.Show("Lưu định mức thất bại \n" + ex.Message);
            }
            finally
            {
                oConn.CloseConnection(false);
            }
            MessageBox.Show("Lưu thành công!!!");
            Load_fg();
            LockEdit(true);
            fg.Tag = 1;
            fg.EndUpdate();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row > -1)
            {
                DialogResult rs = MessageBox.Show("Xác nhận xóa đơn vị " + fg.GetDataDisplay(fg.Row, "Ten_DonViNgoai"), "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rs == DialogResult.Yes)
                {
                    var cls = new clsDM_Append();
                    cls.DM_DonViNgoai_Delete_Append(fg.GetIntValue(fg.Row, "ID_DonViNgoai"));
                }
            }

            Load_fg();
        }
    }
}
