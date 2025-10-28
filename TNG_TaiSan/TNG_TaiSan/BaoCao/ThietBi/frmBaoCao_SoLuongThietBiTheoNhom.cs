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
using C1.Win.C1FlexGrid;

namespace TNG_TaiSan.BaoCao.ThietBi
{
    public partial class frmBaoCao_SoLuongThietBiTheoNhom : Form
    {
        public string maChiNhanh = "";
        public string DanhDau;
        public int idLoaiTS, tunam, dennam, idNhomTS;
        public frmBaoCao_SoLuongThietBiTheoNhom()
        {
            InitializeComponent();
            fg_QLy.AutoSizeRow(0);
        }

        private void frmBaoCao_SoLuongThietBiTheoNhom_Load(object sender, EventArgs e)
        {
            clsHeThong_Append cls = new clsHeThong_Append();
            var chiNhanhXem = cls.Select_WMaChiNhanh(maChiNhanh);
            if (DanhDau == "QuanLy")
            {
                this.Text += "Số lượng thiết bị chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " - Tổng số lượng quản lý";
            }
            if (DanhDau == "Xuat")
            {
                this.Text += "Số lượng thiết bị chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " - Xuất";
            }
            if (DanhDau == "Nhap")
            {
                this.Text += "Số lượng thiết bị chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " - Nhập";
            }
            if (DanhDau == "ThucTe")
            {
                this.Text += "Số lượng thiết bị chi nhánh: " + chiNhanhXem.Rows[0]["TenChiNhanh"].ToString() + " - Tổng số lượng thực tế";
            }
            Load_DuLieu();
        }

        private void Load_DuLieu()
        {
            clsBaoCaoThietBi cls = new clsBaoCaoThietBi();
            DataTable dt = new DataTable();
            fg_QLy.Visible = false;
            tab_Xuat.Visible = false;
            tab_Nhap.Visible = false;
            if (DanhDau == "QuanLy" || DanhDau == "ThucTe")
            {
                fg_QLy.Visible = true;
                if (DanhDau == "QuanLy")
                {
                    dt = cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "QuanLy");
                }
                if (DanhDau == "ThucTe")
                {
                    dt = cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "ThucTe");
                }
                fg_QLy.SetDataSource(dt, true);
                fg_QLy.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                for (int i = fg_QLy.Rows.Fixed; i < fg_QLy.Rows.Count; i++)
                {
                    var sonam = fg_QLy.GetIntValue(i, "SoNamSD");
                    if (sonam >= 11)
                    {
                        CellStyle cs3 = fg_QLy.Styles.Add("Duyet2");
                        cs3.BackColor = Color.Red;
                        fg_QLy.SetCellStyle(i, fg_QLy.Cols["SoNamSD"].Index, cs3);
                    }
                }
            }
            if (DanhDau == "Xuat")
            {
                tab_Xuat.Visible = true;
                fg_ChoMuonNB.SetDataSource(cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "XuatChoMuonNoiBo"));
                fg_ChoMuonNB.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                fg_ChoMuonNgoai.SetDataSource(cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "XuatChoMuonNgoai"));
                fg_ChoMuonNgoai.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                for (int i = fg_ChoMuonNB.Rows.Fixed; i < fg_ChoMuonNB.Rows.Count; i++)
                {
                    var sonam = fg_ChoMuonNB.GetIntValue(i, "SoNamSD");
                    if (sonam >= 11)
                    {
                        CellStyle cs3 = fg_ChoMuonNB.Styles.Add("Duyet2");
                        cs3.BackColor = Color.Red;
                        fg_ChoMuonNB.SetCellStyle(i, fg_ChoMuonNB.Cols["SoNamSD"].Index, cs3);
                    }
                }
                for (int i = fg_ChoMuonNgoai.Rows.Fixed; i < fg_ChoMuonNgoai.Rows.Count; i++)
                {
                    var sonam = fg_ChoMuonNgoai.GetIntValue(i, "SoNamSD");
                    if (sonam >= 11)
                    {
                        CellStyle cs3 = fg_ChoMuonNgoai.Styles.Add("Duyet2");
                        cs3.BackColor = Color.Red;
                        fg_ChoMuonNgoai.SetCellStyle(i, fg_ChoMuonNgoai.Cols["SoNamSD"].Index, cs3);
                    }
                }
            }
            if (DanhDau == "Nhap")
            {
                tab_Nhap.Visible = true;
                fg_MuonNB.SetDataSource(cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "MuonNoiBo"));
                fg_MuonNB.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                fg_MuonNgoai.SetDataSource(cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "MuonNgoai"));
                fg_MuonNgoai.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                fg_Thue.SetDataSource(cls.BaoCao_SoLuongThietBi_ChiTiet_TheoChiNhanh_v3(maChiNhanh, idLoaiTS, idNhomTS, "ThueNgoai"));
                fg_Thue.FlexGrid_AddGrandAndSubTotalRow("SoThe_TaiSan", "TenNhomTS");
                for (int i = fg_MuonNB.Rows.Fixed; i < fg_MuonNB.Rows.Count; i++)
                {
                    var sonam = fg_MuonNB.GetIntValue(i, "SoNamSD");
                    if (sonam >= 11)
                    {
                        CellStyle cs3 = fg_MuonNB.Styles.Add("Duyet2");
                        cs3.BackColor = Color.Red;
                        fg_MuonNB.SetCellStyle(i, fg_MuonNB.Cols["SoNamSD"].Index, cs3);
                    }
                }
            }
        }

        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_DuLieu();
        }

        private void cbbChiNhanh_EditValueChanged(object sender, EventArgs e)
        {
           
        }
    }
}
