using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace webcuanen.Models
{
    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
        public decimal DonGia { get; set; }
        public string DonVi { get; set; }
        public int SoLuong { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public DateTime NgayTao { get; set; }
        public bool NoiBat { get; set; }

        private static SanPham FromRow(DataRow r)
        {
            return new SanPham
            {
                MaSP = (int)r["MaSP"],
                TenSP = r["TenSP"].ToString(),
                MaLoai = (int)r["MaLoai"],
                TenLoai = r.Table.Columns.Contains("TenLoai") && r["TenLoai"] != DBNull.Value ? r["TenLoai"].ToString() : "",
                DonGia = Convert.ToDecimal(r["DonGia"]),
                DonVi = r["DonVi"] == DBNull.Value ? "" : r["DonVi"].ToString(),
                SoLuong = Convert.ToInt32(r["SoLuong"]),
                MoTa = r["MoTa"] == DBNull.Value ? "" : r["MoTa"].ToString(),
                HinhAnh = r["HinhAnh"] == DBNull.Value ? "" : r["HinhAnh"].ToString(),
                NgayTao = Convert.ToDateTime(r["NgayTao"]),
                NoiBat = Convert.ToBoolean(r["NoiBat"])
            };
        }

        private const string SELECT_SQL = @"
            SELECT sp.MaSP, sp.TenSP, sp.MaLoai, l.TenLoai, sp.DonGia, sp.DonVi,
                   sp.SoLuong, sp.MoTa, sp.HinhAnh, sp.NgayTao, sp.NoiBat
            FROM SanPham sp INNER JOIN LoaiSP l ON sp.MaLoai = l.MaLoai";

        public static List<SanPham> GetAll()
        {
            var list = new List<SanPham>();
            var dt = DbHelper.ExecuteQuery(SELECT_SQL + " ORDER BY sp.MaSP DESC");
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<SanPham> GetNoiBat(int top = 8)
        {
            var list = new List<SanPham>();
            var dt = DbHelper.ExecuteQuery(
                @"SELECT sp.MaSP, sp.TenSP, sp.MaLoai, l.TenLoai, sp.DonGia, sp.DonVi,
                        sp.SoLuong, sp.MoTa, sp.HinhAnh, sp.NgayTao, sp.NoiBat
                 FROM SanPham sp INNER JOIN LoaiSP l ON sp.MaLoai = l.MaLoai
                 WHERE sp.NoiBat = 1 ORDER BY sp.NgayTao DESC LIMIT @top",
                new MySqlParameter("@top", top));
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<SanPham> GetByLoai(int maLoai)
        {
            var list = new List<SanPham>();
            var dt = DbHelper.ExecuteQuery(
                SELECT_SQL + " WHERE sp.MaLoai=@id ORDER BY sp.TenSP",
                new MySqlParameter("@id", maLoai));
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<SanPham> Search(string keyword)
        {
            var list = new List<SanPham>();
            var dt = DbHelper.ExecuteQuery(
                SELECT_SQL + " WHERE sp.TenSP LIKE @kw ORDER BY sp.TenSP",
                new MySqlParameter("@kw", "%" + (keyword ?? "") + "%"));
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static SanPham GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                SELECT_SQL + " WHERE sp.MaSP=@id",
                new MySqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            return FromRow(dt.Rows[0]);
        }

        public static int Insert(SanPham sp)
        {
            return DbHelper.ExecuteNonQuery(
                @"INSERT INTO SanPham(TenSP, MaLoai, DonGia, DonVi, SoLuong, MoTa, HinhAnh, NoiBat)
                  VALUES(@ten, @loai, @gia, @dv, @sl, @mt, @ha, @nb)",
                new MySqlParameter("@ten", sp.TenSP ?? ""),
                new MySqlParameter("@loai", sp.MaLoai),
                new MySqlParameter("@gia", sp.DonGia),
                new MySqlParameter("@dv", (object)sp.DonVi ?? DBNull.Value),
                new MySqlParameter("@sl", sp.SoLuong),
                new MySqlParameter("@mt", (object)sp.MoTa ?? DBNull.Value),
                new MySqlParameter("@ha", (object)sp.HinhAnh ?? DBNull.Value),
                new MySqlParameter("@nb", sp.NoiBat));
        }

        public static int Update(SanPham sp)
        {
            return DbHelper.ExecuteNonQuery(
                @"UPDATE SanPham SET TenSP=@ten, MaLoai=@loai, DonGia=@gia, DonVi=@dv,
                                     SoLuong=@sl, MoTa=@mt, HinhAnh=@ha, NoiBat=@nb
                  WHERE MaSP=@id",
                new MySqlParameter("@ten", sp.TenSP ?? ""),
                new MySqlParameter("@loai", sp.MaLoai),
                new MySqlParameter("@gia", sp.DonGia),
                new MySqlParameter("@dv", (object)sp.DonVi ?? DBNull.Value),
                new MySqlParameter("@sl", sp.SoLuong),
                new MySqlParameter("@mt", (object)sp.MoTa ?? DBNull.Value),
                new MySqlParameter("@ha", (object)sp.HinhAnh ?? DBNull.Value),
                new MySqlParameter("@nb", sp.NoiBat),
                new MySqlParameter("@id", sp.MaSP));
        }

        public static int Delete(int id)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM SanPham WHERE MaSP=@id",
                new MySqlParameter("@id", id));
        }

        public static int GiamSoLuong(int maSP, int soLuong)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE SanPham SET SoLuong = SoLuong - @sl WHERE MaSP=@id AND SoLuong >= @sl",
                new MySqlParameter("@sl", soLuong),
                new MySqlParameter("@id", maSP));
        }
    }
}
