using C1.Win.C1FlexGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TNG_TaiSan.Classes;
using TNG_TaiSan.QuanLyKho.XuatKho;

namespace TNG_TaiSan.QuanLyKho.NhapKho
{
    public partial class frmNhapKho_ChiTiet : HeThong.FormBaseTNG
    {
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter;
        VSCM.Base.Utils.FlexGridFilterManager m_oFilter2;
        public int idLoaiPhieuNhap = 0;
        public string SoHoaDonSelect = "";
        public string MaChiNhanh = "";
        public int iID_PhieuNhap = 0, iID_TrangThai = 0;
        public frmNhapKho_ChiTiet()
        {
            InitializeComponent();
            m_oFilter = new VSCM.Base.Utils.FlexGridFilterManager(fg_TheTS);
            m_oFilter.AddFilterControl(txtTenTS);
            m_oFilter.AddFilterControl(txtKyHieu);

            m_oFilter2 = new VSCM.Base.Utils.FlexGridFilterManager(fg_ChiTiet);
            m_oFilter2.AddFilterControl(txtTenTS);
            m_oFilter2.AddFilterControl(txtKyHieu);
            btnSua.KiemTraChucNang(399);
            btnXoa.KiemTraChucNang(400);
        }

        private void frmNhapKho_ChiTiet_Load(object sender, EventArgs e)
        {
            LoadThongTinPhieuNhap();
      
        }

        #region sự kiện

        #endregion

        #region LOAD DATA
        private void LoadPhieuNhap()
        {
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count > 0)
            {
                txtChiNhanh.Text = dt.Rows[0]["TenChiNhanh"] == null ? string.Empty : dt.Rows[0]["TenChiNhanh"].ToString();
                MaChiNhanh = dt.Rows[0]["MaChiNhanh"] == null ? string.Empty : dt.Rows[0]["MaChiNhanh"].ToString();
                txtKho.Text = dt.Rows[0]["TenKho"] == null ? string.Empty : dt.Rows[0]["TenKho"].ToString();
                txtLoaiPhieuNhap.Text = dt.Rows[0]["TenLoaiPhieu"] == null ? string.Empty : dt.Rows[0]["TenLoaiPhieu"].ToString();
                idLoaiPhieuNhap = dt.Rows[0]["iddmLoaiPhieuNhap"] == null ? 0 : Convert.ToInt32(dt.Rows[0]["iddmLoaiPhieuNhap"]);
                txtSoPhieuNhap.Text = Convert.ToString(dt.Rows[0]["SoPhieuNhap"]);
                txtNgayNhapKho.Text = dt.Rows[0]["NgayNhap"] == null ? string.Empty : Convert.ToDateTime(dt.Rows[0]["NgayNhap"]).ToString("dd/MM/yyyy");
                txtNhaCungCap.Text = dt.Rows[0]["TenNhaCungCap"] == null ? string.Empty : dt.Rows[0]["TenNhaCungCap"].ToString();
                txtNoiDung.Text = dt.Rows[0]["NoiDung"] == null ? string.Empty : dt.Rows[0]["NoiDung"].ToString();
                txtDonDatHang.Text = dt.Rows[0]["So_DonDatHang"] == null ? string.Empty : dt.Rows[0]["So_DonDatHang"].ToString();
                txtSoHoaDon.Text = dt.Rows[0]["SoHoaDon"] == null ? string.Empty : dt.Rows[0]["SoHoaDon"].ToString();
                txtNgayXuatHD.Text = dt.Rows[0]["NgayNCCXuatHoaDon"] == null ? string.Empty : Convert.ToDateTime(dt.Rows[0]["NgayNCCXuatHoaDon"]).ToString("dd/MM/yyyy");
                txtSoHoaDon.Text = dt.Rows[0]["SoHoaDon"] == null ? string.Empty : dt.Rows[0]["SoHoaDon"].ToString();
                txtPhieuXuat.Text = dt.Rows[0]["SoPhieuXuat"] == null ? string.Empty : dt.Rows[0]["SoPhieuXuat"].ToString();

                iID_TrangThai = dt.Rows[0]["iddmTrangThai"] == null ? 0 : Convert.ToInt32(dt.Rows[0]["iddmTrangThai"]);

                // chi tiết phiếu nhập
                DataTable dtChiTiet = kho.Select_WID_PhieuNhap(iID_PhieuNhap);
                fg_ChiTiet.SetDataSource(dtChiTiet, true);
                Load_fgChiTiet(idLoaiPhieuNhap);
                //fg.AddSummaryRowAuto();
                LoadButton(iID_TrangThai);

            }
        }

