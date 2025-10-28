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
    public partial class frmDanhMucChucNang_ChiTiet : HeThong.FormBaseTNG
    {
        public int iIDChucNang, iIDCapCha, levelCha = 0;
        public bool them4cn = false;
        DataTable dtAll = new DataTable();
        public frmDanhMucChucNang_ChiTiet()
        {
            InitializeComponent();
        }

        private void frmDanhMucChucNang_ChiTiet_Load(object sender, EventArgs e)
        {

            cbxXem.Visible = cbxThemMoi.Visible = cbxCapNhat.Visible = cbxXoa.Visible = them4cn;
            txtIDChucNang.Enabled = false;
            clsPQ_ChucNang cls = new clsPQ_ChucNang();
            dtAll = cls.GetAll();

            cbbLevel.SelectedIndex = 0;
            cbbCNLv1.Tag = "0";
            DataView dv1 = dtAll.DefaultView;
            dv1.RowFilter = string.Format("Level = 1");
            cbbCNLv1.DataSource = dv1.ToTable(); // setting the datasource property of combobox
            cbbCNLv1.DisplayMember = "TenChucNang"; // Display Member which will display on screen
            cbbCNLv1.ValueMember = "ID"; //ID Member using which you will get the selected Item ID
            cbbCNLv1.SelectedIndex = 0;

            LoaddataCbbBP();
            #region // Sửa thông tin chức năng
            if (iIDChucNang != 0)
            {
                DataRow[] dr = dtAll.Select("ID = " + iIDChucNang.ToString());
                DataRow row = dr[0];
                txtIDChucNang.Text = iIDChucNang.ToString();
                txtTenChucNang.Text = row["TenChucNang"].ToString();
                txtMoTa.Text = row["MoTa"].ToString();
                cbbLevel.SelectedItem = Convert.ToInt32(row["Level"]);
                if (Convert.ToInt32(row["Level"]) == 1)
                {
                    cbbLevel.SelectedItem = "1";
                    cbbCNLv1.SelectedValue = Convert.ToInt32(row["idCapCha"]);
                }
                if (Convert.ToInt32(row["Level"]) == 2)
                {
                    cbbLevel.SelectedItem = "2";
                    cbbCNLv1.SelectedValue = Convert.ToInt32(row["idCapCha"]);
                }
                if (Convert.ToInt32(row["Level"]) == 3)
                {
                    cbbLevel.SelectedItem = "3";

                    DataRow[] dr2 = dtAll.Select("ID = " + Convert.ToInt32(row["idCapCha"]));
                    DataRow row2 = dr2[0];

                    DataRow[] dr3 = dtAll.Select("ID = " + Convert.ToInt32(row2["idCapCha"]));
                    DataRow row3 = dr3[0];
                    cbbCNLv1.SelectedValue = Convert.ToInt32(row3["ID"]);
                    LoaddataCbbBP();
                    cbbCNLv2.SelectedValue = Convert.ToInt32(row2["ID"]);
                }
                cbbCNLv1.Tag = "1";
            }
            #endregion

            #region //Thêm chức năng mới
            else
            {
                cbbLevel.SelectedIndex = levelCha;
                if (cbbLevel.SelectedIndex == 0)
                {

                }
                if (cbbLevel.SelectedIndex == 1)
                {
                    cbbCNLv1.SelectedValue = iIDCapCha;
                }
                if (cbbLevel.SelectedIndex == 2)
                {

                    DataRow[] dr2 = dtAll.Select("ID = " + iIDCapCha);
                    DataRow row2 = dr2[0];
                    DataRow[] dr3 = dtAll.Select("ID = " + Convert.ToInt32(row2["idCapCha"]));
                    DataRow row3 = dr3[0];
                    cbbCNLv1.SelectedValue = row3["ID"];
                    LoaddataCbbBP();
                    cbbCNLv2.SelectedValue = row2["ID"];
                }
                cbbCNLv1.Tag = "1";
            }
            #endregion
        }
        private void LoaddataCbbBP()
        {
            DataView dv = dtAll.DefaultView;
            dv.RowFilter = string.Format("idCapCha = " + cbbCNLv1.SelectedValue.ToString());
            cbbCNLv2.DataSource = dv.ToTable(); // setting the datasource property of combobox
            cbbCNLv2.DisplayMember = "TenChucNang"; // Display Member which will display on screen
            cbbCNLv2.ValueMember = "ID"; //ID Member using which you will get the selected Item ID
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsPQ_ChucNang cls = new clsPQ_ChucNang();
            if (!them4cn)
            {
                if (string.IsNullOrWhiteSpace(txtTenChucNang.Text) || string.IsNullOrWhiteSpace(cbbLevel.Text))
                {
                    MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(cbbCNLv1.Text) && cbbLevel.SelectedIndex == 1)
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                        return;
                    }
                    if (cbbLevel.SelectedIndex == 2 && ((string.IsNullOrWhiteSpace(cbbCNLv1.Text)) || (string.IsNullOrWhiteSpace(cbbCNLv2.Text))))
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                        return;
                    }
                }
            }

            if (iIDChucNang == 0)
            {
                int iLevel = Convert.ToInt32(cbbLevel.SelectedItem);
                if (cbbLevel.SelectedIndex == 0)
                {
                    int iIdCapCha = 0;
                    string sTenChucNang = txtTenChucNang.Text;
                    string sMoTa = txtMoTa.Text;
                    cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                }
                if (cbbLevel.SelectedIndex == 1)
                {
                    int iIdCapCha = Convert.ToInt32(cbbCNLv1.SelectedValue);
                    string sTenChucNang = txtTenChucNang.Text;
                    string sMoTa = txtMoTa.Text;
                    cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                }
                if (cbbLevel.SelectedIndex == 2)
                {
                    int iIdCapCha = Convert.ToInt32(cbbCNLv2.SelectedValue);
                    if (!them4cn)
                    {
                        string sTenChucNang = txtTenChucNang.Text;
                        string sMoTa = txtMoTa.Text;
                        cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                    }
                    else
                    {
                        if (cbxXem.Checked)
                        {
                            string sTenChucNang = cbxXem.Text;
                            string sMoTa = txtMoTa.Text;
                            cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                        }
                        if (cbxThemMoi.Checked)
                        {
                            string sTenChucNang = cbxThemMoi.Text;
                            string sMoTa = txtMoTa.Text;
                            cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                        }
                        if (cbxCapNhat.Checked)
                        {
                            string sTenChucNang = cbxCapNhat.Text;
                            string sMoTa = txtMoTa.Text;
                            cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                        }
                        if (cbxXoa.Checked)
                        {
                            string sTenChucNang = cbxXoa.Text;
                            string sMoTa = txtMoTa.Text;
                            cls.PQ_ChucNang_Insert(iIdCapCha, sTenChucNang, iLevel, sMoTa);
                        }
                    }
                }
            }
            else
            {
                int iID = Convert.ToInt32(txtIDChucNang.Text);
                string sTenChucNang = txtTenChucNang.Text;
                int iLevel = Convert.ToInt32(cbbLevel.SelectedItem);
                int iIdCapCha = 0;
                if (cbbLevel.SelectedIndex == 0)
                {
                    iIdCapCha = 0;
                }
                if (cbbLevel.SelectedIndex == 1)
                {
                    iIdCapCha = Convert.ToInt32(cbbCNLv1.SelectedValue);
                }
                if (cbbLevel.SelectedIndex == 2)
                {
                    iIdCapCha = Convert.ToInt32(cbbCNLv2.SelectedValue);
                }
                string sMoTa = txtMoTa.Text;
                cls.PQ_ChucNang_Update(iID, iIdCapCha, sTenChucNang, iLevel, sMoTa);
            }
            //if (cls.iErrorCode == 0)
            //{
            //    if (iIDChucNang == 0)
            //    {
            //        //new Alert().ShowSuccess("Đã thêm mới thành công");
            //        this.DialogResult = DialogResult.OK;
            //        this.Close();
            //    }
            //    else
            //    {
            //        //new Alert().ShowSuccess("Đã cập nhật thông tin thành công");
            //        this.DialogResult = DialogResult.OK;
            //        this.Close();
            //    }

            //}
            //else
            //{
            //    MessageBox.Show("Thêm mới thất bại, vui lòng liên hệ quản trị viên", "Thông báo", MessageBoxButtons.OK);
            //}
            new Alert().ShowSuccess("Thêm mới thành công!!!");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            new Alert().ShowWarning("Đã hủy thay đổi thông tin");
            this.Close();
        }
        private void cbbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbLevel.SelectedIndex == 0)
            {
                lblLv1.Text = "Đây là mục chức năng gốc.";
                lblLv2.Visible = cbbCNLv1.Visible = cbbCNLv2.Visible = false;
            }
            if (cbbLevel.SelectedIndex == 1)
            {
                lblLv2.Visible = cbbCNLv2.Visible = false;
                lblLv1.Visible = cbbCNLv1.Visible = true;
                lblLv1.Text = "Chức năng cha";
            }
            if (cbbLevel.SelectedIndex == 2)
            {
                lblLv1.Text = "Chức năng gốc Lv1";
                lblLv1.Visible = lblLv2.Visible = cbbCNLv1.Visible = cbbCNLv2.Visible = true;
            }
            //cbbCNLv1.Tag = "1";
        }
        private void cbbCNLv1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbCNLv1.Tag == "1")
            {
                DataView dvn = dtAll.DefaultView;
                dvn.RowFilter = string.Format("idCapCha = " + cbbCNLv1.SelectedValue.ToString());
                DataTable dtlv2 = dvn.ToTable();
                cbbCNLv2.DataSource = dtlv2; // setting the datasource property of combobox
                cbbCNLv2.DisplayMember = "TenChucNang"; // Display Member which will display on screen
                cbbCNLv2.ValueMember = "ID"; //ID Member using which you will get the selected Item ID
                if (dtlv2.Rows.Count == 0)
                {
                    cbbCNLv2.Text = "";
                }
            }
        }

        private void frmDanhMucChucNang_ChiTiet_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var cls = new clsPQ_ChucNang();
                if (string.IsNullOrWhiteSpace(txtTenChucNang.Text) || string.IsNullOrWhiteSpace(cbbLevel.Text))
                {
                    MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                    return;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(cbbCNLv1.Text) && cbbLevel.SelectedIndex == 1)
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                        return;
                    }
                    if (cbbLevel.SelectedIndex == 2 && ((string.IsNullOrWhiteSpace(cbbCNLv1.Text)) || (string.IsNullOrWhiteSpace(cbbCNLv2.Text))))
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin", "Thông báo", MessageBoxButtons.OK);
                        return;
                    }
                }
                if (iIDChucNang == 0)
                {
                    cls.sTenChucNang = txtTenChucNang.Text;
                    cls.iLevel = Convert.ToInt32(cbbLevel.SelectedItem);
                    if (cbbLevel.SelectedIndex == 0)
                    {
                        cls.iIdCapCha = 0;
                    }
                    if (cbbLevel.SelectedIndex == 1)
                    {
                        cls.iIdCapCha = Convert.ToInt32(cbbCNLv1.SelectedValue);
                    }
                    if (cbbLevel.SelectedIndex == 2)
                    {
                        cls.iIdCapCha = Convert.ToInt32(cbbCNLv2.SelectedValue);
                    }
                    cls.sMoTa = txtMoTa.Text;
                    cls.Insert();
                }
                else
                {
                    cls.iID = Convert.ToInt32(txtIDChucNang.Text);
                    cls.sTenChucNang = txtTenChucNang.Text;
                    cls.iLevel = Convert.ToInt32(cbbLevel.SelectedItem);
                    if (cbbLevel.SelectedIndex == 0)
                    {
                        cls.iIdCapCha = 0;
                    }
                    if (cbbLevel.SelectedIndex == 1)
                    {
                        cls.iIdCapCha = Convert.ToInt32(cbbCNLv1.SelectedValue);
                    }
                    if (cbbLevel.SelectedIndex == 2)
                    {
                        cls.iIdCapCha = Convert.ToInt32(cbbCNLv2.SelectedValue);
                    }
                    cls.sMoTa = txtMoTa.Text;
                    cls.Update();
                }
                if (cls.iErrorCode == 0)
                {
                    if (iIDChucNang == 0)
                    {
                        new Alert().ShowSuccess("Đã thêm mới thành công");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        new Alert().ShowSuccess("Đã cập nhật thông tin thành công");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }

                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại, vui lòng liên hệ quản trị viên", "Thông báo", MessageBoxButtons.OK);
                }
            }
        }

    }
}
