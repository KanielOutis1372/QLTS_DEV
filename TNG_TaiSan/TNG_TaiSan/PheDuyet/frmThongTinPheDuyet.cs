using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes.PheDuyet;
using TNG_TaiSan.Classes;

namespace TNG_TaiSan.PheDuyet
{
    public partial class frmThongTinPheDuyet : Form
    {
        public int idPheDuyet = 0;
        public string tenBangThongTin = "";
        public string idThongTin = "";
        public int thuTuDuyet = 0;
        public int soLanDuyet = 0;
        // 0: không thao tác, 1: Duyệt, 2: Không duyệt, 3: Hủy duyệt
        public int eventReturn = 0;

        public int iID_LoaiToTrinh = 0;
        public string sMaChiNhanh_Lap = "";  // lấy theo chi nhánh của tờ trình / đơn hàng
        public frmThongTinPheDuyet()
        {
            InitializeComponent();
        }

        private void frmThongTinPheDuyet_Load(object sender, EventArgs e)
        {
            if (idPheDuyet == 0)
            {
                new Alert().ShowWarning("Thông tin không tồn tại");
                this.Close();
            }
            clsPheDuyet pheDuyet = new clsPheDuyet();
            var thongTinDuyet = pheDuyet.ThongTinDuyet(idPheDuyet);
            if (thongTinDuyet.Rows.Count == 0)
            {
                new Alert().ShowWarning("Thông tin không tồn tại");
                this.Close();
            }

            lblCongViec.Text = thongTinDuyet.Rows[0]["TenCongViec"].ToString();
            lblNguoiTrinh.Text = thongTinDuyet.Rows[0]["TenNhanVienGui"].ToString();
            lblThoiGianTrinh.Text = thongTinDuyet.Rows[0]["ThoiGianGui"].ToString();
            lblLanDuyet.Text = thongTinDuyet.Rows[0]["ThuTuDuyet"].ToString();
            lblNguoiDuyet.Text = thongTinDuyet.Rows[0]["TenNhanVienDuyet"].ToString();
            lblThoiGianDuyet.Text = thongTinDuyet.Rows[0]["ThoiGianDuyet"].ToString();
            lblGhiChu.Text = thongTinDuyet.Rows[0]["GhiChuDuyet"].ToString();

            //
            tenBangThongTin = thongTinDuyet.Rows[0]["TenBangThongTin"].ToString();
            idThongTin = thongTinDuyet.Rows[0]["ID_ThongTin"].ToString();
            thuTuDuyet = Convert.ToInt32(thongTinDuyet.Rows[0]["ThuTuDuyet"].ToString());

            LoadButton();
        }

