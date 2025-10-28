using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using C1.Win.C1FlexGrid;
using System.IO;

namespace TNG_TaiSan.DanhMuc
{
    public partial class frmDM_ChiNhanh : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmDM_ChiNhanh()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtChiNhanh);
            fg.AutoSizeRow(0);

            btnCapNhat.KiemTraChucNang(336);
            btnLuu.KiemTraChucNang(336);
            btnHuy.KiemTraChucNang(336);
            btnXoa.KiemTraChucNang(337);
        }

        private void frmDM_ChiNhanh_Load(object sender, EventArgs e)
        {
            Load_DanhSach();
            LockEdit(true);
        }

        #region Danh sách dữ liệu
        private void LockEdit(bool block)
        {
            fg.AllowEditing = !block;
            btnLuu.Visible = btnHuy.Visible = !block;
            btnCapNhat.Visible = btnXoa.Visible = block;
            if (!block) fg.DoubleClick += fg_DoubleClick;
            else fg.DoubleClick -= fg_DoubleClick;
        }

        private void Load_DanhSach()
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            DataTable dtRaw = cls.DanhSach();

            // Tạo DataTable mới với cột Logo là kiểu Image
            DataTable dt = new DataTable();
            dt.Columns.Add("MaChiNhanh", typeof(string)); // thêm các cột cần hiển thị
            dt.Columns.Add("TenChiNhanh", typeof(string));
            dt.Columns.Add("TienTo", typeof(string));
            dt.Columns.Add("TenDayDu", typeof(string));
            dt.Columns.Add("DiaChi", typeof(string));
            dt.Columns.Add("STT_HT", typeof(int));
            dt.Columns.Add("Logo", typeof(Image)); // dùng chính cột "Logo" để hiển thị ảnh

            foreach (DataRow row in dtRaw.Rows)
            {
                DataRow newRow = dt.NewRow();
                newRow["MaChiNhanh"] = row["MaChiNhanh"];
                newRow["TenChiNhanh"] = row["TenChiNhanh"];
                newRow["TienTo"] = row["TienTo"];
                newRow["TenDayDu"] = row["TenDayDu"];
                newRow["DiaChi"] = row["DiaChi"];
                newRow["STT_HT"] = row["STT_HT"];
                if (row["Logo"] != DBNull.Value)
                {
                    byte[] bytes = (byte[])row["Logo"];
                    if (bytes.Length > 0)
                    {
                        try
                        {
                            using (MemoryStream ms = new MemoryStream(bytes))
                            {
                                Image img = Image.FromStream(ms);
                                newRow["Logo"] = ResizeImage(img, 100); // resize nếu muốn
                            }
                        }
                        catch
                        {
                            newRow["Logo"] = null;
                        }
                    }
                }

                dt.Rows.Add(newRow);
            }

            // Gán vào FlexGrid
            fg.SetDataSource(dt, true);

            // Cấu hình hiển thị ảnh
            if (fg.Cols.Contains("Logo"))
            {
                fg.Cols["Logo"].DataType = typeof(Image);
                fg.Cols["Logo"].ImageAlign = ImageAlignEnum.CenterCenter;
            }

            fg.Rows.DefaultSize = 40;
            fg.Styles.Normal.WordWrap = true;
            fg.AutoSizeRows();
            fg.AutoSizeCols();
        }
        #endregion

        #region button
        private void btnLoađL_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            LockEdit(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "IsEdit") == true)
                {
                    string MaChiNhanh = fg.GetDataDisplay(i, "MaChiNhanh");
                    string TenChiNhanh = fg.GetDataDisplay(i, "TenChiNhanh");
                    string TenDayDu = fg.GetDataDisplay(i, "TenDayDu");
                    string DiaChi = fg.GetDataDisplay(i, "DiaChi");
                    string TienTo = fg.GetDataDisplay(i, "TienTo");
                    int STT = fg.GetIntValue(i, "STT_HT");
                    if (MaChiNhanh == "" || MaChiNhanh == null)
                    {
                        MessageBox.Show("Thiếu thông tin: Mã chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (TenChiNhanh == "")
                    {
                        MessageBox.Show("Thiếu thông tin: Tên chi nhánh", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (STT == 0)
                    {
                        MessageBox.Show("Thiếu thông tin: STT hiển thị", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Lấy ảnh từ cell "Logo"
                    Image img = fg.GetCellImage(i, fg.Cols["Logo"].Index);
                    byte[] logoBytes = null;

                    if (img != null)
                    {
                        logoBytes = ImageToByteArray(img);
                    }

                    cls.ThemSua(MaChiNhanh, TenChiNhanh, TenDayDu, DiaChi, STT, TienTo, logoBytes);
                }
                //else
                //{
                //    new Alert().ShowWarning("Không có thông tin thay đổi");
                //    Load_DanhSach();
                //    LockEdit(true);
                //    return;
                //}
            }
            Load_DanhSach();
            new Alert().ShowSuccess("Cập nhật thành công!!!");
            LockEdit(true);
        }

        private byte[] ImageToByteArray(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }


        private void btnHuy_Click(object sender, EventArgs e)
        {
            Load_DanhSach();
            LockEdit(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                new Alert().ShowWarning("Mời chọn dòng muốn xóa");
                return;
            }
            clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
            string MaChiNhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
            cls.Xoa(MaChiNhanh);
            new Alert().ShowWarning("Xóa thành công !!!!");
            Load_DanhSach();
        }
        #endregion

        #region sự kiện
        private void fg_KeyUp(object sender, KeyEventArgs e)
        {
            if (btnCapNhat.Visible == false)
            {
                if (e.KeyCode == Keys.Insert)
                {
                    fg.Rows.Insert(fg.Rows.Count);
                }
            }
        }

        private void fg_AfterEdit(object sender, C1.Win.C1FlexGrid.RowColEventArgs e)
        {
            fg[e.Row, "IsEdit"] = true;
            //check mã chi nhánh đã có chưa, đã có thì k cho điền 
            if (fg.Cols[fg.Col].Name == "MaChiNhanh" && fg.GetDataDisplay(e.Row, "MaChiNhanh") == "")
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("MaChiNhanh", typeof(string));
                clsDM_ChiNhanh_Append cls = new clsDM_ChiNhanh_Append();
                DataTable dtCN = cls.DanhSach();
                foreach (DataRow dr in dtCN.Rows)
                {
                    if (dr["MaChiNhanh"].ToString() == fg.GetDataDisplay(fg.Row, "MaChiNhanh"))
                    {
                        DataRow newRow = dt.NewRow();
                        newRow["MaChiNhanh"] = dr["MaChiNhanh"].ToString();
                        dt.Rows.Add(newRow);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Mã chi nhánh đã có, mời điền mã chi nhánh khác!!!");
                    fg.SetData(fg.Row, "MaChiNhanh", "");
                }
            }

        }

        private void fg_MouseClick(object sender, MouseEventArgs e)
        {
            if (fg.Row < 0)
            {
                return;
            }
            // k dc phép sửa mã chi nhánh
            if (btnCapNhat.Visible == false)
            {
                if (fg.GetDataDisplay(fg.Row, "MaChiNhanh") != "" && fg.GetDataDisplay(fg.Row, "STT") != "")
                {
                    fg.Cols["MaChiNhanh"].AllowEditing = false;
                }
                else
                {
                    fg.Cols["MaChiNhanh"].AllowEditing = true;
                }
            }
        }
        #endregion

        Image ResizeImage(Image img, int fixedHeight)
        {
            double ratio = (double)fixedHeight / img.Height;
            int newWidth = (int)(img.Width * ratio);
            Bitmap resized = new Bitmap(img, new Size(newWidth, fixedHeight));
            return resized;
        }
       
        private void fg_DoubleClick(object sender, EventArgs e)
        {
            // Lấy vị trí chuột hiện tại trong FlexGrid
            Point pt = fg.PointToClient(Cursor.Position);
            HitTestInfo hit = fg.HitTest(pt.X, pt.Y);

            // Kiểm tra đúng ô đang double click và đúng cột Logo
            if (hit.Row > 0 && hit.Column == fg.Cols["Logo"].Index)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = ofd.FileName;
                    Image originalImage = Image.FromFile(imagePath);
                    Image resizedImage = ResizeImage(originalImage, 100); // Resize theo chiều cao 100

                    // Gán ảnh vào cell
                    fg.SetCellImage(hit.Row, hit.Column, resizedImage);

                    // Cập nhật kích thước phù hợp
                    fg.Rows[hit.Row].Height = 100;
                    fg.Cols[hit.Column].Width = resizedImage.Width;

                    // Đánh dấu là đã chỉnh sửa nếu có cột IsEdit
                    if (fg.Cols.Contains("IsEdit"))
                    {
                        fg[hit.Row, "IsEdit"] = true;
                    }
                }
            }
        }
    }
}
