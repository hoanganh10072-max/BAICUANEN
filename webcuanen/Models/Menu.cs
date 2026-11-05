using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace webcuanen.Models
{
    public class Menu
    {
        public int MaMenu { get; set; }
        public string TenMenu { get; set; }
        public string Url { get; set; }
        public int ThuTu { get; set; }
        public bool HienThi { get; set; } = true;

        private static Menu FromRow(DataRow r)
        {
            return new Menu
            {
                MaMenu = (int)r["MaMenu"],
                TenMenu = r["TenMenu"].ToString(),
                Url = r["Url"].ToString(),
                ThuTu = Convert.ToInt32(r["ThuTu"]),
                HienThi = Convert.ToBoolean(r["HienThi"])
            };
        }

        public static List<Menu> GetAll()
        {
            var list = new List<Menu>();
            var dt = DbHelper.ExecuteQuery(
                "SELECT MaMenu, TenMenu, Url, ThuTu, HienThi FROM Menu ORDER BY ThuTu, MaMenu");
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static List<Menu> GetVisible()
        {
            var list = new List<Menu>();
            var dt = DbHelper.ExecuteQuery(
                "SELECT MaMenu, TenMenu, Url, ThuTu, HienThi FROM Menu WHERE HienThi=1 ORDER BY ThuTu, MaMenu");
            foreach (DataRow r in dt.Rows) list.Add(FromRow(r));
            return list;
        }

        public static Menu GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT MaMenu, TenMenu, Url, ThuTu, HienThi FROM Menu WHERE MaMenu=@id",
                new MySqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            return FromRow(dt.Rows[0]);
        }

        public static int Insert(Menu m)
        {
            return DbHelper.ExecuteNonQuery(
                "INSERT INTO Menu(TenMenu, Url, ThuTu, HienThi) VALUES(@t, @u, @tt, @h)",
                new MySqlParameter("@t", m.TenMenu ?? ""),
                new MySqlParameter("@u", m.Url ?? ""),
                new MySqlParameter("@tt", m.ThuTu),
                new MySqlParameter("@h", m.HienThi));
        }

        public static int Update(Menu m)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE Menu SET TenMenu=@t, Url=@u, ThuTu=@tt, HienThi=@h WHERE MaMenu=@id",
                new MySqlParameter("@t", m.TenMenu ?? ""),
                new MySqlParameter("@u", m.Url ?? ""),
                new MySqlParameter("@tt", m.ThuTu),
                new MySqlParameter("@h", m.HienThi),
                new MySqlParameter("@id", m.MaMenu));
        }

        public static int Delete(int id)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM Menu WHERE MaMenu=@id",
                new MySqlParameter("@id", id));
        }
    }
}
