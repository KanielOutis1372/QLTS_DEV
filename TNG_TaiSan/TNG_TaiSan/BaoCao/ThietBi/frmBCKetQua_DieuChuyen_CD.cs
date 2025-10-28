using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBCKetQua_DieuChuyen_CD : Form
    {
        public frmBCKetQua_DieuChuyen_CD()
        {
            InitializeComponent();
        }

        private void frmBCKetQua_DieuChuyen_CD_Load(object sender, EventArgs e)
        {
            fg.Merge(0, 0, "KH_Giam", "ConLai_Giam", "Giảm");
            fg.Merge(0, 0, "KH_Tang", "ConLai_Tang", "Tăng");
            fg.Merge(1, 1, "KH_Giam", "KH_Giam", "Kế hoạch");
            fg.Merge(1, 1, "DaGiam", "DaGiam", "Đã thực hiện");
            fg.Merge(1, 1, "KH_Tang", "KH_Tang", "Kế hoạch");
            fg.Merge(1, 1, "DaTang", "DaTang", "Đã thực hiện");
            fg.Merge(1, 1, "ConLai_Giam", "ConLai_Giam", "Còn lại");
            fg.Merge(1, 1, "ConLai_Tang", "ConLai_Tang", "Còn lại");
            fg.Merge(0, 1, "STT", "STT", "STT");
            fg.Merge(0, 1, "TenChiNhanh", "TenChiNhanh", "Chi nhánh");

            clsLanCanDoi_Append clsCD = new clsLanCanDoi_Append();
            DataTable dtCD = clsCD.LanCanDoi_DanhSach();
            cbbLan.Properties.DataSource = dtCD;
            if (dtCD.Rows.Count > 0)
            {
                cbbLan.EditValue = dtCD.Rows[dtCD.Rows.Count - 1]["ID"];
            }
        }

        private void Load_fg() {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = cls.BaoCao_KQ_DieuChuyen_CanDoi(Convert.ToInt32(cbbLan.EditValue), Convert.ToDateTime(dtpTuNgay.Value), Convert.ToDateTime(dtpDenNgay.Value));
            fg.SetDataSource(dt, true);
            fg.AddSummaryRowAuto();
            fg.FlexGrid_RemoveZero("KH_Giam", "ConLai_Tang");
        }

        private void cbbLan_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
                DataTable dtTuNgay = cls.LanCanDoi_TuNgayDenNgay_Duyet(Convert.ToInt32(cbbLan.EditValue));
                if (dtTuNgay.Rows.Count > 0)
                {
                    dtpTuNgay.Value = Convert.ToDateTime(dtTuNgay.Rows[0]["TuNgay"]);
                    dtpDenNgay.Value = Convert.ToDateTime(dtTuNgay.Rows[0]["DenNgay"]);
                }
                else
                {
                    dtpTuNgay.Value = DateTime.Now;
                    dtpDenNgay.Value = DateTime.Now;
                }
            }
            catch 
            {
                dtpTuNgay.Value = DateTime.Now;
                dtpDenNgay.Value = DateTime.Now;
            }
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void dtpDenNgay_ValueChanged(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void fg_DoubleClick(object sender, EventArgs e)
        {
            if (fg.Cols[fg.Col].Name == "DaGiam")
            {
                frmBCKetQua_DieuChuyen_CDChiTiet frm = new frmBCKetQua_DieuChuyen_CDChiTiet();
                frm.tungay = dtpTuNgay.Value;
                frm.denngay = dtpDenNgay.Value;
                frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
                frm.Show();
            }
            if (fg.Cols[fg.Col].Name == "DaTang")
            {
                frmBCKetQua_DieuChuyen_CDKHTang frm = new frmBCKetQua_DieuChuyen_CDKHTang();
                frm.tungay = dtpTuNgay.Value;
                frm.denngay = dtpDenNgay.Value;
                frm.machinhanh = fg.GetDataDisplay(fg.Row, "MaChiNhanh");
                frm.Show();
            }

        }
    }
}
