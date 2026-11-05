using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace webcuanen.Models
{
    public class DonHang
    {
        public int MaDH { get; set; }
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public DateTime NgayDat { get; set; }
        public string HoTenNhan { get; set; }
        public string SDTNhan { get; set; }
        public string DiaChiGiao { get; set; }
        public string GhiChu { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
        public string AnhBill { get; set; }

        public List<ChiTietDonHang> ChiTiet { get; set; } = new List<ChiTietDonHang>();

        public string TrangThaiClass
        {
            get
            {
                switch (TrangThai)
                {
                    case "Chờ thanh toán": return "waiting-payment";
                    case "Chờ xử lý": return "pending";
                    case "Đã xác nhận": return "confirmed";
                    case "Đang giao": return "shipping";
                    case "Hoàn thành": return "completed";
                    case "Đã hủy": return "cancelled";
                    default: return "pending";
                }
            }
        }

        private static DonHang FromRow(DataRow r)
        {
            return new DonHang
            {
                MaDH = (int)r["MaDH"],
                MaKH = (int)r["MaKH"],
                TenKH = r.Table.Columns.Contains("TenKH") ? r["TenKH"].ToString() : "",
                NgayDat = Convert.ToDateTime(r["NgayDat"]),
                HoTenNhan = r["HoTenNhan"].ToString(),
                SDTNhan = r["SDTNhan"].ToString(),
                DiaChiGiao = r["DiaChiGiao"].ToString(),
                GhiChu = r["GhiChu"] == DBNull.Value ? "" : r["GhiChu"].ToString(),
                TongTien = Convert.ToDecimal(r["TongTien"]),
                TrangThai = r["TrangThai"].ToString(),
                AnhBill = r.Table.Columns.Contains("AnhBill") && r["AnhBill"] != DBNull.Value ? r["AnhBill"].ToString() : ""
            };
        }

        public static int UpdateAnhBill(int maDH, string anhBill)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE DonHang SET AnhBill=@a, TrangThai='Chờ xử lý' WHERE MaDH=@id",
                new MySqlParameter("@a", (object)anhBill ?? DBNull.Value),
                new MySqlParameter("@id", maDH));
        }

        public static List<DonHang> GetAll()
        {
            var list = new List<DonHang>();
            var dt = DbHelper.ExecuteQuery(
                @"SELECT dh.*, kh.HoTen AS TenKH
                  FROM DonHang dh INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                  ORDER BY dh.NgayDat DESC");
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<DonHang> GetByKhachHang(int maKH)
        {
            var list = new List<DonHang>();
            var dt = DbHelper.ExecuteQuery(
                @"SELECT dh.*, kh.HoTen AS TenKH
                  FROM DonHang dh INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                  WHERE dh.MaKH=@id ORDER BY dh.NgayDat DESC",
                new MySqlParameter("@id", maKH));
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<DonHang> GetByTrangThai(string trangThai)
        {
            var list = new List<DonHang>();
            var dt = DbHelper.ExecuteQuery(
                @"SELECT dh.*, kh.HoTen AS TenKH
                  FROM DonHang dh INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                  WHERE dh.TrangThai=@t ORDER BY dh.NgayDat DESC",
                new MySqlParameter("@t", trangThai ?? ""));
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static int DemTheoTrangThai(string trangThai)
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM DonHang WHERE TrangThai=@t",
                new MySqlParameter("@t", trangThai ?? ""));
            return Convert.ToInt32(o);
        }

        public static DonHang GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                @"SELECT dh.*, kh.HoTen AS TenKH
                  FROM DonHang dh INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                  WHERE dh.MaDH=@id",
                new MySqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            var dh = FromRow(dt.Rows[0]);
            dh.ChiTiet = ChiTietDonHang.GetByDonHang(id);
            return dh;
        }

        public static int Insert(DonHang dh, List<ChiTietDonHang> chiTiet)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        var cmd = new MySqlCommand(
                            @"INSERT INTO DonHang(MaKH, HoTenNhan, SDTNhan, DiaChiGiao, GhiChu, TongTien, TrangThai)
                              VALUES(@kh, @ht, @sdt, @dc, @gc, @tt, @tth);
                              SELECT LAST_INSERT_ID();", conn, tran);
                        cmd.Parameters.AddWithValue("@kh", dh.MaKH);
                        cmd.Parameters.AddWithValue("@ht", dh.HoTenNhan ?? "");
                        cmd.Parameters.AddWithValue("@sdt", dh.SDTNhan ?? "");
                        cmd.Parameters.AddWithValue("@dc", dh.DiaChiGiao ?? "");
                        cmd.Parameters.AddWithValue("@gc", (object)dh.GhiChu ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@tt", dh.TongTien);
                        cmd.Parameters.AddWithValue("@tth", dh.TrangThai ?? "Chờ thanh toán");
                        int maDH = Convert.ToInt32(cmd.ExecuteScalar());

                        foreach (var ct in chiTiet)
                        {
                            var cmdCT = new MySqlCommand(
                                @"INSERT INTO ChiTietDonHang(MaDH, MaSP, SoLuong, DonGia)
                                  VALUES(@dh, @sp, @sl, @dg)", conn, tran);
                            cmdCT.Parameters.AddWithValue("@dh", maDH);
                            cmdCT.Parameters.AddWithValue("@sp", ct.MaSP);
                            cmdCT.Parameters.AddWithValue("@sl", ct.SoLuong);
                            cmdCT.Parameters.AddWithValue("@dg", ct.DonGia);
                            cmdCT.ExecuteNonQuery();

                            var cmdUpd = new MySqlCommand(
                                "UPDATE SanPham SET SoLuong = SoLuong - @sl WHERE MaSP=@id", conn, tran);
                            cmdUpd.Parameters.AddWithValue("@sl", ct.SoLuong);
                            cmdUpd.Parameters.AddWithValue("@id", ct.MaSP);
                            cmdUpd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        return maDH;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int UpdateTrangThai(int maDH, string trangThai)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE DonHang SET TrangThai=@t WHERE MaDH=@id",
                new MySqlParameter("@t", trangThai ?? ""),
                new MySqlParameter("@id", maDH));
        }

        public static int Delete(int id)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM DonHang WHERE MaDH=@id",
                new MySqlParameter("@id", id));
        }

        public static decimal TongDoanhThu()
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COALESCE(SUM(TongTien),0) FROM DonHang WHERE TrangThai='Hoàn thành'");
            return Convert.ToDecimal(o);
        }

        public static int DemDonHang()
        {
            var o = DbHelper.ExecuteScalar("SELECT COUNT(*) FROM DonHang");
            return Convert.ToInt32(o);
        }

        public static int DemDonChoXuLy()
        {
            var o = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM DonHang WHERE TrangThai='Chờ xử lý'");
            return Convert.ToInt32(o);
        }
    }
}