        private void Load_fgChiTiet(int iddmLoaiPhieuNhap)
        {
            if (iID_PhieuNhap <= 0 && iddmLoaiPhieuNhap <= 0)
            {
                return;
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.Select_WID_PhieuNhap(iID_PhieuNhap);
            fg_ChiTiet.SetDataSource(dt, true);
            fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = false;
            fg_ChiTiet.Cols["DonGia"].Visible = false;
            fg_ChiTiet.Cols["NgayYCHoanTra"].Visible = false;
            fg_ChiTiet.Cols["TenTinhTrang"].Visible = false;
            fg_ChiTiet.Cols["NhaCC"].Visible = false;
            fg_ChiTiet.Cols["NgayThueDuKien"].Visible = false;
            fg_ChiTiet.Cols["NgayTraDuKien"].Visible = false;
            fg_ChiTiet.Cols["ThoiGianThue"].Visible = false;
            fg_ChiTiet.Cols["ThongSoKyThuat"].Visible = false;
            //SoHoaDonSelect = fg.GetDataDisplay(fg.Row, "SoHoaDon").ToString();

            if (iddmLoaiPhieuNhap == 41 | iddmLoaiPhieuNhap == 385) // loại phiếu thuê ngoài / thuê nội bộ
            {
                fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                fg_ChiTiet.Cols["NhaCC"].Visible = true;
                fg_ChiTiet.Cols["NgayThueDuKien"].Visible = true;
                fg_ChiTiet.Cols["NgayTraDuKien"].Visible = true;
                fg_ChiTiet.Cols["ThoiGianThue"].Visible = true;
                fg_ChiTiet.Cols["ThongSoKyThuat"].Visible = true;
                fg_ChiTiet.Cols["DonGia"].Visible = true;
            }

            if (iddmLoaiPhieuNhap == 324) // mua PT(VTK)
            {
                fg_ChiTiet.Cols["DonGia"].Visible = true;
                fg_ChiTiet.Cols["ThanhTien"].Visible = true;
                fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
            }
            if (iddmLoaiPhieuNhap == 42) // nhập mượn đơn vị ngoài
            {
                fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                fg_ChiTiet.Cols["NhaCC"].Visible = true;
            }
            if (iddmLoaiPhieuNhap == 40 || iddmLoaiPhieuNhap == 186) // mua mới MMTB
            {
                fg_ChiTiet.Cols["DonGia"].Visible = true;
                fg_ChiTiet.Cols["TenTinhTrang"].Visible = true;
                fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                fg_ChiTiet.Cols["ThongSoKyThuat"].Visible = true;
            }
            if (iddmLoaiPhieuNhap == 282) // nhập chuyển đơn vị quản lý
            {
                fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
            }
            if (iddmLoaiPhieuNhap == 366) // nhập chuyển đơn vị quản lý
            {
                fg_ChiTiet.Cols["ThanhTien"].Visible = false;
                fg_ChiTiet.Cols["SoMay"].Visible = true;
            }
            if (iddmLoaiPhieuNhap == 368
                | iddmLoaiPhieuNhap == 369) // nhập PT/VTK sau sản xuất | nhập PT/VTK phế liệu
            {
                fg_ChiTiet.Cols["ThanhTien"].Visible = false;
                fg_ChiTiet.Cols["SoMay"].Visible = false;
            }

            if (iddmLoaiPhieuNhap == 361) // nhập thuê nội bộ
            {
                fg_ChiTiet.Cols["DonGia"].Visible = true;
                fg_ChiTiet.Cols["ThanhTien"].Visible = true;
            }

            if (iddmLoaiPhieuNhap == 362) // nhập trả thuê nội bộ
            {
                fg_ChiTiet.Cols["DonGia"].Visible = false;
                fg_ChiTiet.Cols["ThanhTien"].Visible = false;
            }
            if (iddmLoaiPhieuNhap == 384) // nhập tồn đầu kỳ
            {
                fg_ChiTiet.Cols["SoLuongTheTaiSan"].Visible = true;
                fg_ChiTiet.Cols["ThanhTien"].Visible = false;
            }
            fg_ChiTiet.FlexGrid_AddGrandAndSubTotalRow("TenTaiSan", "TenKhoiTaiSan");
            fg_ChiTiet.Tree.Show(3);
            fg_ChiTiet.Cols.Frozen = fg_ChiTiet.Cols["DonViTinh"].Index + 1;
        }

        private void Load_fg_TheTS()
        {
            if (iID_PhieuNhap <= 0)
            {
                return;
            }
            Functions.Fg_ClearAll(fg_TheTS);
            clsKho_PhieuNhap_TaiSan taisan = new clsKho_PhieuNhap_TaiSan();
            DataTable dt = taisan.TaiSan_DanhSachTheTaiSan(iID_PhieuNhap);
            fg_TheTS.SetDataSource(dt, true);
            fg_TheTS.AddSummaryRowAuto();
        }

        public void Grouping_fg()
        {
            //Cột hiển thị group
            fg_ChiTiet.Tree.Column = fg_ChiTiet.Cols["TenTaiSan"].Index;
            fg_ChiTiet.Tree.Style = TreeStyleFlags.SimpleLeaf;
            fg_ChiTiet.Tree.Show(1);
            //Cột bị group
            fg_ChiTiet.Subtotal(AggregateEnum.Clear);
            fg_ChiTiet.Subtotal(AggregateEnum.Count, 2, fg_ChiTiet.Cols["TenNhomTS"].Index, fg_ChiTiet.Cols["TenNhomTS"].Index, 1, "Nhóm: {0}");

            //Lấy danh sách các cột kiểu int hoặc decimal
            List<string> cols = new List<string>();
            for (int i = 0; i < fg_ChiTiet.Cols.Count; i++)
            {
                //bỏ qua cột ẩn
                //if (fg_ChiTiet.Cols[i].Visible == false) continue;
                if (fg_ChiTiet.Cols[i].DataType == typeof(int) ||
                    fg_ChiTiet.Cols[i].DataType == typeof(decimal))
                    cols.Add(fg_ChiTiet.Cols[i].Name);
            }
            //thêm dòng tổng cho tất cả các cột trên
            foreach (string col in cols)
            {
                fg_ChiTiet.Subtotal(AggregateEnum.Sum, 0, -1, fg_ChiTiet.Cols[col].Index, "Tổng:");
            }

            CellStyle cs;
            cs = fg_ChiTiet.Styles[CellStyleEnum.Subtotal0];
            cs.BackColor = Color.Blue;
            cs.ForeColor = Color.White;
            cs.Font = new Font(Font, FontStyle.Bold);

            fg_ChiTiet.AutoSizeRows();
            fg_ChiTiet.AllowMerging = AllowMergingEnum.Nodes;
        }


        #endregion

        #region button
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            //var frm = new frmNhapKhoChiTiet(-1, true);
            //frm.ShowDialog();
        }



        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (iID_PhieuNhap <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập bạn muốn xoá!!!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xoá??", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
                kho.Xoa(iID_PhieuNhap);
                Functions.Fg_ClearAll(fg_ChiTiet);
                Functions.Fg_ClearAll(fg_TheTS);
                new Alert().ShowSuccess("Xóa phiếu nhập thành công.");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnDaDuyetXong_Click(object sender, EventArgs e)
        {
            if (iID_PhieuNhap <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập muốn duyệt!!!");
                return;
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            kho.iID_PhieuNhap = iID_PhieuNhap;
            DataTable dt = kho.SelectOne();
            if (kho.sNguoiTao.IsNull == false)
            {

                kho.iIddmTrangThai = (int)Common.TrangThai.PheDuyet4;
                kho.Update();
            }
            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                clsKho_TaiSan khoTS = new clsKho_TaiSan();
                //khoTS.iID_Kho = Convert.ToInt32(cbbKho.EditValue);
                khoTS.iID_ChungLoaiTS = fg_ChiTiet.GetIntValue(i, "ID_ChungLoaiTS");
                khoTS.sTenChungLoai = fg_ChiTiet.GetDataDisplay(i, "TenTaiSan");
                khoTS.sKyHieu = fg_ChiTiet.GetDataDisplay(i, "KyHieu");
                khoTS.sDonViTinh = fg_ChiTiet.GetDataDisplay(i, "DonViTinh");
                khoTS.fSoLuong = Convert.ToDouble(fg_ChiTiet.GetData(i, "SoLuong"));
                khoTS.ThemMoi();
            }
            MessageBox.Show("Đã nhập kho tài sản");

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (iID_PhieuNhap <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập bạn muốn cập nhật!!!");
                return;
            }
            frmNhapKhoChiTiet_v2 frmSua = new frmNhapKhoChiTiet_v2();
            frmSua.Text = "Sửa phiếu nhập";
            frmSua.bIsUpdate = true;
            frmSua.iID_PN = iID_PhieuNhap;
            frmSua.sMaChiNhanh = MaChiNhanh;
            if (frmSua.ShowDialog() == DialogResult.OK)
            {
                LoadThongTinPhieuNhap();
            }
        }
        private void btnTaiDuLieu_Click(object sender, EventArgs e)
        {
            Load_TrinhDuyet();

        }
        private void btnXemIn_Click(object sender, EventArgs e)
        {
            XemIn();
        }
        private void XemIn()
        {
            if (iID_PhieuNhap <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập kho muốn in");
            }
            clsKho_PhieuNhap kho = new clsKho_PhieuNhap();
            DataTable dt = kho.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count == 0)
            {
                return;
            }
            var iddmLoaiPhieuNhap = Convert.ToInt32(dt.Rows[0]["iddmLoaiPhieuNhap"]);
            var ngayNhap = Convert.ToDateTime(dt.Rows[0]["NgayNhap"]);
            //if (iddmLoaiPhieuNhap == 324 || iddmLoaiPhieuNhap == 368 || iddmLoaiPhieuNhap == 369)
            //{
            //    rptPhieuNhap_PT rpt = new rptPhieuNhap_PT(iID_PhieuNhap, ngayNhap);
            //    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            //    rpt.Run(true);
            //    frm.Show();

            //}
            //else if (iddmLoaiPhieuNhap == 44 || iddmLoaiPhieuNhap == 318 || iddmLoaiPhieuNhap == 282 || iddmLoaiPhieuNhap == 361 || iddmLoaiPhieuNhap == 362)
            //{
            //    rptPhieuNhap_BanGiao rpt = new rptPhieuNhap_BanGiao(iID_PhieuNhap, ngayNhap, "PhieuNhap");
            //    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            //    rpt.Run(true);
            //    frm.Show();
            //}
            //else
            //{
            //    rptPhieuNhap rpt = new rptPhieuNhap(iID_PhieuNhap, ngayNhap);
            //    TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
            //    rpt.Run(true);
            //    frm.Show();
            //}
        }
        private void btnInChiTiet_Click(object sender, EventArgs e)
        {
            if (iID_PhieuNhap <= 0)
            {
                MessageBox.Show("Hãy chọn phiếu nhập kho muốn in");
            }
            else
            {
                rptPhieuNhapChiTiet rpt = new rptPhieuNhapChiTiet(iID_PhieuNhap);
                TienIch.PreviewForm frm = new TienIch.PreviewForm(rpt.Document, this);
                rpt.Run(true);
                frm.Show();
            }
        }

