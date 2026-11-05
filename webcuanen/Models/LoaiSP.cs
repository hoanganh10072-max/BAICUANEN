using System.Collections.Generic;
using MySqlConnector;

namespace webcuanen.Models
{
    public class LoaiSP
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string MoTa { get; set; }

        public string Icon
        {
            get
            {
                var name = (TenLoai ?? "").ToLower();
                if (name.Contains("xi măng") || name.Contains("xi mang")) return "🏗️";
                if (name.Contains("gạch") || name.Contains("gach")) return "🧱";
                if (name.Contains("sắt") || name.Contains("thép") || name.Contains("sat") || name.Contains("thep")) return "🔩";
                if (name.Contains("cát") || name.Contains("đá") || name.Contains("cat") || name.Contains("da")) return "⛰️";
                if (name.Contains("sơn") || name.Contains("son")) return "🎨";
                if (name.Contains("điện") || name.Contains("nước") || name.Contains("dien") || name.Contains("nuoc")) return "🔌";
                if (name.Contains("gỗ") || name.Contains("go")) return "🪵";
                if (name.Contains("kính") || name.Contains("kinh")) return "🪟";
                if (name.Contains("ống") || name.Contains("ong")) return "🚿";
                if (name.Contains("khóa") || name.Contains("khoa")) return "🔒";
                if (name.Contains("dụng cụ") || name.Contains("dung cu")) return "🔧";
                return "📦";
            }
        }

        public static List<LoaiSP> GetAll()
        {
            var list = new List<LoaiSP>();
            var dt = DbHelper.ExecuteQuery("SELECT MaLoai, TenLoai, MoTa FROM LoaiSP ORDER BY TenLoai");
            foreach (System.Data.DataRow r in dt.Rows)
            {
                list.Add(new LoaiSP
                {
                    MaLoai = (int)r["MaLoai"],
                    TenLoai = r["TenLoai"].ToString(),
                    MoTa = r["MoTa"] == System.DBNull.Value ? "" : r["MoTa"].ToString()
                });
            }
            return list;
        }

        public static LoaiSP GetById(int id)
        {
            var dt = DbHelper.ExecuteQuery(
                "SELECT MaLoai, TenLoai, MoTa FROM LoaiSP WHERE MaLoai=@id",
                new MySqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new LoaiSP
            {
                MaLoai = (int)r["MaLoai"],
                TenLoai = r["TenLoai"].ToString(),
                MoTa = r["MoTa"] == System.DBNull.Value ? "" : r["MoTa"].ToString()
            };
        }

        public static int Insert(LoaiSP l)
        {
            return DbHelper.ExecuteNonQuery(
                "INSERT INTO LoaiSP(TenLoai, MoTa) VALUES(@t, @m)",
                new MySqlParameter("@t", l.TenLoai ?? ""),
                new MySqlParameter("@m", (object)l.MoTa ?? System.DBNull.Value));
        }

        public static int Update(LoaiSP l)
        {
            return DbHelper.ExecuteNonQuery(
                "UPDATE LoaiSP SET TenLoai=@t, MoTa=@m WHERE MaLoai=@id",
                new MySqlParameter("@t", l.TenLoai ?? ""),
                new MySqlParameter("@m", (object)l.MoTa ?? System.DBNull.Value),
                new MySqlParameter("@id", l.MaLoai));
        }

        public static int Delete(int id)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM LoaiSP WHERE MaLoai=@id",
                new MySqlParameter("@id", id));
        }
    }
}
