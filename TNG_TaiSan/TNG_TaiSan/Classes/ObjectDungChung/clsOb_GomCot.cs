using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TNG_TaiSan.Classes.ObjectDungChung
{
    public class clsOb_GomCot
    {
        public int[] arrViTri { get; set; }
        public string sHienThi { get; set; }
        public string sHienThi2 { get; set; }
        public string sHienThi3 { get; set; }
        public string sHienThi4 { get; set; }
        public string sHienThi5 { get; set; }
        public string sHienThi6 { get; set; }
        public decimal dcTong { get; set; }
        public decimal dcTong2 { get; set; }
        public decimal dcTong3 { get; set; }
        public int idChuyen { get; set; }
        public int STT { get; set; }
        public bool flag { get; set; } //dùng cho các khoảng trắng k có đơn hàng
        public clsOb_MauSac mauSac { get; set; }
        public long idKH { get; set; }
        public bool gopKH { get; set; } 
    }
}