        #endregion

        #region TRÌNH DUYỆT
        private void Load_TrinhDuyet()
        {
            if (iID_PhieuNhap <= 0)
            {
                ucPheDuyet1.tenBangThongTin = "";
                ucPheDuyet1.idThongTin = "";
                ucPheDuyet1.LoadView();
                return;
            }
            else
            {
                ucPheDuyet1.tenBangThongTin = "PhieuNhap";
                ucPheDuyet1.idThongTin = iID_PhieuNhap.ToString();
                ucPheDuyet1.LoadView();
                LoadButton(iID_TrangThai);
            }
        }

        private void LoadButton(int iddmTrangThai)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ucPheDuyet1.btnTrinhDuyet_Set_Enabled(false);
            ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(false);
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();

                /// chưa trình duyệt, user đăng nhập = người tạo => sửa + xóa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 54)
                {
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    ucPheDuyet1.btnTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// trình duyệt, nếu là duyệt 1:
                /// người trình: bật: hủy trình + sửa, tắt xóa
                /// người trong bước duyệt: bật sửa
                if (GlobalModuls.Global.glbUName == nguoiTao && iddmTrangThai == 55)
                {
                    ucPheDuyet1.btnHuyTrinhDuyet_Set_Enabled(true);
                    return;
                }

                /// user khác người tạo, từ duyệt 2 đến duyệt 4, có trong list duyệt => bật sửa
                if (iddmTrangThai == 55 || iddmTrangThai == 56 || iddmTrangThai == 322 || iddmTrangThai == 323)
                {
                    return;
                }
            }
        }

        private void Check_MMTBVPCT()
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.CheckSoLuongMMTB_VPCT();
            if (dt.Rows.Count > 0)
            {
                int check = Convert.ToInt32(dt.Rows[0]["checkDL"]);
            }
        }

        private void ucPheDuyet1_PheDuyet_TrinhDuyet_Click(object sender, EventArgs e)
        {
            if (iID_PhieuNhap <= 0)
            {
                return;
            }

            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                if (fg_ChiTiet.Rows[i].IsNode) continue;
                int iIDKhoiTS = fg_ChiTiet.GetIntValue(i, "ID_KhoiTaiSan");
                int iSoLuongThe = fg_ChiTiet.GetIntValue(i, "SoLuongTheTaiSan");
                int iSoLuongNhap = fg_ChiTiet.GetIntValue(i, "SoLuong");
                if (iIDKhoiTS != 10 && iSoLuongThe < iSoLuongNhap)
                {
                    MessageBox.Show("Số lượng thẻ tài sản < số lượng thiết bị nhập tại dòng " + (fg_ChiTiet.GetIntValue(i, "STT")) +
                                    ".\n Vui lòng nhập đủ trước khi trình duyệt", "Cảnh báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    clsPheDuyet pheDuyet = new clsPheDuyet();
                    pheDuyet.KhongDuyet(iID_PhieuNhap.ToString(), "PhieuNhap");
                    Load_TrinhDuyet();
                    return;
                }
            }
            var danhSachDuyet = new clsPheDuyet().DanhSachDuyet("PhieuNhap", iID_PhieuNhap.ToString());
            if (danhSachDuyet.Rows.Count <= 0)
            {
                MessageBox.Show("Chưa có thiết lập phê duyệt, cần cài đặt trước", "Cảnh Báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            cls.CapNhatTrangThai(iID_PhieuNhap, 55);
            LoadThongTinPhieuNhap();
        }

        private void LoadThongTinPhieuNhap()
        {
            LoadPhieuNhap();
            Load_TrinhDuyet();
            //Load_fgChiTiet();
            Load_fg_TheTS();
        }

        private void ucPheDuyet1_PheDuyet_HuyTrinh_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (iID_PhieuNhap <= 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(iID_PhieuNhap);
            cls.CapNhatTrangThai(idQuyetDinh, 54);
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_Duyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 56);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 322);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 323);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 4)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 59);
            }
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (iID_PhieuNhap <= 0)
            {
                return;
            }
            if (ucPheDuyet1.thuTuDaDuyet == 0)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 55);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 1)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 56);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 2)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 322);
            }
            if (ucPheDuyet1.thuTuDaDuyet == 3)
            {
                cls.CapNhatTrangThai(iID_PhieuNhap, 323);
            }
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_DuyetXong_Click(object sender, EventArgs e)
        {

            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            int idQuyetDinh = Convert.ToInt32(iID_PhieuNhap);
            cls.CapNhatTrangThai(idQuyetDinh, 59);
            LoadButton(59);

            ////Cập nhật trạng thái Thẻ tài sản sau khi duyệt xong
            cls.CapNhatSauDuyet(idQuyetDinh);
            new Alert().ShowSuccess("Đã thay đổi trạng thái thẻ tài sản của phiếu nhập");
            LoadThongTinPhieuNhap();
        }

        private void ucPheDuyet1_PheDuyet_HuyDuyetXong_Click(object sender, EventArgs e)
        {
            ////Cập nhật thông tin , trừ số lượng trong kho tài sản
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.PhieuNhap_Select_One(iID_PhieuNhap);
            for (int i = fg_ChiTiet.Rows.Fixed; i < fg_ChiTiet.Rows.Count; i++)
            {
                if (fg_ChiTiet.Rows[i].IsNode || fg_ChiTiet.GetIntValue(i, "ID_ChungLoaiTS") == 0)
                {
                    continue;
                }
                clsKho_TaiSan khoTS = new clsKho_TaiSan();
                var idKhoTS = Convert.ToInt32(dt.Rows[0]["ID_DMKhoTS"]);
                if (idKhoTS == 0)
                {
                    MessageBox.Show("Thông tin kho nhập không hợp lệ. \nHãy liên hệ quản trị viên để kiểm tra.", "Thông báo:", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var idChungLoai = Convert.ToInt32(dt.Rows[0]["ID_ChungLoaiTS"]);
                var soluong = Convert.ToDouble(dt.Rows[0]["SoLuong"]);
                khoTS.TaiSan_TruSoLuongTrongKho(idKhoTS, idChungLoai, soluong);
            }
            new Alert().ShowSuccess("Đã cập nhật số lượng tài sản vào trong kho");
            LoadThongTinPhieuNhap();

        }

        private void ucPheDuyet1_PheDuyet_KhongDuyet_Click(object sender, EventArgs e)
        {
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            if (iID_PhieuNhap <= 0)
            {
                return;
            }
            int idQuyetDinh = Convert.ToInt32(iID_PhieuNhap);
            cls.CapNhatTrangThai(idQuyetDinh, 54);
            LoadThongTinPhieuNhap();
        }
        #endregion

        #region TÀI SẢN
        private void fg_ChiTiet_DoubleClick(object sender, EventArgs e)
        {
            if (fg_ChiTiet.Row < 0 || fg_ChiTiet.Rows[fg_ChiTiet.Row].IsNode == true)
            {
                return;
            }
            var iIDKhoiTS = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_KhoiTaiSan");
            if (iIDKhoiTS == 10) return;

            frmDanhSachTheTaiSan_NhapKho frm = new frmDanhSachTheTaiSan_NhapKho();
            frm.idLoaiNhapKho = idLoaiPhieuNhap;
            frm.idphieunhap = iID_PhieuNhap;
            frm.idPhieuNhap_chitiet = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID");
            frm.idkho = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_DMKhoTS");
            frm.iDchungloai = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_ChungLoaiTS");
            frm.sTenTaiSan = fg_ChiTiet.GetDataDisplay(fg_ChiTiet.RowSel, "TenTaiSan").ToString();
            frm.SLthietbi = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "SoLuong");
            frm.idNhaCC = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "ID_NhaCC");
            //frm.sThongSoKyThuat = fg_ChiTiet.GetDataDisplay(fg_ChiTiet.RowSel, "ThongSoKyThuat");
            //frm.dDonGia = fg_ChiTiet.GetDecimalValue(fg_ChiTiet.RowSel, "DonGia");
            //frm.ThanhTien = fg_ChiTiet.GetDecimalValue(fg_ChiTiet.RowSel, "ThanhTien");
            //frm.SoLuongNhap = fg_ChiTiet.GetIntValue(fg_ChiTiet.RowSel, "SoLuong");
            //frm.soHoaDon = SoHoaDonSelect;
            frm.ShowDialog();
            LoadThongTinPhieuNhap();
        }
        private void fg_TheTS_DoubleClick(object sender, EventArgs e)
        {
            if (fg_TheTS.Row < 0 || fg_TheTS.Rows[fg_TheTS.Row].IsNode == true)
            {
                return;
            }
            if (iID_PhieuNhap <= 0)
            {
                return;
            }
            //check quyền
            clsKho_PhieuNhap cls = new clsKho_PhieuNhap();
            DataTable dt = cls.PhieuNhap_Select_One(iID_PhieuNhap);
            if (dt.Rows.Count > 0)
            {
                string nguoiTao = dt.Rows[0]["NguoiTao"].ToString();
                if (GlobalModuls.Global.glbUName != nguoiTao)
                {
                    new Alert().ShowWarning("Chỉ người tạo phiếu được sửa thông tin tài sản");
                    return;
                }
            }
            //
            int idTaiSan = fg_TheTS.GetIntValue(fg_TheTS.Row, "idTheTaiSan");
            //frmCapNhatTaiSan frmCapNhat = new frmCapNhatTaiSan();
            //frmCapNhat.idTaiSan = idTaiSan;
            //if (frmCapNhat.ShowDialog() == DialogResult.OK)
            //{
            //    LoadThongTinPhieuNhap();
            //}
        }
        #endregion

    }
}
