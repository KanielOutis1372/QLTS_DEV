using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.QuanLyKho.DanhSachTaiSan
{
    public partial class frmSoMayTrongKho_ChiTietChungLoai : Form
    {
        public int idtaisan;
        public frmSoMayTrongKho_ChiTietChungLoai()
        {
            InitializeComponent();
        }

        private void frmSoMayTrongKho_ChiTietChungLoai_Load(object sender, EventArgs e)
        {
            LoadTaiSan();
        }

        private void LoadTaiSan()
        {
            if (idtaisan > 0)
            {
                var cls = new clsTaiSan();
                DataTable dt = cls.GettAll(idtaisan);
                if (dt != null && dt.Rows.Count == 1)
                {
                    txtSoThe.Text = dt.Rows[0]["SoThe_TaiSan"].ToString();
                    lblLoaiTS.Text = dt.Rows[0]["TenLoai"].ToString();
                    lblNhomTS.Text = dt.Rows[0]["TenNhomTS"].ToString();
                    lblKyHieu.Text = dt.Rows[0]["KyHieu"].ToString();
                    lblChungLoai.Text = dt.Rows[0]["TenTaiSan"].ToString();
                    lblCN_Goc.Text = dt.Rows[0]["TenChiNhanh"].ToString();
                    lblCN_TT.Text = dt.Rows[0]["TenChiNhanhSD"].ToString();
                    lblKho.Text = dt.Rows[0]["TenKho"].ToString();
                    lblTinhTrang.Text = dt.Rows[0]["TenTinhTrang"].ToString();
                    lblTrangThai.Text = dt.Rows[0]["TenTrangThai"].ToString();
                    lblNguonGoc.Text = dt.Rows[0]["TenNguonGoc"].ToString();
                    ckSuDung.Checked = Convert.ToBoolean(dt.Rows[0]["TonTai"]);

                    if (dt.Rows[0]["CongSuat"] != DBNull.Value)
                    {
                        lblCongSuat.Text = Convert.ToDouble(dt.Rows[0]["CongSuat"]).ToString();
                    }
                    if (dt.Rows[0]["KhoiLuong"] != DBNull.Value)
                    {
                        lblKhoiLuong.Text = Convert.ToDouble(dt.Rows[0]["KhoiLuong"]).ToString();
                    }
                    if (dt.Rows[0]["KichThuoc"] != DBNull.Value)
                    {
                        lblKichThuoc.Text = dt.Rows[0]["KichThuoc"].ToString();
                    }

                    //if (dt.Rows[0]["ID_NhaCC"] != DBNull.Value)
                    //{
                    //    lblNhaCC.Text= dt.Rows[0]["ID_NhaCC"].ToString();
                    //}
                    if (dt.Rows[0]["SoMay"] != DBNull.Value)
                    {
                        lblSoMay.Text = dt.Rows[0]["SoMay"].ToString();
                    }
                    if (dt.Rows[0]["NamSanXuat"] != DBNull.Value)
                    {
                        lblNamSX.Text =  dt.Rows[0]["NamSanXuat"].ToString();
                    }
                    
                    if (dt.Rows[0]["HanBaoHanh"] != DBNull.Value)
                    {
                        lblHanBH.Text = dt.Rows[0]["HanBaoHanh"].ToString();
                    }
                    
                    if (dt.Rows[0]["NienHanSuDung"] != DBNull.Value)
                    {
                        lblNienHan.Text = dt.Rows[0]["NienHanSuDung"].ToString();
                    }
                    

                }

            }
        }
    }
}