        private void LoadButton()
        {
            clsPheDuyet pheDuyet = new clsPheDuyet();
            var thongTinDuyet = pheDuyet.ThongTinDuyet(idPheDuyet);
            // Không có quyền
            var quyenDuyet = new clsPheDuyet().KiemTraQuyenDuyet(idPheDuyet, GlobalModuls.Global.glbUName);

            if (tenBangThongTin == "ToTrinh" || tenBangThongTin == "DonHang")
            {
                /// lấy ra tổng giá trị tờ trình | đơn hàng
                var dtTongTien = new clsPheDuyet().TongTien_ToTrinh_or_DonHang(tenBangThongTin, Convert.ToInt32(idThongTin));
                int iTongTien = Convert.ToInt32(dtTongTien.Rows[0]["TongTien"]);

                /// lấy ra đinh mức duyệt của user

                string sMaNhanVien = GlobalModuls.Global.glbUName;
                var dtHanMucDuyet = new clsPD_QuyenDuyet_Append().PD_QuyenDuyet_HanMucDuyet_ByUser(tenBangThongTin, sMaChiNhanh_Lap, iID_LoaiToTrinh, sMaNhanVien, thuTuDuyet);
                if (dtHanMucDuyet.Rows.Count != 0)
                {
                    int iHanMuc = Convert.ToInt32(dtHanMucDuyet.Rows[0]["HanMucDuyet"]);
                    if (iTongTien > iHanMuc) quyenDuyet = false;
                    if (iHanMuc == 0) quyenDuyet = true;
                }
            }
       

            if (quyenDuyet == false)
            {
                btnPheDuyet.Enabled = false;
                btnKhongDuyet.Enabled = false;
                btnHuyDuyet.Enabled = false;
                return;
            }
            // Nếu nút duyệt trước chưa duyệt : ẩn hết nút
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet(tenBangThongTin, idThongTin);
            soLanDuyet = danhSachDuyet.Rows.Count;
            if (thuTuDuyet > 1 && danhSachDuyet.Rows[thuTuDuyet - 2]["NhanVienDuyet"].ToString() == "")
            {
                btnPheDuyet.Enabled = false;
                btnKhongDuyet.Enabled = false;
                btnHuyDuyet.Enabled = false;
                return;
            }
            var x = danhSachDuyet.Rows[thuTuDuyet - 1]["NhanVienDuyet"].ToString();
            // Nếu chưa duyệt: Nút duyệt mở, nút không duyệt mở, nút hủy đóng
            if (danhSachDuyet.Rows[thuTuDuyet - 1]["NhanVienDuyet"].ToString() == "")
            {
                btnPheDuyet.Enabled = true;
                btnKhongDuyet.Enabled = true;
                btnHuyDuyet.Enabled = false;
            }
            // Nếu đã duyệt: nút duyệt đóng, nút không duyệt đóng, nút hủy duyệt mở
            else
            {
                btnPheDuyet.Enabled = false;
                btnKhongDuyet.Enabled = false;
                btnHuyDuyet.Enabled = true;
                ///Nếu duyệt cuối đã duyệt : Nút hủy duyệt cũng đóng (trong 1 số trường hợp)
                if (thuTuDuyet == danhSachDuyet.Rows.Count)
                {
                    /// 1. TỜ trình chỉ hiện nút hủy duyệt khi chưa dc lập đơn hàng.
                    if (tenBangThongTin == "ToTrinh" || tenBangThongTin == "ToTrinhMua_Tbi")
                    {
                        DataTable dtcheckTT = pheDuyet.CheckHuyDuyetDonHangChoToTrinh(Convert.ToInt32(idThongTin));
                        if (dtcheckTT.Rows.Count > 0)
                        {
                            btnHuyDuyet.Enabled = false;
                        }
                    }
                    /// 2. Đơn hàng chỉ hiện nút khi chưa dc tạo phiếu nhập
                    if (tenBangThongTin == "DonHang")
                    {
                        DataTable dtcheckDH = pheDuyet.CheckHuyDuyetChoDonHang(Convert.ToInt32(idThongTin));
                        if (dtcheckDH.Rows.Count > 0)
                        {
                            btnHuyDuyet.Enabled = false;
                        }
                    }
                    /// 3. Phiếu xuất chỉ hiện nút khi chưa dc tạo phiếu nhập, phải xóa phiếu nhập thì mới hiện nút hủy duyệt của phiếu xuất
                    if (tenBangThongTin == "PhieuXuat")
                    {
                        clsKho_PhieuXuat clsPX = new clsKho_PhieuXuat();
                        DataTable dtPX = clsPX.PhieuXuat_SelectOne(Convert.ToInt32(idThongTin));
                        if (dtPX.Rows.Count > 0)
                        {
                            /// Xuất trả  mượn đơn vị ngoài || Xuất hoàn trả nhà cung cấp || Xuất thanh lý || Xuất trả đơn vị ngoài  || Xuất cho đơn vị ngoài mượn 
                            if (Convert.ToInt32(dtPX.Rows[0]["iddmLoaiPhieuXuat"]) == 313 || Convert.ToInt32(dtPX.Rows[0]["iddmLoaiPhieuXuat"]) == 312
                                || Convert.ToInt32(dtPX.Rows[0]["iddmLoaiPhieuXuat"]) == 38 || Convert.ToInt32(dtPX.Rows[0]["iddmLoaiPhieuXuat"]) == 39
                                || Convert.ToInt32(dtPX.Rows[0]["iddmLoaiPhieuXuat"]) == 230
                                )
                            {
                                btnHuyDuyet.Enabled = false;
                            }
                            else
                            {
                                DataTable dtcheckPX = pheDuyet.CheckHuyDuyetPhieuXuat(Convert.ToInt32(idThongTin));
                                if (dtcheckPX.Rows.Count > 0)
                                {
                                    btnHuyDuyet.Enabled = false;
                                }
                            }
                        }
                    }

                    ///4. Tờ trình thanh lý hiện nút hủy duyệt khi chưa có phiếu xuất
                    if (tenBangThongTin == "ToTrinhThanhLySauDeNghi")
                    {
                        DataTable dtcheckTT = pheDuyet.CheckHuyDuyetToTrinhThanhLy(Convert.ToInt32(idThongTin));
                        if (dtcheckTT.Rows.Count > 0)
                        {
                            btnHuyDuyet.Enabled = false;
                        }
                    }
                }
                // Nếu duyệt sau đã duyệt : Nút hủy duyệt cũng đóng
                if (thuTuDuyet < danhSachDuyet.Rows.Count)
                {
                    if (danhSachDuyet.Rows[thuTuDuyet]["NhanVienDuyet"].ToString() != "")
                    {
                        btnHuyDuyet.Enabled = false;
                    }
                }
            }
            //if (tenBangThongTin == "CoCauChuyen" || tenBangThongTin == "KeHoachBaoDuong")
            //{
            //    btnHuyDuyet.Enabled = true;
            //}
            //else
            //{
            //    if (thuTuDuyet == soLanDuyet)
            //    {
            //        btnHuyDuyet.Enabled = false;
            //    }
            //}

            //////Kiểm tra bổ sung
            //////1. Kế hoạch năm: Chỉ hủy duyệt khi KH năm bên sản xuất trạng thái = 0 
            //var idThongTinKH = idThongTin.Split('_')[0];
            //var quyenHuyKeHoachNam = new clsPheDuyet().KiemTraHuyDuyetKeHoachNam(Convert.ToInt32(idThongTinKH));
            //if (quyenHuyKeHoachNam == false & thongTinDuyet.Rows[0]["TenBangThongTin"].ToString() == "KeHoachNam_CN")
            //{
            //    btnHuyDuyet.Enabled = false;  
            //}
        }

        private void btnPheDuyet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện phê duyệt") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.Duyet(this.tenBangThongTin, this.idThongTin, thuTuDuyet, GlobalModuls.Global.glbUName);
                eventReturn = 1;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnKhongDuyet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Không duyệt nội dung trình ký?") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                for (int i = 1; i <= soLanDuyet; i++)
                {
                    //pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, i, GlobalModuls.Global.glbUName);
                    pheDuyet.KhongDuyet(this.idThongTin, this.tenBangThongTin);
                }
                eventReturn = 2;
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }

        private void btnHuyDuyet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Thực hiện hủy duyệt ") == DialogResult.OK)
            {
                clsPheDuyet pheDuyet = new clsPheDuyet();
                pheDuyet.HuyDuyet(this.tenBangThongTin, this.idThongTin, thuTuDuyet, GlobalModuls.Global.glbUName);
                eventReturn = 3;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
