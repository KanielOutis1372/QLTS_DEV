using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.BaoCao;
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao.BaoCao_New
{
    public partial class frmBC_ChiTietTS : Form
    {
        public string maCN;
        public int idLoaiTS;
        public int idDonViNgoai;
        public int typeFrmTS_CT;

        public frmBC_ChiTietTS()
        {
            InitializeComponent();
        }

        private void frmBC_ChiTietTS_Load(object sender, EventArgs e)
        {
            LoadDanhSach(maCN, idLoaiTS, idDonViNgoai, typeFrmTS_CT);
            BaoHanTraThueMuon();
        }

        private void BaoHanTraThueMuon()
        {

            C1.Win.C1FlexGrid.CellStyle redCellStyle = fg_BCTaiSan_ChiTiet.Styles.Add("RedCellStyle");
            redCellStyle.BackColor = System.Drawing.Color.Red;
            redCellStyle.ForeColor = System.Drawing.Color.White;

            C1.Win.C1FlexGrid.CellStyle yellowCellStyle = fg_BCTaiSan_ChiTiet.Styles.Add("YellowCellStyle");
            yellowCellStyle.BackColor = System.Drawing.Color.Yellow;
            yellowCellStyle.ForeColor = System.Drawing.Color.Black;

            DateTime current_date = DateTime.Now;
            for (int row = fg_BCTaiSan_ChiTiet.Rows.Fixed; row < fg_BCTaiSan_ChiTiet.Rows.Count; row++)
            {
                DateTime ngayTrongRow = Convert.ToDateTime(fg_BCTaiSan_ChiTiet[row, 11]);
                
                // Tính khoảng cách ngày
                TimeSpan khoangCach = current_date - ngayTrongRow;

                //Nếu khoảng cách với các mốc thời gian trả hạn: 30, 20, 0 và đổ màu row data theo hạn
            
                if (Math.Abs(khoangCach.Days) <= 20 && Math.Abs(khoangCach.Days) > 0)
                {
                    fg_BCTaiSan_ChiTiet.Rows[row].Style = fg_BCTaiSan_ChiTiet.Styles["YellowCellStyle"];
                }
                if (Math.Abs(khoangCach.Days) == 0)
                {
                    fg_BCTaiSan_ChiTiet.Rows[row].Style = fg_BCTaiSan_ChiTiet.Styles["RedCellStyle"];
                }
            }
        }

        private void LoadDanhSach(string _maCN, int _idLoaiTS, int _idDonViNgoai, int _typeFrmTS_CT)
        {
            clsBaoCao_New cls = new clsBaoCao_New();
            DataTable dt = null;
            if (_typeFrmTS_CT == 1)
            {
                dt = cls.BCThueMuon_Muon_TheoDonViNgoai_ChiTiet(maCN, idLoaiTS, idDonViNgoai);
            }
            else if (_typeFrmTS_CT == 2)
            {
                dt = cls.BCThueMuon_Thue_TheoDonViNgoai_ChiTiet(maCN, idLoaiTS, idDonViNgoai);
            }
            fg_BCTaiSan_ChiTiet.SetDataSource(dt, true);
            Grouping_fg();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_BCTaiSan_ChiTiet.Tree.Column = fg_BCTaiSan_ChiTiet.Cols["TenTaiSan"].Index;
            fg_BCTaiSan_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_BCTaiSan_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_BCTaiSan_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_BCTaiSan_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_BCTaiSan_ChiTiet.Cols["TenNhomTS"].Index, fg_BCTaiSan_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");
            fg_BCTaiSan_ChiTiet.AutoSizeRows();
            fg_BCTaiSan_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
            //cột tổng cộng
            fg_BCTaiSan_ChiTiet.AddSummaryRowAuto();
        }

        
    }
}
