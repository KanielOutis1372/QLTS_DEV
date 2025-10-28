using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.DanhSachTaiSan;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    
    public partial class frmThemNhieuTSVaoCLTS : Form
    {
        public List<int> lstTaiSan = new List<int>();
        public frmThemNhieuTSVaoCLTS()
        {
            InitializeComponent();
        }

        private void frmThemNhieuTSVaoCLTS_Load(object sender, EventArgs e)
        {
            var cls = new clsDM_ChungLoaiTS();
            DataTable dt = cls.GetAll_WNhomTaiSan();
            cbbChungLoai.Properties.DataSource = dt;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cbbChungLoai.Text))
            {
                var cls = new clsTaiSan();
                foreach (var item in lstTaiSan)
                {
                    cls.Update_ChungLoai_MaTS(item, Convert.ToInt32(cbbChungLoai.EditValue));
                }
                new Alert().ShowSuccess("Cập nhật thành công");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Hãy chọn chủng loại tài sản trước!");
            }
        }

        

        
    }

    public class tempIdtaisan
    {
        public int idTaiSan { get; set; }
        public string somay { get; set; }
    }
}
