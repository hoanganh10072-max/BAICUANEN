using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace webcuanen.Models
{
    public class KhachHang
    {
        public int MaKH { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayDangKy { get; set; }

        private static KhachHang FromRow(DataRow r)
        {
            return new KhachHang
            {
                MaKH = (int)r["MaKH"],
                TenDangNhap = r["TenDangNhap"].ToString(),
                MatKhau = r["MatKhau"].ToString(),
                HoTen = r["HoTen"].ToString(),
                Email = r["Email"] == DBNull.Value ? "" : r["Email"].ToString(),
                SDT = r["SDT"] == DBNull.Value ? "" : r["SDT"].ToString(),
                DiaChi = r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString(),
                NgayDangKy = Convert.ToDateTime(r["NgayDangKy"])
            };
        }

        public static List<KhachHang> GetAll()
        {
            var list = new List<KhachHang>();
            var dt = DbHelper.ExecuteQuery("SELECT * FROM KhachHang ORDER BY MaKH DESC");
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static KhachHang GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM KhachHang WHERE MaKH=@id",
                new MySqlParameter("@id", id));
            return dt.Rows.Count == 0 ? null : FromRow(dt.Rows[0]);
        }

        public static KhachHang Login(string tenDangNhap, string matKhau)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT * FROM KhachHang WHERE TenDangNhap=@u AND MatKhau=@p",
                new MySqlParameter("@u", tenDangNhap ?? ""),
                new MySqlParameter("@p", matKhau ?? ""));
            return dt.Rows.Count == 0 ? null : FromRow(dt.Rows[0]);
        }

        public static bool IsUsernameTaken(string tenDangNhap)
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM KhachHang WHERE TenDangNhap=@u",
                new MySqlParameter("@u", tenDangNhap ?? ""));
            return Convert.ToInt32(o) > 0;
        }

        public static int Register(KhachHang kh)
        {
            return DbHelper.ExecuteNonQuery(
                @"INSERT INTO KhachHang(TenDangNhap, MatKhau, HoTen, Email, SDT, DiaChi)
                  VALUES(@u, @p, @ht, @em, @sdt, @dc)",
                new MySqlParameter("@u", kh.TenDangNhap ?? ""),
                new MySqlParameter("@p", kh.MatKhau ?? ""),
                new MySqlParameter("@ht", kh.HoTen ?? ""),
                new MySqlParameter("@em", (object)kh.Email ?? DBNull.Value),
                new MySqlParameter("@sdt", (object)kh.SDT ?? DBNull.Value),
                new MySqlParameter("@dc", (object)kh.DiaChi ?? DBNull.Value));
        }

        public static int Update(KhachHang kh)
        {
            return DbHelper.ExecuteNonQuery(
                @"UPDATE KhachHang SET HoTen=@ht, Email=@em, SDT=@sdt, DiaChi=@dc
                  WHERE MaKH=@id",
                new MySqlParameter("@ht", kh.HoTen ?? ""),
                new MySqlParameter("@em", (object)kh.Email ?? DBNull.Value),
                new MySqlParameter("@sdt", (object)kh.SDT ?? DBNull.Value),
                new MySqlParameter("@dc", (object)kh.DiaChi ?? DBNull.Value),
                new MySqlParameter("@id", kh.MaKH));
        }

        public static int ChangePassword(int maKH, string matKhauMoi)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE KhachHang SET MatKhau=@p WHERE MaKH=@id",
                new MySqlParameter("@p", matKhauMoi ?? ""),
                new MySqlParameter("@id", maKH));
        }

        public static int Delete(int id)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM KhachHang WHERE MaKH=@id",
                new MySqlParameter("@id", id));
        }
    }
}
