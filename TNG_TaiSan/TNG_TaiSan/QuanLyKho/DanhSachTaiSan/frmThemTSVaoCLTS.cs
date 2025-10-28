using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.DanhSachTaiSan;

namespace TNG_TaiSan.DanhSachTaiSan
{
    public partial class frmThemTSVaoCLTS : HeThong.FormBaseTNG
    {
        public List<tempIdtaisan> lstTaiSan = new List<tempIdtaisan>();
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmThemTSVaoCLTS()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtSoMay);
            //btnCapNhat.KiemTraChucNang(360);
            //btnCapNhat_NhieuTS.KiemTraChucNang(360);
        }

        private void frmThemTSVaoCLTS_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.ChiNhanhDuocPhanQuyen(GlobalModuls.Global.glbUName);
            DataRow dRow = dt.NewRow();
            dRow[0] = "";
            dRow[1] = "Tất cả";
            dt.Rows.InsertAt(dRow, 0);
            cbbCNQuanLy.Properties.DataSource = dt;
            cbbCNQuanLy.Tag = 0;
            cbbCNQuanLy.Tag = 1;
            cbbCNQuanLy.EditValue = "";
        }

        private void cbbCNQuanLy_EditValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (fg.Row < 0)
            {
                new Alert().ShowWarning("Mởi chọn dòng muốn cập nhật");
                return;
            }
            var frm = new frmThemTSVaoCLTS_ChiTiet(fg.GetIntValue(fg.Row, "ID_TaiSan"));
            if (frm.ShowDialog() == DialogResult.OK)
            {
                string sAlert = ("Đã cập nhật thông tin tài sản: ") + fg.GetDataDisplay(fg.Row, "SoThe_TaiSan").ToString() + (" thành công.");
                new Alert().ShowSuccess(sAlert);
                LoadData();
            }
            else
            {
                new Alert().ShowWarning("Đã hủy cập nhật.");
            }
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {

            if (btnCapNhat.Enabled == true)
            {
                if (fg.Row > 0)
                {
                    var frm = new frmThemTSVaoCLTS_ChiTiet(fg.GetIntValue(fg.Row, "ID_TaiSan"));
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        new Alert().ShowSuccess("Đã cập nhật thông tin thành công.");
                        //LoadData();
                    }
                    else
                    {
                        new Alert().ShowWarning("Đã hủy cập nhật.");
                    }
                }
            }
        }

        private void LoadData()
        {
            Functions.Fg_ClearAll(fg);
            var cls = new clsTaiSan();
            DataTable dt = cls.TaiSanThieuChungLoai(cbbCNQuanLy.EditValue.ToString(), GlobalModuls.Global.glbUName);
            fg.SetDataSource(dt);
            fg.AddSummaryRowAuto();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnCapNhat_NhieuTS_Click(object sender, EventArgs e)
        {
            List<int> listID = new List<int>();

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    listID.Add(fg.GetIntValue(i, "ID_TaiSan"));
                }
            }
            if (listID.Count <= 0)
            {
                MessageBox.Show("Hãy chọn tài sản muốn cập nhật!!!");
                return;
            }
            var frm = new frmThemNhieuTSVaoCLTS();
            frm.lstTaiSan = listID;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
