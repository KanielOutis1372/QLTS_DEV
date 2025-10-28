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

namespace TNG_TaiSan.DonHang.HanMuc
{
    public partial class frmHanMucMuaTheoKeHoachNam : Form
    {
        public frmHanMucMuaTheoKeHoachNam()
        {
            InitializeComponent();
             
            fgHanMuc.AutoSizeRow(1); 

            fgHanMuc.Merge(0,1,"STT","STT","STT");
            fgHanMuc.Merge(0, 1, "TenNhomTS", "TenNhomTS", "Nhóm tài sản");

            fgHanMuc.Merge(0, 0, "DonGiaKeHoach", "TongTienKeHoach", "Kế hoạch");  
            fgHanMuc[1, "DonGiaKeHoach"] = "Đơn giá";
            fgHanMuc[1, "SoLuongKeHoach"] = "Số lượng";
            fgHanMuc[1, "TongTienKeHoach"] = "Tổng tiền";

            fgHanMuc.Merge(0, 0, "SoLuongDaTrinh", "TongTienTrinhConLai", "Tờ trình");
            fgHanMuc[1, "SoLuongDaTrinh"] = "Số lượng đã trình";
            fgHanMuc[1, "TongTienDaTrinh"] = "Tổng tiền đã trình";
            fgHanMuc[1, "SoLuongTrinhConLai"] = "Số lượng còn lại";
            fgHanMuc[1, "TongTienTrinhConLai"] = "Tổng tiền còn lại";

            fgHanMuc.Merge(0, 0, "SoLuongDatHang", "TongTienDatHangConLai", "Đơn đặt hàng");
            fgHanMuc[1, "SoLuongDatHang"] = "Số lượng đã đặt";
            fgHanMuc[1, "TongTienDatHang"] = "Tổng tiền đã đặt";
            fgHanMuc[1, "SoLuongDatHangConLai"] = "Số lượng còn lại";
            fgHanMuc[1, "TongTienDatHangConLai"] = "Tổng tiền còn lại";
        }

        private void frmHanMucMuaTheoKeHoachNam_Load(object sender, EventArgs e)
        {
            var dtnow = GlobalModuls.Global.NgayLV();
            cbbNam.Tag = 0;
            cbbNam.Items.Add(dtnow.AddYears(1).Year);
            cbbNam.Items.Add(dtnow.Year);
            for (int i = 1; i < 10; i++)
            {
                cbbNam.Items.Add(dtnow.AddYears(-i).Year);
            }
            cbbNam.Tag = 1;
            cbbNam.SelectedIndex = 1; 
            Load_ccbChiNhanh(); 
        }
        private void Load_ccbChiNhanh()
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            DataTable dt = cls.GetDanhSach_ChiNhanh();
            DataRow newRow = dt.NewRow();
            newRow[0] = "";
            newRow[1] = "Tất cả";
            dt.Rows.InsertAt(newRow, 0);
            cbbChiNhanh.Properties.DataSource = dt;
            cbbChiNhanh.Tag = 0;
            cbbChiNhanh.Tag = 1;
            cbbChiNhanh.EditValue = "";
        }
        private void Load_FG_HanMuc()
        {
            if (cbbNam.Text == "" || cbbChiNhanh.EditValue == null)
            {
                return;
            }
            clsHanMucChiPhiTheoKeHoach hanMuc = new clsHanMucChiPhiTheoKeHoach();
            DataTable dtHanMuc = hanMuc.DanhSach(Convert.ToInt32(cbbNam.Text), cbbChiNhanh.EditValue.ToString());
            fgHanMuc.SetDataSource(dtHanMuc, true);
            Grouping_fg();
        }
        public void Grouping_fg()
        {
            //Cột hiển thị group
            fgHanMuc.Tree.Column = fgHanMuc.Cols["TenNhomTS"].Index;
            fgHanMuc.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fgHanMuc.Tree.Show(1);
            //Cột bị group
            fgHanMuc.Subtotal(AggregateEnum.Clear);
            fgHanMuc.Subtotal(AggregateEnum.Count, 2, fgHanMuc.Cols["TenHangMuc"].Index, fgHanMuc.Cols["TenHangMuc"].Index, 1, "Nhóm: {0}");
            fgHanMuc.AutoSizeRows();
            fgHanMuc.AllowMerging = AllowMergingEnum.Nodes;
        }   
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_FG_HanMuc();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
            Load_FG_HanMuc();
        }

        private void cbbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            Load_FG_HanMuc();
        }
         
         
    }
}
