using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.QuanLyKho.QuyetDinhDieuChuyen
{
    public partial class frmThueMuon_QuyetDinhDieuChuyen : Form
    {
        public List<LuaChon_TaiSanThueMuon> lstTaiSan = new List<LuaChon_TaiSanThueMuon>();
        public string machinhanh;
        public int idDonViNgoai;
        public int LoaiDieuChuyen;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public frmThueMuon_QuyetDinhDieuChuyen()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtSoMay);

            fg.Cols.Frozen = fg.Cols["Chon"].Index + 1;
        }

        private void frmThueMuon_QuyetDinhDieuChuyen_Load(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void Load_fg() {
            if (LoaiDieuChuyen == 39) // xuất trả máy thuê, nguồn gốc thuê ngoài
            {
                clsKho_QuyetDinhDieuChuyen quyetdinh = new clsKho_QuyetDinhDieuChuyen();
                DataTable dt = quyetdinh.DanhSachTaiSan_ThueNgoai(machinhanh, idDonViNgoai);
                fg.SetDataSource(dt, true);
            }
            if (LoaiDieuChuyen == 313) // xuất trả máy mượn, nguồn gốc mượn ngoài
            {
                clsKho_QuyetDinhDieuChuyen quyetdinh = new clsKho_QuyetDinhDieuChuyen();
                DataTable dt = quyetdinh.DanhSachTaiSan_MuonNgoai(machinhanh, idDonViNgoai);
                fg.SetDataSource(dt, true);
            }
        
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_fg();
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    var chon = new LuaChon_TaiSanThueMuon();
                    chon.ID = 0;
                    chon.ID_Kho = 0;
                    chon.ID_ChungLoaiTS = fg.GetIntValue(i, "ID_ChungLoaiTS");
                    chon.TenChungLoai = fg.GetDataDisplay(i, "TenTaiSan");
                    chon.KyHieu = fg.GetDataDisplay(i, "KyHieu");
                    chon.SoLuong = 1;
                    chon.idTaiSan = fg.GetIntValue(i, "ID_TaiSan");
                    chon.SoMay = fg.GetDataDisplay(i, "SoMay");
                    chon.SoTheTaiSan = fg.GetDataDisplay(i, "SoThe_TaiSan");
                    chon.DonViTinh = fg.GetDataDisplay(i, "DonViTinh");
                    chon.TenHangSX = fg.GetDataDisplay(i, "TenHangSX");
                    lstTaiSan.Add(chon);
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
    public class LuaChon_TaiSanThueMuon
    {
        public int ID { get; set; }
        public int ID_Kho { get; set; }
        public int ID_ChungLoaiTS { get; set; }
        public string TenChungLoai { get; set; }
        public string KyHieu { get; set; }
        public string DonViTinh { get; set; }
        public double SoLuong { get; set; }
        public int ID_NhomTaiSan { get; set; }
        public string TenNhomTS { get; set; }
        public string TenHangSX { get; set; }
        public int idTaiSan { get; set; }
        public string SoMay { get; set; }
        public string GhiChu { get; set; }
        public string SoTheTaiSan { get; set; }
    }
}
