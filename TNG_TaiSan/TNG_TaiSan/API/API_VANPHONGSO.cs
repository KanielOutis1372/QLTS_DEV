using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RestSharp;
using Newtonsoft.Json;
namespace TNG_TaiSan.API
{
    public class API_VANPHONGSO
    {
        //private string domainHost = "http://localhost:8021/";
        private string domainHost = "https://apivps.tng.vn/";
        private string userName_Token;

        public API_VANPHONGSO(string userToken)
        {
            userName_Token = userToken;
        } 

        public string GetToken()
        {
            ////Lấy token của API
            try
            {  
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("/token", Method.POST);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("grant_type", "password");
                request.AddParameter("Username", userName_Token);
                request.AddParameter("Password", "dev@app2022");
                IRestResponse response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string jsonRespon = response.Content;
                    dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);
                    return "bearer " + jsonObject["access_token"].ToString();
                }
                else
                {
                    return "";
                }
            }
            catch
            {
                return "";
            }
        }

        public int TaoVanBan(int idMau, string sNhanVienTao, string TenVanBan, string MaChiNhanh)
        {
            // Tạo văn bản
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("/Api/DongBoVBNB/TaoVanBan/?id=" + idMau + "&nhanvientao=" + sNhanVienTao + "&tenVanBan=" + TenVanBan + "&maBoPhan=" + MaChiNhanh, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);
                int idVanban = Convert.ToInt32(jsonObject["status"].ToString());
                return idVanban; 
            }
            catch (Exception e)
            {

                return 0;
            }
        }

        public bool LuuBieuMau(int idVanBan, string kyHieuThongTin, string thongTin)
        {
            // cập nhật dữ liệu lên biểu mẫu của VPS
            try
            {
                string sToKen = GetToken();

                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/LuuThongTin/",Method.POST);
                request.AddHeader("Authorization", sToKen);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("idVanBan", idVanBan);
                request.AddParameter("key", kyHieuThongTin);
                request.AddParameter("thongTin", thongTin);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return  false;
            }
        }

        public List<clsThongTinDuyet> ThongTinDuyet(int idVanBan)
        {
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                Uri u = new Uri(domainHost);
                client.BaseUrl = u.ToString();
                var request = new RestRequest("Api/DongBoVBNB/ThongTinDuyet/?idVanBan=" + idVanBan, Method.GET);
                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                MyDataList myList = JsonConvert.DeserializeObject<MyDataList>(jsonRespon);
                List<clsThongTinDuyet> myDataList = myList.Data;
                return myDataList;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public bool PheDuyet(int idDuyet, string nguoiDuyet)
        {
            // Thực hiện duyệt ở QLTS thì cập nhật lên VPS
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/ThucHienDuyet/?ID=" + idDuyet + "&nhanVienDuyet=" + nguoiDuyet, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool GuiDanhSachPheDuyet(int idVanBan, string nguoiDuyet)
        {
            // Thực hiện gửi danh sách duyệt ở QLTS sang VPS
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/ThemNguoiDuyet/?idVanBan=" + idVanBan + "&nhanVien=" + nguoiDuyet, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool KhongDuyet(int idDuyet, string nguoiDuyet, string NhanVienTao)
        {
            // Thực hiện hủy trình ở QLTS thì cập nhật lên VPS 
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/KhongDuyet/?ID=" + idDuyet + "&nhanVienDuyet=" + nguoiDuyet + "&nhanVienTao=" + NhanVienTao, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool HuyDuyet(int idDuyet, string nguoiDuyet)
        {
            // Thực hiện huỷ duyệt ở QLTS thì cập nhật lên VPS

            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/HuyDuyet/?ID=" + idDuyet + "&nhanVienDuyet=" + nguoiDuyet, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool GuiDuyet(int idVanBan, string nguoiDuyet) 
        {
            // gửi duyệt lại khi đã có ID văn bản, trong trường hợp bị hủy duyệt cần gửi duyệt lại
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/GuiDuyet/?idVanBan=" + idVanBan + "&nhanVienTao=" + nguoiDuyet, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool GanChuKy(int idVanBan)
        {
            // gán chữ ký bên VPS 
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/GanChuKy/?&idVanBan=" + idVanBan, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        public bool GanNoiDung(int idVanBan)
        {
            // gán chữ ký bên VPS 
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/GanNoiDung/?&idVanBan=" + idVanBan, Method.POST);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }

        }

        public bool XoaVanBan(int idVanBan ) {
            // xoóa tờ trình bên QLTB đồng thời xóa  bên VPS 
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/XoaVanBan/?&idVanBan=" + idVanBan, Method.DELETE);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public bool CheckTonTai(int idVanBan)
        {
            try
            {
                string sToKen = GetToken();
                var client = new RestClient();
                client.BaseUrl = domainHost;
                var request = new RestRequest("Api/DongBoVBNB/CheckTonTai/?&idVanBan=" + idVanBan, Method.GET);

                request.AddHeader("Authorization", sToKen);
                IRestResponse response = client.Execute(request);
                string jsonRespon = response.Content;
                dynamic jsonObject = JsonConvert.DeserializeObject(jsonRespon);

                bool status = Convert.ToBoolean(jsonObject["status"].ToString());

                return status;
            }
            catch (Exception e)
            {
                return false;
            }

        }
    }
    public class MyDataList
    {
        public List<clsThongTinDuyet> Data { get; set; }
    }
    public class clsThongTinDuyet{
        public int ID { get; set; }
        public int ThuTuDuyet { get; set; }
        public string NhanVienDuyet { get; set; }
        public string ChucVuDuyet { get; set; }
        public DateTime? ThoiGianDuyet { get; set; }
        public bool? isDuyet { get; set; }
    }
}
