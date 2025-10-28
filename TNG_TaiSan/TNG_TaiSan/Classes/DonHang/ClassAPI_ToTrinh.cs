using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Interop.Excel;
using System.Data.SqlClient;

namespace TNG_TaiSan.Classes.DonHang
{
    class ClassAPI_ToTrinh
    {
        public int idVB { get; set; }
        public string  NhanVienTao { get; set; }
        public string TenVanBan { get; set; }
        public string NoiDung { get; set; }
        public List<string> BangChiTiet { get; set; }

        
    
    }
}
