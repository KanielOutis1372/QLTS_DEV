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

namespace TNG_TaiSan.BangCanDoi.MaHang
{
    public partial class frmChonNhomTaiSan : Form
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        public List<ListChon> lstNhomMayCNSelected = new List<ListChon>();
        public frmChonNhomTaiSan()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg);
            m_oFilter.AddFilterControl(txtTenNhomTaiSan);
        }

        private void frmChonThietBi_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        #region XỬ LÝ HIỂN THỊ 
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg.Tree.Column = fg.Cols["TenNhomTS"].Index;
            fg.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg.Tree.Show(1);
            //Cột bị group
            fg.Subtotal(AggregateEnum.Clear);
            fg.Subtotal(AggregateEnum.Count, 1, fg.Cols["TenLoai"].Index, fg.Cols["TenLoai"].Index, 1, "Nhóm: {0}");
            fg.AutoSizeRows();
            fg.AllowMerging = AllowMergingEnum.Nodes;
        }
        #endregion XỬ LÝ HIỂN THỊ

        #region DISPLAY DATA
        private void LoadDanhSach()
        {
            var dt = new clsDM_NhomTaiSan().DanhSachTheoLoaiTS(0);
            fg.SetDataSource(dt, true);
            fg.AutoSizeRows();
            //Grouping_fg();
            fg.FlexGrid_AddGroup("TenNhomTS", "TenLoai", "Nhóm: {0}", 2);

            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                foreach (var item in lstNhomMayCNSelected)
                {
                    if (fg.GetIntValue(i, "ID_NhomTaiSan") == item.iID_NhomTaiSan)
                    {
                        fg[i, "Chon"] = true;
                        break;
                    }
                }
            }
        }
        #endregion DISPLAY DATA
       
        #region BUTTONS

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            xuLyChonTS();
            this.Close();
        }

        #endregion BUTTONS

        #region EVENT
        private void xuLyChonTS()
        {
            for (int i = fg.Rows.Fixed; i < fg.Rows.Count; i++)
            {
                if (fg.GetBoolValue(i, "Chon") == true)
                {
                    int iID_NhomTaiSan = fg.GetIntValue(i, "ID_NhomTaiSan");
                    bool exists = lstNhomMayCNSelected.Any(item => item.iID_NhomTaiSan == iID_NhomTaiSan);
                    if (exists == false)
                    {
                        string tenNhomMay = fg.GetDataDisplay(i, "TenNhomTS");
                        string dvt = fg.GetDataDisplay(i, "DonViTinh");
                        int soLuong = 1;
                        string mucDich = "";
                        lstNhomMayCNSelected.Add(new ListChon(iID_NhomTaiSan, tenNhomMay, dvt, soLuong, mucDich));
                    }
                }
            }
        }

        private void fg_Click(object sender, EventArgs e)
        {
            int iRow = fg.Row;
            int iCol = fg.Col;
            if (iRow > 0 && iCol > 0 && !fg.GetBoolValue(iRow, "Chon"))
            {
                int iID_NhomTaiSan = fg.GetIntValue(iRow, "ID_NhomTaiSan");
                lstNhomMayCNSelected.RemoveAll(item => item.iID_NhomTaiSan == iID_NhomTaiSan);
            }
        }
        #endregion EVENT
    }

    public class ListChon
    {
        public int iID_NhomTaiSan { get; set; }
        public string sTenNhomTaiSan { get; set; }
        public string sDVT { get; set; }
        public int iSoLuongSD { get; set; }
        public string sMucDich { get; set; }
       
        public ListChon() { }

        public ListChon(int _iID_NhomTaiSan, string _sTenNhomTaiSan, string _dvt, int _soLuongSD, string _mucDich) {
            this.iID_NhomTaiSan = _iID_NhomTaiSan;
            this.sTenNhomTaiSan = _sTenNhomTaiSan;
            this.sDVT = _dvt;
            this.iSoLuongSD = _soLuongSD;
            this.sMucDich = _mucDich;
        }
    }
}
