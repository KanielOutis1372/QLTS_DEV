using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TNG_TaiSan.PheDuyet
{
    public partial class ucPheDuyet : UserControl
    {
        //Input
        public string tenBangThongTin { set; get; }
        public string idThongTin { set; get; }
        public string maChiNhanh { set; get; }
        public int idKho { set; get; }
        public int idLoaiPhieuXuat { set; get; }
        public int idLoaiPhieuNhap { set; get; }
        public int iID_LoaiToTrinh { set; get; }
        public string sMaChiNhanh_Lap { set; get; }
        //Output 
        public int thuTuDaDuyet = 0;
        public int soLanDuyet = 0;
        public bool isDuyetXong = false;
        public event EventHandler PheDuyet_Duyet_Click;
        public event EventHandler PheDuyet_KhongDuyet_Click;
        public event EventHandler PheDuyet_DuyetXong_Click;
        public event EventHandler PheDuyet_HuyDuyet_Click;
        public event EventHandler PheDuyet_TrinhDuyet_Click;
        public event EventHandler PheDuyet_HuyTrinh_Click;
        public event EventHandler PheDuyet_HuyDuyetXong_Click;
        protected virtual void OnPheDuyet_Duyet_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_Duyet_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_KhongDuyet_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_KhongDuyet_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_DuyetXong_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_DuyetXong_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_HuyDuyet_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_HuyDuyet_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_TrinhDuyet_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_TrinhDuyet_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_HuyTrinh_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_HuyTrinh_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        protected virtual void OnPheDuyet_HuyDuyetXong_Click(EventArgs e)
        {
            EventHandler handler = this.PheDuyet_HuyDuyetXong_Click;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        public ucPheDuyet()
        {
            InitializeComponent();
        }

        private void ucPheDuyet_Load(object sender, EventArgs e)
        {
            //var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            //if (danhSachDuyet.Rows.Count <= 0)
            //{
            //    btnTrinhDuyet.Visible = true;
            //}
            //else
            //{
            //    btnTrinhDuyet.Visible = false;
            //    LoadTrinhDuyet(danhSachDuyet);
            //} 
        }

        public void Reset()
        {
            btnTrinhDuyet.Visible = false;
            btnHuyTrinhDuyet.Visible = false;

            btnPheDuyet1.Visible = false;
            btnPheDuyet2.Visible = false;
            btnPheDuyet3.Visible = false;
            btnPheDuyet4.Visible = false; 

            btnDaDuyet1.Visible = false;
            btnDaDuyet2.Visible = false;
            btnDaDuyet3.Visible = false;
            btnDaDuyet4.Visible = false; 

            thuTuDaDuyet = 0;
            isDuyetXong = false;
            soLanDuyet = 0;
        }

        public void LoadView()
        {
            Reset();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            soLanDuyet = danhSachDuyet.Rows.Count;
            if (tenBangThongTin == "" | idThongTin == "")
            {
                return;
            }
            if (danhSachDuyet.Rows.Count <= 0)
            {
                btnTrinhDuyet.Visible = true;
                btnHuyTrinhDuyet.Visible = false;
            }
            else
            {
                btnTrinhDuyet.Visible = false;
                btnHuyTrinhDuyet.Visible = true;
                LoadTrinhDuyet(danhSachDuyet);
            }
        }
        private void LoadTrinhDuyet(DataTable danhSachDuyet)
        {
            if (danhSachDuyet.Rows.Count >= 1)
            {
                LoadDuyet1(danhSachDuyet);
            }
            if (danhSachDuyet.Rows.Count >= 2)
            {
                LoadDuyet2(danhSachDuyet);
            }
            if (danhSachDuyet.Rows.Count >= 3)
            {
                LoadDuyet3(danhSachDuyet);
            }
            if (danhSachDuyet.Rows.Count >= 4)
            {
                LoadDuyet4(danhSachDuyet);
            }
        }
        private void LoadDuyet1(DataTable danhSachDuyet)
        {
            //TH1. Chờ duyệt
            if (danhSachDuyet.Rows[0]["NhanVienDuyet"].ToString() == "")
            {
                btnHuyTrinhDuyet.Enabled = true;
                btnPheDuyet1.Visible = true;
                btnPheDuyet1.Text = "1. "+  danhSachDuyet.Rows[0]["ChucVu"].ToString(); 
            }
            else
            {
                thuTuDaDuyet = 1;
                btnHuyTrinhDuyet.Enabled = false;

                btnDaDuyet1.Visible = true;
                btnDaDuyet1.Text = "1. " + danhSachDuyet.Rows[0]["ChucVu"].ToString();
                if (soLanDuyet == 1)
                {
                    isDuyetXong = true;
                }
            }
        }
        private void LoadDuyet2(DataTable danhSachDuyet)
        {
            //TH1. Chờ duyệt
            if (danhSachDuyet.Rows[1]["NhanVienDuyet"].ToString() == "")
            {
                btnPheDuyet2.Visible = true;
                btnPheDuyet2.Text = "2. " + danhSachDuyet.Rows[1]["ChucVu"].ToString(); 
            }
            else
            {
                thuTuDaDuyet = 2;
                btnDaDuyet2.Visible = true;
                btnDaDuyet2.Text = "2. " + danhSachDuyet.Rows[1]["ChucVu"].ToString();
                if (soLanDuyet == 2)
                {
                    isDuyetXong = true;
                }
            } 

        }
        private void LoadDuyet3(DataTable danhSachDuyet)
        { 
            if (danhSachDuyet.Rows[2]["NhanVienDuyet"].ToString() == "")
            {
                btnPheDuyet3.Visible = true;
                btnPheDuyet3.Text = "3. " + danhSachDuyet.Rows[2]["ChucVu"].ToString(); 
            }
            else
            {
                thuTuDaDuyet = 3;
                btnDaDuyet3.Visible = true;
                btnDaDuyet3.Text = "3. " + danhSachDuyet.Rows[2]["ChucVu"].ToString();
                if (soLanDuyet == 3)
                {
                    isDuyetXong = true;
                }
            } 
        }
        private void LoadDuyet4(DataTable danhSachDuyet)
        {
            //TH1. Chờ duyệt
            if (danhSachDuyet.Rows[3]["NhanVienDuyet"].ToString() == "")
            {
                btnPheDuyet4.Visible = true;
                btnPheDuyet4.Text = "4. " + danhSachDuyet.Rows[3]["ChucVu"].ToString(); 
            }
            else
            {
                thuTuDaDuyet = 4;
                btnDaDuyet4.Visible = true;
                btnDaDuyet4.Text = "4. " + danhSachDuyet.Rows[3]["ChucVu"].ToString();
                if (soLanDuyet == 4)
                {
                    isDuyetXong = true;
                }
            } 
        }

        #region TRÌNH DUYỆT
        private void btnTrinhDuyet_Click(object sender, EventArgs e)
        {
            //Thực hiện gọi store trình duyệt
            if (MessageBox.Show("Gửi duyệt thông tin") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.TrinhDuyet(this.tenBangThongTin, this.maChiNhanh ?? "", this.idKho, this.idLoaiPhieuXuat, this.idLoaiPhieuNhap ,this.idThongTin, GlobalModuls.Global.glbUName);
                LoadView();
                OnPheDuyet_TrinhDuyet_Click(e);
            }
        }
        private void btnHuyTrinhDuyet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Hủy trình duyệt thông tin") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyTrinhDuyet(this.tenBangThongTin, this.idThongTin);
                LoadView();
                OnPheDuyet_HuyTrinh_Click(e);
            }
        }
        public void HuyTrinh()
        {
            clsPheDuyet pheDuyet = new clsPheDuyet();
            pheDuyet.HuyTrinhDuyet(this.tenBangThongTin, this.idThongTin);
            LoadView();
        }
        #endregion

        #region Thực hiện duyệt
        private void btnPheDuyet1_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[0]["ID"].ToString());
            frm.iID_LoaiToTrinh = iID_LoaiToTrinh;
            frm.sMaChiNhanh_Lap = sMaChiNhanh_Lap;
            if (frm.ShowDialog() == DialogResult.OK)
            { 
                LoadView();
                //Duyệt
                if (frm.eventReturn == 1)
                {
                    thuTuDaDuyet = 1;
                    if (soLanDuyet == 1)
                    {
                        OnPheDuyet_DuyetXong_Click(e);
                    }
                    else
                    {
                        OnPheDuyet_Duyet_Click(e);
                    }
                }
                //Không duyệt
                if (frm.eventReturn == 2)
                {
                    thuTuDaDuyet = 0; 
                    OnPheDuyet_KhongDuyet_Click(e);
                }
            } 
        }

        private void btnPheDuyet2_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[1]["ID"].ToString());
            frm.iID_LoaiToTrinh = iID_LoaiToTrinh;
            frm.sMaChiNhanh_Lap = sMaChiNhanh_Lap;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                if (frm.eventReturn == 1)
                {
                    thuTuDaDuyet = 2;
                    if (soLanDuyet == 2)
                    {
                        OnPheDuyet_DuyetXong_Click(e);
                    }
                    else
                    {
                        OnPheDuyet_Duyet_Click(e);
                    }
                }
                //Không duyệt
                if (frm.eventReturn == 2)
                {
                    thuTuDaDuyet = 0;
                    OnPheDuyet_KhongDuyet_Click(e);
                }
            }  
        }

        private void btnPheDuyet3_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[2]["ID"].ToString());
            frm.iID_LoaiToTrinh = iID_LoaiToTrinh;
            frm.sMaChiNhanh_Lap = sMaChiNhanh_Lap;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                if (frm.eventReturn == 1)
                {
                    thuTuDaDuyet = 3;
                    if (soLanDuyet == 3)
                    {
                        OnPheDuyet_DuyetXong_Click(e);
                    }
                    else
                    {
                        OnPheDuyet_Duyet_Click(e);
                    }
                }
                //Không duyệt
                if (frm.eventReturn == 2)
                {
                    thuTuDaDuyet = 0;
                    OnPheDuyet_KhongDuyet_Click(e);
                }
            }   
        }

        private void btnPheDuyet4_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[3]["ID"].ToString());
            frm.iID_LoaiToTrinh = iID_LoaiToTrinh;
            frm.sMaChiNhanh_Lap = sMaChiNhanh_Lap;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                if (frm.eventReturn == 1)
                {
                    thuTuDaDuyet = 4;
                    if (soLanDuyet == 4)
                    {
                        OnPheDuyet_DuyetXong_Click(e);
                    }
                    else
                    {
                        OnPheDuyet_Duyet_Click(e);
                    }
                }
                //Không duyệt
                if (frm.eventReturn == 2)
                {
                    thuTuDaDuyet = 0;
                    OnPheDuyet_KhongDuyet_Click(e);
                }
            }  
        }
        #endregion

        #region HỦY DUYỆT
        private void btnHuyDuyet1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện hủy duyệt 1") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, 1, GlobalModuls.Global.glbUName);
                LoadView();
                thuTuDaDuyet = 1;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 1)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }
            }

        }

        private void btnHuyDuyet2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện hủy duyệt 2") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, 2, GlobalModuls.Global.glbUName);
                LoadView();
                thuTuDaDuyet = 2;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 2)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }
            }
        }

        private void btnHuyDuyet3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện hủy duyệt 3") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, 3, GlobalModuls.Global.glbUName);
                LoadView();
                thuTuDaDuyet = 3;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 3)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }
            }
        }

        private void btnHuyDuyet4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện hủy duyệt 4") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, 4, GlobalModuls.Global.glbUName);
                LoadView();
                thuTuDaDuyet = 4;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 4)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }
            }
        }
        #endregion

        #region KHÔNG DUYỆT
        private void btnKhongDuyet1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Không duyệt nội dung trình ký?") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                for (int i = 1; i <= soLanDuyet; i++)
                {
                    pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, i, GlobalModuls.Global.glbUName);
                }
                LoadView();
                thuTuDaDuyet = 0;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 1)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }

                pheDuyet.HuyTrinhDuyet(this.tenBangThongTin, this.idThongTin);
                LoadView();
            }

        }

        private void btnKhongDuyet2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Không duyệt nội dung trình ký?") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                for (int i = 1; i <= soLanDuyet; i++)
                {
                    pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, i, GlobalModuls.Global.glbUName);
                }
                LoadView();
                thuTuDaDuyet = 0;
                OnPheDuyet_KhongDuyet_Click(e);
            }
        }

        private void btnKhongDuyet3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Không duyệt nội dung trình ký?") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                for (int i = 1; i <= soLanDuyet; i++)
                {
                    pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, i, GlobalModuls.Global.glbUName);
                }
                LoadView();
                thuTuDaDuyet = 0;
                OnPheDuyet_HuyDuyet_Click(e);
                if (soLanDuyet == 3)
                {
                    OnPheDuyet_HuyDuyetXong_Click(e);
                }
            }
        }

        private void btnKhongDuyet4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Không duyệt nội dung trình ký?") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                for (int i = 1; i <= soLanDuyet; i++)
                {
                    pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, i, GlobalModuls.Global.glbUName);
                }
                thuTuDaDuyet = 0;
                LoadView();
                OnPheDuyet_KhongDuyet_Click(e);
            }
        }
        #endregion

        private void btnDaDuyet1_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[0]["ID"].ToString());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                // Hủy duyệt
                if (frm.eventReturn == 3)
                {
                    thuTuDaDuyet = 0;
                    OnPheDuyet_HuyDuyet_Click(e);
                    if (soLanDuyet == 1)
                    {
                        OnPheDuyet_HuyDuyetXong_Click(e);
                    }
                }
               
            }  
        }

        private void btnDaDuyet2_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[1]["ID"].ToString());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                if (frm.eventReturn == 3)
                {
                    thuTuDaDuyet = 1;
                    OnPheDuyet_HuyDuyet_Click(e);
                    if (soLanDuyet == 2)
                    {
                        OnPheDuyet_HuyDuyetXong_Click(e);
                    }
                }
            }
        }

        private void btnDaDuyet3_Click(object sender, EventArgs e)
        {
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[2]["ID"].ToString());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView();
                if (frm.eventReturn == 3)
                {
                    thuTuDaDuyet = 2;
                    OnPheDuyet_HuyDuyet_Click(e);
                    if (soLanDuyet == 3)
                    {
                        OnPheDuyet_HuyDuyetXong_Click(e);
                    }
                }
            } 
        }

        private void btnDaDuyet4_Click(object sender, EventArgs e)
        { 
            frmThongTinPheDuyet frm = new frmThongTinPheDuyet();
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            frm.idPheDuyet = Convert.ToInt32(danhSachDuyet.Rows[3]["ID"].ToString());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadView(); 
                if (frm.eventReturn == 3)
                {
                    thuTuDaDuyet = 3;
                    OnPheDuyet_HuyDuyet_Click(e);
                    if (soLanDuyet == 4)
                    {
                        OnPheDuyet_HuyDuyetXong_Click(e);
                    }
                }
            } 
        }

        public void btnTrinhDuyet_Set_Enabled(bool check)
        {
            btnTrinhDuyet.Enabled = check;
        }

        public void btnHuyTrinhDuyet_Set_Enabled(bool check)
        {
            btnHuyTrinhDuyet.Enabled = check;
        }
    }
}
