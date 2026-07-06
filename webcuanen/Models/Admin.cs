using System.Data.SqlClient;

namespace webcuanen.Models
{
    public class Admin
    {
        public int MaAdmin { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }

        public static Admin Login(string tenDangNhap, string matKhau)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM Admin WHERE TenDangNhap=@u AND MatKhau=@p",
                new SqlParameter("@u", tenDangNhap ?? ""),
                new SqlParameter("@p", matKhau ?? ""));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Admin
            {
                MaAdmin = (int)r["MaAdmin"],
                TenDangNhap = r["TenDangNhap"].ToString(),
                MatKhau = r["MatKhau"].ToString(),
                HoTen = r["HoTen"].ToString()
            };
        }
    }
}
